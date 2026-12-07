using System.Security.Claims;
using System.Text.Json;
using Chiniseapp.Api.Controllers;
using Chiniseapp.Domain.Entities;
using Chiniseapp.Domain.Enums;
using Chiniseapp.Infrastructure;
using Chiniseapp.Infrastructure.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Chiniseapp.Tests;

public class EntryHistoryPostgresTests
{
    [LocalPostgresFact]
    public async Task History_returns_only_this_entry_newest_first_with_field_descriptions_and_permissions()
    {
        var connection = new NpgsqlConnectionStringBuilder(Environment.GetEnvironmentVariable("CHINESE_TEST_POSTGRES"));
        Assert.Contains(connection.Host, new[] { "localhost", "127.0.0.1", "::1" });
        var database = "chinese_history_test_" + Guid.NewGuid().ToString("N");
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
            var editor = new Editor { Email = "history@example.test", DisplayName = "History Editor", Role = EditorRole.SuperAdmin, CreatedAtUtc = DateTime.UtcNow };
            var entry = new Entry { Lemma = "漭", Status = EntryStatus.NewEntry, CreatedAtUtc = DateTime.UtcNow, UpdatedAtUtc = DateTime.UtcNow };
            db.Editors.Add(editor);
            await db.SaveChangesAsync();
            entry.CreatedByEditorId = entry.LastEditorEditorId = editor.Id;
            db.Entries.Add(entry);
            await db.SaveChangesAsync();
            var time = DateTime.UtcNow;
            AuditLogEntry Audit(int entityId, AuditAction action, DateTime at) => new() {
                EntityType = nameof(Entry), EntityId = entityId, Action = action,
                PerformedByEditorId = editor.Id, PerformedAtUtc = at };
            var edit = Audit(entry.Id, AuditAction.ContentEdited, time);
            edit.OldValue = """{"content":{"Senses":[{"Definition":"old"}]}}""";
            edit.NewValue = """{"content":{"Senses":[{"Definition":"new"}]}}""";
            var status = Audit(entry.Id, AuditAction.StatusChanged, time);
            status.OldValue = """{"status":"ZhReview"}""";
            status.NewValue = """{"status":"KaReview"}""";
            db.AuditLogEntries.AddRange(Audit(entry.Id, AuditAction.CommentAdded, time.AddMinutes(-1)), edit, status,
                Audit(entry.Id + 1, AuditAction.ContentEdited, time.AddMinutes(1)));
            await db.SaveChangesAsync();
            var controller = new EditorialActivityController(db) { ControllerContext = new() { HttpContext = new DefaultHttpContext {
                User = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, editor.Id.ToString()),
                    new Claim(ClaimTypes.Role, nameof(EditorRole.SuperAdmin))], "Test")) } } };
            var response = Assert.IsType<OkObjectResult>(await controller.History(entry.Id, default));
            using var json = JsonDocument.Parse(JsonSerializer.Serialize(response.Value));
            var rows = json.RootElement.EnumerateArray().ToArray();
            Assert.Equal(3, rows.Length);
            Assert.Equal("StatusChanged", rows[0].GetProperty("Action").GetString());
            Assert.Equal("History Editor", rows[0].GetProperty("PerformedByDisplayName").GetString());
            Assert.Contains("Definitions", rows[1].GetProperty("Notes").GetString());
            Assert.Equal("CommentAdded", rows[2].GetProperty("Action").GetString());
            Assert.IsType<NotFoundResult>(await controller.History(entry.Id + 99, default));
        }
        finally
        {
            await using var drop = new NpgsqlCommand($"DROP DATABASE {database} WITH (FORCE)", admin);
            await drop.ExecuteNonQueryAsync();
        }
    }
}
