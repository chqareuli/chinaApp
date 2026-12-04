using Chiniseapp.Application.Legacy;
using Chiniseapp.Infrastructure.Entries;
using Chiniseapp.Domain.Entities;

namespace Chiniseapp.Tests;

public class LegacySemanticParserTests
{
    [Theory]
    [InlineData("合、 四、 一、 上、 尺、 工、 凡、 六、 五、 乙")]
    [InlineData("合、四、一、上、尺、工、凡、六、五、乙")]
    public void MusicalNoteListStaysInGeorgianExample(string notes)
    {
        var parsed = LegacySemanticParser.Parse(new("review", "工尺",
            $"名 განმარტება: 工尺谱 ქართული თარგმანი ({notes})"), true);
        var example = Assert.Single(Assert.Single(parsed.ProposedContent!.GramGroups).Senses.Single().Examples);
        Assert.Equal("工尺谱", example.Zh);
        Assert.Equal($"ქართული თარგმანი ({notes})", example.Ka);
    }

    [Fact]
    public void LeadingLinksBelongToTheFirstPosAndLinkInternalStyleIsOmitted()
    {
        var tree = LegacySemanticParser.Parse(new("review", "鸦片",
            "(ასევე 雅片 〈旧〉) 名 განმარტება:."), true).ProposedContent!;
        Assert.Empty(tree.GramGroups.Single().Markers);
        Assert.Empty(tree.CrossReferences);
        Assert.Equal("雅片", Assert.Single(tree.GramGroups.Single().CrossReferences).Target);
    }

    [Theory]
    [InlineData("漂木", "(ასევე 浮木) 名 ნაპირზე გამორიყული ხეები:.", "浮木")]
    [InlineData("枳", "(ასევე 枸橘) 名 【植】 ტრიფოლიატა:.", "枸橘")]
    [InlineData("出界", "(ასევე 出线) 动 【体】 მოედნიდან გასვლა:.", "出线")]
    [InlineData("弥勒", "(ასევე 弥勒佛 ) 名 【佛】 მაიტრეა:.", "弥勒佛")]
    [InlineData("马铃薯", "(ასევე 土豆儿 , 洋芋 , 山药蛋) 名 კარტოფილი:.", "土豆儿")]
    [InlineData("分米", "(ასევე 公寸 〈旧〉) 量 დეციმეტრი (dm):.", "公寸")]
    public void ImportedPrefixLinkFollowsItsPosWithoutChangingTheSource(string word, string text, string target)
    {
        var source = new LegacyArticle("tester", word, text);
        var parsed = LegacySemanticParser.Parse(source, true);
        var tree = parsed.ProposedContent!;
        Assert.Equal(text, parsed.Source.Translation);
        Assert.Empty(tree.CrossReferences);
        Assert.Equal(target, Assert.Single(Assert.Single(tree.GramGroups).CrossReferences).Target);
    }

    [Fact]
    public void SharedInsertionNotationPrefixesEachVerbSenseOnce()
    {
        var tree = LegacySemanticParser.Parse(new("review", "哈腰",
            "I 动 (-//-) 〈口〉 1 ერთი:. 2 ორი:. II 形 მესამე:."), true).ProposedContent!;
        Assert.All(tree.GramGroups[0].Senses, sense => Assert.StartsWith("(-//-) ", sense.Definition));
        Assert.DoesNotContain("(-//-)", tree.GramGroups[1].Senses.Single().Definition);
    }

    [Fact]
    public void NestedIllustrationDoesNotHideTheSecondCrossReferenceTarget()
    {
        var tree = LegacySemanticParser.Parse(new("review", "老子",
            "名 განმარტება (იხ. 春秋 2-1 , 道教 (იხ. სურ. 老子)):."), true).ProposedContent!;
        var references = tree.GramGroups.Single().Senses.Single().CrossReferences;
        Assert.Equal(new[] { "春秋", "道教" }, references.First().Targets.Select(t => t.Target));
        Assert.Equal("illustration", references.Last().Type);
        foreach (var reference in references) CrossReferenceRules.ValidateTargets(reference);
    }

    [Fact]
    public void MarksBeforeExamplesBelongToTheFollowingExample()
    {
        var tree = LegacySemanticParser.Parse(new("review", "周期",
            "名 პერიოდი: 【化】 周期表 სისტემა 【化】 周期律 კანონი 周期现象 მოვლენა"), true).ProposedContent!;
        var examples = tree.GramGroups.Single().Senses.Single().Examples;
        Assert.Equal(3, examples.Count);
        Assert.Equal("化", Assert.Single(examples[0].Markers).Value);
        Assert.Equal("化", Assert.Single(examples[1].Markers).Value);
        Assert.Empty(examples[2].Markers);
        Assert.Equal("სისტემა", examples[0].Ka);
    }

    [Fact]
    public void QuotedChineseCallAndResponseRemainOneExample()
    {
        var tree = LegacySemanticParser.Parse(new("review", "有",
            "动 ვარ: \"王强！\" \"有！\" \"ვანგ ციანგი!\" \"ვარ!\""), true).ProposedContent!;
        var example = Assert.Single(tree.GramGroups.Single().Senses.Single().Examples);
        Assert.Equal("\"王强！\" \"有！\"", example.Zh);
        Assert.Equal("\"ვანგ ციანგი!\" \"ვარ!\"", example.Ka);
    }

