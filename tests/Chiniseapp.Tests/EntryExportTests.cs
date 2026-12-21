using System.Text.Json;
using System.Xml.Linq;
using Chiniseapp.Application.Entries;
using Chiniseapp.Infrastructure.Entries;
using Chiniseapp.Domain.Entities;

namespace Chiniseapp.Tests;

public class EntryExportTests
{
    [Fact]
    public void TargetClarificationRemainsInsideLinkedTextInJsonAndXmlWithUtf16Lengths()
    {
        const string targetText="不下 𠀀 bùxià II 2";
        const string display="(ასევე "+targetText+")";
        var target=new CrossReferenceTargetDto("entry-73", "不下",73,"不下",targetText,"(ასევე ".Length);
        var xr=new CrossReferenceDto(9,"seeAlso","ასევე","不下",73,"不下",display,"Inline") {
            TextField="definition",TextOffset=0,Targets=[target] };
        var entry=Entry() with { Senses=[new(1,display,[]){CrossReferences=[xr]}] };
        var json=Json(entry).GetProperty("senses")[0].GetProperty("crossReferences")[0];
        Assert.Equal(display,json.GetProperty("displayText").GetString());
        var exported=json.GetProperty("targets")[0];
        Assert.Equal(targetText,exported.GetProperty("displayText").GetString());
        Assert.Equal(targetText.Length,exported.GetProperty("textLength").GetInt32());
        Assert.Equal(display.Length,json.GetProperty("textLength").GetInt32());
        var reference=XDocument.Parse(EntryExportSerializer.Xml([entry])).Descendants(Tei+"ref").Single();
        Assert.Equal(targetText,reference.Value);
        Assert.Equal("#entry-73",reference.Attribute("target")!.Value);
        Assert.Equal(display, reference.Parent!.Value);
        Assert.Equal(")", Assert.IsType<XText>(reference.NextNode).Value);
    }
    private static readonly XNamespace Tei = "http://www.tei-c.org/ns/1.0";
    private static EntryDetail Entry() => new(1, "测试", null, "Ready", null, "Private editor", DateTime.UtcNow, DateTime.UtcNow, 1, [], new(true, []));
    private static JsonElement Json(EntryDetail entry, params MediaAsset[] media)
    {
        var result = JsonSerializer.SerializeToElement(EntryExportSerializer.DictionaryContent(entry, media), new JsonSerializerOptions(JsonSerializerDefaults.Web));
        ExportTestSamples.Write($"entry-{entry.Id}-{Guid.NewGuid():N}", entry, media);
        return result;
    }

    [Fact]
    public void JsonHasOneCanonicalSensePathAndExplicitHomographModes()
    {
        var sense = new SenseDto(1, "განმარტება", []) { Id = 30 };
        var entry = Entry() with { Pinyins = [new(2, "cè", 0)], Homonyms = [
            new([sense]) { Id = 10, Text = "cè", PinyinId = 2, GramGroups = [new() { Id = 20, Number = 1, Pos = "n", Senses = [sense] }] },
            new([]) { Id = 11, Text = "დამოუკიდებელი სათაური" }
        ] };
        var json = Json(entry);
        Assert.False(json.GetProperty("homonyms")[0].TryGetProperty("senses", out _));
        Assert.Equal(30, json.GetProperty("homonyms")[0].GetProperty("gramGroups")[0].GetProperty("senses")[0].GetProperty("id").GetInt32());
        Assert.Equal("pinyin", json.GetProperty("homonyms")[0].GetProperty("labelMode").GetString());
        Assert.Equal("independent", json.GetProperty("homonyms")[1].GetProperty("labelMode").GetString());
        var xml = XDocument.Parse(EntryExportSerializer.Xml([entry]));
        Assert.Single(xml.Descendants(Tei + "sense"));
        Assert.Equal("#entry-1-pinyin-2", xml.Descendants(Tei + "hom").First().Descendants(Tei + "pron").Single().Attribute("corresp")!.Value);
        Assert.Equal("დამოუკიდებელი სათაური", xml.Descendants(Tei + "label").Single().Value);
    }

