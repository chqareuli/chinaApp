using Chiniseapp.Application.Entries;
using System.Text.RegularExpressions;

namespace Chiniseapp.Application.Legacy;

internal static class LegacyDisplayText
{
    private static string Text(string text) => text.Replace("_", "");
    // The old renderer used this CJK stroke only to start examples beginning
    // with a number or quotation mark. Keep real occurrences of 丶 unchanged.
    private static string ExampleText(string text) => Regex.Replace(text,
        "(?<!\\S)丶(?=[0-9\"'“‘])", "", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(2));

    private static CrossReferenceDto Reference(CrossReferenceDto reference, string? field)
    {
        var display = reference.DisplayText ?? reference.Label;
        return reference with
        {
            DisplayText = Text(display), Target = Text(reference.Target),
            TextOffset = field is not null && reference.TextOffset is { } offset
                ? Text(field[..offset]).Length : reference.TextOffset,
            Targets = reference.Targets.Select(t => t with
            {
                Target = Text(t.Target), DisplayText = Text(t.DisplayText),
                TextOffset = Text(display[..t.TextOffset]).Length
            }).ToList()
        };
    }

    private static SenseDto Sense(SenseDto sense) => sense with
    {
        Definition = Text(sense.Definition),
        CrossReferences = sense.CrossReferences.Select(r => Reference(r, r.Placement == "Inline" ? sense.Definition : null)).ToList(),
        Examples = sense.Examples.Select(e => e with
        {
            Zh = Text(ExampleText(e.Zh)), Ka = Text(e.Ka),
            CrossReferences = e.CrossReferences.Select(r => Reference(r, r.Placement == "Inline" ? e.Ka : null)).ToList()
        }).ToList()
    };

    private static GramGroupDto Group(GramGroupDto group) => group with
    {
        Senses = group.Senses.Select(Sense).ToList(),
        CrossReferences = group.CrossReferences.Select(r => Reference(r, null)).ToList()
    };

    public static SaveEntryContentRequest Clean(SaveEntryContentRequest tree) => tree with
    {
        CrossReferences = tree.CrossReferences.Select(r => Reference(r, null)).ToList(),
        Senses = tree.Senses.Select(Sense).ToList(), GramGroups = tree.GramGroups.Select(Group).ToList(),
        Homonyms = tree.Homonyms.Select(h => h with
        {
            DirectSenses = h.DirectSenses.Select(Sense).ToList(), GramGroups = h.GramGroups?.Select(Group).ToList(),
            CrossReferences = h.CrossReferences.Select(r => Reference(r, null)).ToList()
        }).ToList()
    };
}
