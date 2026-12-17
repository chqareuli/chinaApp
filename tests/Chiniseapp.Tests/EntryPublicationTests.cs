using Chiniseapp.Application.Entries;
using Chiniseapp.Infrastructure.Entries;

namespace Chiniseapp.Tests;

public class EntryPublicationTests
{
    [Fact]
    public void InlineReferenceOnlySenseNeedsNoClassificationButRealDefinitionStillDoes()
    {
        const string display = "(იგივეა, რაც 散光 2)";
        var sense = new SenseDto(1,display,[]) { CrossReferences = [Reference with {
            Placement = "Inline", TextField = "definition", TextOffset = 0, DisplayText = display }] };
        var tree = new SaveEntryContentRequest(null,null,[],0) { Senses = [sense] };
        Assert.Empty(EntryPublicationValidator.Issues(tree,Forms));
        Assert.Contains(EntryPublicationValidator.Issues(tree with { Senses=[sense with {Definition=display+" meaning"}] },Forms),
            issue=>issue.Message==EntryValidationMessages.DefinitionClassification);
    }
    [Fact]
    public void SharedReferencesOnlySupplyContentToASingleDescendantSense()
    {
        var group = new GramGroupDto { Pos = "名", CrossReferences = [Reference], Senses = [new(1,"",[]),new(2,"",[])] };
        var tree = new SaveEntryContentRequest(null,null,[],0) { GramGroups = [group] };
        var issues = EntryPublicationValidator.Issues(tree,Forms);
        Assert.Equal(new[] {"entry/G1/S1","entry/G1/S2"}, issues.Select(i=>i.Path));
        Assert.All(issues, i=>Assert.Equal(EntryValidationMessages.EmptyOwnSense,i.Message));
        var h = new HomonymDto(null) { PinyinId = 1, CrossReferences = [Reference],
            DirectSenses = [new(1,"",[])], GramGroups = [group with { CrossReferences = [], Senses = [new(1,"",[])] }] };
        issues = EntryPublicationValidator.Issues(new(null,null,[h,new(null){PinyinId=1,CrossReferences=[Reference]}],0),Forms);
        Assert.Equal(new[] {"H1/S1","H1/G1/S1"},issues.Select(i=>i.Path));
    }

    [Fact]
    public void SingleSharedPronunciationIsAssignedWithoutReplacingIndependentLabels()
    {
        var h = new HomonymDto(null) { Text = "介", CrossReferences = [Reference] };
        var tree = new SaveEntryContentRequest(null,null,[h,h],0);
        var linked = EntryTreeMapper.LinkPronunciations(tree,Forms);
        Assert.All(linked.Homonyms, value => { Assert.Equal(new[]{1},value.PinyinIds); Assert.Equal("介",value.Text); });
        Assert.Empty(EntryPublicationValidator.Issues(tree,Forms));
        Assert.All(EntryTreeMapper.AssignSinglePronunciation(tree,new([new(1,"a",0),new(2,"b",1)],[])).Homonyms,
            value=>Assert.Empty(value.PinyinIds));
    }
    private static SaveEntryContentRequest Content(SenseDto sense) => new(null, null, [], 0) {
        Senses = [sense], Markers = [new(null, "Style", "成")] };

    [Fact]
    public void MissingPronunciationCannotPublishEvenWithCompleteDefinition() =>
        Assert.Throws<EntryValidationException>(() => EntryPublicationValidator.Validate(Content(new(1, "definition", [])), new([], [])));

    [Fact]
    public void EmptyDefinitionWithValidReferenceCanPublish()
    {
        var sense = new SenseDto(1, "", []) { CrossReferences = [new(1, "equivalent", "იგივეა", "测试", 9, null, null, "Attached")] };
        EntryPublicationValidator.Validate(Content(sense), new([new(1, "cè", 0)], []));
        Assert.Throws<EntryValidationException>(() => EntryPublicationValidator.Validate(Content(sense with { CrossReferences = [] }), new([new(1, "cè", 0)], [])));
        Assert.Throws<EntryValidationException>(() => EntryPublicationValidator.Validate(Content(sense with {
            CrossReferences = [new(1, "equivalent", "იგივეა", "", null, null, null, "Attached")] }), new([new(1, "cè", 0)], [])));
    }

