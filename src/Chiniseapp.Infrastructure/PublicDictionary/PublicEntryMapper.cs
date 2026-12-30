using Chiniseapp.Application.Entries;
using Chiniseapp.Application.PublicDictionary;
using Chiniseapp.Domain.Entities;
using Chiniseapp.Infrastructure.Entries;

namespace Chiniseapp.Infrastructure.PublicDictionary;

/// <summary>
/// Projects the shared editor tree onto the public contract, dropping segment ids and
/// links to entries that are not published.
/// </summary>
public static class PublicEntryMapper
{
    /// <summary>Every entry id linked from anywhere in the tree, including examples.</summary>
    public static HashSet<int> LinkedEntryIds(SaveEntryContentRequest tree)
    {
        var groups = tree.GramGroups.Concat(tree.Homonyms.SelectMany(h => h.GramGroups ?? [])).ToList();
        var senses = tree.Senses
            .Concat(tree.Homonyms.SelectMany(h => h.DirectSenses))
            .Concat(groups.SelectMany(g => g.Senses))
            .Concat(tree.DirectPoses.SelectMany(p => p.Senses))
            .ToList();
        return tree.Homonyms.SelectMany(h => h.CrossReferences)
            .Concat(groups.SelectMany(g => g.CrossReferences))
            .Concat(tree.DirectPoses.SelectMany(p => p.CrossReferences))
            .Concat(senses.SelectMany(s => s.CrossReferences))
            .Concat(senses.SelectMany(s => s.Examples ?? []).SelectMany(e => e.CrossReferences))
            .SelectMany(r => (r.Targets ?? []).Select(t => t.TargetEntryId).Append(r.TargetEntryId))
            .OfType<int>()
            .ToHashSet();
    }

    /// <param name="entry">The published entry.</param>
    /// <param name="tree">Content read by <see cref="EntryTreeMapper.Read"/>.</param>
    /// <param name="publishedLemmas">Lemmas of the published entries among <see cref="LinkedEntryIds"/>.</param>
    /// <param name="labels">Vocabulary display labels keyed by category name and code.</param>
    public static PublicDictionaryEntry Map(
        Entry entry,
        SaveEntryContentRequest tree,
        IReadOnlyDictionary<int, string> publishedLemmas,
        IReadOnlyDictionary<(string Category, string Code), string> labels)
    {
        var forms = EntryTreeMapper.ReadForms(entry);
        tree = EntryTreeMapper.AssignSinglePronunciation(tree, forms);

        (int? Id, string? Lemma) Published(int? id) =>
            id is int key && publishedLemmas.TryGetValue(key, out var lemma) ? (key, lemma) : (null, null);

        List<PublicDictionaryMarker> Markers(List<MarkerDto> markers) => markers
            .Select(m => new PublicDictionaryMarker(
                m.Category, m.Value, labels.GetValueOrDefault((m.Category, m.Value), m.Value),
                m.DisplayText, m.TextField, m.TextOffset))
            .ToList();

        List<PublicDictionaryCrossReference> References(List<CrossReferenceDto> references) => references
            .Select(r =>
            {
                var linked = Published(r.TargetEntryId);
                return new PublicDictionaryCrossReference(
                    r.Type, r.Label, r.Target, r.DisplayText, r.Placement, r.TextField, r.TextOffset,
                    linked.Id, linked.Lemma,
                    (r.Targets ?? []).Select(t =>
                    {
                        var target = Published(t.TargetEntryId);
                        return new PublicDictionaryCrossReferenceTarget(
                            t.Id, t.Target, target.Id, target.Lemma, t.DisplayText, t.TextOffset);
                    }).ToList());
            })
            .ToList();

        List<PublicDictionarySense> Senses(List<SenseDto> senses) => senses
            .Select(s => new PublicDictionarySense(
                s.Number, s.Definition, Markers(s.Markers), References(s.CrossReferences),
                (s.Examples ?? []).Select(e => new PublicDictionaryExample(
                    e.Zh, e.Ka, Markers(e.Markers), References(e.CrossReferences))).ToList()))
            .ToList();

        List<PublicDictionaryGramGroup> Groups(List<GramGroupDto> groups) => groups
            .Select(g => new PublicDictionaryGramGroup(
                g.Number, g.Pos, Markers(g.Markers), References(g.CrossReferences), Senses(g.Senses)))
            .ToList();

        // Same precedence as the editorial panel: linked pronunciations, then the stored label.
        string? HomonymText(HomonymDto homonym)
        {
            var linked = forms.Pinyins
                .Where(p => p.Id is int id && (homonym.PinyinIds.Contains(id) || homonym.PinyinId == id))
                .Select(p => p.Value)
                .ToList();
            return linked.Count > 0 ? string.Join("; ", linked)
                : string.IsNullOrWhiteSpace(homonym.Text) ? null : homonym.Text;
        }

        return new PublicDictionaryEntry(
            entry.Id,
            entry.Lemma,
            entry.Pinyin,
            forms.Pinyins.OrderBy(p => p.Order).Select(p => p.Value).ToList(),
            forms.ComplexForms.OrderBy(f => f.Order).Select(f => f.Value).ToList(),
            entry.UpdatedAtUtc,
            tree.Homonyms.Select(h => new PublicDictionaryHomonym(
                HomonymText(h), Markers(h.Markers), References(h.CrossReferences),
                Groups(h.GramGroups ?? []), Senses(h.DirectSenses))).ToList(),
            Groups(tree.GramGroups),
            tree.DirectPoses.Select(p => new PublicDictionaryDirectPos(
                p.Pos, Markers(p.Markers), References(p.CrossReferences), Senses(p.Senses))).ToList(),
            Senses(tree.Senses), tree.Note);
    }
}
