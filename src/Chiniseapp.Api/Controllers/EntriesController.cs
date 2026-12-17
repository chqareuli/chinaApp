using Chiniseapp.Application.Entries;
using Chiniseapp.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Chiniseapp.Api.Controllers;

[ApiController]
[Route("entries")]
[Authorize]
public class EntriesController(IEntryService entryService) : ControllerBase
{
    [HttpGet("all")]
    public async Task<ActionResult<PagedResult<EntrySummary>>> All(
        [FromQuery] int page = 1, [FromQuery] int pageSize = 25, [FromQuery] string? q = null,
        [FromQuery] EntryStatus? status = null, [FromQuery] int? editorId = null,
        [FromQuery] int? authorId = null, [FromQuery] bool excludeDrafts = false,
        [FromQuery] string sort = "UpdatedDesc", CancellationToken ct = default,
        [FromQuery] int? workEditorId = null, [FromQuery] string? scoreKind = null)
    {
        if (!string.IsNullOrWhiteSpace(q) && !EntryListQuery.CanSearchContent(q))
            return BadRequest(new { message = "Enter at least one Chinese character or two letters." });
        var filter = new EntryListFilter(page, pageSize, q, status, editorId, authorId, excludeDrafts, sort, workEditorId, scoreKind);
        return Ok(await entryService.GetFilteredListAsync(filter, User.GetEditorRole(), ct));
    }

    /// <summary>5.1 Main editor page list: all entries except new_entry.</summary>
    [HttpGet]
    public async Task<ActionResult<PagedResult<EntrySummary>>> List(
        [FromQuery] int page = 1, [FromQuery] int pageSize = 50, CancellationToken ct = default)
    {
        return Ok(await entryService.GetMainListAsync(page, pageSize, User.GetEditorRole(), ct));
    }

    /// <summary>5.2 Search dropdown: starts-with match, includes new_entry.</summary>
    [HttpGet("search")]
    public async Task<ActionResult<IReadOnlyList<EntrySummary>>> Search(
        [FromQuery] string q, [FromQuery] int limit = 20, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(q))
        {
            return Ok(Array.Empty<EntrySummary>());
        }

        return Ok(await entryService.SearchAsync(q, limit, User.GetEditorRole(), ct));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EntryDetail>> Get(int id, CancellationToken ct)
    {
        var entry = await entryService.GetAsync(id, User.GetEditorRole(), ct);
        return entry is null ? NotFound() : Ok(entry);
    }

    /// <summary>Minimum viable create: headword only (spec 9 — title is the only required field).</summary>
    [HttpPost]
    [Authorize(Roles = AuthorizationPolicies.EntryCreatorRoles)]
    public async Task<ActionResult<EntryDetail>> Create(CreateEntryRequest request, CancellationToken ct)
    {
        try
        {
            var entry = await entryService.CreateAsync(request, User.GetEditorId(), User.GetEditorRole(), ct);
            return CreatedAtAction(nameof(Get), new { id = entry.Id }, entry);
        }
        catch (EntryDuplicateTitleException ex)
        {
            return Conflict(new { code = "duplicate_title", message = ex.Message });
        }
        catch (EntryValidationException ex)
        {
            return BadRequest(new { message = ex.Message, issues = ex.Issues });
        }
        catch (EntryAccessDeniedException ex)
        {
            return Problem(detail: ex.Message, statusCode: StatusCodes.Status403Forbidden);
        }
    }

    /// <summary>
    /// Full-replace structured content save, gated to "Edit new_entry content" from the 11.1
    /// permissions matrix. Note: this is still a fixed role list, not status-aware — an entry
    /// that's moved past new_entry (via M5's status endpoint below) should really narrow who can
    /// edit it further (e.g. ka_editor should gain ka_review-only edit rights); that refinement
    /// isn't built yet and is a known gap, not an oversight.
    /// </summary>
    [HttpPut("{id:int}/content")]
    [Authorize(Roles = AuthorizationPolicies.ContentEditorRoles)]
    public async Task<ActionResult<EntryDetail>> SaveContent(int id, SaveEntryContentRequest request, CancellationToken ct)
    {
        try
        {
            var entry = await entryService.SaveContentAsync(
                id, request, User.GetEditorId(), User.GetEditorRole(), ct);
            return Ok(entry);
        }
        catch (EntryConcurrencyException)
        {
            return Conflict(new { message = "This entry was modified by someone else since you loaded it. Reload and try again." });
        }
        catch (EntryDuplicateTitleException ex)
        {
            return Conflict(new { code = "duplicate_title", message = ex.Message });
        }
        catch (EntryValidationException ex)
        {
            return BadRequest(new { message = ex.Message, issues = ex.Issues });
        }
        catch (EntryAccessDeniedException ex)
        {
            return Problem(detail: ex.Message, statusCode: StatusCodes.Status403Forbidden);
        }
    }

    public record ChangeStatusRequest(string TargetStatus);

    /// <summary>
    /// Status transition, gated by the resolved role x status table
    /// (Domain.Rules.StatusTransitionRules) rather than a static role list —
    /// permission genuinely depends on the entry's current status.
    /// </summary>
    [HttpPost("{id:int}/status")]
    public async Task<ActionResult<EntryDetail>> ChangeStatus(int id, ChangeStatusRequest request, CancellationToken ct)
    {
        if (!Enum.TryParse<EntryStatus>(request.TargetStatus, out var targetStatus))
        {
            return BadRequest(new { message = $"Unknown status '{request.TargetStatus}'." });
        }

        try
        {
            var entry = await entryService.ChangeStatusAsync(id, targetStatus, User.GetEditorId(), ct);
            return Ok(entry);
        }
        catch (EntryStatusTransitionForbiddenException ex)
        {
            return Problem(detail: ex.Message, statusCode: StatusCodes.Status403Forbidden);
        }
        catch (EntryValidationException ex)
        {
            return BadRequest(new { message = ex.Message, issues = ex.Issues });
        }
    }
}
