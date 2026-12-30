using Chiniseapp.Application.Entries;
using Chiniseapp.Application.Legacy;
using Chiniseapp.Domain.Entities;
using Chiniseapp.Domain.Enums;
using Chiniseapp.Infrastructure.Entries;
using Chiniseapp.Infrastructure.PublicDictionary;

namespace Chiniseapp.Tests;

/// <summary>The note about a whole article, and headwords that contain commas of their own.</summary>
public sealed class EntryNoteTests
{
    private static SaveEntryContentRequest Parse(string word, string source, string? pinyin = null, string? traditional = null) =>
        Assert.IsType<SaveEntryContentRequest>(LegacySemanticParser.Parse(
            new("fixture", word, source, Transcription: pinyin, Traditional: traditional), true).ProposedContent);

    [Fact]
    public void ANoteBeforeTheHomographsBelongsToTheArticle()
    {
        var content = Parse("一", "{შენიშვნა} [_''一'' წარმოითქმის (მაგ. _十一 (shíyī)) 1 ტონით]:. {一 1} 数 ერთი:. {一 2} 名 ნოტი:.", "yī");
        Assert.Equal("[''一'' წარმოითქმის (მაგ. 十一 (shíyī)) 1 ტონით]", content.Note);
        Assert.Equal(["一 1", "一 2"], content.Homonyms.Select(h => h.Text));
    }

    [Fact]
    public void ANoteAfterTheLastSenseBelongsToTheArticleEvenWhenMisspelled()
    {
        var content = Parse("一把手", "名 1 წევრი:. 2 ოსტატი:. {შენიშნვნა} [სასაუბრო ენაში _一 წარმოითქმის 1-ლი ტონით]:.");
        Assert.Equal("[სასაუბრო ენაში 一 წარმოითქმის 1-ლი ტონით]", content.Note);
        Assert.Empty(content.Homonyms);
        Assert.Equal(["წევრი", "ოსტატი"], content.GramGroups.Single().Senses.Select(s => s.Definition));
    }

    [Fact]
    public void ArticlesWithoutANoteHaveNone() => Assert.Null(Parse("词", "名 სიტყვა:.").Note);

    [Theory]
    [InlineData("挂羊头,卖狗肉", "guà yángtóu, mài gǒuròu", "掛羊頭,賣狗肉")]
    [InlineData("天作孽,犹可违;自作孽,不可活", "tiān zuòniè, yóu kě wéi; zì zuòniè, bù kě huó", "天作孽,猶可違;自作孽,不可活")]
    public void CommasOfTheHeadwordDoNotSplitItsForms(string word, string pinyin, string traditional)
    {
        var content = Parse(word, "〈熟〉 ანდაზა:.", pinyin, traditional);
        Assert.Equal(pinyin, Assert.Single(content.Pinyins!).Value);
        Assert.Equal(traditional, Assert.Single(content.ComplexForms!).Value);
    }

    [Fact]
    public void CommasStillSeparateFormsOfAnOrdinaryHeadword() =>
        Assert.Equal(["ɡuǎnɡ", "Guǎnɡ"], Parse("广", "形 ფართო:.", "ɡuǎnɡ; Guǎnɡ").Pinyins!.Select(p => p.Value));

    [Theory]
    [InlineData("(ასევე\u00a0拖布_ ， _墩布)\u00a0名 შვაბრა:.", "拖布", "墩布")]
    [InlineData("(ასევე 烂熳,_ 烂缦) 形 კაშკაშა:.", "烂熳", "烂缦")]
    [InlineData("(ასევე 耳光子_ ，_ _耳刮子 〈口〉) 名 სილა:.", "耳光子", "耳刮子")]
    public void UnderscoresAroundACommaDoNotBreakAReferenceList(string source, string first, string second)
    {
        var group = Parse("词", source).GramGroups.Single();
        Assert.Equal([first, second], Assert.Single(group.CrossReferences).Targets.Select(t => t.Target));
        Assert.DoesNotContain(second, group.Senses.Single().Definition);
    }

    [Fact]
    public void TheCommaBetweenTwoReferencesIsNotLeftInTheDefinition()
    {
        var sense = Parse("塞音", "(ასევე_ _爆发音 იხ. 爆发) , (ასევე 破裂音) 名 【语】 მსკდომი (იხ. 语音):.").GramGroups.Single().Senses.Single();
        Assert.StartsWith("მსკდომი", sense.Definition);
        var inline = Assert.Single(sense.CrossReferences, r => r.Placement == "Inline");
        Assert.Equal(inline.DisplayText, sense.Definition.Substring(inline.TextOffset!.Value, inline.DisplayText!.Length));
    }

    [Fact]
    public void AGeorgianOpeningQuotationMarkIsKept() =>
        Assert.StartsWith(",,ცხრა", Parse("九流十家", "名 ,,ცხრა მიმდინარეობა'' - სკოლები:.").GramGroups.Single().Senses.Single().Definition);

    [Fact]
    public void TheNoteKeepsItsIdentityAndCanBeRemoved()
    {
        var request = new SaveEntryContentRequest(null, null, [], 0) { Note = " შენიშვნა ", Senses = [new(1, "განმარტება", [])] };
        var saved = Save(request, []);
        var note = saved.Single(s => s.SegmentType == SegmentType.Definition && s.ParentSegmentId is null);
        var read = EntryTreeMapper.Read(saved);
        Assert.Equal("შენიშვნა", read.Note);
        Assert.Equal("განმარტება", Assert.Single(read.Senses).Definition);

        var changed = new EntryTreeMapper(1, saved, DateTime.UtcNow);
        changed.Apply(read with { Note = "ახალი" });
        Assert.Empty(changed.Removed);
        Assert.Equal("ახალი", changed.Nodes.Single(s => s.Id == note.Id).Value);

        var removed = new EntryTreeMapper(1, saved, DateTime.UtcNow);
        removed.Apply(read with { Note = null });
        Assert.Equal(note.Id, Assert.Single(removed.Removed).Id);
    }

    [Fact]
    public void TheNoteReachesThePublicPageAndTheExport()
    {
        var tree = new SaveEntryContentRequest(null, null, [], 0) { Note = "შენიშვნა", Senses = [new(1, "განმარტება", []) { Id = 2, DefinitionId = 3 }] };
        Assert.Equal("შენიშვნა", PublicEntryMapper.Map(new Entry { Id = 1, Lemma = "一" }, tree,
            new Dictionary<int, string>(), new Dictionary<(string, string), string>()).Note);

        var entry = new EntryDetail(41, "一", "yī", "Ready", null, "Editor", DateTime.UtcNow, DateTime.UtcNow, 1, [], new(true, []))
            { Pinyins = [new(1, "yī", 0)], Note = tree.Note, Senses = tree.Senses };
        ExportTestSamples.Write("entry-note", entry);
        var note = System.Xml.Linq.XDocument.Parse(EntryExportSerializer.Xml([entry])).Descendants()
            .Single(e => e.Name.LocalName == "note");
        Assert.Equal("entry", note.Attribute("type")!.Value);
        Assert.Equal("შენიშვნა", note.Value);
    }

    private static List<Segment> Save(SaveEntryContentRequest request, IReadOnlyList<Segment> existing)
    {
        var mapper = new EntryTreeMapper(1, existing, DateTime.UtcNow);
        mapper.Apply(request);
        foreach (var (node, i) in mapper.Nodes.Select((n, i) => (n, i))) node.Id = i + 1;
        foreach (var node in mapper.Nodes) node.ParentSegmentId = node.Parent?.Id;
        return mapper.Nodes;
    }
}
