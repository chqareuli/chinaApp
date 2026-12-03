using System.Text.Json;
using Chiniseapp.Application.Entries;
using Chiniseapp.Domain.Entities;
using Chiniseapp.Domain.Enums;
using Chiniseapp.Infrastructure;
using Chiniseapp.Infrastructure.Entries;
using Chiniseapp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Chiniseapp.Tests;

public class EditorialNotesMigrationPostgresTests
{
    [LocalPostgresFact]
    public async Task UpdatesOnlyVerifiedWrongLinkAndAddsAllRequestedAbbreviations()
    {
        var connection = new NpgsqlConnectionStringBuilder(Environment.GetEnvironmentVariable("CHINESE_TEST_POSTGRES"));
        Assert.Contains(connection.Host, new[] { "localhost", "127.0.0.1", "::1" });
        var database = "chinese_notes_test_" + Guid.NewGuid().ToString("N");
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
            await db.GetService<IMigrator>().MigrateAsync("20261028160000_AddUniqueEntryTitleIndex");
            var editor = new Editor { Email = "notes@example.test", DisplayName = "Notes", Role = EditorRole.SuperAdmin, CreatedAtUtc = DateTime.UtcNow };
            db.Editors.Add(editor);
            await db.SaveChangesAsync();
            foreach (var (id, lemma) in new[] { (2, "标测"), (3, "控"), (588, "贵") })
                db.Entries.Add(new Entry { Id = id, Lemma = lemma, SearchNormalizedTitle = lemma,
                    CreatedByEditorId = editor.Id, LastEditorEditorId = editor.Id,
                    CreatedAtUtc = DateTime.UtcNow, UpdatedAtUtc = DateTime.UtcNow });
            await db.SaveChangesAsync();
            const string attributes = """{"type":"antonym","label":"იხ. ანტ.","target":"贵","targetEntryId":2,"targetEntryLemma":"贵","placement":"Inline","textField":"definition","textOffset":34,"displayText":"იხ. ანტ. 贵"}""";
            db.Segments.Add(new Segment { Id = 624, EntryId = 3, SegmentType = SegmentType.Xr, Value = "贵", Attributes = attributes });
            db.Segments.Add(new Segment { Id = 625, EntryId = 3, SegmentType = SegmentType.Xr, Value = "别", Attributes = """{"target":"别","targetEntryId":2,"targetEntryLemma":"别"}""" });
            await db.SaveChangesAsync();
            await db.Database.MigrateAsync();
            db.ChangeTracker.Clear();
            var repaired = await db.Segments.SingleAsync(s => s.Id == 624);
            using var original = JsonDocument.Parse(attributes);
            using var updated = JsonDocument.Parse(repaired.Attributes!);
            Assert.Equal(588, updated.RootElement.GetProperty("targetEntryId").GetInt32());
            foreach (var property in original.RootElement.EnumerateObject().Where(p => p.Name != "targetEntryId"))
                Assert.Equal(property.Value.ToString(), updated.RootElement.GetProperty(property.Name).ToString());
            Assert.Equal("贵", repaired.Value);
            var reference = JsonSerializer.Deserialize<CrossReferenceDto>(repaired.Attributes!, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
            var detail = new EntryDetail(3, "控", null, "Ready", null, "Test editor", DateTime.UtcNow, DateTime.UtcNow, 1, [], new(true, [])) {
                Senses = [new(1, new string(' ', 34) + reference.DisplayText, []) { CrossReferences = [reference] }]
            };
            var exported = JsonSerializer.SerializeToElement(EntryExportSerializer.DictionaryContent(detail), new JsonSerializerOptions(JsonSerializerDefaults.Web));
            Assert.Equal(588, exported.GetProperty("senses")[0].GetProperty("crossReferences")[0].GetProperty("targetEntryId").GetInt32());
            Assert.Contains("target=\"#entry-588\"", EntryExportSerializer.Xml([detail]));
            using var unrelated = JsonDocument.Parse((await db.Segments.SingleAsync(s => s.Id == 625)).Attributes!);
            Assert.Equal(2, unrelated.RootElement.GetProperty("targetEntryId").GetInt32());
            var abbreviations = await db.ControlledVocabularies.Where(v => v.Category == VocabularyCategory.Abbr && v.IsActive).OrderBy(v => v.SortOrder).ToListAsync();
            Assert.Equal(28, abbreviations.Count);
            Assert.Contains(abbreviations, v => v.Code == "იაპ.");
            Assert.Contains(abbreviations, v => v.Code == "კორ.");
            Assert.Contains(abbreviations, v => v.Code == "სანსკრ.");
            Assert.All(abbreviations, v => Assert.Equal(v.Code, v.DisplayZh));
        }
        finally
        {
            await using var drop = new NpgsqlCommand($"DROP DATABASE {database} WITH (FORCE)", admin);
            await drop.ExecuteNonQueryAsync();
        }
    }
}
