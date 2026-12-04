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
            foreach (var (id, lemma) in new[] { (2, "标测"), (3, "控"), (588, "贵"), (220,"弥勒"), (222,"马铃薯"), (268,"分米") })
                db.Entries.Add(new Entry { Id = id, Lemma = lemma, SearchNormalizedTitle = lemma,
                    CreatedByEditorId = editor.Id, LastEditorEditorId = editor.Id,
                    CreatedAtUtc = DateTime.UtcNow, UpdatedAtUtc = DateTime.UtcNow });
            await db.SaveChangesAsync();
            const string attributes = """{"type":"antonym","label":"იხ. ანტ.","target":"贵","targetEntryId":2,"targetEntryLemma":"贵","placement":"Inline","textField":"definition","textOffset":34,"displayText":"იხ. ანტ. 贵"}""";
            db.Segments.Add(new Segment { Id = 624, EntryId = 3, SegmentType = SegmentType.Xr, Value = "贵", Attributes = attributes });
            db.Segments.Add(new Segment { Id = 625, EntryId = 3, SegmentType = SegmentType.Xr, Value = "别", Attributes = """{"target":"别","targetEntryId":2,"targetEntryLemma":"别"}""" });
            var scopeRepairs = new[] { (Entry:220, Group:4291, Xr:4294, Target:"弥勒佛"), (Entry:222, Group:4302, Xr:4304, Target:"土豆儿"), (Entry:268, Group:5343, Xr:5346, Target:"公寸") };
            foreach (var row in scopeRepairs)
            {
                db.Segments.Add(new Segment { Id=row.Group, EntryId=row.Entry, SegmentType=SegmentType.GramGrp });
                db.Segments.Add(new Segment { Id=row.Group+1, EntryId=row.Entry, ParentSegmentId=row.Group, SegmentType=SegmentType.Pos, Value="名" });
                db.Segments.Add(new Segment { Id=row.Xr, EntryId=row.Entry, SegmentType=SegmentType.Xr, Placement=Placement.Attached, OrderIndex=1,
                    Attributes=JsonSerializer.Serialize(new { type="seeAlso", target=row.Target, displayText=$"(ასევე {row.Target})", targets=new[] { new { id="stable-target", target=row.Target, textOffset=7, displayText=row.Target, targetEntryId=588 } } }) });
            }
            db.Segments.Add(new Segment { Id=6000, EntryId=220, SegmentType=SegmentType.Xr, Placement=Placement.Attached,
                Attributes="""{"type":"seeAlso","target":"弥勒佛"}""" });
            await db.SaveChangesAsync();
            var referenceBefore = await db.Segments.AsNoTracking().Where(s=>scopeRepairs.Select(r=>r.Xr).Contains(s.Id)).ToDictionaryAsync(s=>s.Id);
            var entryBefore = await db.Entries.AsNoTracking().Where(e=>scopeRepairs.Select(r=>r.Entry).Contains(e.Id))
                .Select(e=>new { e.Id,e.UpdatedAtUtc,Version=EF.Property<uint>(e,"xmin") }).ToDictionaryAsync(e=>e.Id);
            await db.Database.MigrateAsync();
            db.ChangeTracker.Clear();
            foreach (var row in scopeRepairs)
            {
                var referenceAfter=await db.Segments.SingleAsync(s=>s.Id==row.Xr);
                Assert.Equal(row.Group,referenceAfter.ParentSegmentId);
                Assert.Equal(referenceBefore[row.Xr].Attributes,referenceAfter.Attributes);
                Assert.Equal(referenceBefore[row.Xr].OrderIndex,referenceAfter.OrderIndex);
                var entryAfter=await db.Entries.SingleAsync(e=>e.Id==row.Entry);
                Assert.Equal(entryBefore[row.Entry].UpdatedAtUtc,entryAfter.UpdatedAtUtc);
                Assert.NotEqual(entryBefore[row.Entry].Version,db.Entry(entryAfter).Property<uint>("xmin").CurrentValue);
            }
            Assert.Null((await db.Segments.SingleAsync(s=>s.Id==6000)).ParentSegmentId);
            Assert.Equal(3,await db.AuditLogEntries.CountAsync(a=>a.EntityType=="LegacyReferenceScopeRepair"));
            var scopeMigration=new Chiniseapp.Infrastructure.Persistence.Migrations.RepairVerifiedImportedPosReferences();
            foreach (var operation in scopeMigration.UpOperations.OfType<Microsoft.EntityFrameworkCore.Migrations.Operations.SqlOperation>())
                await db.Database.ExecuteSqlRawAsync(operation.Sql);
            Assert.Equal(3,await db.AuditLogEntries.CountAsync(a=>a.EntityType=="LegacyReferenceScopeRepair"));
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
