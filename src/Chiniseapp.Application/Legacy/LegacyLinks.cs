using System.Text.RegularExpressions;
using Chiniseapp.Application.Entries;

namespace Chiniseapp.Application.Legacy;

/// <summary>
/// The editor's link rules of 2027-01-02. In "ასევე X იხ. Y" the reader sees X and opens Y, the article whose text
/// contains X. X stays plain in the old source because it has no article of its own.
/// </summary>
internal static class LegacyLinks
{
    private static Regex Rx(string pattern) => new(pattern, RegexOptions.CultureInvariant, TimeSpan.FromSeconds(2));

    // Supplementary characters, such as 𬶏, are two UTF-16 code units.
    private const string Han = @"(?:[\u3007\u3400-\u9fff]|[\ud840-\ud8bf][\udc00-\udfff])";
    // A comma without spaces belongs to the phrase: 上得厅堂,下得厨房.
    private const string Word = Han + "+(?:[,，]" + Han + "+)*";
    private const string Latin = @"[a-zA-Z\u00c0-\u024f\u0261\u0300-\u036f]";
    private const string DetailItem = @"(?:[0-9]+(?:-[0-9]+)?²?|[IVX]+|" + Latin + "+[0-9]?)";
    // The sense or reading meant in the target: 明星 2_, 掠 lüè _2, 提 _II _2.
    private const string Detail = @"(?:(?:[\s_]+|(?=[0-9]))" + DetailItem + @"(?:[\s_]+" + DetailItem + @")*_?(?=[\s_]*(?:[),，;；:.]|$)))";

    // A combined link is rewritten as one target: shown text, target and clarification between private-use characters.
    private const char Open = '\ue000', Divider = '\ue001', Close = '\ue002';
    private const string Joined = "\ue000[^\ue002]*\ue002";
    private const string Separator = @"(?:\s+[,，]\s*|[,，]\s+)";
    private const string Target = "(?:" + Joined + "|" + Word + Detail + "?)";

    public static readonly Regex Links = Rx(
        @"(?<open>[(（]\s*)?(?<label>იხ\.\s*სურ\.|იხ\.\s*ანტ\.|იგივეა,?\s+რაც|იხილეთ|იხ\.|ასევე)(?:\s+|(?=" + Han + "))(?<body>" +
        Target + "(?:" + Separator + Target + @")*)(?<close>\s*[)）])?");
    private static readonly Regex Parts = Rx("(?<part>" + Target + ")|(?<separator>" + Separator + ")");
    private static readonly Regex FirstWord = Rx("^" + Word);

    // Underscores switched the old site's own links off; a marker inside a link is repeated in the target article.
    private const string Filler = @"(?:[\s_]|〈[^〈〉]{1,12}〉|【[^【】]{1,12}】)*";
    private const string Label = @"(?:ასევე|ასვე|იგივეა,?[\s_]*(?:რაც)+|იხ\.[\s_]*ანტ\.?|ანტ\.|იხ\.)";
    private const string Shown = "(?:" + Word + "|[(（]" + Word + @"[)）])(?:[\s_]*(?:\([a-z]+\)[\s_]*)?(?:[0-9]+|[IVX]+)(?![0-9A-Za-z]))?";
    private static readonly Regex Combined = Rx(
        @"(?<open>[(（]\s*)?(?<![\u10a0-\u10ff])(?<label>" + Label + ")" + Filler +
        "(?<shown>" + Shown + ")(?:" + Filler + "[,，;；]" + Filler + "(?:" + Label + Filler + ")?(?<shown>" + Shown + "))*" +
        "(?<gap>" + Filler + @"[,，;；]?" + Filler + @")(?<inner>[(（])?[\s_]*იხ\.[\s_]*" +
        "(?<target>" + Word + Detail + @"?)(?:[\s_]*[,，][\s_]+(?<target>" + Word + Detail + @"?)|[\s_]+[,，][\s_]*(?<target>" + Word + Detail + "?))*" +
        @"(?<close>(?:" + Filler + @"[)）]){0,2})");

