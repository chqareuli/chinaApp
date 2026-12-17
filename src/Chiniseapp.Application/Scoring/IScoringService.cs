using Chiniseapp.Domain.Entities;
using Chiniseapp.Domain.Enums;

namespace Chiniseapp.Application.Scoring;

/// <summary>
/// Scoring rules from the 9 December 2026 assignment. Callers hold the entry's
/// database row lock and persist staged awards alongside the action and audit.
/// </summary>
public interface IScoringService
{
    Task AwardForCreationAsync(Entry entry, EditorRole actingEditorRole, int actingEditorId, CancellationToken ct = default);
    Task AwardForCommentAsync(Entry entry, EditorRole actingEditorRole, int actingEditorId, CancellationToken ct = default);
    /// <summary>
    /// Draft contributions are deferred until first promotion. After author
    /// assignment, a nonauthor's content save shares the Additional limit.
    /// </summary>
    Task AwardForContentEditAsync(
        Entry entry, EditorRole actingEditorRole, int actingEditorId, CancellationToken ct = default);

    /// <summary>
    /// Call after a status change, after MainAuthorEditorId has been finalized
    /// on <paramref name="entry"/> for this transition. Awards Main score
    /// (once, on the first nonarchival transition out of new_entry),
    /// plus an Additional score when the actor's contribution qualifies.
    /// </summary>
    Task AwardForStatusChangeAsync(
        Entry entry, EntryStatus previousStatus, EditorRole actingEditorRole, int actingEditorId, CancellationToken ct = default);
}