    [Fact]
    public void InlineReferencesAndAbbreviationsStayAtTheirExactPositionsWithoutRepeatedText()
    {
        const string text = "😀 中国 და მაგ. 中国\n① ბოლო 中国";
        var offsets = new[] { text.IndexOf("中国", StringComparison.Ordinal), text.IndexOf("中国", 6, StringComparison.Ordinal), text.LastIndexOf("中国", StringComparison.Ordinal) };
        var refs = offsets.Select((offset, i) => new CrossReferenceDto(100 + i, "see", "იხ.", "中国", 2, null, "中国", "Inline") { TextField = "definition", TextOffset = offset }).ToList();
        var entry = Entry() with { Senses = [new(1, text, []) { Id = 30, DefinitionId = 31, CrossReferences = refs,
            Markers = [new(40, "Abbr", "example") { DisplayText = "მაგ.", TextField = "definition", TextOffset = text.IndexOf("მაგ.", StringComparison.Ordinal) }] }] };
        var xml = XDocument.Parse(EntryExportSerializer.Xml([entry]));
        var def = xml.Descendants(Tei + "def").Single();
        Assert.Equal(text, def.Value);
        Assert.Equal(3, def.Elements(Tei + "xr").Count());
        Assert.Equal("მაგ.", def.Element(Tei + "abbr")!.Value);
        Assert.Equal("example", def.Element(Tei + "abbr")!.Attribute("type")!.Value);
        Assert.Empty(xml.Descendants(Tei + "usg"));
        Assert.Equal("preserve", def.Attribute(XNamespace.Xml + "space")!.Value);
        var json = Json(entry);
        Assert.Equal("utf16CodeUnit", json.GetProperty("textOffsetUnit").GetString());
        Assert.All(json.GetProperty("senses")[0].GetProperty("crossReferences").EnumerateArray(), r => Assert.Equal(2, r.GetProperty("textLength").GetInt32()));
    }

    [Theory]
    [InlineData("")]
    [InlineData("იგივეა, რაც 圣诞节")]
    public void ReferenceOnlySenseIsNotExportedAsAnIndependentDefinition(string text)
    {
        var reference = new CrossReferenceDto(44, "equivalent", "იგივეა, რაც", "圣诞节", 9, null, "იგივეა, რაც 圣诞节", text.Length == 0 ? "Attached" : "Inline")
            { TextField = text.Length == 0 ? null : "definition", TextOffset = text.Length == 0 ? null : 0 };
        var entry = Entry() with { Senses = [new(1, text, []) { Id = 30, CrossReferences = [reference] }] };
        var sense = Json(entry).GetProperty("senses")[0];
        Assert.Equal(JsonValueKind.Null, sense.GetProperty("definition").ValueKind);
        Assert.Equal("crossReferenceOnly", sense.GetProperty("definitionKind").GetString());
        Assert.Equal(text, sense.GetProperty("displayText").GetString());
        var xml = XDocument.Parse(EntryExportSerializer.Xml([entry]));
        Assert.Empty(xml.Descendants(Tei + "def"));
        Assert.Single(xml.Descendants(Tei + "xr"));
    }

    [Fact]
    public void SharedMediaIdentityPlacementAndResolvedOffsetsSurviveBothExports()
    {
        var entry = Entry() with { Senses = [new(1, "new before after", []) { Id = 30 }] };
        var media = new MediaAsset { Id = 7, EntryId = 1, SafeStorageName = "shared-file", StorageUrl = "https://dictionary.test/media/7/content", MimeType = "image/png",
            DisplayName = "Art of War", InsertedIntoSegmentId = 30,
            Placement = "inline:{\"kind\":\"sense\",\"nodeId\":30,\"field\":\"definition\",\"offset\":7,\"before\":\"before \",\"after\":\"after\"}" };
        var linked = new MediaAsset { Id = 8, EntryId = 2, SafeStorageName = "shared-file", StorageUrl = "https://dictionary.test/media/8/content", MimeType = "image/png", Placement = "cover" };
        var json = Json(entry, media, linked);
        Assert.Single(json.GetProperty("media").EnumerateArray());
        Assert.Equal(11, json.GetProperty("media")[0].GetProperty("position").GetProperty("offset").GetInt32());
        Assert.Equal("shared-file", json.GetProperty("media")[0].GetProperty("mediaId").GetString());
        var second = Entry() with { Id = 2 };
        var xml = XDocument.Parse(EntryExportSerializer.Xml([entry, second], [media, linked]));
        Assert.Equal(2, xml.Descendants(Tei + "figure").Count());
        Assert.All(xml.Descendants(Tei + "idno"), id => Assert.Equal("shared-file", id.Value));
        var def = xml.Descendants(Tei + "def").Single();
        Assert.Equal("new before ", ((XText)def.Nodes().First()).Value);
        Assert.Equal("#segment-30", def.Element(Tei + "figure")!.Attribute("corresp")!.Value);
        var individual = XDocument.Parse(EntryExportSerializer.Xml([entry], [media]));
        Assert.True(XNode.DeepEquals(individual.Descendants(Tei + "entryFree").First(), xml.Descendants(Tei + "entryFree").First()));
    }