    /// <summary>Rewrites every combined link of the source as an ordinary link whose target is already joined.</summary>
    public static string Join(string text, Func<string, bool>? hasArticle, Action<string> joined) => Combined.Replace(text, m =>
    {
        var shown = m.Groups["shown"].Captures.Select(c => Split(Rx("[()（）]").Replace(c.Value, ""))).ToList();
        var targets = m.Groups["target"].Captures.Select(c => Split(c.Value)).ToList();
        if (!IsCombined(m, shown, targets)) return m.Value;
        joined(m.Value);

        var items = new List<string>();
        for (var i = 0; i < shown.Count; i++)
        {
            var (word, detail) = shown[i];
            // X₁ , X₂ (იხ. Y₁ , Y₂) are pairs. Of several words before one target, those it does not contain have articles of their own.
            var paired = shown.Count > 1 && targets.Count == shown.Count;
            var own = !paired && shown.Count > 1 && word != targets[0].Word && (!word.Contains(targets[0].Word) || hasArticle?.Invoke(word) == true);
            var target = own ? (Word: word, Detail: "") : targets[paired ? i : 0];
            if (word == target.Word) items.Add(Item(word, word, detail.Length > 0 ? detail : target.Detail));
            else items.Add(Item(word, target.Word, target.Detail.Length == 0 ? "" : i < shown.Count - 1 ? "" : $"იხ. {target.Word} {target.Detail}"));
        }
        // X იხ. Y , Z: after the pair, Z is a link to its own article.
        if (shown.Count == 1) items.AddRange(targets.Skip(1).Select(t => Item(t.Word, t.Word, t.Detail)));

        var written = m.Groups["label"].Value;
        var label = written.StartsWith("იგივეა") ? "იგივეა, რაც" : written.Contains("ანტ") ? "იხ. ანტ." : written.StartsWith("იხ") ? "იხ." : "ასევე";
        var link = label + " " + string.Join(", ", items);
        var opened = (m.Groups["open"].Success ? 1 : 0) + (m.Groups["inner"].Success ? 1 : 0);
        var closed = m.Groups["close"].Value.Count(c => c is ')' or '）');
        // (ასევე X (იხ. Y) , ასევე Z): the first bracket surrounds more than this link.
        if (m.Groups["open"].Success && closed < opened && ClosesLater(text, m.Index + m.Length)) return "(" + link;
        return "(" + link + ")" + (closed > opened && Depth(text, m.Index) > 0 ? ")" : "");
    });

    private static string Item(string shown, string target, string clarification) =>
        $"{Open}{shown}{(clarification.Length > 0 ? " " + clarification : "")}{Divider}{target}{Divider}{clarification}{Close}";

    private static (string Word, string Detail) Split(string value)
    {
        value = value.Trim(' ', '_');
        var word = FirstWord.Match(value).Value;
        return (word, Rx(@"[\s_]+").Replace(value[word.Length..], " ").Trim());
    }

    // Underscores are the editors' own sign that X has no article. Without them X must contain Y
    // (闯荡江湖 → 闯荡) or repeat it; otherwise these are two separate links.
    private static bool IsCombined(Match m, List<(string Word, string Detail)> shown, List<(string Word, string Detail)> targets)
    {
        var plain = m.Groups["label"].Value == "იხ.";
        if (plain && m.Groups["gap"].Value.IndexOfAny([',', '，', ';', '；']) >= 0) return false;
        var marked = m.Value[..(m.Groups["target"].Captures[0].Index - m.Index)].Contains('_');
        return marked || shown.Any(s => targets.Any(t => s.Word == t.Word ? !plain : s.Word.Contains(t.Word)));
    }

    /// <summary>Whether a bracket opened before this position is closed after it, within the same definition or translation.</summary>
    private static bool ClosesLater(string text, int start)
    {
        var depth = 1;
        for (var i = start; i < text.Length && text[i] is not (':' or '{'); i++)
        {
            if (text[i] is '(' or '（') depth++;
            else if (text[i] is ')' or '）' && --depth == 0) return true;
        }
        return false;
    }

    private static int Depth(string text, int end)
    {
        var depth = 0;
        for (var i = 0; i < end; i++)
        {
            if (text[i] is '(' or '（') depth++;
            else if (text[i] is ')' or '）') depth = Math.Max(0, depth - 1);
        }
        return depth;
    }

