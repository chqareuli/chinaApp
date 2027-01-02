using System.Text.RegularExpressions;
using Chiniseapp.Application.Entries;

namespace Chiniseapp.Application.Legacy;

/// <summary>
/// Staging-only semantic proposals following Legacy_Parser_Source.xlsx (DB-START/END,
/// LR-START-END and ZH/KA boundaries). Unsupported forms block conversion rather than
/// being guessed. All normalization is confined to the proposal; Source is immutable.
/// </summary>
public static class LegacySemanticParser
{
    private static Regex Rx(string pattern) => new(pattern, RegexOptions.CultureInvariant, TimeSpan.FromSeconds(2));
    // 〈…〉 nested in a book title, such as 《〈庄子〉补正》, is part of the title, not a style marker.
    internal const string MarkerPattern = @"(?<Style>(?<!《[^《》]*)〈[^〈〉]+〉)|(?<Domain>【[^【】]+】)";
    private static readonly Regex Markers = Rx(MarkerPattern);
    private static readonly Regex Links = Rx(@"\(?(?<label>იხ\.\s*სურ\.|იხ\.\s*ანტ\.|იგივეა,?\s+რაც|იხილეთ|იხ\.|ასევე)\s+(?<body>[^():{}〈【]+)\)?");
    private static readonly Regex Chinese = Rx(@"[\u3400-\u9fff][\u3400-\u9fff，、。！？；：“”《》〈〉·…]*");
    private static readonly Regex Pos = Rx(@"(?<!\S)[名动形副代量数介连助叹象缀素音](?!\S)");
    // The note ends at :. or at the next label; one source row misspells the word as შენიშნვნა.
    private static readonly Regex EntryNote = Rx(@"\{\s*შენიშ[\u10a0-\u10ff]*ნა\s*\}\s*(?<note>[^{}]*?)\s*(?::\.|(?=\{)|$)");
    private static readonly Regex Number = Rx(@"(?<!\S)(?<n>30|[12][0-9]|[1-9])(?!\S)");