    [Fact]
    public void ExampleAloneDoesNotCountAsDefinition() =>
        Assert.Throws<EntryValidationException>(() => EntryPublicationValidator.Validate(Content(new(1, "", [new("你好", "გამარჯობა")])), new([new(1, "cè", 0)], [])));

    [Fact]
    public void ReviewAndPublicationApplyTheSameRulesToEveryPlaceholder()
    {
        var content = Content(new(1, "განმარტება", [])) with {
            GramGroups = [new() { Pos = "素", Senses = [new(1, "", [])] }],
            Homonyms = [new([]) { Text = "chǎng", DirectSenses = [] }]
        };
        Assert.Throws<EntryValidationException>(() => EntryPublicationValidator.Validate(content, new([], []), false));
        Assert.Throws<EntryValidationException>(() => EntryPublicationValidator.Validate(content, new([new(1, "chǎng", 0)], [])));
        Assert.Single(content.GramGroups[0].Senses);
        Assert.Single(content.Homonyms);
    }

    [Fact]
    public void ReviewStillRejectsEmptyArticlesAndExampleOnlySenses()
    {
        Assert.Throws<EntryValidationException>(() => EntryPublicationValidator.Validate(Content(new(1, "", [])), new([], []), false));
        Assert.Throws<EntryValidationException>(() => EntryPublicationValidator.Validate(Content(new(1, "", [new("例句", "მაგალითი")])), new([], []), false));
    }

    [Fact]
    public void SixPronunciationsAreValidButSevenAndDuplicatesAreRejected()
    {
        var forms = new LexicalForms(Enumerable.Range(1, 6).Select(i => new FormItemDto(i, $"pinyin{i}", i - 1)).ToList(), []);
        var content = Content(new(1, "definition", []));
        EntryPublicationValidator.Validate(content, forms);
        Assert.Throws<EntryValidationException>(() => EntryPublicationValidator.Validate(content, forms with { Pinyins = [.. forms.Pinyins, new(7, "seventh", 6)] }));
        Assert.Throws<EntryValidationException>(() => EntryPublicationValidator.Validate(content, new([new(1, "cè", 0), new(2, "CÈ", 1)], [])));
    }

    private static readonly LexicalForms Forms = new([new(1, "fēi", 0)], []);
    private static readonly CrossReferenceDto Reference = new(null, "see", "", "飞", 9, "飞", null, "Attached");

    [Fact]
    public void CrossReferenceOnlyHomographsAndSharedPronunciationPass()
    {
        var homograph = new HomonymDto(null) { PinyinId = 1, CrossReferences = [Reference], GramGroups = [] };
        EntryPublicationValidator.Validate(new(null,null,[homograph,homograph],0),Forms);
        var request = new SaveEntryContentRequest(null,null,[homograph,homograph],0);
        var linked = EntryTreeMapper.LinkPronunciations(request,Forms);
        Assert.All(linked.Homonyms,h => Assert.Equal(1,h.PinyinId));
    }

    [Theory]
    [InlineData("sense")]
    [InlineData("group")]
    [InlineData("homograph")]
    public void ReferencesApplyAtTheirOwnOrEnclosingGroupOrHomographLevel(string level)
    {
        var sense = new SenseDto(1,"",[]) { CrossReferences = level == "sense" ? [Reference] : [] };
        var group = new GramGroupDto { Pos = "名", Senses = [sense], CrossReferences = level == "group" ? [Reference] : [] };
        var homograph = new HomonymDto(null) { PinyinId = 1, GramGroups = [group], CrossReferences = level == "homograph" ? [Reference] : [] };
        EntryPublicationValidator.Validate(new(null,null,[homograph,homograph],0),Forms);
    }

