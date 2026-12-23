using Chiniseapp.Application.Entries;
using Chiniseapp.Application.PublicDictionary;
using Chiniseapp.Domain.Entities;
using Chiniseapp.Domain.Enums;
using Chiniseapp.Infrastructure;
using Chiniseapp.Infrastructure.Entries;
using Chiniseapp.Infrastructure.Persistence;
using Chiniseapp.Infrastructure.PublicDictionary;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Chiniseapp.Tests;

public class PublicDictionaryTests
{
    private static CrossReferenceDto Link(int first, int second) =>
        new(null, "see", "参见", "甲", first, "甲", "参见 甲、乙", "Inline")
        {
            TextField = "ka", TextOffset = 0,
            Targets =
            [
                new(null, "甲", first, "甲", "甲", 3),
                new(null, "乙", second, "乙", "乙", 5),
            ],
        };

    private static SaveEntryContentRequest Tree(int first, int second) => new(null, null,
    [
        new HomonymDto(null)
        {
            PinyinIds = [2],
            GramGroups = [],
            DirectSenses =
            [
                new SenseDto(1, "განმარტება", [new ExampleDto("例子", "参见 甲、乙") { CrossReferences = [Link(first, second)] }])
                    { Markers = [new MarkerDto(null, "Style", "书")] },
            ],
        },
    ], 0);

    [Fact]
    public void MapKeepsOnlyPublishedLinkTargetsAndResolvesLabels()
    {
        var entry = new Entry
        {
            Id = 1, Lemma = "为", Pinyin = "wéi",
            LexicalForms = """{"pinyins":[{"id":1,"value":"wéi","order":0},{"id":2,"value":"wèi","order":1}],"complexForms":[{"id":1,"value":"為","order":0}]}""",
        };
        var tree = Tree(10, 11);
        Assert.Equal([10, 11], PublicEntryMapper.LinkedEntryIds(tree).Order());

        var result = PublicEntryMapper.Map(entry, tree,
            new Dictionary<int, string> { [10] = "甲" },
            new Dictionary<(string, string), string> { [("Style", "书")] = "书面" });

        Assert.Equal(["wéi", "wèi"], result.Pinyins);
        Assert.Equal(["為"], result.ComplexForms);
        var homonym = Assert.Single(result.Homonyms);
        Assert.Equal("wèi", homonym.Text);
        var sense = Assert.Single(homonym.DirectSenses);
        Assert.Equal("书面", Assert.Single(sense.Markers).Label);
        var reference = Assert.Single(Assert.Single(sense.Examples).CrossReferences);
        Assert.Equal(10, reference.TargetEntryId);
        Assert.Equal(10, reference.Targets[0].TargetEntryId);
        Assert.Null(reference.Targets[1].TargetEntryId);
        Assert.Null(reference.Targets[1].TargetEntryLemma);
        Assert.Equal("乙", reference.Targets[1].DisplayText);
    }

    [LocalPostgresFact]
    public async Task OnlyPublishedEntriesAreSearchableAndReadable()
    {
        var connection = new NpgsqlConnectionStringBuilder(Environment.GetEnvironmentVariable("CHINESE_TEST_POSTGRES"));
        Assert.Contains(connection.Host, new[] { "localhost", "127.0.0.1", "::1" });
        var database = "chinese_public_test_" + Guid.NewGuid().ToString("N");
        connection.Database = "postgres";
        connection.Pooling = false;
        await using var admin = new NpgsqlConnection(connection.ConnectionString);
        await admin.OpenAsync();
        await using (var command = new NpgsqlCommand($"CREATE DATABASE {database}", admin)) await command.ExecuteNonQueryAsync();
        try
        {
            connection.Database = database;
            var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
                { ["ConnectionStrings:DefaultConnection"] = connection.ConnectionString }).Build();
            await using var provider = new ServiceCollection().AddInfrastructure(config).BuildServiceProvider();
            await using var scope = provider.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<ChiniseDbContext>();
            await db.Database.MigrateAsync();
            var editor = new Editor { Email = "public@example.test", DisplayName = "Editor", Role = EditorRole.Editor, IsActive = true, CreatedAtUtc = DateTime.UtcNow };
            db.Editors.Add(editor);
            await db.SaveChangesAsync();

            Entry NewEntry(string lemma, EntryStatus status, string forms) => new()
            {
                Lemma = lemma, SearchNormalizedTitle = lemma, Status = status, LexicalForms = forms,
                CreatedByEditorId = editor.Id, LastEditorEditorId = editor.Id,
                CreatedAtUtc = DateTime.UtcNow, UpdatedAtUtc = DateTime.UtcNow,
            };
            var published = NewEntry("为", EntryStatus.Published, """{"pinyins":[{"id":1,"value":"wéi","order":0},{"id":2,"value":"wèi","order":1}],"complexForms":[{"id":1,"value":"為","order":0}]}""");
            var draft = NewEntry("为了", EntryStatus.Ready, """{"pinyins":[{"id":1,"value":"wèile","order":0}],"complexForms":[]}""");
            db.Entries.AddRange(published, draft);
            await db.SaveChangesAsync();
            foreach (var entry in new[] { published, draft })
            {
                var mapper = new EntryTreeMapper(entry.Id, [], DateTime.UtcNow);
                mapper.Apply(Tree(published.Id, draft.Id));
                db.Segments.AddRange(mapper.Nodes);
            }
            await db.SaveChangesAsync();
            db.ChangeTracker.Clear();

            var dictionary = scope.ServiceProvider.GetRequiredService<IPublicDictionaryService>();
            foreach (var term in new[] { "为", "為", "wèi" })
                Assert.Equal(published.Id, Assert.Single(await dictionary.SearchAsync(term, PublicSearchMode.Word, 25)).Id);
            Assert.Empty(await dictionary.SearchAsync("%", PublicSearchMode.Word, 25));
            Assert.Empty(await dictionary.SearchAsync("განმარტ", PublicSearchMode.Word, 25));
            var text = Assert.Single(await dictionary.SearchAsync("მარტ", PublicSearchMode.Text, 25));
            Assert.Equal((published.Id, "განმარტება"), (text.Id, text.Snippet));

            Assert.Null(await dictionary.GetEntryAsync(draft.Id));
            var article = (await dictionary.GetEntryAsync(published.Id))!;
            var targets = article.Homonyms[0].DirectSenses[0].Examples[0].CrossReferences[0].Targets;
            Assert.Equal(published.Id, targets[0].TargetEntryId);
            Assert.Null(targets[1].TargetEntryId);
            Assert.Equal(1, (await dictionary.GetStatsAsync()).PublishedEntries);
        }
        finally
        {
            await using var command = new NpgsqlCommand($"DROP DATABASE {database} WITH (FORCE)", admin);
            await command.ExecuteNonQueryAsync();
        }
    }
}
