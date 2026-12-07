using Chiniseapp.Infrastructure.Entries;

namespace Chiniseapp.Tests;

public class EntryHistoryDescriptionTests
{
    [Fact]
    public void Identifies_changed_fields_without_including_private_content()
    {
        var result = EntryHistoryDescription.Describe(
            """{"Lemma":"旧","forms":{"Pinyins":[{"Id":1,"Value":"jiu"}]},"content":{"Senses":[{"Definition":"old","Examples":[{"Zh":"中","Ka":"ძველი"}]}]}}""",
            """{"Lemma":"新","forms":{"Pinyins":[{"Id":1,"Value":"xin"}]},"content":{"Senses":[{"Definition":"new","Examples":[{"Zh":"中","Ka":"ახალი"}]}]}}""");
        Assert.Contains("Headword", result);
        Assert.Contains("Pinyin", result);
        Assert.Contains("Definitions", result);
        Assert.Contains("Georgian translations", result);
        Assert.DoesNotContain("Chinese examples", result);
        Assert.DoesNotContain("ძველი", result);
    }

    [Fact]
    public void Ignores_generated_ids_and_object_property_order()
    {
        Assert.Null(EntryHistoryDescription.Describe(
            """{"id":1,"content":{"DefinitionId":2,"Definition":"same"}}""",
            """{"content":{"Definition":"same","DefinitionId":9},"id":3}"""));
    }

    [Theory]
    [InlineData(null, "{}")]
    [InlineData("invalid", "{}")]
    public void Tolerates_legacy_missing_snapshots(string? oldValue, string newValue) =>
        Assert.Null(EntryHistoryDescription.Describe(oldValue, newValue));

    [Fact]
    public void Detects_added_structure_and_link_changes()
    {
        var result = EntryHistoryDescription.Describe(
            """{"content":{"Senses":[],"CrossReferences":[{"Target":"旧"}]}}""",
            """{"content":{"Senses":[{"Definition":"new"}],"CrossReferences":[{"Target":"新"}]}}""");
        Assert.Contains("Entry structure", result);
        Assert.Contains("Links", result);
    }
}