    /// <param name="hasArticle">Tells whether a word has a finished article, which decides what some links open.</param>
    public static LegacyParseResult Parse(LegacyArticle source, bool complex = false, Func<string, bool>? hasArticle = null)
    {
        var headword = source.Word.Trim();
        var baseline = LegacyParser.Parse(source);
        var issues = baseline.Issues.Where(i => i.Field is "workingSet" or "comment" ||
            i.Code is "MissingHeadword" or "EmptyTranslation" or "UnmatchedBracket").ToList();
        var text = (source.Translation ?? "").Replace('\u00a0', ' ').Replace('　', ' ').Replace('：', ':');
        if (complex) text = text.Replace('｛', '{').Replace('｝', '}');
        var joined = new List<LegacyIssue>();
        if (complex) text = LegacyLinks.Join(text, hasArticle, link => joined.Add(new("CombinedReferenceJoined", "translation", 0, link)));
        if (complex)
            text = Rx(@"\([^()]*\)").Replace(text, match =>
                Rx(@"იხ\.|ასევე|იგივეა").IsMatch(match.Value) ? Markers.Replace(match.Value, marker =>
                    // 战斗机〈旧〉驱逐机 are two words: removing the marker must not join them.
                    IsHan(match.Value[marker.Index - 1]) && IsHan(match.Value[marker.Index + marker.Length]) ? " " : "") : match.Value);
        // (ასევე 拖布_ ， _墩布): the underscores only switched the old site's italics off and on.
        if (complex)
            text = Rx(@"[(（][^()（）]*(?:იხ\.|ასევე|იგივეა)[^()（）]*[)）]").Replace(text, match =>
                Rx(@"(?<=(?:იხ\.|ასევე|რაც)[^()\u10a0-\u10ff]*[\u3400-\u9fff])(?=[\s_]*[,，][\s_]*[\u3400-\u9fff])(?=[\s,，]*_)[\s_]*(?<comma>[,，])[\s_]*").Replace(match.Value, " ${comma} "));
        // {შენიშვნა} is a note about the whole article, not a homograph.
        string? entryNote = null;
        if (complex)
            text = EntryNote.Replace(text, match =>
            {
                entryNote = string.Join("\n", new[] { entryNote, match.Groups["note"].Value.Trim() }.Where(n => !string.IsNullOrEmpty(n)));
                return " ";
            });
        if (!complex && text.IndexOfAny(['{', '}', '｛', '｝', '_', '◊']) >= 0)
            issues.Add(new("UnsupportedSemanticNotation", "translation", 0, source.Translation ?? ""));
        var pinyins = Forms(source.Transcription, headword);
        var traditional = Forms(source.Traditional, headword);
        if (pinyins.Count > 6 || traditional.Count > 3)
            issues.Add(new("TooManyLexicalForms", "word", 0, source.Word));
        if (issues.Any(i => i.Field is "translation" or "word"))
            return baseline with { Issues = issues, ProposedContent = null };
        issues.AddRange(joined);

        var groups = new List<GramGroupDto>();
        var direct = new List<SenseDto>();
        var homonyms = new List<HomonymDto>();
        var scopeMarkers = new List<MarkerDto>();
        var scopeReferences = new List<CrossReferenceDto>();
        var homographLabels = complex ? Rx(@"\{(?<label>[^{}]+)\}").Matches(text).Cast<Match>().ToList() : [];
        if (homographLabels.Count == 0)
            ParseScope(text, headword, groups, direct, issues, complex, scopeMarkers, scopeReferences);
        else
        {
            // A link before the first homograph, such as (ასევე 外面儿) {wàimiàn}, belongs to the whole entry.
            var entryPrefix = text[..homographLabels[0].Index];
            if (!string.IsNullOrWhiteSpace(entryPrefix))
            {
                var entryMarkers = new List<MarkerDto>();
                var entryReferences = new List<CrossReferenceDto>();
                if (string.IsNullOrWhiteSpace(Decorations(entryPrefix, entryMarkers, entryReferences, issues, complex: true)))
                {
                    scopeMarkers.AddRange(entryMarkers);
                    scopeReferences.AddRange(entryReferences);
                }
                else issues.Add(new("UnassignedPrefix", "translation", 0, entryPrefix));
            }
            for (var i = 0; i < homographLabels.Count; i++)
            {
                var match = homographLabels[i];
                var label = match.Groups["label"].Value.Trim();
                var pronunciation = Rx(@"\s*\d+$").Replace(label, "");
                var pronunciations = Forms(pronunciation);
                // A Georgian label is an editorial note, never a pronunciation.
                if (!Chinese.IsMatch(pronunciation) && !Rx(@"[\u10a0-\u10ff]").IsMatch(pronunciation) && Rx(@"^[\p{L}\p{M}\s;'’-]+(?://[\p{L}\p{M}\s;'’-]+)*$").IsMatch(pronunciation))
                    foreach (var reading in pronunciations)
                        if (!pinyins.Any(p => SameReading(p.Value, reading.Value)))
                        {
                            issues.Add(new("HomographPronunciationMissingFromHeader", "translation", match.Index, reading.Value));
                            pinyins.Add(new(null, reading.Value, pinyins.Count));
                        }
                var linkedOrders = pronunciations.Select(p => pinyins.FindIndex(existing => SameReading(existing.Value, p.Value)))
                    .Where(index => index >= 0).ToList();
                var order = pinyins.FindIndex(p => SameReading(p.Value, pronunciation));
                if (order < 0 && pronunciation == source.Word && pinyins.Count == 1) order = 0;
                var end = i + 1 < homographLabels.Count ? homographLabels[i + 1].Index : text.Length;
                var localGroups = new List<GramGroupDto>();
                var localSenses = new List<SenseDto>();
                var localMarkers = new List<MarkerDto>();
                var localReferences = new List<CrossReferenceDto>();
                var homographBody = text[(match.Index + match.Length)..end];
                var neutralReading = Rx(@"^\s*(?://\s*)?(?<reading>·[a-zA-Z\u00c0-\u024f\u0300-\u036f]+)(?=\s+[名动形副代量数介连助叹象缀素音]\s)").Match(homographBody);
                if (neutralReading.Success)
                {
                    var reading = neutralReading.Groups["reading"].Value;
                    if (neutralReading.Value.Contains("//"))
                        issues.Add(new("NormalizedPinyinSeparator", "translation", match.Index + match.Length, neutralReading.Value + " → " + reading));
                    order = pinyins.FindIndex(p => p.Value.Normalize() == reading.Normalize());
                    if (order < 0) { order = pinyins.Count; pinyins.Add(new(null, reading, order)); }
                    linkedOrders = [];
                    homographBody = " " + homographBody[neutralReading.Length..];
                }
                // {水火 1} shuǐ-huǒ 名: the reading follows a Chinese label and is already in the header.
                if (order < 0 && Chinese.IsMatch(pronunciation))
                {
                    var stated = Rx(@"^\s*(?<reading>[a-zA-Z\u00c0-\u024f\u0261\u0300-\u036f][a-zA-Z\u00c0-\u024f\u0261\u0300-\u036f'’·/ -]*?)(?=\s+[名动形副代量数介连助叹象缀素音]\s)").Match(homographBody);
                    var statedOrder = stated.Success ? pinyins.FindIndex(p => SameReading(p.Value, stated.Groups["reading"].Value)) : -1;
                    if (statedOrder >= 0) { order = statedOrder; homographBody = " " + homographBody[stated.Length..]; }
                }
                ParseScope(homographBody, headword, localGroups, localSenses, issues, complex, localMarkers, localReferences, homographScope: true);
                homonyms.Add(new HomonymDto(null) { Text = label, PinyinOrder = order < 0 ? null : order,
                    PinyinOrders = linkedOrders.Count > 1 ? linkedOrders : [],
                    Markers = localMarkers, CrossReferences = localReferences,
                    LabelMode = order < 0 ? "independent" : "pinyin", GramGroups = localGroups, DirectSenses = localSenses });
                if (order < 0 && linkedOrders.Count == 0) issues.Add(new("HomographPronunciationNeedsReview", "translation", match.Index, label));
            }
        }
        var proposal = new SaveEntryContentRequest(source.Word.Trim(), source.Transcription, homonyms, 0)
        {
            Note = entryNote, Markers = scopeMarkers, CrossReferences = scopeReferences,
            Pinyins = pinyins, ComplexForms = traditional, GramGroups = groups, Senses = direct
        };
        if (pinyins.Count > 6)
            return baseline with { ProposedContent = null, Issues = [new("TooManyLexicalForms", "word", 0, source.Word)] };
        if (complex) proposal = LegacyLinks.ShowPhrases(LegacyDisplayText.Clean(proposal), hasArticle);
        issues.Add(new("StagingDraftNeedsEditorialReview", "migration", 0, source.SourceId));
        var blocking = issues.Any(i => i.Code is "UnassignedPrefix" or "UnparsedExampleText" or
            "InvalidSenseSequence" or "UnparsedChineseDefinition" or "InvalidCrossReference" or "DuplicatePosGroupsNeedReview" or
            "UnsupportedSharedSenseDecorations");
        return baseline with { ProposedContent = blocking ? null : proposal, Issues = issues };
    }

