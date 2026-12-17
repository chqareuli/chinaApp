using Chiniseapp.Application.Entries;
using Chiniseapp.Domain.Entities;
using Chiniseapp.Domain.Enums;
using Chiniseapp.Domain.Rules;
using Chiniseapp.Infrastructure;
using Chiniseapp.Infrastructure.Entries;
using Chiniseapp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Chiniseapp.Tests;

public class PosUniquenessPostgresTests
{
    [LocalPostgresFact]
    public async Task PersistedDuplicatePosBlocksEverySaveAndWorkingTransitionWithoutSideEffects()
    {
        var connection = new NpgsqlConnectionStringBuilder(Environment.GetEnvironmentVariable("CHINESE_TEST_POSTGRES"));
        Assert.Contains(connection.Host, new[] { "localhost", "127.0.0.1", "::1" });
        var database = "chinese_pos_test_" + Guid.NewGuid().ToString("N");
        connection.Database = "postgres"; connection.Pooling = false;
        await using var admin = new NpgsqlConnection(connection.ConnectionString);
        await admin.OpenAsync();
        await using (var create = new NpgsqlCommand($"CREATE DATABASE {database}", admin)) await create.ExecuteNonQueryAsync();
        try
        {
            connection.Database = database;
            var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string,string?> {
                ["ConnectionStrings:DefaultConnection"] = connection.ConnectionString }).Build();
            await using var provider = new ServiceCollection().AddInfrastructure(configuration).BuildServiceProvider();
            await using var scope = provider.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<ChiniseDbContext>();
            await db.Database.MigrateAsync();
            var creator = new Editor { Email="pos-creator@example.test",DisplayName="Creator",Role=EditorRole.SuperAdmin,CreatedAtUtc=DateTime.UtcNow };
            var actor = new Editor { Email="pos-actor@example.test",DisplayName="Actor",Role=EditorRole.SuperAdmin,CreatedAtUtc=DateTime.UtcNow };
            var ce = new Editor { Email="ce@example.test",DisplayName="CE",Role=EditorRole.Editor,CreatedAtUtc=DateTime.UtcNow };
            db.Editors.AddRange(creator,actor,ce);
            db.ControlledVocabularies.Add(new(){Category=VocabularyCategory.Pos,Code="pos-test",DisplayZh="测试",IsActive=true});
            await db.SaveChangesAsync();
            var service = scope.ServiceProvider.GetRequiredService<IEntryService>();
            var created = await service.CreateAsync(new("同词性",null){Pinyins=["tóngcíxìng"]},creator.Id,creator.Role);
            var group = new GramGroupDto { Pos="pos-test",Senses=[new(1,"meaning",[])] };
            // Simulate existing corrupted/imported data rather than using the protected content endpoint.
            var mapper = new EntryTreeMapper(created.Id,[],DateTime.UtcNow);
            mapper.Apply(new(null,null,[],0){GramGroups=[group,group]});
            db.Segments.AddRange(mapper.Nodes);await db.SaveChangesAsync();db.ChangeTracker.Clear();

            foreach (var status in Enum.GetValues<EntryStatus>())
            {
                var record = await db.Entries.SingleAsync(e=>e.Id==created.Id);
                record.Status=status;record.StatusPriority=EntryStatusPriority.For(status);
                await db.SaveChangesAsync();db.ChangeTracker.Clear();
                var detail=(await service.GetAsync(created.Id,EditorRole.SuperAdmin))!;
                var before=await db.Entries.AsNoTracking().SingleAsync(e=>e.Id==created.Id);
                var tree=EntryTreeMapper.Read(await db.Segments.AsNoTracking().Where(s=>s.EntryId==created.Id).ToListAsync()) with {RowVersion=detail.RowVersion};
                var saveError=await Assert.ThrowsAsync<EntryValidationException>(()=>service.SaveContentAsync(created.Id,tree,actor.Id,actor.Role));
                Assert.Equal(EntryValidationMessages.DuplicatePos,saveError.Message);
                db.ChangeTracker.Clear();
                var target=status==EntryStatus.Ready ? EntryStatus.ZhReview : EntryStatus.Ready;
                var transitionError=await Assert.ThrowsAsync<EntryValidationException>(()=>service.ChangeStatusAsync(created.Id,target,actor.Id));
                Assert.Contains(transitionError.Issues,i=>i.Path=="entry/G2/pos" && i.Message==EntryValidationMessages.DuplicatePos);
                db.ChangeTracker.Clear();
                var after=await db.Entries.AsNoTracking().SingleAsync(e=>e.Id==created.Id);
                Assert.Equal(before.Status,after.Status);Assert.Equal(before.LastEditorEditorId,after.LastEditorEditorId);
                Assert.Equal(before.UpdatedAtUtc,after.UpdatedAtUtc);Assert.Equal(before.MainAuthorEditorId,after.MainAuthorEditorId);
                Assert.Empty(await db.ScoreEntries.Where(s=>s.EntryId==created.Id).ToListAsync());
                Assert.Empty(await db.AuditLogEntries.Where(a=>a.EntityType==nameof(Entry) && a.EntityId==created.Id).ToListAsync());
            }
            // Recovery transitions operate on the saved version and do not validate working content.
            await service.ChangeStatusAsync(created.Id,EntryStatus.NewEntry,actor.Id);
            await service.ChangeStatusAsync(created.Id,EntryStatus.Archived,actor.Id);
            var complete=await service.CreateAsync(new("权限",null){Pinyins=["quánxiàn"]},creator.Id,creator.Role);
            await service.SaveContentAsync(complete.Id,new(null,null,[],complete.RowVersion){GramGroups=[group]},creator.Id,creator.Role);
            await service.ChangeStatusAsync(complete.Id,EntryStatus.Published,creator.Id);
            var capabilities=(await service.GetAsync(complete.Id,ce.Role))!.Capabilities;
            Assert.Contains("Ready",capabilities.AllowedStatusTransitions);
            var returned=await service.ChangeStatusAsync(complete.Id,EntryStatus.Ready,ce.Id);
            Assert.Equal("Ready",returned.Status);Assert.Equal(creator.DisplayName,returned.MainAuthorDisplayName);
            Assert.Equal(ce.DisplayName,returned.LastEditorDisplayName);
            await Assert.ThrowsAsync<EntryStatusTransitionForbiddenException>(()=>service.ChangeStatusAsync(complete.Id,EntryStatus.Published,ce.Id));
        }
        finally
        {
            await using var drop = new NpgsqlCommand($"DROP DATABASE {database} WITH (FORCE)",admin);
            await drop.ExecuteNonQueryAsync();
        }
    }
}
