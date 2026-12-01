using System.Text.Json;
using Chiniseapp.Application.Entries;
using Chiniseapp.Application.Legacy;
using Chiniseapp.Infrastructure.Entries;

namespace Chiniseapp.Tests;

public class LegacyReviewRegressionTests
{
    [Fact]
    public void ExampleDomainRemainsOnExampleAndOutOfChineseText()
    {
        var tree = LegacySemanticParser.Parse(new("1", "太极", "名 【哲】 განმარტება: 太极图 【道】 სურათის აღწერა"), true).ProposedContent!;
        var example = tree.GramGroups.Single().Senses.Single().Examples.Single();
        Assert.Equal("太极图", example.Zh);
        Assert.Equal("道", example.Markers.Single().Value);
        Assert.Equal("哲", tree.GramGroups.Single().Markers.Single().Value);
    }
    [Theory]
    [InlineData("分", 18, 38)]
    [InlineData("是", 15, 43)]
    [InlineData("拉", 23, 48)]
    [InlineData("点", 29, 55)]
    [InlineData("哈", 8, 11)]
    public void ReviewedSourceKeepsExpectedStructureAndValidPositions(string word, int senseCount, int exampleCount)
    {
        var rows = JsonSerializer.Deserialize<List<LegacyArticle>>(
            File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "legacy-reviewed-articles.json")),
            new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
        var source = rows.Single(r => r.Word == word);
        var original = source.Translation;
        var tree = Assert.IsType<SaveEntryContentRequest>(LegacySemanticParser.Parse(source, true).ProposedContent);
        var senses = tree.Senses.Concat(tree.GramGroups.SelectMany(g => g.Senses))
            .Concat(tree.Homonyms.SelectMany(h => h.DirectSenses.Concat((h.GramGroups ?? []).SelectMany(g => g.Senses)))).ToList();
        Assert.Equal(senseCount, senses.Count);
        Assert.Equal(exampleCount, senses.Sum(s => s.Examples.Count));
        foreach (var sense in senses)
        {
            Assert.DoesNotContain("_", sense.Definition);
            InlineAnnotationPositions.Resolve(null, new Dictionary<string, string> { ["definition"] = sense.Definition }, sense.Markers, sense.CrossReferences);
            foreach (var example in sense.Examples)
            {
                Assert.DoesNotContain("_", example.Zh + example.Ka);
                InlineAnnotationPositions.Resolve(null, new Dictionary<string, string> { ["zh"] = example.Zh, ["ka"] = example.Ka }, example.Markers, example.CrossReferences);
                foreach (var reference in example.CrossReferences) CrossReferenceRules.ValidateTargets(reference);
            }
        }
        Assert.Equal(original, source.Translation);
        if (word == "是")
        {
            Assert.Equal(11, tree.Homonyms[0].GramGroups![0].Senses[3].Examples.Count);
            Assert.Contains(senses.SelectMany(s => s.Examples), e => e.Zh == "《阿Q正传》的作者是鲁迅。");
        }
        if (word == "分")
            Assert.Contains(senses.SelectMany(s => s.Examples), e => e.Zh == "成40度20分角");
        if (word == "点")
            Assert.Contains(senses.SelectMany(s => s.Examples), e => e.Zh == "下午6点钟 (上午六点)");
    }

    [Fact]
    public void SharedArticleDecorationsApplyOnceToBothSenses()
    {
        var result = LegacySemanticParser.Parse(new("1", "指手画脚", "(ასევე 指手划脚) 〈成〉 1 ერთი:. 2 ორი:."), true);
        var tree = Assert.IsType<SaveEntryContentRequest>(result.ProposedContent);
        Assert.Equal("成", tree.Markers.Single().Value);
        Assert.Equal("指手划脚", tree.CrossReferences.Single().Target);
        Assert.Equal(2, tree.Senses.Count);
        Assert.All(tree.Senses, sense => { Assert.Empty(sense.Markers); Assert.Empty(sense.CrossReferences); });
        var mapper = new EntryTreeMapper(1, [], DateTime.UtcNow);
        mapper.Apply(tree);
        var id = 1;
        foreach (var node in mapper.Nodes) node.Id = id++;
        foreach (var node in mapper.Nodes) node.ParentSegmentId = node.Parent?.Id;
        var restored = EntryTreeMapper.Read(mapper.Nodes);
        Assert.Single(restored.Markers);
        Assert.Single(restored.CrossReferences);
        Assert.All(restored.Senses, s => Assert.Empty(s.Markers));
    }

    [Fact]
    public void HomographPronunciationsDiscoveredInRawAreLinkedAndRoundTrip()
    {
        var parsed = LegacySemanticParser.Parse(new("1", "落", "{là} 动 ერთი:. {lào; luò} 动 ორი:.", Transcription: "là"), true);
        var tree = Assert.IsType<SaveEntryContentRequest>(parsed.ProposedContent);
        Assert.Equal(new[] { "là", "lào", "luò" }, tree.Pinyins!.Select(p => p.Value));
        var entry = new Chiniseapp.Domain.Entities.Entry();
        EntryTreeMapper.SaveForms(entry, tree.Pinyins, tree.ComplexForms);
        tree = EntryTreeMapper.LinkPronunciations(tree, EntryTreeMapper.ReadForms(entry));
        Assert.Equal(2, tree.Homonyms[1].PinyinIds.Count);
        Assert.Null(tree.Homonyms[1].PinyinId);
        var mapper = new EntryTreeMapper(1, [], DateTime.UtcNow);
        mapper.Apply(tree);
        var key = 1;
        foreach (var node in mapper.Nodes) node.Id = key++;
        foreach (var node in mapper.Nodes) node.ParentSegmentId = node.Parent?.Id;
        Assert.Equal(tree.Homonyms[1].PinyinIds, EntryTreeMapper.Read(mapper.Nodes).Homonyms[1].PinyinIds);
    }
}
