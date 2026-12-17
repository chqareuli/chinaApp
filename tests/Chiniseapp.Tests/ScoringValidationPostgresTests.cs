using Chiniseapp.Application.Accounting;
using Chiniseapp.Application.Comments;
using Chiniseapp.Application.Entries;
using Chiniseapp.Domain.Entities;
using Chiniseapp.Domain.Enums;
using Chiniseapp.Infrastructure;
using Chiniseapp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Chiniseapp.Tests;

public class ScoringValidationPostgresTests
{
    [LocalPostgresFact]
    public async Task FirstTransitionCreditsActorAndDraftContributorsAndArchiveRestoresExistingScores()
    {
        var connection = new NpgsqlConnectionStringBuilder(Environment.GetEnvironmentVariable("CHINESE_TEST_POSTGRES"));
        Assert.Contains(connection.Host,new[]{"localhost","127.0.0.1","::1"});
        var database = "chinese_scoring_v5_" + Guid.NewGuid().ToString("N");
        connection.Database="postgres"; connection.Pooling=false;
        await using var admin = new NpgsqlConnection(connection.ConnectionString);
        await admin.OpenAsync();
        await using(var create=new NpgsqlCommand($"CREATE DATABASE {database}",admin)) await create.ExecuteNonQueryAsync();
        try
        {
            connection.Database=database;
            var configuration=new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string,string?>{
                ["ConnectionStrings:DefaultConnection"]=connection.ConnectionString}).Build();
            await using var provider=new ServiceCollection().AddInfrastructure(configuration).BuildServiceProvider();
            int creator, promoter, contributor, assistant, commenter, entryId, raceEntryId;
            await using(var scope=provider.CreateAsyncScope())
            {
                var db=scope.ServiceProvider.GetRequiredService<ChiniseDbContext>();
                await db.Database.MigrateAsync();
                var people=Enumerable.Range(1,5).Select(i=>new Editor{Email=$"v5-{i}@example.test",DisplayName=$"Editor {i}",
                    Role=i==4?EditorRole.AssistantEditor:EditorRole.SuperAdmin,CreatedAtUtc=DateTime.UtcNow}).ToArray();
                db.Editors.AddRange(people);
                db.ControlledVocabularies.Add(new(){Category=VocabularyCategory.Style,Code="v5-style",DisplayZh="v5",IsActive=true});
                await db.SaveChangesAsync();
                creator=people[0].Id; promoter=people[1].Id; contributor=people[2].Id; assistant=people[3].Id; commenter=people[4].Id;
                var entries=scope.ServiceProvider.GetRequiredService<IEntryService>();
                var created=await entries.CreateAsync(new("酕醄",null){Pinyins=["máotáo"]},creator,EditorRole.SuperAdmin);
                entryId=created.Id;
                var saved=await entries.SaveContentAsync(entryId,new(null,null,[],created.RowVersion){
                    Markers=[new(null,"Style","v5-style")],Senses=[new(1,"meaning",[])]},contributor,EditorRole.SuperAdmin);
                Assert.Empty(await db.ScoreEntries.Where(s=>s.EntryId==entryId).ToListAsync());
                await entries.ChangeStatusAsync(entryId,EntryStatus.ZhReview,promoter);
                var locked=await db.Entries.AsNoTracking().SingleAsync(e=>e.Id==entryId);
                Assert.Equal(promoter,locked.MainAuthorEditorId);
                Assert.Equal(promoter,locked.LastEditorEditorId);
                Assert.Equal(1,await db.ScoreEntries.CountAsync(s=>s.EntryId==entryId && s.EditorId==promoter && s.ScoreType==ScoreType.Main));
                Assert.Equal(2,await db.ScoreEntries.CountAsync(s=>s.EntryId==entryId && s.ScoreType==ScoreType.Additional));

                var comments=scope.ServiceProvider.GetRequiredService<ICommentService>();
                await comments.AddAsync(entryId,new("first comment"),creator);
                await comments.AddAsync(entryId,new("second comment"),creator);
                Assert.Equal(promoter,(await db.Entries.AsNoTracking().SingleAsync(e=>e.Id==entryId)).LastEditorEditorId);
                Assert.Equal(1,await db.ScoreEntries.CountAsync(s=>s.EntryId==entryId && s.EditorId==creator));
                await entries.ChangeStatusAsync(entryId,EntryStatus.Archived,promoter);
                var accounting=scope.ServiceProvider.GetRequiredService<IAccountingService>();
                var archived=(await accounting.GetEditorDetailAsync(creator))!;
                Assert.Equal(1,archived.EntriesByStatus["Archived"]);
                Assert.Empty(archived.ScoresByStatus.Additional);
                await entries.ChangeStatusAsync(entryId,EntryStatus.NewEntry,promoter);
                await entries.ChangeStatusAsync(entryId,EntryStatus.Ready,promoter);
                Assert.Equal(3,await db.ScoreEntries.CountAsync(s=>s.EntryId==entryId));
                Assert.Equal(1,(await accounting.GetEditorDetailAsync(creator))!.ScoresByStatus.Additional["Ready"]);
                var existing=(await entries.GetAsync(entryId,EditorRole.SuperAdmin))!;
                await entries.SaveContentAsync(entryId,new(null,null,[],existing.RowVersion){Pinyins=existing.Pinyins,
                    ComplexForms=existing.ComplexForms,Markers=existing.Markers,Senses=existing.Senses},commenter,EditorRole.SuperAdmin);
                Assert.Equal(promoter,(await db.Entries.AsNoTracking().SingleAsync(e=>e.Id==entryId)).LastEditorEditorId);
                Assert.False(await db.ScoreEntries.AnyAsync(s=>s.EntryId==entryId && s.EditorId==commenter));
                await Assert.ThrowsAsync<EntryValidationException>(()=>entries.SaveContentAsync(entryId,new(null,null,[new(null){PinyinId=existing.Pinyins[0].Id}],existing.RowVersion),creator,EditorRole.SuperAdmin));
                db.ChangeTracker.Clear();
                var stillSaved=(await entries.GetAsync(entryId,EditorRole.SuperAdmin))!;
                Assert.Empty(stillSaved.Homonyms);Assert.Single(stillSaved.Senses);

                var ae=await entries.CreateAsync(new("酕",null){Pinyins=["máo"]},assistant,EditorRole.AssistantEditor);
                Assert.Equal(1,await db.ScoreEntries.CountAsync(s=>s.EntryId==ae.Id && s.EditorId==assistant && s.ScoreType==ScoreType.Additional));
                await entries.SaveContentAsync(ae.Id,new(null,null,[],ae.RowVersion){Markers=[new(null,"Style","v5-style")],Senses=[new(1,"meaning",[])]},assistant,EditorRole.AssistantEditor);
                await entries.ChangeStatusAsync(ae.Id,EntryStatus.ZhReview,promoter);
                Assert.Equal(promoter,(await db.Entries.AsNoTracking().SingleAsync(e=>e.Id==ae.Id)).MainAuthorEditorId);
                Assert.Equal(2,await db.ScoreEntries.CountAsync(s=>s.EntryId==ae.Id));

                var draft=await entries.CreateAsync(new("未完",null),creator,EditorRole.SuperAdmin);
                await Assert.ThrowsAsync<EntryValidationException>(()=>entries.ChangeStatusAsync(draft.Id,EntryStatus.Ready,promoter));
                db.ChangeTracker.Clear();
                var unchanged=await db.Entries.SingleAsync(e=>e.Id==draft.Id);
                Assert.Equal(EntryStatus.NewEntry,unchanged.Status); Assert.Null(unchanged.MainAuthorEditorId);
                Assert.Empty(await db.ScoreEntries.Where(s=>s.EntryId==draft.Id).ToListAsync());
                await entries.ChangeStatusAsync(draft.Id,EntryStatus.Archived,promoter);
                Assert.Null((await db.Entries.AsNoTracking().SingleAsync(e=>e.Id==draft.Id)).MainAuthorEditorId);
                Assert.Empty(await db.ScoreEntries.Where(s=>s.EntryId==draft.Id).ToListAsync());
                var race=await entries.CreateAsync(new("并发",null){Pinyins=["bìngfā"]},creator,EditorRole.SuperAdmin);
                raceEntryId=race.Id;
                await entries.SaveContentAsync(race.Id,new(null,null,[],race.RowVersion){Markers=[new(null,"Style","v5-style")],Senses=[new(1,"meaning",[])]},creator,EditorRole.SuperAdmin);
            }
            async Task<bool> Promote(int actor)
            {
                await using var scope=provider.CreateAsyncScope();
                try { await scope.ServiceProvider.GetRequiredService<IEntryService>().ChangeStatusAsync(raceEntryId,EntryStatus.ZhReview,actor); return true; }
                catch(EntryValidationException) { return false; }
            }
            var promotions=await Task.WhenAll(Promote(creator),Promote(promoter));
            Assert.Single(promotions.Where(success=>success));
            // Two separate requests contend for the same entry. Only one first-comment credit survives.
            async Task Comment(string text)
            {
                await using var scope=provider.CreateAsyncScope();
                await scope.ServiceProvider.GetRequiredService<ICommentService>().AddAsync(entryId,new(text),commenter);
            }
            await Task.WhenAll(Comment("parallel one"),Comment("parallel two"));
            await using(var scope=provider.CreateAsyncScope())
            {
                var db=scope.ServiceProvider.GetRequiredService<ChiniseDbContext>();
                Assert.Equal(1,await db.ScoreEntries.CountAsync(s=>s.EntryId==entryId && s.EditorId==commenter && s.ScoreType==ScoreType.Additional));
                var winner=await db.Entries.SingleAsync(e=>e.Id==raceEntryId);
                Assert.Equal(winner.MainAuthorEditorId,winner.LastEditorEditorId);
                var main=await db.ScoreEntries.SingleAsync(s=>s.EntryId==raceEntryId && s.ScoreType==ScoreType.Main);
                Assert.Equal(winner.MainAuthorEditorId,main.EditorId);
            }
        }
        finally
        {
            await using var drop=new NpgsqlCommand($"DROP DATABASE {database} WITH (FORCE)",admin);
            await drop.ExecuteNonQueryAsync();
        }
    }
}
