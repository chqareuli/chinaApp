using Chiniseapp.Application.ReferenceMaterials;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Chiniseapp.Infrastructure.Persistence;
using Chiniseapp.Infrastructure.Entries;
using Chiniseapp.Domain.Entities;
using Chiniseapp.Domain.Enums;
using Chiniseapp.Domain.Rules;
using Chiniseapp.Application.Notifications;
using Chiniseapp.Application.Scoring;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Chiniseapp.Api.Controllers;

/// <summary>
/// Auxiliary/legacy dictionary-prep material shown to the editor for reference only —
/// never part of the public entry content.
/// </summary>
[ApiController]
[Route("entries/{entryId:int}/reference-material")]
[Authorize]
public class ReferenceMaterialController(IReferenceMaterialService referenceMaterialService, ChiniseDbContext db, INotificationService notifications, IScoringService scores) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ReferenceMaterialDetail>> Get(int entryId, CancellationToken ct)
    {
        var entry = await db.Entries.AsNoTracking().SingleOrDefaultAsync(e => e.Id == entryId, ct);
        if (entry is null || !EntryPermissionRules.CanView(User.GetEditorRole(), entry.Status)) return NotFound();
        var detail = await referenceMaterialService.GetForEntryAsync(entryId, ct);
        return detail is null ? NotFound() : Ok(detail);
    }

    [HttpPut]
    [Authorize(Roles = AuthorizationPolicies.ContentEditorRoles)]
    public async Task<ActionResult<ReferenceMaterialDetail>> Save(int entryId, SaveReferenceMaterialRequest request, CancellationToken ct)
    {
        try
        {
            await using var transaction = await db.Database.BeginTransactionAsync(ct);
            await db.Database.ExecuteSqlInterpolatedAsync($"SELECT id FROM entries WHERE id = {entryId} FOR UPDATE", ct);
            var entry = await db.Entries.SingleOrDefaultAsync(e => e.Id == entryId, ct);
            if (entry is null) return NotFound();
            await db.Entry(entry).ReloadAsync(ct);
            if (!EntryPermissionRules.CanEditContent(User.GetEditorRole(), entry.Status)) return Forbid();
            var before = await referenceMaterialService.GetForEntryAsync(entryId, ct);
            if (before is null && string.IsNullOrEmpty(request.G1) && string.IsNullOrEmpty(request.G2) &&
                string.IsNullOrEmpty(request.G3) && string.IsNullOrEmpty(request.G4) && string.IsNullOrEmpty(request.G5))
                return Ok(new ReferenceMaterialDetail(entryId, "", "", "", "", "", "", entry.UpdatedAtUtc));
            if (before is not null && before.G1 == (request.G1 ?? "") && before.G2 == (request.G2 ?? "") &&
                before.G3 == (request.G3 ?? "") && before.G4 == (request.G4 ?? "") && before.G5 == (request.G5 ?? ""))
                return Ok(before);
            var segments = await db.Segments.AsNoTracking().Where(s => s.EntryId == entryId).ToListAsync(ct);
            var content = EntryTreeMapper.Read(segments);
            var forms = EntryTreeMapper.ReadForms(entry);
            var detail = await referenceMaterialService.SaveAsync(entryId, request, ct);
            db.AuditLogEntries.Add(new AuditLogEntry { EntityType = nameof(Entry), EntityId = entryId,
                PerformedByEditorId = User.GetEditorId(), PerformedAtUtc = DateTime.UtcNow, Action = AuditAction.ContentEdited,
                Notes = "Reference materials updated · 参考资料已更新",
                OldValue = JsonSerializer.Serialize(new { schemaVersion = 1, entry.Id, entry.Lemma, entry.Status, forms, content, reference = before }),
                NewValue = JsonSerializer.Serialize(new { schemaVersion = 1, entry.Id, entry.Lemma, entry.Status, forms, content, reference = detail }) });
            await scores.AwardForContentEditAsync(entry, User.GetEditorRole(), User.GetEditorId(), ct);
            await notifications.NotifyEntryChangedAsync(entry, User.GetEditorId(), nameof(AuditAction.ContentEdited), ct, "Reference materials updated · 参考资料已更新");
            entry.LastEditorEditorId = User.GetEditorId(); entry.UpdatedAtUtc = DateTime.UtcNow;
            await db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            return Ok(detail);
        }
        catch (ReferenceMaterialValidationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
