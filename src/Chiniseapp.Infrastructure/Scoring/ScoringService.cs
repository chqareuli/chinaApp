using Chiniseapp.Application.Scoring;
using Chiniseapp.Domain.Entities;
using Chiniseapp.Domain.Enums;
using Chiniseapp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Chiniseapp.Infrastructure.Scoring;

public class ScoringService(ChiniseDbContext db) : IScoringService
{
    public async Task AwardForCreationAsync(Entry entry, EditorRole actingEditorRole, int actingEditorId, CancellationToken ct = default)
    {
        if (actingEditorRole == EditorRole.AssistantEditor)
            await AwardOnceAsync(entry.Id, actingEditorId, ScoreType.Additional, ct);
    }
    public async Task AwardForContentEditAsync(
        Entry entry, EditorRole actingEditorRole, int actingEditorId, CancellationToken ct = default)
    {
        // Draft content contributors are credited together at the first qualifying transition.
        // An assistant's creation credit is immediate and shares the same Additional limit.
        if (entry.MainAuthorEditorId is null && entry.Status == EntryStatus.NewEntry)
            return;
        if (actingEditorId != entry.MainAuthorEditorId)
        {
            await AwardOnceAsync(entry.Id, actingEditorId, ScoreType.Additional, ct);
        }
    }

    public async Task AwardForCommentAsync(Entry entry, EditorRole actingEditorRole, int actingEditorId, CancellationToken ct = default)
    {
        if (actingEditorId != entry.MainAuthorEditorId)
            await AwardOnceAsync(entry.Id, actingEditorId, ScoreType.Additional, ct);
    }

    public async Task AwardForStatusChangeAsync(
        Entry entry, EntryStatus previousStatus, EditorRole actingEditorRole, int actingEditorId, CancellationToken ct = default)
    {
        if (previousStatus == EntryStatus.NewEntry && entry.Status != EntryStatus.Archived && entry.MainAuthorEditorId is int mainAuthorId)
        {
            if (!await db.ScoreEntries.AnyAsync(s => s.EntryId == entry.Id && s.ScoreType == ScoreType.Main, ct))
                await AwardOnceAsync(entry.Id, mainAuthorId, ScoreType.Main, ct);
            var edits = await db.AuditLogEntries.Where(a => a.EntityType == nameof(Entry) && a.EntityId == entry.Id &&
                a.Action == AuditAction.ContentEdited && a.OldValue != null)
                .Select(a => new { a.PerformedByEditorId, a.OldValue }).ToListAsync(ct);
            bool WasDraft(string json)
            {
                try
                {
                    using var document = JsonDocument.Parse(json);
                    return document.RootElement.ValueKind == JsonValueKind.Object &&
                        (document.RootElement.TryGetProperty("Status", out var status) || document.RootElement.TryGetProperty("status", out status)) &&
                        (status.ValueKind == JsonValueKind.Number ? status.TryGetInt32(out var value) && value == (int)EntryStatus.NewEntry :
                            status.ValueKind == JsonValueKind.String && status.GetString() == nameof(EntryStatus.NewEntry));
                }
                catch (JsonException) { return false; } // Legacy audit strings remain untouched.
            }
            foreach (var contributor in edits.Where(a => WasDraft(a.OldValue!)).Select(a => a.PerformedByEditorId)
                .Append(entry.CreatedByEditorId).Distinct().Where(id => id != mainAuthorId))
                await AwardOnceAsync(entry.Id, contributor, ScoreType.Additional, ct);
        }

        if (entry.MainAuthorEditorId is not null && actingEditorId != entry.MainAuthorEditorId)
        {
            await AwardOnceAsync(entry.Id, actingEditorId, ScoreType.Additional, ct);
        }
    }

    private async Task AwardOnceAsync(int entryId, int editorId, ScoreType scoreType, CancellationToken ct)
    {
        // The unique index on (entry_id, editor_id, score_type) is the real
        // guarantee against double-awarding; this check is just the
        // common-case fast path within a single request/transaction.
        var alreadyAwarded = db.ScoreEntries.Local.Any(s => s.EntryId == entryId && s.EditorId == editorId && s.ScoreType == scoreType) || await db.ScoreEntries.AnyAsync(
            s => s.EntryId == entryId && s.EditorId == editorId && s.ScoreType == scoreType, ct);
        if (alreadyAwarded)
        {
            return;
        }

        db.ScoreEntries.Add(new ScoreEntry
        {
            EntryId = entryId,
            EditorId = editorId,
            ScoreType = scoreType,
            AwardedAtUtc = DateTime.UtcNow,
        });
    }
}