    private static void ParseScope(string text, string headword, List<GramGroupDto> groups, List<SenseDto> direct,
        List<LegacyIssue> issues, bool complex, List<MarkerDto> scopeMarkers, List<CrossReferenceDto> scopeReferences, bool homographScope = false)
    {
        // Roman labels precede POS, and never establish homograph identity.
        var roman = Rx(@"(?<!\S)(?:VIII|VII|III|VI|IV|IX|II|V|X|I)(?=\s+[名动形副代量数介连助叹象缀素音]\s)");
        var firstPos = Pos.Match(text);
        var leadingPosReferences = new List<CrossReferenceDto>();
        if (complex && firstPos.Success)
        {
            var firstRoman = roman.Match(text);
            var prefixEnd = firstRoman.Success && firstRoman.Index < firstPos.Index ? firstRoman.Index : firstPos.Index;
            var leadingMarkers = new List<MarkerDto>();
            var leadingReferences = new List<CrossReferenceDto>();
            if (string.IsNullOrWhiteSpace(Decorations(text[..prefixEnd], leadingMarkers, leadingReferences, issues, complex: true)))
            {
                scopeMarkers.AddRange(leadingMarkers);
                // A link preceding the first POS in the legacy display belongs
                // beside that POS in the compact editor, rather than Entry markers.
                if (homographScope) scopeReferences.AddRange(leadingReferences);
                else leadingPosReferences.AddRange(leadingReferences);
                text = text[prefixEnd..];
            }
        }
        var blocks = roman.Split(text).Where(s => !string.IsNullOrWhiteSpace(s)).ToList();
        foreach (var block in blocks)
        {
            var matches = Pos.Matches(block).Cast<Match>().ToList();
            if (matches.Count == 0)
            {
                var numberedStart = Number.Match(block);
                if (complex && numberedStart.Success && numberedStart.Value == "1")
                {
                    var sharedPrefix = block[..numberedStart.Index];
                    var sharedMarkers = new List<MarkerDto>();
                    var sharedReferences = new List<CrossReferenceDto>();
                    if (string.IsNullOrWhiteSpace(Decorations(sharedPrefix, sharedMarkers, sharedReferences, issues, complex: true)))
                    {
                        scopeMarkers.AddRange(sharedMarkers);
                        scopeReferences.AddRange(sharedReferences);
                        direct.AddRange(ParseSenses(block[numberedStart.Index..], headword, issues, complex));
                        continue;
                    }
                }
                direct.AddRange(ParseSenses(block, headword, issues, complex));
                continue;
            }
            var prefix = block[..matches[0].Index];
            var prefixReferences = new List<CrossReferenceDto>();
            if (groups.Count == 0) prefixReferences.AddRange(leadingPosReferences);
            var prefixMarkers = new List<MarkerDto>();
            var remainingPrefix = Decorations(prefix, prefixMarkers, prefixReferences, issues, complex: complex);
            if (!string.IsNullOrWhiteSpace(remainingPrefix))
            {
                if (complex && IsNote(remainingPrefix)) issues.Add(new("NotePrefixAttached", "translation", 0, prefix));
                else { issues.Add(new("UnassignedPrefix", "translation", 0, prefix)); remainingPrefix = ""; }
            }
            var groupsBeforeBlock = groups.Count;
            var repeatedPosPrefix = "";
            for (var i = 0; i < matches.Count; i++)
            {
                var start = matches[i].Index + matches[i].Length;
                var end = i + 1 < matches.Count ? matches[i + 1].Index : block.Length;
                var body = block[start..end];
                if (complex && i + 1 < matches.Count && matches[i].Value == matches[i + 1].Value &&
                    LegacyLinks.Links.IsMatch(body) && string.IsNullOrWhiteSpace(LegacyLinks.Links.Replace(body, "")))
                {
                    repeatedPosPrefix += body;
                    continue;
                }
                var groupMarkers = new List<MarkerDto>();
                var sharedInsertion = complex && Rx(@"^\s*\(-//-\)").IsMatch(body);
                if (sharedInsertion) body = Rx(@"^\s*\(-//-\)\s*").Replace(body, "");
                // Leading style/domain apply to the whole POS group, before sense numbers.
                body = Rx(@"^\s*(?:(?:〈[^〈〉]+〉|【[^【】]+】)\s*)+").Replace(body, m =>
                {
                    _ = Decorations(m.Value, groupMarkers, [], issues);
                    return "";
                });
                var firstGroup = groups.Count == groupsBeforeBlock;
                if (firstGroup) groupMarkers.InsertRange(0, prefixMarkers);
                var groupReferences = firstGroup ? prefixReferences : new List<CrossReferenceDto>();
                if (complex)
                {
                    // References immediately after POS belong to that POS, before any sense.
                    var firstNumber = Number.Match(body);
                    var prefixEnd = firstNumber.Success ? firstNumber.Index : 0;
                    if (prefixEnd > 0)
                    {
                        var attachedMarkers = new List<MarkerDto>();
                        var attachedReferences = new List<CrossReferenceDto>();
                        if (string.IsNullOrWhiteSpace(Decorations(body[..prefixEnd], attachedMarkers, attachedReferences, issues, complex: true)))
                        {
                            groupMarkers.AddRange(attachedMarkers);
                            groupReferences.AddRange(attachedReferences);
                            body = " " + body[prefixEnd..];
                        }
                    }
                }
                var senses = ParseSenses(repeatedPosPrefix + body, headword, issues, complex);
                if (sharedInsertion)
                    senses = senses.Select(sense => PrefixInsertion(sense)).ToList();
                if (firstGroup && complex && !string.IsNullOrWhiteSpace(remainingPrefix) && senses.Count > 0)
                    senses[0] = PrefixInsertion(senses[0], remainingPrefix.Trim() + " ");
                groups.Add(new GramGroupDto
                {
                    Number = groups.Count + 1, Pos = matches[i].Value,
                    Markers = groupMarkers, CrossReferences = groupReferences,
                    Senses = senses
                });
                repeatedPosPrefix = "";
            }
        }
        if (groups.GroupBy(g => g.Pos).Any(g => g.Count() > 1) && (!complex || !roman.IsMatch(text)))
            issues.Add(new("DuplicatePosGroupsNeedReview", "translation", 0, text));
    }