    [Theory]
    [InlineData("sense", "definition")]
    [InlineData("example", "zh")]
    [InlineData("example", "ka")]
    public void DeletedMediaTargetDoesNotBlockBulkExportOrLoseTheOriginalLink(string kind, string field)
    {
        var entry = Entry() with { Senses = [new(1, "Current definition", []) { Id = 30 }] };
        var media = new MediaAsset { Id = 12, EntryId = entry.Id, InsertedIntoSegmentId = 138,
            SafeStorageName = "shared-image", StorageUrl = "/media/12/content", MimeType = "image/png", DisplayName = "Image",
            Placement = "inline:" + JsonSerializer.Serialize(new { kind, nodeId = 138, field, offset = 4, before = "old ", after = "text" }) };
        var originalPlacement = media.Placement;
        var json = Json(entry, media);
        var asset = Assert.Single(json.GetProperty("media").EnumerateArray());
        Assert.Equal(138, asset.GetProperty("parentSegmentId").GetInt32());
        Assert.Equal(media.Placement, asset.GetProperty("placement").GetString());
        Assert.Equal(JsonValueKind.Null, asset.GetProperty("position").ValueKind);
        var warning = Assert.Single(json.GetProperty("exportWarnings").EnumerateArray());
        Assert.Equal("missingMediaTarget", warning.GetProperty("code").GetString());
        Assert.Equal(12, warning.GetProperty("mediaId").GetInt32());
        Assert.Equal(138, warning.GetProperty("targetSegmentId").GetInt32());
        var second = Entry() with { Id = 2 };
        var document = XDocument.Parse(EntryExportSerializer.Xml([entry, second], [media]));
        Assert.Equal(2, document.Descendants(Tei + "body").Single().Elements(Tei + "entryFree").Count());
        var figure = document.Descendants(Tei + "figure").Single();
        Assert.Equal("unresolvedPlacement", figure.Attribute("type")!.Value);
        Assert.Null(figure.Attribute("corresp"));
        Assert.Equal("/media/12/content", figure.Element(Tei + "graphic")!.Attribute("url")!.Value);
        Assert.Equal(media.Placement, figure.Elements(Tei + "note").Single(n => (string?)n.Attribute("type") == "placement").Value);
        Assert.Contains("138", figure.Elements(Tei + "note").Single(n => (string?)n.Attribute("type") == "exportWarning").Value);
        Assert.Empty(document.Descendants(Tei + "def").Single().Descendants(Tei + "figure"));
        Assert.Equal(originalPlacement, media.Placement);
        Assert.Equal(138, media.InsertedIntoSegmentId);
    }

    [Fact]
    public void InvalidInlineOffsetsFailWithTheParentAndFieldInsteadOfDroppingLinks()
    {
        var entry = Entry() with { Senses = [new(1, "中国", []) { Id = 30,
            CrossReferences = [new(44, "see", "", "中国", 2, null, "中国", "Inline") { TextOffset = 9, TextField = "definition" }] }] };
        var error = Assert.Throws<EntryValidationException>(() => EntryExportSerializer.Xml([entry]));
        Assert.Contains("30", error.Message);
        Assert.Contains("definition", error.Message);
        Assert.Throws<EntryValidationException>(() => Json(entry));
    }

