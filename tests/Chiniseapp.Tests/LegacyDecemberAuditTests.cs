using Chiniseapp.Application.Legacy;

namespace Chiniseapp.Tests;

public class LegacyDecemberAuditTests
{
    [Theory]
    [InlineData("丶1914年奥匈", "1914年奥匈")]
    [InlineData("丶“你好”", "“你好”")]
    [InlineData("丶字", "丶字")]
    public void OldNumericOrQuotedExampleSentinelsAreRemovedOnlyFromTheProposal(string zh, string expected)
    {
        var source = $"名 განმარტება: {zh} თარგმანი";
        var result = LegacySemanticParser.Parse(new("review", "词", source), true);
        var example = Assert.Single(result.ProposedContent!.GramGroups.Single().Senses.Single().Examples);
        Assert.Equal(expected, example.Zh);
        Assert.Equal(source, result.Source.Translation);
    }

    [Fact]
    public void CommaSeparatedDomainAndStyleCodesAlreadyBecomeSeparateMarkers()
    {
        var result = LegacySemanticParser.Parse(new("review", "词", "名 【解，物】 〈成 , 俚〉 განმარტება:."), true);
        var markers = result.ProposedContent!.GramGroups.Single().Markers;
        Assert.Equal(new[] { "解", "物", "成", "俚" }, markers.Select(m => m.Value));
    }

    [Fact]
    public void FullwidthHomographsPreserveDoubleSlashPronunciationExactly()
    {
        const string source="｛shuō//huà｝ 动 საუბარი:. ｛shuōhuà｝ 形 მალე:.";
        var result=LegacySemanticParser.Parse(new("review","说话",source,Transcription:"shuō//huà; shuōhuà"),true);
        var tree=result.ProposedContent!;
        Assert.Equal(2,tree.Homonyms.Count);
        Assert.Equal(new int?[]{0,1},tree.Homonyms.Select(h=>h.PinyinOrder));
        Assert.Equal("shuō//huà",tree.Pinyins![0].Value);
        Assert.Empty(tree.Senses);Assert.Empty(tree.GramGroups);
        Assert.Equal(source,result.Source.Translation);
    }

    [Theory]
    [InlineData("这儿能停车吗？ ——能停(不能停).","აქ შეიძლება? დიახ. (არა)")]
    [InlineData("给您添麻烦了！ —— 麻烦什么！","უკაცრავად. — რას ამბობთ!")]
    [InlineData("他在干什么？ —— 他还在睡觉呢。","რას აკეთებს? — სძინავს.")]
    public void DialogueIsOneBilingualExampleWithoutRewritingWhitespace(string zh,string ka)
    {
        var tree=LegacySemanticParser.Parse(new("review","词",$"动 განმარტება: {zh} {ka}"),true).ProposedContent!;
        var example=Assert.Single(tree.GramGroups.Single().Senses.Single().Examples);
        Assert.Equal(zh,example.Zh);Assert.Equal(ka,example.Ka);
    }

    [Fact]
    public void GeorgianTranslationBetweenChineseSentencesPreventsDialogueMerge()
    {
        var tree=LegacySemanticParser.Parse(new("review","词","动 განმარტება: 甲问？ კითხვა. —— 乙答。 პასუხი."),true).ProposedContent!;
        Assert.Equal(2,tree.GramGroups.Single().Senses.Single().Examples.Count);
    }

    [Fact]
    public void NumberedDefinitionWithClearRepeatedBilingualSentencesCanLackColon()
    {
        var source="动 1 მოთხოვნა 这活儿要不了这么多人。 ამდენი ადამიანი არ სჭირდება. 这项任务要十天才能完成。 ათი დღე სჭირდება. 我做件上衣要多少布? რამდენი ნაჭერი მჭირდება?";
        var result=LegacySemanticParser.Parse(new("review","要",source),true);
        var sense=result.ProposedContent!.GramGroups.Single().Senses.Single();
        Assert.Equal("მოთხოვნა",sense.Definition);Assert.Equal(3,sense.Examples.Count);
        Assert.Contains(result.Issues,i=>i.Code=="InferredDefinitionBoundary");
        Assert.Equal(source,result.Source.Translation);
    }

    [Fact]
    public void SingleChineseTermInAColonlessDefinitionIsNotGuessedToBeAnExample()
    {
        var result=LegacySemanticParser.Parse(new("review","词","名 1 სიტყვა 中文 ახსნა"),true);
        var sense=result.ProposedContent!.GramGroups.Single().Senses.Single();
        Assert.Contains("中文",sense.Definition);Assert.Empty(sense.Examples);
        Assert.DoesNotContain(result.Issues,i=>i.Code=="InferredDefinitionBoundary");
    }

    [Theory]
    [InlineData("以眼还眼,以牙还牙")]
    [InlineData("上有老,下有小")]
    [InlineData("上有老，下有小")]
    public void UnspacedCommaIsPartOfOneReferenceTitle(string title)
    {
        var tree=LegacySemanticParser.Parse(new("review","词",$"动 განმარტება (იხ. {title}):."),true).ProposedContent!;
        var reference=tree.GramGroups.Single().Senses.Single().CrossReferences.Single();
        Assert.Equal(title,Assert.Single(reference.Targets).Target);
    }

    [Fact]
    public void SpacedCommaSeparatesReferenceTargets()
    {
        var tree=LegacySemanticParser.Parse(new("review","词","(ასევე 中国 , 中文) 名 განმარტება:."),true).ProposedContent!;
        Assert.Equal(new[]{"中国","中文"},tree.GramGroups.Single().CrossReferences.Single().Targets.Select(t=>t.Target));
    }

    [Theory]
    [InlineData("纸烟, 卷烟")]
    [InlineData("纸烟 ,卷烟")]
    [InlineData("纸烟， 卷烟")]
    public void CommaSpacedOnOneSideStillSeparatesReferenceTargets(string body)
    {
        // Real sources such as 香烟 and 前任 space only one side; losing the second
        // target there blocked the article or silently dropped the link.
        var tree=LegacySemanticParser.Parse(new("review","词",$"(ასევე {body}) 名 განმარტება:."),true).ProposedContent!;
        Assert.Equal(new[]{"纸烟","卷烟"},tree.GramGroups.Single().CrossReferences.Single().Targets.Select(t=>t.Target));
    }
}
