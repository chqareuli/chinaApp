namespace Chiniseapp.Application.Entries;

// Display messages from the approved scoring and validation assignment, section 4.
public static class EntryValidationMessages
{
    public const string Headword = "Enter a headword.";
    public const string DuplicateHeadword = "This headword already exists.";
    public const string DuplicatePinyin = "This pinyin is already listed for this entry.";
    public const string DuplicateTraditional = "This traditional form is already listed for this entry.";
    public const string PinyinLimit = "An entry can have up to six pinyin readings.";
    public const string TraditionalLimit = "An entry can have up to three traditional forms.";
    public const string MissingPinyin = "Add at least one pinyin reading.";
    public const string SingleHomograph = "Add a second homograph or use a structure without homographs.";
    public const string HomographPinyin = "Assign a pinyin reading to this homograph.";
    public const string MixedStructure = "Place the grammatical groups and senses either directly under the entry or under its homographs.";
    public const string MissingPos = "Select a part of speech for this group.";
    public const string EmptyEntry = "Add lexical content to this entry.";
    public const string EmptyHomograph = "Add a grammatical group, a sense, or a valid cross-reference to this homograph.";
    public const string EmptyGroup = "Add a sense or a valid cross-reference to this grammatical group.";
    public const string EmptySense = "Add a definition or a valid cross-reference to this sense or to a group or homograph that contains only this sense.";
    public const string EmptyOwnSense = "Add a definition or a valid cross-reference to this sense.";
    public const string DefinitionClassification = "Assign a part of speech or a style label to this definition.";
    public const string MissingChinese = "Enter the Chinese example text.";
    public const string ChineseCharacter = "The Chinese example must contain at least one Chinese character.";
    public const string MissingGeorgian = "Enter the Georgian translation for this example.";
    public const string SavedIncomplete = "Changes saved. Some fields are incomplete.";
    public const string SaveBeforeStage = "Save your changes before changing the stage.";
    public const string StageBlocked = "Stage change blocked.";
    public const string ReturnTitle = "Return to New Entry?";
    public const string ReturnWarning = "The last saved version will return to New Entry. Your unsaved changes will be discarded.";
    public const string ReturnAction = "Return to New Entry";
    public const string Cancel = "Cancel";
    public const string SingleHomographSaveBlocked = "Saving is blocked because the entry contains exactly one homograph.";
    public const string DuplicatePos = "A group with this part of speech already exists here. Add the senses to that group.";
}
