using Chiniseapp.Application.Entries;
using static Chiniseapp.Application.Entries.EntryValidationMessages;

namespace Chiniseapp.Infrastructure.Entries;

public static class EntryPublicationValidator
{
    public static List<EntryValidationIssue> DuplicatePosIssues(SaveEntryContentRequest tree)
    {
        var issues = new List<EntryValidationIssue>();
        void Check(IEnumerable<(string? Pos, string Path)> groups)
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var (pos, path) in groups)
                if (!string.IsNullOrWhiteSpace(pos) && !seen.Add(pos.Trim().Normalize()))
                    issues.Add(new(path + "/pos", DuplicatePos));
        }
        Check(tree.GramGroups.Select((g, i) => (g.Pos, $"entry/G{i + 1}"))
            .Concat(tree.DirectPoses.Select((p, i) => ((string?)p.Pos, $"entry/POS{i + 1}"))));
        foreach (var (h, i) in tree.Homonyms.Select((h, i) => (h, i)))
            Check((h.GramGroups ?? []).Select((g, j) => (g.Pos, $"H{i + 1}/G{j + 1}")));
        return issues;
    }
    public static bool HasValidReference(SenseDto sense) => sense.CrossReferences.Any(r => ValidReference(r));
    public static bool ValidReference(CrossReferenceDto r, ISet<int>? targets = null) =>
        r.Type is "see" or "seeAlso" or "equivalent" or "antonym" or "illustration" &&
        (r.Targets.Count > 0 ? r.Targets.All(t => t.TargetEntryId is > 0 && (targets is null || targets.Contains(t.TargetEntryId.Value)))
            : r.TargetEntryId is > 0 && (targets is null || targets.Contains(r.TargetEntryId.Value)));

    public static void Validate(SaveEntryContentRequest tree, LexicalForms forms, bool requirePinyin = true,
        ISet<string>? activePos = null, ISet<string>? activeStyles = null, ISet<int>? targets = null)
    {
        var issues = Issues(tree, forms, activePos, activeStyles, targets);
        if (issues.Count > 0) throw new EntryValidationException(issues[0].Message) { Issues = issues };
    }

    // Every working stage uses these rules. Content saves can expose them as warnings.
    public static List<EntryValidationIssue> Issues(SaveEntryContentRequest tree, LexicalForms forms,
        ISet<string>? activePos = null, ISet<string>? activeStyles = null, ISet<int>? targets = null)
    {
        tree = EntryTreeMapper.AssignSinglePronunciation(tree, forms);
        var issues = DuplicatePosIssues(tree);
        void Add(string path, string message) => issues.Add(new(path, message));
        bool Pos(string? value) => !string.IsNullOrWhiteSpace(value) && (activePos is null || activePos.Contains(value));
        bool Style(IEnumerable<MarkerDto> markers) => markers.Any(m => m.Category == "Style" &&
            !string.IsNullOrWhiteSpace(m.Value) && (activeStyles is null || activeStyles.Contains(m.Value)));
        bool Xr(IEnumerable<CrossReferenceDto> values) => values.Any(r => ValidReference(r, targets));
        if (forms.Pinyins.Count == 0) Add("pinyins", MissingPinyin);
        if (forms.Pinyins.Count > 6) Add("pinyins", PinyinLimit);
        if (forms.Pinyins.Select(p => p.Value.Trim().Normalize()).Distinct(StringComparer.OrdinalIgnoreCase).Count() != forms.Pinyins.Count)
            Add("pinyins", DuplicatePinyin);
        if (forms.ComplexForms.Count > 3) Add("complexForms", TraditionalLimit);
        if (tree.Homonyms.Count == 1) Add("H1", SingleHomograph);
        if (tree.Homonyms.Count > 0 && (tree.GramGroups.Count > 0 || tree.DirectPoses.Count > 0 || tree.Senses.Count > 0))
            Add("entry", MixedStructure);
        if (tree.Homonyms.Count + tree.GramGroups.Count + tree.DirectPoses.Count + tree.Senses.Count == 0)
            Add("entry", EmptyEntry);
        void Senses(IEnumerable<SenseDto> senses, string parent, bool pos, bool style, bool inheritedXr)
        {
            var senseList = senses.ToList();
            foreach (var (s, i) in senseList.Select((s, i) => (s, i)))
            {
                var path = $"{parent}/S{i + 1}";
                if (string.IsNullOrWhiteSpace(s.Definition))
                {
                    if (!inheritedXr && !Xr(s.CrossReferences)) Add(path, senseList.Count == 1 ? EmptySense : EmptyOwnSense);
                }
                else if (!pos && !style && !Style(s.Markers) && !(Xr(s.CrossReferences) && EntryExportSerializer.IsCrossReferenceOnly(s))) Add(path + "/definition", DefinitionClassification);
                foreach (var (e, j) in s.Examples.Select((e, j) => (e, j)))
                {
                    var ep = $"{path}/E{j + 1}";
                    if (string.IsNullOrWhiteSpace(e.Zh)) Add(ep + "/zh", MissingChinese);
                    else if (!e.Zh.EnumerateRunes().Any(r => r.Value is >= 0x3400 and <= 0x4DBF or >= 0x4E00 and <= 0x9FFF or >= 0xF900 and <= 0xFAFF or >= 0x20000 and <= 0x323AF))
                        Add(ep + "/zh", ChineseCharacter);
                    if (string.IsNullOrWhiteSpace(e.Ka)) Add(ep + "/ka", MissingGeorgian);
                }
            }
        }
        void Groups(IEnumerable<GramGroupDto> groups, string parent, bool style, bool inheritedXr)
        {
            foreach (var (g, i) in groups.Select((g, i) => (g, i)))
            {
                var path = $"{parent}/G{i + 1}";
                if (!Pos(g.Pos)) Add(path + "/pos", MissingPos);
                if (g.Senses.Count == 0 && !Xr(g.CrossReferences)) Add(path, EmptyGroup);
                Senses(g.Senses, path, Pos(g.Pos), style || Style(g.Markers), inheritedXr || (g.Senses.Count == 1 && Xr(g.CrossReferences)));
            }
        }
        var rootStyle = Style(tree.Markers);
        // Entry-level references do not supply content to unrelated senses or homographs.
        Senses(tree.Senses, "entry", false, rootStyle, false);
        Groups(tree.GramGroups, "entry", rootStyle, false);
        foreach (var (p, i) in tree.DirectPoses.Select((p, i) => (p, i)))
        {
            var path = $"entry/POS{i + 1}";
            if (!Pos(p.Pos)) Add(path + "/pos", MissingPos);
            if (p.Senses.Count == 0 && !Xr(p.CrossReferences)) Add(path, EmptyGroup);
            Senses(p.Senses, path, Pos(p.Pos), rootStyle || Style(p.Markers), p.Senses.Count == 1 && Xr(p.CrossReferences));
        }
        foreach (var (h, i) in tree.Homonyms.Select((h, i) => (h, i)))
        {
            var path = $"H{i + 1}";
            var ids = h.PinyinIds.Count > 0 ? h.PinyinIds : h.PinyinId is int id ? [id] : new List<int>();
            if (ids.Count == 0 || ids.Any(id => !forms.Pinyins.Any(p => p.Id == id))) Add(path + "/pinyin", HomographPinyin);
            var groups = h.GramGroups ?? [];
            if (groups.Count == 0 && h.DirectSenses.Count == 0 && !Xr(h.CrossReferences)) Add(path, EmptyHomograph);
            var singleSense = h.DirectSenses.Count + groups.Sum(g => g.Senses.Count) == 1;
            Senses(h.DirectSenses, path, false, rootStyle || Style(h.Markers), singleSense && Xr(h.CrossReferences));
            Groups(groups, path, rootStyle || Style(h.Markers), singleSense && Xr(h.CrossReferences));
        }
        return issues;
    }
}
