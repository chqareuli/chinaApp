using Chiniseapp.Application.Entries;
using Chiniseapp.Application.Legacy;

namespace Chiniseapp.Tests;

/// <summary>Recurring omissions by legacy editors that the parser repairs, always leaving a review issue.</summary>
public class LegacyEditorOmissionTests
{
    private static (LegacyParseResult Result, List<SenseDto> Senses) Parse(string word, string source)
    {
        var result = LegacySemanticParser.Parse(new("review", word, source), true);
        Assert.Equal(source, result.Source.Translation);
        return (result, result.ProposedContent!.GramGroups.Single().Senses);
    }

    [Fact]
    public void HeadwordInsideALongerPhraseStartsExamplesWithoutAColon()
    {
        var (result, senses) = Parse("稳流", "名 მუდმივი დინება 稳流管 ნათურა 稳流器 რეგულატორი");
        Assert.Equal("მუდმივი დინება", senses.Single().Definition);
        Assert.Equal(new[] { "稳流管", "稳流器" }, senses.Single().Examples.Select(e => e.Zh));
        Assert.Contains(result.Issues, i => i.Code == "InferredDefinitionBoundary");
    }

    [Theory]
    [InlineData("名 სიტყვა 中文 ახსნა")]
    [InlineData("名 სიტყვა 稳流 ახსნა")]
    [InlineData("名 განმარტება (稳流管) ახსნა")]
    public void UnrelatedOrBareChineseInAColonlessDefinitionIsNotAnExample(string source)
    {
        var (_, senses) = Parse("稳流", source);
        Assert.Empty(senses.Single().Examples);
    }

    [Fact]
    public void UnnumberedFirstDefinitionBeforeNumberTwoBecomesSenseOne()
    {
        var (result, senses) = Parse("概念", "名 ცნება: 基本概念 ძირითადი ცნება 2 წარმოდგენა:. 3 აზრი:.");
        Assert.Equal(new[] { "ცნება", "წარმოდგენა", "აზრი" }, senses.Select(s => s.Definition));
        Assert.Equal(new[] { 1, 2, 3 }, senses.Select(s => s.Number));
        Assert.Equal("基本概念", senses[0].Examples.Single().Zh);
        Assert.Contains(result.Issues, i => i.Code == "InferredFirstSenseNumber");
        Assert.DoesNotContain(result.Issues, i => i.Code == "RenumberedSense");
    }

    [Theory]
    [InlineData("名 (脖儿) 1 კისერი:. 2 ყელი:.", "(脖儿) კისერი", 2)]
    [InlineData("(ასევე shífèn) 名 დრო:.", "(ასევე shífèn) დრო", 1)]
    [InlineData("树林(子) shùlín(zi) 名 ტყე:.", "树林(子) shùlín(zi) ტყე", 1)]
    public void LeadingNoteIsKeptWithTheFirstDefinition(string source, string definition, int count)
    {
        var (result, senses) = Parse("词", source);
        Assert.Equal(count, senses.Count); Assert.Equal(definition, senses[0].Definition);
        Assert.Contains(result.Issues, i => i.Code == "NotePrefixAttached");
    }

    [Fact]
    public void FreeGeorgianTextBeforeSenseOneStillNeedsAnEditor()
    {
        var result = LegacySemanticParser.Parse(new("review", "词", "名 რკინის დაფა - გადატ. 1 ანგარიში:. 2 გათვლა:."), true);
        Assert.Null(result.ProposedContent);
        Assert.Contains(result.Issues, i => i.Code == "UnassignedPrefix");
    }

    [Fact]
    public void ReferenceBetweenTwoColonsBelongsToTheDefinition()
    {
        var (_, senses) = Parse("水灾", "名 წყალდიდობა: (იხ. ანტ. 旱灾): 水灾保险 დაზღვევა");
        var sense = senses.Single();
        Assert.Equal("წყალდიდობა (იხ. ანტ. 旱灾)", sense.Definition);
        var reference = Assert.Single(sense.CrossReferences);
        Assert.Equal("旱灾", reference.Targets.Single().Target);
        Assert.Equal(sense.Definition.IndexOf('('), reference.TextOffset);
        Assert.Equal("水灾保险", sense.Examples.Single().Zh);
    }

    [Fact]
    public void SecondColonStaysInTheDefinition()
    {
        var (result, senses) = Parse("方面", "名 [ნაწილი]: მხარე; ასპექტი: 好的方面 კარგი მხარე");
        Assert.Equal("[ნაწილი]: მხარე; ასპექტი", senses.Single().Definition);
        Assert.Equal("好的方面", senses.Single().Examples.Single().Zh);
        Assert.Contains(result.Issues, i => i.Code == "SecondColonJoined");
    }

    [Fact]
    public void GeorgianTextAfterTheColonWithoutAnExampleStillNeedsAnEditor()
    {
        var result = LegacySemanticParser.Parse(new("review", "词", "动 განმარტება: ◊ ვერ ითმენს 忍不住 ვერ მოითმინა"), true);
        Assert.Null(result.ProposedContent);
    }
}