    [Fact]
    public void ExampleAnnotationsAndMediaInsideReferencePreserveBothLanguageSegments()
    {
        var entry = Entry() with { Senses = [new(1, "definition", [new("中国", "ჩინეთი") {
            Id = 50, ZhSegmentId = 51, KaSegmentId = 52,
            CrossReferences = [new(60, "see", "", "中国", 2, null, "中国", "Inline") { TextField = "zh", TextOffset = 0 }],
            Markers = [new(61, "Abbr", "China") { TextField = "ka", TextOffset = 0, DisplayText = "ჩინეთი" }]
        }]) { Id = 30 }] };
        var media = new MediaAsset { Id = 7, EntryId = 1, SafeStorageName = "image", StorageUrl = "/media/7/content", MimeType = "image/png",
            Placement = "inline:{\"kind\":\"example\",\"nodeId\":50,\"field\":\"zh\",\"offset\":1}" };
        var xml = XDocument.Parse(EntryExportSerializer.Xml([entry], [media]));
        var quotes = xml.Descendants(Tei + "quote").ToArray();
        Assert.Equal("segment-51", quotes[0].Attribute(XNamespace.Xml + "id")!.Value);
        Assert.Equal("segment-52", quotes[1].Attribute(XNamespace.Xml + "id")!.Value);
        Assert.Single(quotes[0].Descendants(Tei + "ref").Single().Elements(Tei + "figure"));
        Assert.Equal("ჩინეთი", quotes[1].Element(Tei + "abbr")!.Value);
        Assert.Equal(50, Json(entry, media).GetProperty("media")[0].GetProperty("parentSegmentId").GetInt32());
    }

    [Fact]
    public void SixPronunciationsAndMarkerOrderSurviveExport()
    {
        var entry = Entry() with { Pinyins = Enumerable.Range(1, 6).Select(i => new FormItemDto(i, $"pinyin{i}", i - 1)).ToList(),
            GramGroups = [new() { Id = 20, Number = 1, Pos = "名", Markers = [new(21, "Style", "粗"), new(22, "Style", "成"), new(23, "Domain", "动"), new(24, "Domain", "船")] }] };
        Assert.Equal(6, Json(entry).GetProperty("pinyins").GetArrayLength());
        var xml = XDocument.Parse(EntryExportSerializer.Xml([entry]));
        Assert.Equal(6, xml.Descendants(Tei + "pron").Count());
        Assert.Equal(new[] { "粗", "成", "动", "船" }, xml.Descendants(Tei + "usg").Select(m => m.Value));
    }

    [Theory]
    [InlineData(0, 0, false)]
    [InlineData(2, 1, false)]
    [InlineData(4, 2, false)]
    [InlineData(0, 0, true)]
    [InlineData(2, 1, true)]
    [InlineData(4, 2, true)]
    public void MediaOnReferenceBoundariesIsAFieldChildNotPartOfEitherLink(int offset, int precedingLinks, bool referenceOnly)
    {
        var entry = Entry() with { Senses = [new(1, "中国圣母" + (referenceOnly ? "" : " განმარტება"), []) { Id = 917, DefinitionId = 918,
            CrossReferences = [
                new(919, "seeAlso", "", "中国", 9, null, "中国", "Inline") { TextField = "definition", TextOffset = 0 },
                new(920, "seeAlso", "", "圣母", 22, null, "圣母", "Inline") { TextField = "definition", TextOffset = 2 }
            ] }] };
        var media = new MediaAsset { Id = 21, EntryId = 1, InsertedIntoSegmentId = 917, SafeStorageName = "shared-file",
            StorageUrl = "/media/21/content", MimeType = "image/jpeg",
            Placement = "inline:" + JsonSerializer.Serialize(new { kind = "sense", nodeId = 917, field = "definition", offset }) };
        var document = XDocument.Parse(EntryExportSerializer.Xml([entry], [media]));
        var figure = document.Descendants(Tei + "figure").Single();
        Assert.Equal(Tei + (referenceOnly ? "seg" : "def"), figure.Parent!.Name);
        Assert.Equal(precedingLinks, figure.ElementsBeforeSelf(Tei + "xr").Count());
        Assert.Empty(document.Descendants(Tei + "ref").SelectMany(r => r.Descendants(Tei + "figure")));
        Assert.Equal("#segment-917", figure.Attribute("corresp")!.Value);
        Assert.Equal(offset, Json(entry, media).GetProperty("media")[0].GetProperty("position").GetProperty("offset").GetInt32());
    }

