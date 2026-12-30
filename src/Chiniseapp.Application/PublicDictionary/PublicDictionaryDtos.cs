namespace Chiniseapp.Application.PublicDictionary;

public enum PublicSearchMode
{
    Word,
    Text,
}

public record PublicDictionarySearchItem(int Id, string Lemma, string? Pinyin, string Snippet);

public record PublicDictionaryMarker(
    string Category,
    string Value,
    string Label,
    string? DisplayText,
    string? TextField,
    int? TextOffset);

public record PublicDictionaryCrossReferenceTarget(
    string? Id,
    string Target,
    int? TargetEntryId,
    string? TargetEntryLemma,
    string DisplayText,
    int TextOffset);

/// <summary>Target ids are set only when the linked entry is itself published.</summary>
public record PublicDictionaryCrossReference(
    string Type,
    string Label,
    string Target,
    string? DisplayText,
    string Placement,
    string? TextField,
    int? TextOffset,
    int? TargetEntryId,
    string? TargetEntryLemma,
    List<PublicDictionaryCrossReferenceTarget> Targets);

public record PublicDictionaryExample(
    string Zh,
    string Ka,
    List<PublicDictionaryMarker> Markers,
    List<PublicDictionaryCrossReference> CrossReferences);

public record PublicDictionarySense(
    int Number,
    string Definition,
    List<PublicDictionaryMarker> Markers,
    List<PublicDictionaryCrossReference> CrossReferences,
    List<PublicDictionaryExample> Examples);

public record PublicDictionaryGramGroup(
    int Number,
    string? Pos,
    List<PublicDictionaryMarker> Markers,
    List<PublicDictionaryCrossReference> CrossReferences,
    List<PublicDictionarySense> Senses);

public record PublicDictionaryHomonym(
    string? Text,
    List<PublicDictionaryMarker> Markers,
    List<PublicDictionaryCrossReference> CrossReferences,
    List<PublicDictionaryGramGroup> GramGroups,
    List<PublicDictionarySense> DirectSenses);

public record PublicDictionaryDirectPos(
    string Pos,
    List<PublicDictionaryMarker> Markers,
    List<PublicDictionaryCrossReference> CrossReferences,
    List<PublicDictionarySense> Senses);

public record PublicDictionaryEntry(
    int Id,
    string Lemma,
    string? Pinyin,
    List<string> Pinyins,
    List<string> ComplexForms,
    DateTime UpdatedAtUtc,
    List<PublicDictionaryHomonym> Homonyms,
    List<PublicDictionaryGramGroup> GramGroups,
    List<PublicDictionaryDirectPos> DirectPoses,
    List<PublicDictionarySense> Senses,
    string? Note = null);

public record PublicDictionaryStats(int PublishedEntries);
