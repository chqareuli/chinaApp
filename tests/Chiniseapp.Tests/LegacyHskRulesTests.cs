using Chiniseapp.Application.Legacy;

namespace Chiniseapp.Tests;

public class LegacyHskRulesTests
{
    [Fact]
    public void NumberingNormalizesWithinEachGroupAndPreservesOrdinaryNumbersAndSource()
    {
        const string text = "I 名 1 პირველი:. 3 მეორე 31 120 _37 0 32 37:. 3 მესამე:. II 动 2 სხვა:.";
        var result = LegacySemanticParser.Parse(new("test", "词", text), true);
        var tree = Assert.IsType<Chiniseapp.Application.Entries.SaveEntryContentRequest>(result.ProposedContent);
        Assert.Equal(new[] { 1, 2, 3 }, tree.GramGroups[0].Senses.Select(s => s.Number));
        Assert.Contains("31 120 37 0 32 37", tree.GramGroups[0].Senses[1].Definition);
        Assert.Equal(1, tree.GramGroups[1].Senses.Single().Number);
        Assert.Equal(2, result.Issues.Count(i => i.Code == "RenumberedSense"));
        Assert.Equal(text, result.Source.Translation);
    }

    [Fact]
    public void MissingFirstNumberIsInferredWithReviewIssue()
    {
        var result = LegacySemanticParser.Parse(new("test", "二", "名 უნომრო განმარტება:. 2 მეორე:."), true);
        Assert.Equal(new[] { "უნომრო განმარტება", "მეორე" }, result.ProposedContent!.GramGroups.Single().Senses.Select(s => s.Definition));
        Assert.Contains(result.Issues, i => i.Code == "InferredFirstSenseNumber");
    }

    [Theory]
    [InlineData("//·qù")]
    [InlineData("// ·qù")]
    [InlineData("·qù")]
    public void NeutralReadingIsLinkedWithoutChangingOriginalSource(string reading)
    {
        var source = new LegacyArticle("test", "去", $"{{去 1}} {reading} 动 განმარტება:.", Transcription: "qù");
        var result = LegacySemanticParser.Parse(source, true);
        var tree = result.ProposedContent!;
        Assert.Equal("·qù", tree.Pinyins![tree.Homonyms.Single().PinyinOrder!.Value].Value);
        Assert.Equal(source.Translation, result.Source.Translation);
        Assert.Equal(reading.Contains("//"), result.Issues.Any(i => i.Code == "NormalizedPinyinSeparator"));
    }

    [Fact]
    public void ReferenceDoesNotSwallowNextSenseBeforeParenthesis()
    {
        var result = LegacySemanticParser.Parse(new("test", "号", "名 1 პირველი: 分号 იხ. 分号 2 (号儿) მეორე:."), true);
        var senses = result.ProposedContent!.GramGroups.Single().Senses;
        Assert.Equal(2, senses.Count);
        Assert.Contains("მეორე", senses[1].Definition);
        Assert.DoesNotContain(result.Issues, i => i.Code == "RenumberedSense");
    }

    [Fact]
    public void LinksFollowTheirExplicitStructuralScope()
    {
        var pos = LegacySemanticParser.Parse(new("test", "大", "形 (იხ. ანტ. 小) 1 დიდი:. 2 დიადი:."), true).ProposedContent!;
        Assert.Single(pos.GramGroups.Single().CrossReferences);
        Assert.All(pos.GramGroups.Single().Senses, s => Assert.Empty(s.CrossReferences));
        var homograph = LegacySemanticParser.Parse(new("test", "流星", "{流星 1} (ასევე 贼星) 名 განმარტება:.", Transcription: "liúxīng"), true).ProposedContent!;
        Assert.Single(homograph.Homonyms.Single().CrossReferences);
        Assert.Empty(homograph.Homonyms.Single().GramGroups!.Single().CrossReferences);
        var prefix = LegacySemanticParser.Parse(new("test", "饺子", "(ასევე 角子 jiǎozi) 名 პელმენი:."), true).ProposedContent!;
        Assert.Equal("角子", prefix.GramGroups.Single().CrossReferences.Single().Target);
        var entry = LegacySemanticParser.Parse(new("test", "新陈代谢", "〈成〉 (იხ. 代谢) 1 პირველი:. 2 მეორე:."), true).ProposedContent!;
        Assert.Single(entry.Markers);
        Assert.Single(entry.CrossReferences);
        Assert.All(entry.Senses, s => Assert.Empty(s.CrossReferences));
    }

    [Theory]
    [InlineData("მასალა **", true)]
    [InlineData("მასალა ** ***", true)]
    [InlineData("მასალა ** სხვა", false)]
    public void OnlyEmptyTrailingReferenceSeparatorsAreIgnored(string text, bool ignored)
    {
        var result = LegacyParser.Parse(new("test", "词", "განმარტება", text));
        Assert.Equal(ignored, result.Issues.Any(i => i.Code == "IgnoredTrailingReferenceDelimiter"));
        if (!ignored) Assert.Equal(" სხვა", result.ReferenceMaterial.G2);
        Assert.Equal(text, result.Source.WorkingSet);
    }
}
