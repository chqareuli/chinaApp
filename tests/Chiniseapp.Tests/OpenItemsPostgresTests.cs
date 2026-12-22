using Chiniseapp.Application.Auth;
using Chiniseapp.Application.Entries;
using Chiniseapp.Application.Notifications;
using Chiniseapp.Domain.Entities;
using Chiniseapp.Domain.Enums;
using Chiniseapp.Infrastructure;
using Chiniseapp.Infrastructure.Auth;
using Chiniseapp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Chiniseapp.Tests;

public class OpenItemsPostgresTests
{
    private sealed class Tokens(int editorId) : IJwtTokenService
    {
        public TokenResult CreateAccessToken(Editor editor) => throw new Exception("Cancelled accounts must not get tokens");
        public TokenResult CreateRefreshToken(Editor editor) => throw new Exception("Cancelled accounts must not get tokens");
        public int? ValidateRefreshToken(string token) => editorId;
    }

    [LocalPostgresFact]
    public async Task CancelledAccountsAreDistinctAndGeOnlyReceivesRelevantPreviouslyContributedWork()
    {
        var connection = new NpgsqlConnectionStringBuilder(Environment.GetEnvironmentVariable("CHINESE_TEST_POSTGRES"));
        Assert.Contains(connection.Host,new[]{"localhost","127.0.0.1","::1"});
        connection.Database="postgres";connection.Pooling=false;
        var database="chinese_open_items_"+Guid.NewGuid().ToString("N");
        await using var admin=new NpgsqlConnection(connection.ConnectionString);
        await admin.OpenAsync();
        await using(var create=new NpgsqlCommand($"CREATE DATABASE {database}",admin)) await create.ExecuteNonQueryAsync();
        try
        {
            connection.Database=database;
            var config=new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string,string?>{
                ["ConnectionStrings:DefaultConnection"]=connection.ConnectionString}).Build();
            await using var provider=new ServiceCollection().AddInfrastructure(config).BuildServiceProvider();
            await using var scope=provider.CreateAsyncScope();
            var db=scope.ServiceProvider.GetRequiredService<ChiniseDbContext>();
            await db.Database.MigrateAsync();
            var people=Enumerable.Range(0,5).Select(i=>new Editor {Email=$"open{i}@example.test",DisplayName=$"Editor {i}",
                Role=i==0?EditorRole.Editor:EditorRole.KaEditor,CreatedAtUtc=DateTime.UtcNow}).ToArray();
            people[4].IsCancelled=true;people[4].IsActive=false;
            var hasher=scope.ServiceProvider.GetRequiredService<IPasswordHasherService>();
            people[4].PasswordHash=hasher.HashPassword(people[4],"test-password");
            db.Editors.AddRange(people);await db.SaveChangesAsync();
            var auth=new AuthService(db,hasher,new Tokens(people[4].Id));
            Assert.Equal(AuthFailureReason.AccountCancelled,(await Assert.ThrowsAsync<AuthException>(()=>auth.LoginAsync(people[4].Email,"test-password"))).Reason);
            Assert.Equal(AuthFailureReason.AccountCancelled,(await Assert.ThrowsAsync<AuthException>(()=>auth.RefreshAsync("test"))).Reason);
            Assert.Equal(AuthFailureReason.InvalidCredentials,(await Assert.ThrowsAsync<AuthException>(()=>auth.LoginAsync(people[4].Email,"wrong"))).Reason);
            var entries=scope.ServiceProvider.GetRequiredService<IEntryService>();
            var created=await entries.CreateAsync(new("测试",null),people[0].Id,EditorRole.Editor);
            var row=await db.Entries.SingleAsync(e=>e.Id==created.Id);
            foreach(var i in new[]{1,2,4}) db.AuditLogEntries.Add(new AuditLogEntry {EntityType=nameof(Entry),EntityId=row.Id,
                Action=i==1?AuditAction.ContentEdited:AuditAction.CommentAdded,PerformedByEditorId=people[i].Id,PerformedAtUtc=DateTime.UtcNow.AddMinutes(-5)});
            db.AuditLogEntries.Add(new AuditLogEntry {EntityType=nameof(Entry),EntityId=row.Id,
                Action=AuditAction.StatusChanged,PerformedByEditorId=people[3].Id,PerformedAtUtc=DateTime.UtcNow.AddMinutes(-10)});
            await db.SaveChangesAsync();
            var notifications=scope.ServiceProvider.GetRequiredService<INotificationService>();
            async Task<int[]> Notify(EntryStatus status,string type,int actor,string? detail=null)
            {
                db.Notifications.RemoveRange(await db.Notifications.ToListAsync());
                await db.SaveChangesAsync();row.Status=status;
                await notifications.NotifyEntryChangedAsync(row,actor,type,default,detail);
                await db.SaveChangesAsync();
                return await db.Notifications.Select(n=>n.RecipientEditorId).OrderBy(id=>id).ToArrayAsync();
            }
            foreach(var action in new[]{nameof(AuditAction.StatusChanged),nameof(AuditAction.ContentEdited),nameof(AuditAction.CommentAdded)})
                Assert.Equal(new[]{people[1].Id,people[2].Id,people[3].Id},await Notify(EntryStatus.KaReview,action,people[0].Id));
            foreach(var status in new[]{EntryStatus.NewEntry,EntryStatus.ZhReview,EntryStatus.Ready,EntryStatus.Published,EntryStatus.Archived})
                foreach(var action in new[]{nameof(AuditAction.StatusChanged),nameof(AuditAction.CommentAdded),nameof(AuditAction.ContentEdited)})
                    Assert.Empty(await Notify(status,action,people[0].Id));
            Assert.DoesNotContain(people[1].Id,await Notify(EntryStatus.KaReview,nameof(AuditAction.CommentAdded),people[1].Id));
            Assert.Empty(await Notify(EntryStatus.KaReview,nameof(AuditAction.ContentEdited),people[0].Id,"Comment archived · 评论已归档"));
            // A previous stage-only colleague remains in the work list after another editor takes over.
            var priorWork=await entries.GetFilteredListAsync(new(WorkEditorId:people[3].Id),EditorRole.Editor);
            Assert.Equal(created.Id,Assert.Single(priorWork.Items).Id);
            Assert.NotEqual(people[3].Id,row.LastEditorEditorId);
            var workSummary=await scope.ServiceProvider.GetRequiredService<Chiniseapp.Application.Accounting.IAccountingService>().GetEditorDetailAsync(people[3].Id);
            Assert.Equal(1,workSummary!.EntriesByStatus.Values.Sum());

            var target=await entries.CreateAsync(new("不下","bùxià"),people[0].Id,EditorRole.Editor);
            foreach (var role in Enum.GetValues<EditorRole>())
            {
                var byId = await entries.GetFilteredListAsync(new(Query:$"#{target.Id}"), role);
                Assert.Equal(target.Id, Assert.Single(byId.Items).Id);
                Assert.Equal(target.Id, Assert.Single(await entries.SearchAsync($"#{target.Id}", 6, role)).Id);
            }
            var draft=await entries.CreateAsync(new("草稿","cǎogǎo"),people[0].Id,EditorRole.Editor);
            Assert.Contains(draft.ValidationIssues,i=>i.Message==EntryValidationMessages.EmptyEntry);
            const string display="(ასევე 不下 1)";
            var reference=new CrossReferenceDto(null,"seeAlso","ასევე","不下",target.Id,"不下",display,"Inline") {
                TextField="definition",TextOffset=0,Targets=[new(null,"不下",target.Id,"不下","不下 1","(ასევე ".Length)] };
            var saved=await entries.SaveContentAsync(draft.Id,new(null,null,[],draft.RowVersion) {
                Senses=[new(1,display,[]){CrossReferences=[reference]}] },people[0].Id,EditorRole.Editor);
            Assert.Empty(saved.ValidationIssues);
            db.ChangeTracker.Clear();
            var reopened=(await entries.GetAsync(draft.Id,EditorRole.Editor))!;
            Assert.Equal(display,reopened.Senses[0].Definition);
            Assert.Equal("不下 1",reopened.Senses[0].CrossReferences[0].Targets[0].DisplayText);
            Assert.Equal(target.Id,reopened.Senses[0].CrossReferences[0].TargetEntryId);
            Assert.Empty((await entries.ChangeStatusAsync(draft.Id,EntryStatus.ZhReview,people[0].Id)).ValidationIssues);

            var multi=await entries.CreateAsync(new("滴答",null),people[0].Id,EditorRole.Editor);
            var h1=new HomonymDto(null){PinyinOrder=0,LabelMode="pinyin",GramGroups=[],CrossReferences=[reference with {Placement="Attached",TextField=null,TextOffset=null}]};
            var h2=h1 with {PinyinOrder=1};
            var assigned=await entries.SaveContentAsync(multi.Id,new(null,null,[h1,h2],multi.RowVersion){
                Pinyins=[new(null,"dīdā",0),new(null,"dīdādī",1)] },people[0].Id,EditorRole.Editor);
            db.ChangeTracker.Clear();
            reopened=(await entries.GetAsync(multi.Id,EditorRole.Editor))!;
            Assert.Equal(assigned.Pinyins[0].Id,reopened.Homonyms[0].PinyinId);
            Assert.Equal(assigned.Pinyins[1].Id,reopened.Homonyms[1].PinyinId);
            Assert.Empty(reopened.ValidationIssues);
            Assert.Empty((await entries.ChangeStatusAsync(multi.Id,EntryStatus.ZhReview,people[0].Id)).ValidationIssues);
        }
        finally { await using var drop=new NpgsqlCommand($"DROP DATABASE {database} WITH (FORCE)",admin);await drop.ExecuteNonQueryAsync(); }
    }
}
