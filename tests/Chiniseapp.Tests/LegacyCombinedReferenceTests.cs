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
    [InlineData("(ასევე_ _电影明星 იხ. 明星 2_) 名 ვარსკვლავი:.", "(ასევე 电影明星 იხ. 明星 2)", "明星", "იხ. 明星 2")]
    [InlineData("(ასევე_ _温和派 იხ. 温和 wēnhé) 名 მტრედები:.", "(ასევე 温和派 იხ. 温和 wēnhé)", "温和", "იხ. 温和 wēnhé")]
    [InlineData("(ასევე前身儿  იხ. 前身 2) 名 კალთა:.", "(ასევე 前身儿 იხ. 前身 2)", "前身", "იხ. 前身 2")]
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
        Assert.Equal(new[] { "屯邅", "屯謇 იხ. 屯 zhūn" }, shared.Targets.Select(t => t.DisplayText));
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

    private static void AssertInline(CrossReferenceDto reference, string field, string text, string type, string display, string target)
    {
        Assert.Equal((type, "Inline", field, display), (reference.Type, reference.Placement, reference.TextField, reference.DisplayText));
        Assert.Equal(display, text.Substring(reference.TextOffset!.Value, display.Length));
        Assert.Equal(target, Assert.Single(reference.Targets).Target);
        CrossReferenceRules.ValidateTargets(reference);
    }

    [Theory]
    [InlineData("იგივეა, რაც 面包屑 (იხ. 面包):.", "equivalent", "(იგივეა, რაც 面包屑)", "面包")]
    [InlineData("名 იგივეა, რაც_ _中国同盟会_  _(იხ. 中国):.", "equivalent", "(იგივეა, რაც 中国同盟会)", "中国")]
    [InlineData("名 ლიდერი (ასევე_ _青春痘 იხ. 青春):.", "seeAlso", "(ასევე 青春痘)", "青春")]
    [InlineData("名 საერთო (იხ. ანტ._ _私有制 იხ. 私有):.", "antonym", "(იხ. ანტ. 私有制)", "私有")]
    [InlineData("名 ცხოველი (ანტ. _低等动物, იხ. 低等):.", "antonym", "(იხ. ანტ. 低等动物)", "低等")]
    [InlineData("名 კლიტე (იხ. 弹簧锁  იხ. 弹簧 ):.", "see", "(იხ. 弹簧锁)", "弹簧")]
    public void CombinedLinkInsideADefinitionStaysInTheSentence(string source, string type, string display, string target)
    {
        var (result, content) = Parse("词", source);
        var sense = content.Senses.Concat(content.GramGroups!.SelectMany(g => g.Senses)).Single();
        AssertInline(Assert.Single(sense.CrossReferences), "definition", sense.Definition, type, display, target);
        Assert.DoesNotContain("_", sense.Definition);
        Assert.Contains(result.Issues, i => i.Code == "CombinedReferenceJoined");
    }

    [Fact]
    public void LinksAroundACombinedLinkKeepTheirOffsets()
    {
        var (_, content) = Parse("词", "名 ერთი (იხ. 甲) ორი (ასევე_ _青春痘 იხ. 青春) სამი (იგივეა, რაც_ _面包屑 იხ. 面包) ოთხი (იხ. 乙):.");
        var sense = content.GramGroups!.Single().Senses.Single();
        Assert.Equal("ერთი (იხ. 甲) ორი (ასევე 青春痘) სამი (იგივეა, რაც 面包屑) ოთხი (იხ. 乙)", sense.Definition);
        Assert.Equal(new[] { "甲", "青春", "面包", "乙" }, sense.CrossReferences.Select(r => r.Target));
        Assert.All(sense.CrossReferences, r => Assert.Equal(r.DisplayText, sense.Definition.Substring(r.TextOffset!.Value, r.DisplayText!.Length)));
    }

    [Fact]
    public void CombinedLinkInAnExampleTranslationIsJoined()
    {
        var (_, content) = Parse("变动", "名 ცვლილება: 变动成本 (ასევე__可变成本 იხ. 可变) 【经】 კურსი 变动次序 თანმიმდევრობის შეცვლა:.");
        var examples = content.GramGroups!.Single().Senses.Single().Examples;
        Assert.Equal(new[] { "变动成本", "变动次序" }, examples.Select(e => e.Zh));
        AssertInline(Assert.Single(examples[0].CrossReferences), "ka", examples[0].Ka, "seeAlso", "(ასევე 可变成本)", "可变");
    }

    [Theory]
    [InlineData("名 დონე (იხ. 科级; იხ. 局级):.")]
    [InlineData("名 იგივეა, რაც 外胎 (იხ. ანტ. 内带):.")]
    [InlineData("名 იგივეა, რაც 甲 (იხ. 乙):.")]
    [InlineData("名 თვითმფრინავი (ასევე 战斗机〈旧〉驱逐机 იხ. 驱逐):.")]
    public void SeparateLinksInsideADefinitionAreNotJoined(string source) =>
        Assert.DoesNotContain(Parse("词", source).Result.Issues, i => i.Code == "CombinedReferenceJoined");

    [Theory]
    [InlineData("名 თვითმწერი (რეგისტრატორი. იხ. სურ. 黑匣子):.", "იხ. სურ. 黑匣子")]
    [InlineData("名 თვითმწერი (იხ. სურ. 黑匣子):.", "(იხ. სურ. 黑匣子)")]
    public void AClosingBracketBelongsToTheLinkOnlyWhenTheLinkOpenedIt(string source, string display)
    {
        var sense = Parse("黑匣子", source).Content.GramGroups!.Single().Senses.Single();
        AssertInline(Assert.Single(sense.CrossReferences), "definition", sense.Definition, "illustration", display, "黑匣子");
        Assert.EndsWith(")", sense.Definition);
    }

    [Fact]
    public void PlainShownWordBeforeThePartOfSpeechIsJoined()
    {
        var reference = Parse("闯江湖", "(ასევე 闯荡江湖 იხ. 闯荡) 动 ხეტიალი:.").Content.GramGroups!.Single().CrossReferences.Single();
        Assert.Equal(("(ასევე 闯荡江湖)", "闯荡", "Attached"), (reference.DisplayText, reference.Target, reference.Placement));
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
        Assert.Equal(0, Assert.Single(content.Homonyms).PinyinOrder);
        Assert.Equal("[წარმოთქმა]", content.Note);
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

    private static readonly HashSet<string> Articles = ["丝绸之路", "屯邅", "白种", "万事开头难", "踢足球", "手机"];

    private static CrossReferenceDto[] DefinitionLinks(string source, out string definition)
    {
        var content = Assert.IsType<SaveEntryContentRequest>(LegacySemanticParser.Parse(new("fixture", "词", source), true, Articles.Contains).ProposedContent);
        var sense = content.Senses.Concat(content.GramGroups!.SelectMany(g => g.Senses)).Single();
        definition = sense.Definition;
        foreach (var link in sense.CrossReferences)
        {
            CrossReferenceRules.ValidateTargets(link);
            Assert.Equal(link.DisplayText, sense.Definition.Substring(link.TextOffset!.Value, link.DisplayText!.Length));
        }
        return [.. sense.CrossReferences];
    }

    // The editor's reviewed list of 2027-01-02: what the reader sees and which articles open.
    [Theory]
    [InlineData("იგივეა, რაც_ _变动成本 იხ. 变动 :.", "(იგივეა, რაც 变动成本)", "变动")]
    [InlineData("იგივეა, რაც 丝绸之路 (იხ. 丝绸 ):.", "(იგივეა, რაც 丝绸之路)", "丝绸")]
    [InlineData("იგივეა, რაც 没奈何 (იხ. 没奈何):.", "(იგივეა, რაც 没奈何)", "没奈何")]
    [InlineData("იგივეა, რაც_ _手机_ , _移动电话_ (იხ. 手机 , 移动 ):.", "(იგივეა, რაც 手机, 移动电话)", "手机,移动")]
    [InlineData("იგივეა, რაც_ _生日宴会 იხ. 生日 ,  派对:.", "(იგივეა, რაც 生日宴会, 派对)", "生日,派对")]
    [InlineData("იგივეა, რაც_ _师傅领进门,修行在个人 იხ. 师傅:.", "(იგივეა, რაც 师傅领进门,修行在个人)", "师傅")]
    [InlineData("იგივეა, რაც_ _对流层; იხ. 对流:.", "(იგივეა, რაც 对流层)", "对流")]
    [InlineData("იგივეა რაც_ _协调世界时 იხ. 协调):.", "(იგივეა, რაც 协调世界时)", "协调")]
    [InlineData("იგივეა, რაც 橡皮膏 (იხ. 橡皮:.", "(იგივეა, რაც 橡皮膏)", "橡皮")]
    [InlineData("იგივეა, რაც_ _受膏者 იხ. 膏 _gào _1 :.", "(იგივეა, რაც 受膏者 იხ. 膏 gào 1)", "膏")]
    [InlineData("იგივეა, რაც_ _阀2_ იხ. 阀:.", "(იგივეა, რაც 阀 2)", "阀")]
    [InlineData("იგივეა, რაც_ _提 იხ. 提 _II _2 :.", "(იგივეა, რაც 提 II 2)", "提")]
    [InlineData("იგივეა, რაც 𬶏 :.", "(იგივეა, რაც 𬶏)", "𬶏")]
    [InlineData("იგივეა, რაც 楷书:.", "(იგივეა, რაც 楷书)", "楷书")]
    public void LinksAreShownAsTheEditorReviewedThem(string source, string display, string targets)
    {
        var link = Assert.Single(DefinitionLinks(source, out var definition));
        Assert.Equal((display, display), (link.DisplayText, definition));
        Assert.Equal(targets, string.Join(",", link.Targets.Select(t => t.Target)));
    }

    [Theory]
    [InlineData("(ასევე 白种 , ასევე_ _欧罗巴人种 იხ. 欧罗巴) 名 რასა:.", "(ასევე 白种, 欧罗巴人种)", "白种,欧罗巴")]
    [InlineData("(ასევე_ _屯邅, _屯謇 იხ. 屯 zhūn) 形 ძნელი:.", "(ასევე 屯邅, 屯謇 იხ. 屯 zhūn)", "屯邅,屯")]
    [InlineData("(ასევე 儿麻 〈简〉，脊髓灰质炎 (იხ. 脊髓) 名 პოლიო:.", "(ასევე 儿麻, 脊髓灰质炎)", "儿麻,脊髓")]
    [InlineData("(ასევე_ _扫帚星 (იხ. 扫帚 ) 名 კომეტა:.", "(ასევე 扫帚星)", "扫帚")]
    public void SeveralShownWordsOpenTheirOwnArticles(string source, string display, string targets)
    {
        var content = LegacySemanticParser.Parse(new("fixture", "词", source), true, Articles.Contains).ProposedContent!;
        var link = Assert.Single(content.GramGroups.Single().CrossReferences);
        Assert.Equal(display, link.DisplayText);
        Assert.Equal(targets, string.Join(",", link.Targets.Select(t => t.Target)));
        CrossReferenceRules.ValidateTargets(link);
    }

    [Fact]
    public void AnOuterBracketStaysAroundSeveralLinks()
    {
        var links = DefinitionLinks("名 ბგერა (ასევე_ _爆发音 (იხ. 爆发) , ასევე 破裂音):.", out var definition);
        Assert.Equal("ბგერა (ასევე 爆发音 , ასევე 破裂音)", definition);
        Assert.Equal(new[] { "爆发", "破裂音" }, links.Select(l => l.Target));
        DefinitionLinks("名 ამპლუა (იხ. 戏曲 _1, 旦 _3. (იხ. სურ. 老旦)):.", out definition);
        Assert.Equal("ამპლუა (იხ. 戏曲 1, 旦 3. (იხ. სურ. 老旦))", definition);
    }

    [Theory]
    [InlineData("新闻公报 (იხ. 新闻)", "(იხ. 新闻公报)", "新闻")]
    [InlineData("踢足球 (იხ. 足球)", "(იხ. 踢足球)", "踢足球")]
    [InlineData("万事开头难 （იხ. 万事 ）", "(იხ. 万事开头难)", "万事开头难")]
    [InlineData("失物招领 (იხ.招领)", "(იხ. 失物招领)", "招领")]
    [InlineData("一掠而过 (იხ. 掠 _lüè _2)", "(იხ. 掠 lüè 2)", "掠")]
    [InlineData("汉族 (იხ. 汉族)", "(იხ. 汉族)", "汉族")]
    public void APhraseRepeatsItselfInItsLink(string example, string display, string target)
    {
        var content = LegacySemanticParser.Parse(new("fixture", "词", "名 განმარტება: " + example + " ბოლო ტექსტი (იხ. 乙)"), true, Articles.Contains).ProposedContent!;
        var translation = content.GramGroups.Single().Senses.Single().Examples.Single();
        Assert.Equal(display + " ბოლო ტექსტი (იხ. 乙)", translation.Ka);
        Assert.Equal(new[] { target, "乙" }, translation.CrossReferences.Select(r => r.Target));
        Assert.All(translation.CrossReferences, r => Assert.Equal(r.DisplayText, translation.Ka.Substring(r.TextOffset!.Value, r.DisplayText!.Length)));
    }

    [Fact]
    public void APhraseInsideADefinitionRepeatsItselfToo()
    {
        Assert.Equal("封建", Assert.Single(DefinitionLinks("名 〈简〉 封建主义 (იხ. 封建 ):.", out var definition)).Target);
        Assert.Equal("封建主义 (იხ. 封建主义)", definition);
    }
}
