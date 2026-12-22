using Chiniseapp.Domain.Entities;

namespace Chiniseapp.Application.Entries;

/// <summary>Work participation survives later edits by another colleague.</summary>
public static class EditorWorkQuery
{
    public static IQueryable<Entry> ForEditor(IQueryable<Entry> entries, IQueryable<ScoreEntry> scores,
        IQueryable<AuditLogEntry> audit, IQueryable<Comment> comments, int editorId) => entries.Where(e =>
            e.CreatedByEditorId == editorId || e.MainAuthorEditorId == editorId || e.LastEditorEditorId == editorId ||
            scores.Any(s => s.EntryId == e.Id && s.EditorId == editorId) ||
            comments.Any(c => c.EntryId == e.Id && c.AuthorEditorId == editorId) ||
            audit.Any(a => a.EntityType == nameof(Entry) && a.EntityId == e.Id && a.PerformedByEditorId == editorId));
}
