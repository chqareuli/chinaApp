using System.Text.Json;
using System.Xml.Linq;
using Chiniseapp.Application.Entries;
using Chiniseapp.Domain.Entities;
using Chiniseapp.Domain.Enums;
using Chiniseapp.Infrastructure;
using Chiniseapp.Infrastructure.Entries;
using Chiniseapp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Chiniseapp.Tests;

public class XrBracketRepairPostgresTests
{
    [LocalPostgresFact]
    public async Task ScopedRepairPreservesTargetsBumpsVersionAndExportsClosingBracketOutsideRef()
    {
        var connection = new NpgsqlConnectionStringBuilder(Environment.GetEnvironmentVariable("CHINESE_TEST_POSTGRES"));
        Assert.Contains(connection.Host, new[]{"localhost","127.0.0.1","::1"});
        connection.Database="postgres"; connection.Pooling=false;
        var database="chinese_xr_repair_test_"+Guid.NewGuid().ToString("N");
        await using var admin=new NpgsqlConnection(connection.ConnectionString);
        await admin.OpenAsync();
        await using(var create=new NpgsqlCommand($"CREATE DATABASE {database}",admin)) await create.ExecuteNonQueryAsync();
        try
        {
            connection.Database=database;
            var config=new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string,string?> {
                ["ConnectionStrings:DefaultConnection"]=connection.ConnectionString }).Build();
            await using var provider=new ServiceCollection().AddInfrastructure(config).BuildServiceProvider();
            await using var scope=provider.CreateAsyncScope();
            var db=scope.ServiceProvider.GetRequiredService<ChiniseDbContext>();
            await db.Database.MigrateAsync();
            var now=DateTime.UtcNow;
            db.Editors.Add(new Editor{Id=1,Email="repair@example.test",DisplayName="Fixture editor",Role=EditorRole.SuperAdmin,CreatedAtUtc=now});
            foreach(var (id,lemma) in new[]{(73,"不下"),(271,"不下于")})
                db.Entries.Add(new Entry{Id=id,Lemma=lemma,SearchNormalizedTitle=lemma,CreatedByEditorId=1,LastEditorEditorId=1,CreatedAtUtc=now,UpdatedAtUtc=now});
            const string broken="(ასევე 不下  არანაკლებ; სულ მცირე; მინიმუმ.";
            var attributes=JsonSerializer.Serialize(new {type="seeAlso",label="ასევე",target="不下",targetEntryId=73,targetEntryLemma="不下",displayText="(ასევე 不下",placement="Inline",textField="definition",textOffset=0,
                targets=new[]{new{id="7798e37e46554189ba96a4dab4c22c83",target="不下",targetEntryId=73,targetEntryLemma="不下",displayText="不下",textOffset=7}}});
            Segment Node(int id,int? parent,SegmentType type,string? value=null) => new(){Id=id,EntryId=271,ParentSegmentId=parent,SegmentType=type,Value=value,CreatedAtUtc=now,UpdatedAtUtc=now};
            var xr=Node(5378,5375,SegmentType.Xr,"不下");xr.Attributes=attributes;xr.Placement=Placement.Inline;
            db.Segments.AddRange(Node(5373,null,SegmentType.GramGrp),Node(5374,5373,SegmentType.Pos,"动"),Node(5375,5373,SegmentType.Sense),Node(5377,5375,SegmentType.Definition,broken),xr);
            await db.SaveChangesAsync();
            var storedAttributes=(await db.Segments.AsNoTracking().SingleAsync(s=>s.Id==5378)).Attributes;
            var sql=await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory,"Fixtures","repair-entry-271-bracket.sql"));
            async Task Repair()
            {
                await using var repairConnection=new NpgsqlConnection(connection.ConnectionString);
                await repairConnection.OpenAsync();
                await using var command=new NpgsqlCommand(sql,repairConnection);
                await command.ExecuteNonQueryAsync();
            }
            // A concurrent editorial change must fail closed, without partial updates.
            await db.Segments.Where(s=>s.Id==5377).ExecuteUpdateAsync(s=>s.SetProperty(x=>x.Value,"Changed by editor"));
            await Assert.ThrowsAsync<PostgresException>(Repair);
            Assert.Equal(storedAttributes,(await db.Segments.AsNoTracking().SingleAsync(s=>s.Id==5378)).Attributes);
            await db.Segments.Where(s=>s.Id==5377).ExecuteUpdateAsync(s=>s.SetProperty(x=>x.Value,broken));
            db.ChangeTracker.Clear();
            var entries=scope.ServiceProvider.GetRequiredService<IEntryService>();
            var before=(await entries.GetAsync(271,EditorRole.SuperAdmin))!;
            await Repair();db.ChangeTracker.Clear();
            var after=(await entries.GetAsync(271,EditorRole.SuperAdmin))!;
            Assert.NotEqual(before.RowVersion,after.RowVersion);
            var expected="(ასევე 不下)  არანაკლებ; სულ მცირე; მინიმუმ.";
            var json=JsonSerializer.SerializeToElement(EntryExportSerializer.DictionaryContent(after),new JsonSerializerOptions(JsonSerializerDefaults.Web));
            var sense=json.GetProperty("gramGroups")[0].GetProperty("senses")[0];
            Assert.Equal(expected,sense.GetProperty("definition").GetString());
            Assert.Equal(expected,sense.GetProperty("displayText").GetString());
            var reference=sense.GetProperty("crossReferences")[0];
            Assert.Equal("(ასევე 不下)",reference.GetProperty("displayText").GetString());
            Assert.Equal(0,reference.GetProperty("textOffset").GetInt32());
            Assert.Equal(10,reference.GetProperty("textLength").GetInt32());
            var target=reference.GetProperty("targets")[0];
            Assert.Equal(73,target.GetProperty("targetEntryId").GetInt32());
            Assert.Equal("7798e37e46554189ba96a4dab4c22c83",target.GetProperty("id").GetString());
            Assert.Equal(7,target.GetProperty("textOffset").GetInt32());
            Assert.Equal(2,target.GetProperty("textLength").GetInt32());
            XNamespace tei="http://www.tei-c.org/ns/1.0";
            var xml=XDocument.Parse(EntryExportSerializer.Xml([after]));
            var link=xml.Descendants(tei+"ref").Single();
            Assert.Equal("不下",link.Value);Assert.Equal("#entry-73",link.Attribute("target")!.Value);
            Assert.Equal(")",Assert.IsType<XText>(link.NextNode).Value);
            Assert.Equal(expected,xml.Descendants(tei+"def").Single().Value);
            await Repair();db.ChangeTracker.Clear();
            Assert.Equal(after.RowVersion,(await entries.GetAsync(271,EditorRole.SuperAdmin))!.RowVersion);
            Assert.Equal(1,(await db.Entries.FindAsync(271))!.LastEditorEditorId);
        }
        finally {await using var drop=new NpgsqlCommand($"DROP DATABASE {database} WITH (FORCE)",admin);await drop.ExecuteNonQueryAsync();}
    }
}