    /// <summary>Takes the links out of a text, or for an inline field leaves each one in place in its final form.</summary>
    public static string Resolve(string text, string? field, List<CrossReferenceDto> references, List<LegacyIssue> issues)
    {
        var result = new System.Text.StringBuilder();
        var cursor = 0;
        foreach (Match m in Links.Matches(text))
        {
            result.Append(text, cursor, m.Index - cursor);
            cursor = m.Index + m.Length;
            var opens = m.Groups["open"].Success;
            var closes = m.Groups["close"].Success;
            var inside = Depth(text, m.Index) > 0;
            // Every link is shown in brackets unless it already stands inside a longer bracketed note.
            var bracketed = field is null || opens == closes ? field is null || opens || !inside : closes && !inside;
            if (field is not null && opens && !closes)
            {
                if (ClosesLater(text, cursor)) result.Append('('); else bracketed = true;
            }

            var label = m.Groups["label"].Value;
            var display = (bracketed ? "(" : "") + label + " ";
            var targets = new List<CrossReferenceTargetDto>();
            foreach (Match piece in Parts.Matches(m.Groups["body"].Value))
            {
                var written = piece.Value;
                if (piece.Groups["separator"].Success) display += written;
                else if (written[0] == Open)
                {
                    var values = written[1..^1].Split(Divider);
                    targets.Add(new(null, values[1], null, null, values[0], display.Length) { Clarification = values[2].Length > 0 ? values[2] : null });
                    display += values[0];
                }
                else
                {
                    targets.Add(new(null, FirstWord.Match(written).Value, null, null, written, display.Length));
                    display += written;
                }
            }
            if (bracketed) display += ")";
            if (targets.Count == 0) issues.Add(new("InvalidCrossReference", "translation", 0, m.Value));
            else references.Add(new(null, Type(label), label, targets[0].Target, null, null, display, field is null ? "Attached" : "Inline")
                { Targets = targets, TextField = field, TextOffset = field is null ? null : result.Length });
            if (field is null) continue;
            result.Append(display);
            if (closes && !opens && inside) result.Append(m.Groups["close"].Value);
        }
        return result.Append(text, cursor, text.Length - cursor).ToString();
    }

    private static string Type(string label) => label.Contains("სურ") ? "illustration" : label.Contains("ანტ") ? "antonym" :
        label.StartsWith("იგივეა") ? "equivalent" : label == "ასევე" ? "seeAlso" : "see";

    private static readonly Regex Phrase = Rx("(?<phrase>" + Word + @")[,，]?\s*$");

    /// <summary>
    /// X (იხ. Y) is shown as X (იხ. X). It opens X when X has its own article, otherwise Y.
    /// When Y carries a clarification, both the text and the target stay as written.
    /// </summary>
    public static SaveEntryContentRequest ShowPhrases(SaveEntryContentRequest entry, Func<string, bool>? hasArticle)
    {
        return entry with
        {
            Senses = entry.Senses.Select(Sense).ToList(), GramGroups = entry.GramGroups.Select(Group).ToList(),
            Homonyms = entry.Homonyms.Select(h => h with
            {
                DirectSenses = h.DirectSenses.Select(Sense).ToList(), GramGroups = h.GramGroups?.Select(Group).ToList()
            }).ToList()
        };

        GramGroupDto Group(GramGroupDto group) => group with { Senses = group.Senses.Select(Sense).ToList() };

        SenseDto Sense(SenseDto sense)
        {
            var (definition, references, markers) = Field("", sense.Definition, sense.CrossReferences, sense.Markers);
            return sense with { Definition = definition, CrossReferences = references, Markers = markers, Examples = sense.Examples.Select(Example).ToList() };
        }

        ExampleDto Example(ExampleDto example)
        {
            var (ka, references, markers) = Field(example.Zh, example.Ka, example.CrossReferences, example.Markers);
            return example with { Ka = ka, CrossReferences = references, Markers = markers };
        }

        (string Text, List<CrossReferenceDto> References, List<MarkerDto> Markers) Field(
            string before, string text, List<CrossReferenceDto> references, List<MarkerDto> markers)
        {
            references = [.. references];
            for (var i = 0; i < references.Count; i++)
            {
                var reference = references[i];
                if (reference is not { Type: "see", TextOffset: { } start, Targets.Count: 1 } || reference.Targets[0] is not { Clarification: null } target ||
                    target.DisplayText != target.Target || reference.DisplayText != $"(იხ. {target.Target})") continue;
                var phrase = Phrase.Match(string.IsNullOrWhiteSpace(text[..start]) ? before : text[..start]).Groups["phrase"].Value;
                // An article that says "see itself" would tell the reader nothing.
                if (phrase.Length < 2 || phrase == target.Target || phrase == entry.Lemma) continue;
                var display = $"(იხ. {phrase})";
                var end = start + reference.DisplayText.Length;
                var shift = display.Length - reference.DisplayText.Length;
                var opened = hasArticle?.Invoke(phrase) == true ? phrase : target.Target;
                text = text[..start] + display + text[end..];
                references = references.Select((r, index) => index == i
                    ? r with { DisplayText = display, Target = opened, Targets = [target with { Target = opened, DisplayText = phrase }] }
                    : r.TextOffset >= end ? r with { TextOffset = r.TextOffset + shift } : r).ToList();
                markers = markers.Select(m => m.TextOffset >= end ? m with { TextOffset = m.TextOffset + shift } : m).ToList();
            }
            return (text, references, markers);
        }
    }
}