    [Fact]
    public void ParentReferencesDoNotBypassExampleValidation()
    {
        var content = Content(new(1,"",[new("123","")])) with { GramGroups = [new() {
            Pos = "名", CrossReferences = [Reference], Senses = [new(1,"",[new("123","")])] }], Senses = [] };
        var issues = EntryPublicationValidator.Issues(content,Forms);
        Assert.Contains(issues,i=>i.Path=="entry/G1/S1/E1/zh" && i.Message==EntryValidationMessages.ChineseCharacter);
        Assert.Contains(issues,i=>i.Path=="entry/G1/S1/E1/ka" && i.Message==EntryValidationMessages.MissingGeorgian);
        Assert.DoesNotContain(issues,i=>i.Message==EntryValidationMessages.EmptySense);
    }

    [Fact]
    public void InheritedAndOwnActiveStylesClassifyDirectDefinitionsWithoutPos()
    {
        var content = Content(new(1,"meaning",[])) with { Senses = [new(1,"meaning",[]), new(2,"figurative",[]) { Markers = [new(null,"Style","喻")] }] };
        EntryPublicationValidator.Validate(content,Forms,activePos:new HashSet<string>(),activeStyles:new HashSet<string>{"成","喻"});
        var issues = EntryPublicationValidator.Issues(content with { Markers = [new(null,"Domain","成")] },Forms,
            activeStyles:new HashSet<string>{"喻"});
        Assert.Single(issues);
        Assert.Equal(EntryValidationMessages.DefinitionClassification,issues[0].Message);
    }

    [Fact]
    public void DuplicatePosInvalidTargetsAndMixedStructureAreRejected()
    {
        var group = new GramGroupDto { Pos = "名", Senses = [new(1,"meaning",[])] };
        var error = Assert.Throws<EntryValidationException>(() => EntryPublicationValidator.Validate(new(null,null,[],0){GramGroups=[group,group]},Forms));
        Assert.Contains(error.Issues,i=>i.Path=="entry/G2/pos" && i.Message==EntryValidationMessages.DuplicatePos);
        var invalid = Content(new(1,"",[]) { CrossReferences=[Reference] });
        Assert.Contains(EntryPublicationValidator.Issues(invalid,Forms,targets:new HashSet<int>()),i=>i.Message==EntryValidationMessages.EmptySense);
        var mixed = Content(new(1,"meaning",[])) with {Homonyms=[new(null){PinyinId=1,CrossReferences=[Reference]},new(null){PinyinId=1,CrossReferences=[Reference]}]};
        Assert.Contains(EntryPublicationValidator.Issues(mixed,Forms),i=>i.Message==EntryValidationMessages.MixedStructure);
    }

    [Fact]
    public void PosUniquenessUsesTheImmediateParentAndIncludesLegacyDirectPosGroups()
    {
        var group = new GramGroupDto { Pos = "名", Senses = [new(1,"meaning",[])] };
        var h = new HomonymDto(null) { PinyinId = 1, GramGroups = [group] };
        EntryPublicationValidator.Validate(new(null,null,[h,h],0),Forms);
        var duplicated = new SaveEntryContentRequest(null,null,[h with {GramGroups=[group,group]},h],0);
        Assert.Equal("H1/G2/pos", Assert.Single(EntryPublicationValidator.DuplicatePosIssues(duplicated)).Path);
        var root = new SaveEntryContentRequest(null,null,[],0) { GramGroups=[group], DirectPoses=[new(){Pos="名",Senses=[new(1,"meaning",[])]}] };
        Assert.Equal("entry/POS1/pos",Assert.Single(EntryPublicationValidator.DuplicatePosIssues(root)).Path);
        Assert.Empty(EntryPublicationValidator.DuplicatePosIssues(root with {DirectPoses=[new(){Pos="动"}]}));
        Assert.Empty(EntryPublicationValidator.DuplicatePosIssues(new(null,null,[],0){GramGroups=[new(),new()]}));
    }
}