    [Fact]
    public void ReportedEndOfDefinitionMediaStaysAfterTheLastCrossReference()
    {
        const string prefix = "მეთორმეტე ტესტის მეოთხე ბლოკის სახელური მნიშვნელობა სურათით და ორი ბმულის სამიზნით.";
        const string first = "ასევე. 圣诞节", last = "ასევე. 圣母";
        var text = prefix + first + last;
        Assert.Equal(102, text.Length);
        var entry = Entry() with { Id = 6, Senses = [new(1, text, []) { Id = 917, DefinitionId = 918,
            CrossReferences = [
                new(919, "seeAlso", "ასევე.", "圣诞节", 9, null, first, "Inline") { TextField = "definition", TextOffset = prefix.Length },
                new(920, "seeAlso", "ასევე.", "圣母", 22, null, last, "Inline") { TextField = "definition", TextOffset = prefix.Length + first.Length }
            ] }] };
        var media = new MediaAsset { Id = 21, EntryId = 6, InsertedIntoSegmentId = 917, StorageUrl = "/media/21/content", MimeType = "image/jpeg",
            Placement = "inline:" + JsonSerializer.Serialize(new { kind = "sense", nodeId = 917, field = "definition", offset = 102 }) };
        var document = XDocument.Parse(EntryExportSerializer.Xml([entry], [media]));
        var figure = document.Descendants(Tei + "figure").Single();
        Assert.Equal(Tei + "def", figure.Parent!.Name);
        Assert.Equal("segment-920", ((XElement)figure.PreviousNode!).Attribute(XNamespace.Xml + "id")!.Value);
    }
    [Fact]
    public void XmlEscapesTextAndPreservesChineseGeorgianAndReferences()
    {
        var entry = new EntryDetail(1,"测<&",null,"Ready",null,"Private editor",DateTime.UtcNow,DateTime.UtcNow,1,[],new(true,[]))
        {
            Pinyins = [new(1,"cè",0)], ComplexForms = [new(1,"測",0)],
            Senses = [new(1,"ტესტი & <ტექსტი>",[new("你好","გამარჯობა")]) { Id = 3,
                CrossReferences = [new(4,"see","参见","中国",2,null,null,"Attached")] }]
        };
        var xml = EntryExportSerializer.Xml([entry]);
        var document = XDocument.Parse(xml);
        XNamespace ns = "http://www.tei-c.org/ns/1.0";
        Assert.Equal("ტესტი & <ტექსტი>", document.Descendants(ns+"def").Single().Value);
        Assert.Equal("#entry-2", document.Descendants(ns+"ref").Single().Attribute("target")!.Value);
        Assert.Contains("გამარჯობა",xml);
        Assert.DoesNotContain("Private editor",xml);
        var json = JsonSerializer.Serialize(EntryExportSerializer.DictionaryContent(entry));
        Assert.DoesNotContain("Private editor",json);
        Assert.DoesNotContain("Capabilities",json);
    }
    [Fact]
    public void XmlProjectProfileRejectsNonPositiveSenseNumbers()
    {
        var entry = Entry() with { Senses = [new(0, "definition", [])] };
        var error = Assert.Throws<EntryValidationException>(() => EntryExportSerializer.Xml([entry]));
        Assert.Contains("profile 3", error.Message);
    }

    [Fact]
    public void JsonExportsTraditionalFormsUnderTheRequestedFieldName()
    {
        var entry = Entry();
        Assert.Equal(0, Json(entry, []).GetProperty("traditionalForms").GetArrayLength());
        var withForm = Json(entry with { ComplexForms = [new(1, "測", 0)] }, []);
        Assert.Equal("測", withForm.GetProperty("traditionalForms")[0].GetProperty("value").GetString());
        Assert.False(withForm.TryGetProperty("complexForms", out _));
    }
}