    // A bracketed note such as (脖儿), (ასევე shífèn) or [usage], or a variant without Georgian
    // text such as 树林(子) shùlín(zi). Free Georgian text is not a note and still needs review.
    private static bool IsNote(string text) =>
        !Rx(@"[\u10a0-\u10ff]").IsMatch(Rx(@"\([^()]*\)|\[[^\[\]]*\]").Replace(text, ""));

    private static SenseDto PrefixInsertion(SenseDto sense, string prefix = "(-//-) ")
    {
        if (prefix == "(-//-) " && sense.Definition.StartsWith("(-//-)", StringComparison.Ordinal)) return sense;
        return sense with
        {
            Definition = prefix + sense.Definition,
            Markers = sense.Markers.Select(marker => marker.TextField == "definition" && marker.TextOffset.HasValue
                ? marker with { TextOffset = marker.TextOffset + prefix.Length } : marker).ToList(),
            CrossReferences = sense.CrossReferences.Select(reference => reference.TextField == "definition" && reference.TextOffset.HasValue
                ? reference with { TextOffset = reference.TextOffset + prefix.Length } : reference).ToList()
        };
    }

    // The editors typed the IPA letter ɡ (U+0261) and the bullet • interchangeably with g and ·.
    private static bool SameReading(string left, string right) => ReadingKey(left) == ReadingKey(right);
    private static string ReadingKey(string value) => value.Trim().Normalize().Replace('ɡ', 'g').Replace('•', '·');

