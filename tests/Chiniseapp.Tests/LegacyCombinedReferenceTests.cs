using Chiniseapp.Application.Entries;
using Chiniseapp.Application.Legacy;
using Chiniseapp.Infrastructure.Entries;

namespace Chiniseapp.Tests;

public sealed class LegacyCombinedReferenceTests
{
    private static (LegacyParseResult Result, SaveEntryContentRequest Content) Parse(string word, string source, string? pinyin = null)
    {
        var result = LegacySemanticParser.Parse(new("fixture", word, source, Transcription: pinyin), true);
        Assert.Equal(source, result.Source.Translation);
        return (result, Assert.IsType<SaveEntryContentRequest>(result.ProposedContent));
    }

    [Theory]
    [InlineData("(ასევე_ _飞行记录仪 იხ.\u00a0飞行) 名 ყუთი:.", "(ასევე 飞行记录仪)", "飞行", null)]
    [InlineData("(ასვე_ _蒙古人种 იხ. 蒙古) 名 რასა:.", "(ასევე 蒙古人种)", "蒙古", null)]
    [InlineData("(ასევე_ _老年痴呆_ 〈旧〉 იხ. 老年) 名 დემენცია:.", "(ასევე 老年痴呆)", "老年", null)]
    [InlineData("(ასევე_ _病恹恹_ _ იხ. 恹恹) 形 სუსტი:.", "(ასევე 病恹恹)", "恹恹", null)]
    [InlineData("(ასევე_ _电影明星 იხ. 明星 2_) 名 ვარსკვლავი:.", "(ასევე 电影明星 2)", "明星", "2")]
    [InlineData("(ასევე_ _温和派 იხ. 温和 wēnhé) 名 მტრედები:.", "(ასევე 温和派 wēnhé)", "温和", "wēnhé")]
    [InlineData("(ასევე前身儿  იხ. 前身 2) 名 კალთა:.", "(ასევე 前身儿 2)", "前身", "2")]
    public void ShownWordOpensTheArticleContainingIt(string source, string display, string target, string? clarification)
    {
        var (result, content) = Parse("词", source);
        var reference = Assert.Single(content.GramGroups!.Single().CrossReferences);
        Assert.Equal("seeAlso", reference.Type);
        Assert.Equal(display, reference.DisplayText);
        var link = Assert.Single(reference.Targets);
        Assert.Equal(target, link.Target); Assert.Equal(clarification, link.Clarification);
        CrossReferenceRules.ValidateTargets(reference);
        Assert.Contains(result.Issues, i => i.Code == "CombinedReferenceJoined");
    }

    [Fact]
    public void SeveralShownWordsShareOneTargetAndLaterTargetsOpenThemselves()
    {
        var shared = Parse("迍邅", "(ასევე_ _屯邅, _屯謇 იხ. 屯 zhūn) 形 ძნელი:.").Content.GramGroups!.Single().CrossReferences.Single();
        Assert.Equal(new[] { "屯", "屯" }, shared.Targets.Select(t => t.Target));
        Assert.Equal(new[] { "屯邅 zhūn", "屯謇 zhūn" }, shared.Targets.Select(t => t.DisplayText));
        CrossReferenceRules.ValidateTargets(shared);
        var separate = Parse("痤疮", "(ასევე_ _青春痘 იხ. 青春 , 粉刺 〈通〉) 名 აკნე:.").Content.GramGroups!.Single().CrossReferences.Single();
        Assert.Equal(new[] { "青春", "粉刺" }, separate.Targets.Select(t => t.Target));
        Assert.Equal(new[] { "青春痘", "粉刺" }, separate.Targets.Select(t => t.DisplayText));
        CrossReferenceRules.ValidateTargets(separate);
    }

    [Fact]
    public void LinksKeepTheirSourceOrder()
    {
        var links = Parse("罗布麻", "(ასევე 野麻) (ასევე_ _茶叶花 იხ. 茶叶) 名 ქენდირი:.").Content.GramGroups!.Single().CrossReferences;
        Assert.Equal(new[] { "(ასევე 野麻)", "(ასევე 茶叶花)" }, links.Select(l => l.DisplayText));
    }