    [Fact]
    public void ComplexParserKeepsInlineReferenceOffsetsAfterMarkersAndEmoji()
    {
        const string raw = "名 【民】 კალენდარი 🐯 (იხ. 农历) და (იხ. 生肖):.";
        var sense = LegacySemanticParser.Parse(new("1", "十二生肖", raw), complex: true)
            .ProposedContent!.GramGroups.Single().Senses.Single();
        Assert.Contains("🐯", sense.Definition);
        Assert.Equal(new[] { "农历", "生肖" }, sense.CrossReferences.Select(r => r.Target));
        foreach (var reference in sense.CrossReferences)
        {
            Assert.Equal("Inline", reference.Placement);
            Assert.Equal(reference.DisplayText, sense.Definition.Substring(reference.TextOffset!.Value,
                reference.DisplayText!.Length));
        }
    }

    [Fact]
    public void ComplexParserKeepsPronunciationsAndScopesSeparateForHomographs()
    {
        var result = LegacySemanticParser.Parse(new("1", "咖", "{kā} 音 იხ. 咖啡 :. {gā} 音 იხ. 咖喱 :.",
            Transcription: "kā; gā"), complex: true).ProposedContent!;
        Assert.Equal(new int?[] { 0, 1 }, result.Homonyms.Select(h => h.PinyinOrder));
        Assert.Equal(new[] { "咖啡", "咖喱" }, result.Homonyms.Select(h =>
            h.GramGroups!.Single().Senses.Single().CrossReferences.Single().Target));
        Assert.Empty(result.GramGroups);
    }

    [Fact]
    public void FormsAndDefinitionTerminatorAreConvertedWithoutInventingHomographs()
    {
        var r = LegacySemanticParser.Parse(new("1", "词", "名 სიტყვა:.", Transcription: "cí", Traditional: "詞"));
        var p = Assert.IsType<Chiniseapp.Application.Entries.SaveEntryContentRequest>(r.ProposedContent);
        Assert.Empty(p.Homonyms);
        Assert.Equal("cí", p.Pinyins!.Single().Value);
        Assert.Equal("詞", p.ComplexForms!.Single().Value);
        Assert.Equal("სიტყვა", p.GramGroups.Single().Senses.Single().Definition);
        Assert.Empty(p.GramGroups.Single().Senses.Single().Examples);
        Assert.Equal("名 სიტყვა:.", r.Source.Translation);
    }

    [Fact]
    public void RomanPosGroupsNumberedSensesAndMarkerScopeAreIndependent()
    {
        var p = LegacySemanticParser.Parse(new("1", "词", "I 名 〈书〉 1 ერთი:. 2 【医】 ორი:. II 动 მოქმედება:.")).ProposedContent!;
        Assert.Equal(2, p.GramGroups.Count);
        Assert.Equal("书", p.GramGroups[0].Markers.Single().Value);
        Assert.Equal(2, p.GramGroups[0].Senses.Count);
        Assert.Empty(p.GramGroups[0].Senses[0].Markers);
        Assert.Equal("医", p.GramGroups[0].Senses[1].Markers.Single().Value);
        Assert.Empty(p.Homonyms);
    }

    [Fact]
    public void ChineseTargetsInsideReferencesAreNotExtraExamples()
    {
        var r = LegacySemanticParser.Parse(new("1", "词", "名 განმარტება: 中文 ქართული 中国 (იხ. 中国)"));
        var examples = r.ProposedContent!.GramGroups.Single().Senses.Single().Examples;
        Assert.Equal(2, examples.Count);
        Assert.Equal("ქართული", examples[0].Ka);
        Assert.Empty(examples[1].Ka);
        Assert.Equal("中国", examples[1].CrossReferences.Single().Target);
        Assert.Contains(r.Issues, i => i.Code == "IncompleteExample");
    }

    [Fact]
    public void MultiTargetReferenceOffsetsValidateAndSurviveMapperRoundTrip()
    {
        var p = LegacySemanticParser.Parse(new("1", "词", "(ასევე 中国, 中文) 名 განმარტება:.")).ProposedContent!;
        var xr = p.GramGroups.Single().CrossReferences.Single();
        CrossReferenceRules.ValidateTargets(xr);
        Assert.Equal(new[] { "中国", "中文" }, xr.Targets.Select(t => t.Target));
        var mapper = new EntryTreeMapper(123, [], DateTime.UtcNow);
        mapper.Apply(p);
        var key = 1;
        foreach (var node in mapper.Nodes) node.Id = key++;
        foreach (var node in mapper.Nodes) node.ParentSegmentId = node.Parent?.Id;
        var restored = EntryTreeMapper.Read(mapper.Nodes);
        Assert.Equal("განმარტება", restored.GramGroups.Single().Senses.Single().Definition);
        Assert.Equal(2, restored.GramGroups.Single().CrossReferences.Single().Targets.Count);
    }

    [Fact]
    public void StyleOnlyReferenceSenseHasNoArtificialPos()
    {
        var r = LegacySemanticParser.Parse(new("1", "词", "〈书〉იგივეა, რაც 中国"));
        var p = r.ProposedContent!;
        Assert.Empty(p.GramGroups);
        Assert.Equal("书", p.Senses.Single().Markers.Single().Value);
        Assert.Empty(p.Senses.Single().Definition);
        Assert.Equal("equivalent", p.Senses.Single().CrossReferences.Single().Type);
        Assert.Contains(r.Issues, i => i.Code == "MissingDefinitionTerminator");
    }

    [Theory]
    [InlineData("{hé} 名 ტექსტი:.")]
    [InlineData("名 1 ერთი:. 3 სამი:.")]
    [InlineData("名 ტექსტი: ქართული ჩინური საწყისის გარეშე")]
    [InlineData("名 ტექსტი _1:.")]
    public void UnsupportedOrAmbiguousBoundariesBlockProposals(string text)
    {
        Assert.Null(LegacySemanticParser.Parse(new("1", "词", text)).ProposedContent);
    }
}