    private static readonly char[] FormSeparators = [',', '，', ';', '；', '\n'];

    /// <summary>A headword such as 挂羊头,卖狗肉 has commas of its own, so the same number of them in a form separates nothing.</summary>
    private static List<FormItemDto> Forms(string? value, string headword = "")
    {
        if (string.IsNullOrWhiteSpace(value)) return [];
        value = value.Replace('\u00a0', ' ').Trim();
        var own = headword.Count(FormSeparators.Contains);
        return own > 0 && value.Count(FormSeparators.Contains) == own
            ? [new FormItemDto(null, Rx(@"\s+").Replace(value, " "), 0)] : SplitForms(value);
    }

    private static List<FormItemDto> SplitForms(string value) =>
        value.Split(FormSeparators, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase).Select((v, i) => new FormItemDto(null, v, i)).ToList();

    private static List<SenseDto> ParseSenses(string body, string headword, List<LegacyIssue> issues, bool complex)
    {
        // Mask references and parentheses before looking for structural numbers.
        var mask = (complex ? LegacyLinks.Links : Links).Replace(body, m => new string(' ', m.Length));
        var previous = "";
        while (previous != mask)
        {
            previous = mask;
            mask = Rx(@"\([^()]*\)|\[[^\[\]]*\]").Replace(mask, m => new string(' ', m.Length));
        }
        var numbers = Number.Matches(mask).Cast<Match>().ToList();
        var result = new List<SenseDto>();
        if (numbers.Count == 0) return [ParseSense(body, 1, headword, issues, complex)];
        var prefix = body[..numbers[0].Index];
        var prefixMarkers = new List<MarkerDto>();
        var prefixReferences = new List<CrossReferenceDto>();
        var note = "";
        // "definition: examples 2 ..." — the editor omitted the number 1.
        if (complex && numbers[0].Value == "2" && Rx(@"[\u10a0-\u10ff]").IsMatch(prefix) && (TopLevelColon(prefix) >= 0))
        {
            issues.Add(new("InferredFirstSenseNumber", "translation", 0, prefix));
            result.Add(ParseSense(prefix, 1, headword, issues, complex, numbered: true));
        }
        else
        {
            var rest = complex ? Decorations(prefix, prefixMarkers, prefixReferences, issues, complex: true) : prefix;
            if (!string.IsNullOrWhiteSpace(rest))
            {
                if (complex && IsNote(rest)) { note = rest.Trim() + " "; issues.Add(new("NotePrefixAttached", "translation", 0, prefix)); }
                else issues.Add(new("UnassignedPrefix", "translation", 0, prefix));
            }
        }
        var shift = result.Count;
        for (var i = 0; i < numbers.Count; i++)
        {
            if (int.Parse(numbers[i].Value) != i + 1 + shift)
                issues.Add(new(complex ? "RenumberedSense" : "InvalidSenseSequence", "translation", numbers[i].Index,
                    complex ? $"{numbers[i].Value} → {i + 1 + shift}" : body));
            var start = numbers[i].Index + numbers[i].Length;
            var end = i + 1 < numbers.Count ? numbers[i + 1].Index : body.Length;
            result.Add(ParseSense(body[start..end], i + 1 + shift, headword, issues, complex, numbered: true));
        }
        if (note.Length > 0) result[0] = PrefixInsertion(result[0], note);
        if (complex && result.Count > 0)
        {
            if (result.Count > 1 && (prefixMarkers.Count > 0 || prefixReferences.Count > 0))
                issues.Add(new("UnsupportedSharedSenseDecorations", "translation", 0, prefix));
            result[0].CrossReferences.InsertRange(0, prefixReferences);
            foreach (var sense in result) sense.Markers.InsertRange(0, prefixMarkers);
        }
        return result;
    }