    [Fact]
    public void OrdinaryLinksAreNotCombined()
    {
        var (result, content) = Parse("词", "(ასევე 北极狐) 名 მელა:.");
        Assert.Equal("北极狐", content.GramGroups!.Single().CrossReferences.Single().Targets.Single().Target);
        Assert.DoesNotContain(result.Issues, i => i.Code == "CombinedReferenceJoined");
    }

    [Fact]
    public void LinkBeforeTheFirstHomographBelongsToTheEntry()
    {
        var (_, content) = Parse("外面", "(ასევე 外面儿) {wàimiàn} 名 გარეგნობა:. {wài·miàn} 名 გარეთ:.", "wàimiàn; wài·miàn");
        Assert.Equal("外面儿", content.CrossReferences.Single().Targets.Single().Target);
        Assert.Equal(2, content.Homonyms.Count);
    }

    [Theory]
    [InlineData("{shěnɡ} 动 დაზოგვა:. {xǐng} 动 გააზრება:.", "shěng; xǐng", 2)]
    [InlineData("{shěng1} 动 დაზოგვა:. {shěng2} 名 პროვინცია:.", "shěng", 1)]
    [InlineData("{Zhuāng\u00a0zǐ} 名 სახელი:. {zhuāngzi} 名 სოფელი:.", "Zhuāng\u00a0zǐ；zhuāngzi", 2)]
    public void TypingVariantsOfAReadingDoNotCreateAnotherPronunciation(string source, string pinyin, int count)
    {
        var (result, content) = Parse("省", source, pinyin);
        Assert.Equal(count, content.Pinyins!.Count);
        Assert.All(content.Homonyms, h => Assert.NotNull(h.PinyinOrder));
        Assert.DoesNotContain(result.Issues, i => i.Code.StartsWith("HomographPronunciation"));
    }

    [Fact]
    public void ADifferentToneIsStillReported()
    {
        var (result, content) = Parse("派", "{pài} 名 შენაკადი:. {pā} 名 სხვა:.", "pài");
        Assert.Equal(2, content.Pinyins!.Count);
        Assert.Contains(result.Issues, i => i.Code == "HomographPronunciationMissingFromHeader" && i.Fragment == "pā");
    }

    [Fact]
    public void ReadingAfterAChineseHomographLabelLinksThatHomograph()
    {
        var (_, content) = Parse("水火", "{水火 1} shuǐ-huǒ 名 ცეცხლი და წყალი:. {水火 2} shuǐhuǒ 动 გასვლა:.", "shuǐ-huǒ, shuǐhuǒ");
        Assert.Equal(new int?[] { 0, 1 }, content.Homonyms.Select(h => h.PinyinOrder));
        Assert.Equal("ცეცხლი და წყალი", content.Homonyms[0].GramGroups!.Single().Senses.Single().Definition);
    }

    [Fact]
    public void EditorialNoteLabelIsNotAPronunciation()
    {
        var (_, content) = Parse("一", "{შენიშვნა} [წარმოთქმა] {一 1} 数 ერთი:.", "yī");
        Assert.Equal("yī", Assert.Single(content.Pinyins!).Value);
        Assert.Equal(0, content.Homonyms[1].PinyinOrder);
    }

    [Theory]
    [InlineData("名 ტექსტი: 《〈庄子〉补正》 \"ჭუანგ ძძი\" - გამოცემა", "《〈庄子〉补正》")]
    [InlineData("名 რაკეტა:  _《反弹道导弹条约》 ხელშეკრულება:.", "《反弹道导弹条约》")]
    [InlineData("名 ბუნებრივია: ...是理所当然的 ბუნებრივია, რომ... 认为……是理所当然的 ლოგიკურია", "...是理所当然的")]
    public void ExampleKeepsItsWholeChineseText(string source, string zh)
    {
        var (_, content) = Parse("词", source);
        var example = content.GramGroups!.Single().Senses.Single().Examples[0];
        Assert.Equal(zh, example.Zh); Assert.NotEmpty(example.Ka); Assert.Empty(example.Markers);
    }
}
