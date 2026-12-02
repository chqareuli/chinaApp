using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Chiniseapp.Api.Controllers;
using Chiniseapp.Application.Entries;
using Chiniseapp.Domain.Entities;
using Chiniseapp.Domain.Enums;
using Chiniseapp.Infrastructure;
using Chiniseapp.Infrastructure.Entries;
using Chiniseapp.Infrastructure.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Chiniseapp.Tests;

public class EntryExportPostgresTests
{
    [LocalPostgresFact]
    public async Task DownloadsKeepUnicodeReadableAndPreserveContentStructureAndFilters()
    {
        var connection = new NpgsqlConnectionStringBuilder(Environment.GetEnvironmentVariable("CHINESE_TEST_POSTGRES"));
        Assert.Contains(connection.Host, new[] { "localhost", "127.0.0.1", "::1" });
        var database = "chinese_exports_test_" + Guid.NewGuid().ToString("N");
        connection.Database = "postgres";
        connection.Pooling = false;
        await using var admin = new NpgsqlConnection(connection.ConnectionString);
        await admin.OpenAsync();
        await using (var create = new NpgsqlCommand($"CREATE DATABASE {database}", admin)) await create.ExecuteNonQueryAsync();
        try
        {
            connection.Database = database;
            var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
                { ["ConnectionStrings:DefaultConnection"] = connection.ConnectionString }).Build();
            await using var provider = new ServiceCollection().AddInfrastructure(config).BuildServiceProvider();
            await using var scope = provider.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<ChiniseDbContext>();
            await db.Database.MigrateAsync();
            var editor = new Editor { Email = "export@example.test", DisplayName = "ექსპორტი 学习",
                Role = EditorRole.SuperAdmin, CreatedAtUtc = DateTime.UtcNow };
            db.Editors.Add(editor);
            await db.SaveChangesAsync();
            var service = scope.ServiceProvider.GetRequiredService<IEntryService>();
            const string text = "ქართული 学习 Русский Ελληνικά العربية \"quoted\" \\ path\nnew line\ttab <tag>&";
            var statuses = new[] { EntryStatus.Ready, EntryStatus.Published, EntryStatus.ZhReview, EntryStatus.NewEntry, EntryStatus.Archived };
            var eligible = new List<int>();
            for (var i = 0; i < statuses.Length; i++)
            {
                var entry = await service.CreateAsync(new($"学习{i}", null), editor.Id, EditorRole.SuperAdmin);
                await service.SaveContentAsync(entry.Id, new(null, null, [], entry.RowVersion)
                    { Senses = [new(1, text, [new("学习中文", text)])] }, editor.Id, EditorRole.SuperAdmin);
                var row = await db.Entries.SingleAsync(e => e.Id == entry.Id);
                row.Status = statuses[i];
                row.UpdatedAtUtc = DateTime.UtcNow.AddDays(-2);
                db.SupportMaterials.Add(new() { EntryId = entry.Id, AuthorEditorId = editor.Id,
                    Language = "Other", CommentText = text, CreatedAtUtc = row.UpdatedAtUtc });
                db.ReferenceMaterials.Add(new() { EntryId = entry.Id, G1 = text, G2 = "学习",
                    G3 = "Русский", G4 = "", G5 = "ქართული", OriginalRawReferenceMaterial = text,
                    CreatedAtUtc = row.UpdatedAtUtc, UpdatedAtUtc = row.UpdatedAtUtc });
                if (i < 3) eligible.Add(entry.Id);
                await db.SaveChangesAsync();
            }
            var controller = new EntryExportsController(db, service)
            {
                ControllerContext = new() { HttpContext = new DefaultHttpContext {
                    User = new ClaimsPrincipal(new ClaimsIdentity([
                        new(ClaimTypes.NameIdentifier, editor.Id.ToString()),
                        new(ClaimTypes.Role, nameof(EditorRole.SuperAdmin))], "test")) } }
            };
            var defaultJson = new JsonSerializerOptions(JsonSerializerDefaults.Web) { WriteIndented = true };
            var utf8 = new UTF8Encoding(false, true);
            foreach (var format in new[] { "json", "helper", "reference" })
            {
                var file = Assert.IsType<FileContentResult>(await controller.Export(format, null, null, null, null, default));
                Assert.Equal("application/json", file.ContentType);
                Assert.Equal(format switch { "json" => "chinese-ge.json", "helper" => "chinese-ge-helper-materials.json",
                    _ => "chinese-ge-reference-materials.json" }, file.FileDownloadName);
                var output = utf8.GetString(file.FileContents);
                foreach (var word in new[] { "ქართული", "学习", "Русский", "Ελληνικά", "العربية" }) Assert.Contains(word, output);
                Assert.DoesNotContain("\\u5B66", output, StringComparison.OrdinalIgnoreCase);
                Assert.DoesNotContain("\\u10E5", output, StringComparison.OrdinalIgnoreCase);
                var parsed = JsonNode.Parse(output)!;
                Assert.Equal(3, parsed.AsArray().Count);
                object expected;
                if (format == "json")
                {
                    var entries = new List<object>();
                    foreach (var id in eligible) entries.Add(EntryExportSerializer.DictionaryContent((await service.GetAsync(id, EditorRole.SuperAdmin))!));
                    expected = entries;
                }
                else if (format == "reference") expected = await db.ReferenceMaterials.AsNoTracking().Where(r => eligible.Contains(r.EntryId))
                    .OrderBy(r => r.EntryId).ThenBy(r => r.Id)
                    .Select(r => new { r.Id, r.EntryId, r.G1, r.G2, r.G3, r.G4, r.G5,
                        r.OriginalRawReferenceMaterial, r.CreatedAtUtc, r.UpdatedAtUtc }).ToListAsync();
                else expected = await db.SupportMaterials.AsNoTracking().Where(h => eligible.Contains(h.EntryId))
                    .OrderBy(h => h.EntryId).ThenBy(h => h.Id)
                    .Select(h => new { h.Id, h.EntryId, h.Language, h.CommentText, h.CreatedAtUtc }).ToListAsync();
                Assert.True(JsonNode.DeepEquals(JsonNode.Parse(JsonSerializer.Serialize(expected, defaultJson)), parsed));

                var filtered = Assert.IsType<FileContentResult>(await controller.Export(format, EntryStatus.Ready,
                    editor.Id, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-3)), DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1)), default));
                Assert.Single(JsonNode.Parse(filtered.FileContents)!.AsArray());
                var empty = Assert.IsType<FileContentResult>(await controller.Export(format, null, editor.Id,
                    DateOnly.FromDateTime(DateTime.UtcNow), null, default));
                Assert.Empty(JsonNode.Parse(empty.FileContents)!.AsArray());
            }
        }
        finally
        {
            await using var drop = new NpgsqlCommand($"DROP DATABASE {database} WITH (FORCE)", admin);
            await drop.ExecuteNonQueryAsync();
        }
    }
}