    private static SenseDto ParseSense(string raw, int number, string headword, List<LegacyIssue> issues, bool complex, bool numbered = false)
    {
        // The workbook uses : for examples and :. for a definition with no examples.
        var colon = complex ? TopLevelColon(raw) : raw.IndexOf(':');
        var definition = colon < 0 ? raw : raw[..colon];
        var examplesRaw = colon < 0 || raw[(colon + 1)..].Trim() == "." ? "" : raw[(colon + 1)..];
        if (complex && colon < 0 && numbered)
        {
            var candidates = LegacyExampleBoundaries.Find(raw, LegacyLinks.Links);
            // Infer only a clear numbered Georgian definition followed by at least
            // two complete Chinese sentences with Georgian translations. A single
            // Chinese term inside a definition is not enough evidence.
            if (candidates.Count >= 2 && Rx(@"[\u10a0-\u10ff]").IsMatch(raw[..candidates[0].Index]) &&
                candidates.Take(2).All(c => Rx(@"[。！？?!]").IsMatch(raw.Substring(c.Index, c.Length))) &&
                candidates.Select((c, i) => raw[(c.Index+c.Length)..(i+1<candidates.Count?candidates[i+1].Index:raw.Length)])
                    .All(ka => Rx(@"[\u10a0-\u10ff]").IsMatch(ka)))
            {
                definition = raw[..candidates[0].Index]; examplesRaw = raw[candidates[0].Index..];
                issues.Add(new("InferredDefinitionBoundary", "translation", candidates[0].Index, definition.Trim()));
            }
        }
        if (complex && colon < 0 && examplesRaw.Length == 0)
        {
            var candidates = LegacyExampleBoundaries.Find(raw, LegacyLinks.Links);
            // The article's own headword inside a longer Chinese phrase, or a complete Chinese
            // sentence, marks an example even though the editor omitted the colon.
            bool Evidence((int Index, int Length) c) { var zh = raw.Substring(c.Index, c.Length); return Rx(@"[。！？]").IsMatch(zh) || (zh.Contains(headword) && zh.Trim() != headword); }
            if (candidates.Count >= 1 && Rx(@"[\u10a0-\u10ff]").IsMatch(raw[..candidates[0].Index]) && candidates.All(Evidence) &&
                candidates.Select((c, i) => raw[(c.Index+c.Length)..(i+1<candidates.Count?candidates[i+1].Index:raw.Length)]).All(ka => Rx(@"[\u10a0-\u10ff]").IsMatch(ka)))
            {
                definition = raw[..candidates[0].Index]; examplesRaw = raw[candidates[0].Index..];
                issues.Add(new("InferredDefinitionBoundary", "translation", candidates[0].Index, definition.Trim()));
            }
        }
        if (complex && colon < 0 && examplesRaw.Length == 0)
        {
            var bracketExample = Rx(@"^\s*\[[^\]]+\]\s*(?=[\u3400-\u9fff])").Match(raw);
            if (bracketExample.Success)
            {
                definition = bracketExample.Value;
                examplesRaw = raw[bracketExample.Length..];
            }
        }
        // The leading underscore stopped the old site from starting a new line; the text is still the example.
        if (complex && Rx(@"^\s*_[《\u3400-\u9fff]").IsMatch(examplesRaw) && LegacyExampleBoundaries.Find(examplesRaw, LegacyLinks.Links).Count == 0)
            examplesRaw = examplesRaw.TrimStart()[1..];
        if (complex && examplesRaw.TrimStart().StartsWith(".") && !Rx(@"^\s*\.{3}[\u3400-\u9fff]").IsMatch(examplesRaw))
            examplesRaw = examplesRaw.TrimStart()[1..];
        if (complex && LegacyLinks.Links.IsMatch(examplesRaw) &&
            Rx(@"^\s*(?:იხ\.\s*)?$").IsMatch(LegacyLinks.Links.Replace(examplesRaw, "")))
        {
            definition = definition.TrimEnd() + " " + examplesRaw.Trim();
            examplesRaw = "";
        }
        if (complex && !string.IsNullOrWhiteSpace(examplesRaw))
        {
            // Links, notes and a second colon between the definition's colon and the first
            // example belong to the definition; other unexplained text still blocks.
            var found = LegacyExampleBoundaries.Find(examplesRaw, LegacyLinks.Links);
            var lead = found.Count == 0 ? examplesRaw : examplesRaw[..found[0].Index];
            var deco = Rx(@"(?:(?:〈[^〈〉]+〉|【[^【】]+】)\s*)+$").Match(lead);
            if (deco.Success && found.Count > 0) lead = lead[..deco.Index];
            var bare = Rx(@"[\s:.;()]+").Replace(LegacyLinks.Links.Replace(lead, ""), "");
            var isNote = Rx(@"^(?:\s*(?:\[[^\[\]]*\]|\([^()]*\)))+[\s:.;]*$").IsMatch(lead);
            if (lead.Trim().Length > 0 && (bare.Length == 0 || isNote || (found.Count > 0 && lead.TrimEnd().EndsWith(':'))))
            {
                var text = Rx(@"[\s:.;]+$").Replace(lead, "").TrimStart(' ', ':', '.', '\r', '\n', '\t');
                if (text.Length > 0)
                {
                    definition = definition.TrimEnd() + (bare.Length == 0 || isNote ? " " : ": ") + text;
                    issues.Add(new(bare.Length == 0 || isNote ? "NoteBeforeExamplesAttached" : "SecondColonJoined", "translation", 0, lead));
                }
                examplesRaw = examplesRaw[lead.Length..];
            }
        }
        var markers = new List<MarkerDto>();
        var references = new List<CrossReferenceDto>();
        definition = Decorations(definition, markers, references, issues, complex ? "definition" : null, complex).Trim();
        if (!complex && Chinese.IsMatch(definition))
            issues.Add(new("UnparsedChineseDefinition", "translation", 0, raw));
        if (colon < 0) issues.Add(new("MissingDefinitionTerminator", "translation", 0, raw));
        var examples = new List<ExampleDto>();
        // Protect cross-reference targets from being mistaken for new Chinese examples.
        var maskedExamples = (complex ? LegacyLinks.Links : Links).Replace(examplesRaw, m => new string(' ', m.Length));
        if (complex) maskedExamples = Markers.Replace(maskedExamples, m => new string(' ', m.Length));
        var starts = complex ? LegacyExampleBoundaries.Find(examplesRaw, LegacyLinks.Links) :
            Chinese.Matches(maskedExamples).Cast<Match>().Select(m => (m.Index, m.Length)).ToList();
        var decoratedStarts = starts.Select(start =>
        {
            var leading = complex ? Rx(@"(?:(?:〈[^〈〉]+〉|【[^【】]+】)\s*)+$").Match(examplesRaw[..start.Index]) : Match.Empty;
            return (start.Index, start.Length, Prefix: leading.Success ? leading.Index : start.Index);
        }).ToList();
        if (starts.Count == 0 && !string.IsNullOrWhiteSpace(examplesRaw))
            issues.Add(new("UnparsedExampleText", "translation", 0, examplesRaw));
        if (starts.Count > 0 && !string.IsNullOrWhiteSpace(examplesRaw[..decoratedStarts[0].Prefix]))
            issues.Add(new("UnparsedExampleText", "translation", 0, examplesRaw[..decoratedStarts[0].Prefix]));
        for (var i = 0; i < starts.Count; i++)
        {
            var start = starts[i];
            var end = i + 1 < starts.Count ? decoratedStarts[i + 1].Prefix : examplesRaw.Length;
            var ka = examplesRaw[(start.Index + start.Length)..end];
            var exampleMarkers = new List<MarkerDto>();
            var exampleReferences = new List<CrossReferenceDto>();
            if (decoratedStarts[i].Prefix < start.Index)
                _ = Decorations(examplesRaw[decoratedStarts[i].Prefix..start.Index], exampleMarkers, exampleReferences, issues, complex: true);
            ka = Decorations(ka, exampleMarkers, exampleReferences, issues, complex ? "ka" : null, complex).Trim();
            if (ka.Length == 0)
                issues.Add(new("IncompleteExample", "translation", 0, examplesRaw[start.Index..end]));
            examples.Add(new ExampleDto(examplesRaw.Substring(start.Index, start.Length), ka)
            { Markers = exampleMarkers, CrossReferences = exampleReferences });
        }
        return new(number, definition, examples) { Markers = markers, CrossReferences = references };
    }

    private static string Decorations(string text, List<MarkerDto> markers,
        List<CrossReferenceDto> references, List<LegacyIssue> issues, string? field = null, bool complex = false)
    {
        text = Markers.Replace(text, m =>
        {
            var kind = m.Groups["Style"].Success ? "Style" : "Domain";
            foreach (var code in m.Value[1..^1].Split([',', '，'], StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
                markers.Add(new(null, kind, kind == "Style" && code == "多贬" ? "常贬" : code));
            return "";
        });
        text = text.Trim();
        if (complex) return LegacyLinks.Resolve(text, field, references, issues).Trim();
        return Links.Replace(text, m =>
        {
            var label = m.Groups["label"].Value;
            var type = label.Contains("სურ") ? "illustration" : label.Contains("ანტ") ? "antonym" :
                label.StartsWith("იგივეა") ? "equivalent" : label == "ასევე" ? "seeAlso" : "see";
            var targets = new List<CrossReferenceTargetDto>();
            var display = m.Value.Trim();
            var displayCursor = 0;
            foreach (var part in m.Groups["body"].Value.Split([',', '，']).Select(p => p.Trim()).Where(p => p.Length > 0))
            {
                var han = Rx(@"[\u3400-\u9fff]+").Matches(part);
                if (han.Count != 1)
                {
                    issues.Add(new("InvalidCrossReference", "translation", 0, m.Value));
                    continue;
                }
                var visible = part.Trim();
                var targetOffset = display.IndexOf(visible, displayCursor, StringComparison.Ordinal);
                if (targetOffset < 0)
                {
                    issues.Add(new("InvalidCrossReference", "translation", 0, m.Value));
                    continue;
                }
                targets.Add(new(null, han[0].Value, null, null, visible, targetOffset));
                displayCursor = targetOffset + visible.Length;
            }
            if (targets.Count == 0) issues.Add(new("InvalidCrossReference", "translation", 0, m.Value));
            else references.Add(new(null, type, label, targets[0].Target, null, null,
                display, field is null ? "Attached" : "Inline")
            { Targets = targets, TextField = field, TextOffset = field is null ? null : m.Index });
            return field is null ? "" : m.Value;
        });
    }

    private static bool IsHan(char c) => c is >= '\u3400' and <= '\u9fff';

    private static int TopLevelColon(string text)
    {
        var depth = 0;
        for (var i = 0; i < text.Length; i++)
        {
            if (text[i] is '(' or '[' or '（') depth++;
            if (text[i] is ')' or ']' or '）') depth = Math.Max(0, depth - 1);
            if (text[i] == ':' && depth == 0) return i;
        }
        // Legacy sources can contain an unmatched explanatory parenthesis. The
        // workbook's colon + Chinese-run boundary still identifies examples.
        var fallback = Rx(@":\s*(?=[\u3400-\u9fff\u3000-\u303f])").Match(text);
        return fallback.Success ? fallback.Index : -1;
    }
}
