using System.Text.Json;
using Chiniseapp.Application.Entries;
using Chiniseapp.Application.Notifications;
using Chiniseapp.Application.Scoring;
using Chiniseapp.Domain.Entities;
using Chiniseapp.Domain.Enums;
using Chiniseapp.Domain.Rules;
using Chiniseapp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Chiniseapp.Infrastructure.Entries;

public class EntryService(ChiniseDbContext db, IScoringService scoringService, INotificationService notificationService) : IEntryService
{
    private async Task EnsureUniqueTitle(string title, int exceptId, CancellationToken ct)
    {
        if (await db.Database.SqlQuery<int>($"SELECT id AS \"Value\" FROM entries WHERE entry_title_key(lemma) = entry_title_key({title}) AND id <> {exceptId}").AnyAsync(ct))
            throw new EntryDuplicateTitleException();
    }
    private static bool IsDuplicateTitle(DbUpdateException error) =>
        error.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "uq_entries_title" or "uq_entries_lemma_title" };
    public async Task<IReadOnlyList<VocabularyListItem>> GetVocabulariesAsync(CancellationToken ct = default)
    {
        var items = await db.ControlledVocabularies.AsNoTracking().Where(v => v.IsActive)
            .OrderBy(v => v.Category).ThenBy(v => v.SortOrder).ThenBy(v => v.Id).ToListAsync(ct);
        return items.Select(v => new VocabularyListItem(v.Id, v.Category.ToString().ToLowerInvariant(),
            v.Code, v.DisplayZh, v.SortOrder)).ToList();
    }

    public async Task<PagedResult<EntrySummary>> GetFilteredListAsync(
        EntryListFilter filter, EditorRole currentEditorRole, CancellationToken ct = default)
    {
        var page = Math.Max(1, filter.Page);
        var pageSize = Math.Clamp(filter.PageSize, 1, 200);
        var query = EntryListQuery.Filter(db.Entries.AsNoTracking(), db.Segments, filter, currentEditorRole);
        if(filter.WorkEditorId is { } workEditor)
        {
            if(filter.ScoreKind is "main" or "additional")
            {
                var type=filter.ScoreKind=="main"?ScoreType.Main:ScoreType.Additional;
                query=query.Where(e=>e.Status!=EntryStatus.Archived && db.ScoreEntries.Any(s=>s.EntryId==e.Id && s.EditorId==workEditor && s.ScoreType==type));
            }
            else query=EditorWorkQuery.ForEditor(query,db.ScoreEntries,db.AuditLogEntries,db.Comments,workEditor);
        }
        var total = await query.CountAsync(ct);
        var entries = await EntryListQuery.Sort(query, filter.Sort)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        var names = await LoadDisplayNamesAsync(entries, ct);
        return new PagedResult<EntrySummary>(entries.Select(e => ToSummary(e, names)).ToList(), total, page, pageSize);
    }

    public async Task<EntryDetail> CreateAsync(
        CreateEntryRequest request, int currentEditorId, EditorRole currentEditorRole, CancellationToken ct = default)
    {
        if (!EntryPermissionRules.CanCreate(currentEditorRole))
        {
            throw new EntryAccessDeniedException("Your role cannot create entries.");
        }

        var lemma = NormalizeLemma(request.Lemma);
        await EnsureUniqueTitle(lemma, 0, ct);

        var now = DateTime.UtcNow;
        var entry = new Entry
        {
            Lemma = lemma,
            Pinyin = NormalizePinyin(request.Pinyin),
            Status = EntryStatus.NewEntry,
            StatusPriority = EntryStatusPriority.For(EntryStatus.NewEntry),
            CreatedByEditorId = currentEditorId,
            LastEditorEditorId = currentEditorId,
            CreatedAtUtc = now,
            UpdatedAtUtc = now,
            SearchNormalizedTitle = TitleNormalizer.Normalize(lemma),
        };

        EntryTreeMapper.SaveForms(entry,
            request.Pinyins?.Select((value, i) => new FormItemDto(null, value, i)).ToList(), null);
        db.Entries.Add(entry);
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateException error) when (IsDuplicateTitle(error)) { throw new EntryDuplicateTitleException(); }

        await scoringService.AwardForCreationAsync(entry, currentEditorRole, currentEditorId, ct);
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return await BuildDetailAsync(entry, [], currentEditorRole, ct);
    }

    public async Task<EntryDetail?> GetAsync(int id, EditorRole currentEditorRole, CancellationToken ct = default)
    {
        var entry = await db.Entries.FindAsync([id], ct);
        if (entry is null)
        {
            return null;
        }

        if (!EntryPermissionRules.CanView(currentEditorRole, entry.Status))
        {
            return null;
        }

        var homonyms = await LoadHomonymsAsync(id, ct);
        return await BuildDetailAsync(entry, homonyms, currentEditorRole, ct);
    }

    public async Task<EntryDetail> SaveContentAsync(
        int id, SaveEntryContentRequest request, int currentEditorId, EditorRole currentEditorRole, CancellationToken ct = default)
    {

        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT id FROM entries WHERE id = {id} FOR UPDATE", ct);
        var entry = await db.Entries.FindAsync([id], ct)
            ?? throw new EntryValidationException($"Entry {id} does not exist.");
        await db.Entry(entry).ReloadAsync(ct);

        if (!EntryPermissionRules.CanEditContent(currentEditorRole, entry.Status))
        {
            throw new EntryAccessDeniedException("Your role cannot edit this entry in its current status.");
        }

        // The xmin shadow property drives EF Core's optimistic-concurrency
        // check: setting OriginalValue makes the generated UPDATE include
        // "WHERE xmin = <what the client last read>", so a concurrent save
        // since then makes this UPDATE affect 0 rows and throw below.
        db.Entry(entry).Property<uint>("xmin").OriginalValue = request.RowVersion;
        if (db.Entry(entry).Property<uint>("xmin").CurrentValue != request.RowVersion)
            throw new EntryConcurrencyException();

        var existing = await db.Segments.Where(s => s.EntryId == id).ToListAsync(ct);
        var reference = await db.ReferenceMaterials.AsNoTracking().Where(r => r.EntryId == id)
            .Select(r => new { r.G1, r.G2, r.G3, r.G4, r.G5, r.OriginalRawReferenceMaterial }).FirstOrDefaultAsync(ct);
        var media = await db.MediaAssets.AsNoTracking().Where(m => m.EntryId == id)
            .Select(m => new { m.Id, m.InsertedIntoSegmentId, m.Placement, m.OriginalFilename, m.StorageUrl }).ToListAsync(ct);
        string Snapshot(IReadOnlyList<Segment> segments) => JsonSerializer.Serialize(new
        {
            schemaVersion = 1, entry.Id, entry.Lemma, entry.Status,
            forms = EntryTreeMapper.ReadForms(entry), content = EntryTreeMapper.Read(segments), reference, media
        });
        var previousSnapshot = Snapshot(existing);

        if (request.Lemma is not null)
        {
            var title = NormalizeLemma(request.Lemma);
            if (title != entry.Lemma) await EnsureUniqueTitle(title, id, ct);
            entry.Lemma = title;
            entry.SearchNormalizedTitle = TitleNormalizer.Normalize(entry.Lemma);
        }

        if (request.Pinyin is not null)
        {
            entry.Pinyin = NormalizePinyin(request.Pinyin);
        }

        EntryTreeMapper.SaveForms(entry, request.Pinyins ?? (request.Pinyin is not null
            ? (string.IsNullOrWhiteSpace(request.Pinyin) ? [] : [new FormItemDto(null, request.Pinyin, 0)]) : null), request.ComplexForms);
        request = EntryTreeMapper.LinkPronunciations(request, EntryTreeMapper.ReadForms(entry));
        var duplicatePosIssues = EntryPublicationValidator.DuplicatePosIssues(request);
        if (duplicatePosIssues.Count > 0)
            throw new EntryValidationException(EntryValidationMessages.DuplicatePos) { Issues = duplicatePosIssues };
        if (request.Homonyms.Count == 1 && entry.Status != EntryStatus.NewEntry)
            throw new EntryValidationException(EntryValidationMessages.SingleHomographSaveBlocked) {
                Issues = [new("H1", EntryValidationMessages.SingleHomograph)] };
        var savedTree = EntryTreeMapper.Read(existing);
        // A client that does not know the note field sends none; that must not erase the note.
        request = request with { Note = request.Note is null ? savedTree.Note
            : string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim() };
        string Canonical(SaveEntryContentRequest value) => JsonSerializer.Serialize(value with {
            Lemma = null, Pinyin = null, RowVersion = 0, Pinyins = null, ComplexForms = null,
            Homonyms = value.Homonyms.Select(h => h with { Senses = null }).ToList() });
        using var beforeDocument = JsonDocument.Parse(previousSnapshot);
        var sameTitle = beforeDocument.RootElement.GetProperty("Lemma").GetString() == entry.Lemma;
        var sameForms = beforeDocument.RootElement.GetProperty("forms").GetRawText() == JsonSerializer.Serialize(EntryTreeMapper.ReadForms(entry));
        if (sameTitle && sameForms && Canonical(request) == Canonical(savedTree))
        {
            await transaction.CommitAsync(ct);
            return await BuildDetailAsync(entry, await LoadHomonymsAsync(id, ct), currentEditorRole, ct);
        }
        entry.LastEditorEditorId = currentEditorId;
        entry.UpdatedAtUtc = DateTime.UtcNow;
        var mapper = new EntryTreeMapper(id, existing, entry.UpdatedAtUtc);
        mapper.Apply(request);
        db.Segments.AddRange(mapper.Nodes.Where(s => s.Id == 0));

        // Persist moves before removing old ancestors, keeping retained nodes and comments intact.
        // Both phases share the concurrency-checked entry update's transaction.
        try
        {
            // Media insertion uses the same entry lock, so a concurrent upload cannot
            // target a segment between this check and the eventual DELETE.
            await db.Database.ExecuteSqlInterpolatedAsync($"SELECT id FROM entries WHERE id = {id} FOR UPDATE", ct);
            var linkedMedia = await db.MediaAssets.AsNoTracking().Where(m => m.EntryId == id).ToListAsync(ct);
            EntryMediaRules.EnsureSegmentsCanBeRemoved(id, mapper.Removed.Select(s => s.Id).ToHashSet(), linkedMedia);
            var audit = new AuditLogEntry
            {
                EntityType = nameof(Entry),
                EntityId = entry.Id,
                Action = AuditAction.ContentEdited,
                PerformedByEditorId = currentEditorId,
                PerformedAtUtc = entry.UpdatedAtUtc,
                OldValue = previousSnapshot,
            };
            db.AuditLogEntries.Add(audit);

            await scoringService.AwardForContentEditAsync(entry, currentEditorRole, currentEditorId, ct);
            await notificationService.NotifyEntryChangedAsync(entry, currentEditorId, nameof(AuditAction.ContentEdited), ct);

            await db.SaveChangesAsync(ct);
            db.Segments.RemoveRange(mapper.Removed);
            audit.NewValue = Snapshot(mapper.Nodes);
            await db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }
        catch (DbUpdateException error) when (IsDuplicateTitle(error))
        {
            await transaction.RollbackAsync(ct);
            throw new EntryDuplicateTitleException();
        }
        catch (DbUpdateConcurrencyException)
        {
            await transaction.RollbackAsync(ct);
            throw new EntryConcurrencyException();
        }

        return await BuildDetailAsync(entry, await LoadHomonymsAsync(id, ct), currentEditorRole, ct);
    }

    public async Task<EntryDetail> ChangeStatusAsync(int id, EntryStatus targetStatus, int currentEditorId, CancellationToken ct = default)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT id FROM entries WHERE id = {id} FOR UPDATE", ct);
        var entry = await db.Entries.FindAsync([id], ct)
            ?? throw new EntryValidationException($"Entry {id} does not exist.");
        await db.Entry(entry).ReloadAsync(ct);

        var actor = await db.Editors.FindAsync([currentEditorId], ct)
            ?? throw new EntryValidationException("Current editor not found.");

        var previousStatus = entry.Status;
        if (previousStatus == targetStatus)
        {
            throw new EntryValidationException("Entry is already in that status.");
        }

        if (!StatusTransitionRules.CanTransition(actor.Role, previousStatus, targetStatus))
        {
            throw new EntryStatusTransitionForbiddenException(previousStatus.ToString(), targetStatus.ToString());
        }

        if (targetStatus is not (EntryStatus.NewEntry or EntryStatus.Archived))
        {
            NormalizeLemma(entry.Lemma);
            await EnsureUniqueTitle(entry.Lemma, id, ct);
            var tree = EntryTreeMapper.Read(await db.Segments.AsNoTracking().Where(s => s.EntryId == id).ToListAsync(ct));
            var issues = await StructureIssuesAsync(tree, EntryTreeMapper.ReadForms(entry), ct);
            if (issues.Count > 0) throw new EntryValidationException(EntryValidationMessages.StageBlocked) { Issues = issues };
        }
        if (previousStatus == EntryStatus.NewEntry && targetStatus != EntryStatus.Archived && entry.MainAuthorEditorId is null)
            entry.MainAuthorEditorId = currentEditorId;

        var versionContent = EntryTreeMapper.Read(await db.Segments.AsNoTracking().Where(s => s.EntryId == id).ToListAsync(ct));
        var versionForms = EntryTreeMapper.ReadForms(entry);
        entry.Status = targetStatus;
        entry.StatusPriority = EntryStatusPriority.For(targetStatus);
        entry.LastEditorEditorId = currentEditorId;
        entry.UpdatedAtUtc = DateTime.UtcNow;

        db.AuditLogEntries.Add(new AuditLogEntry
        {
            EntityType = nameof(Entry),
            EntityId = entry.Id,
            Action = AuditAction.StatusChanged,
            PerformedByEditorId = currentEditorId,
            PerformedAtUtc = entry.UpdatedAtUtc,
            OldValue = JsonSerializer.Serialize(new { schemaVersion = 1, status = previousStatus.ToString(), entry.Id, entry.Lemma, forms = versionForms, content = versionContent }),
            NewValue = JsonSerializer.Serialize(new { schemaVersion = 1, status = targetStatus.ToString(), entry.Id, entry.Lemma, forms = versionForms, content = versionContent }),
        });

        await scoringService.AwardForStatusChangeAsync(entry, previousStatus, actor.Role, currentEditorId, ct);
        await notificationService.NotifyEntryChangedAsync(entry, currentEditorId, nameof(AuditAction.StatusChanged), ct, $"{previousStatus} → {targetStatus}");

        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        var homonyms = await LoadHomonymsAsync(id, ct);
        return await BuildDetailAsync(entry, homonyms, actor.Role, ct);
    }

    public async Task<PagedResult<EntrySummary>> GetMainListAsync(
        int page, int pageSize, EditorRole currentEditorRole, CancellationToken ct = default)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 200);

        // Matches Entries(status_priority, updated_at_utc) WHERE status <> 'new_entry'.
        var query = currentEditorRole == EditorRole.KaEditor
            ? db.Entries.Where(e => e.Status == EntryStatus.KaReview)
            : db.Entries.Where(e => e.Status != EntryStatus.NewEntry && e.Status != EntryStatus.Archived);

        var totalCount = await query.CountAsync(ct);
        var page1 = await query
            .OrderBy(e => e.StatusPriority)
            .ThenByDescending(e => e.UpdatedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var names = await LoadDisplayNamesAsync(page1, ct);
        var items = page1.Select(e => ToSummary(e, names)).ToList();
        return new PagedResult<EntrySummary>(items, totalCount, page, pageSize);
    }

    public async Task<IReadOnlyList<EntrySummary>> SearchAsync(
        string query, int limit, EditorRole currentEditorRole, CancellationToken ct = default)
    {
        limit = Math.Clamp(limit, 1, 100);
        var normalized = TitleNormalizer.Normalize(query.Trim());
        if (normalized.Length == 0)
        {
            return [];
        }

        // Matches Entries(search_normalized_title) with text_pattern_ops.
        // Includes new_entry (unlike the main list) per the 5.2 search algorithm.
        var entries = db.Entries.AsQueryable();

        var matches = await (EntryListQuery.TryGetEntryId(query, out var entryId)
                ? entries.Where(e => e.Id == entryId)
                : entries.Where(e => EF.Functions.Like(e.SearchNormalizedTitle, normalized + "%")))
            .OrderBy(e => e.Lemma.Length)
            .ThenBy(e => e.StatusPriority)
            .ThenByDescending(e => e.UpdatedAtUtc)
            .Take(limit)
            .ToListAsync(ct);

        var names = await LoadDisplayNamesAsync(matches, ct);
        return matches.Select(e => ToSummary(e, names)).ToList();
    }

    private static string NormalizeLemma(string? lemma)
    {
        var trimmed = lemma?.Trim();
        if (string.IsNullOrWhiteSpace(trimmed))
        {
            throw new EntryValidationException(EntryValidationMessages.Headword);
        }

        if (trimmed.Length > 255)
        {
            throw new EntryValidationException("Lemma must be 255 characters or fewer.");
        }

        return trimmed;
    }

    private static string? NormalizePinyin(string? pinyin) =>
        string.IsNullOrWhiteSpace(pinyin) ? null : pinyin.Trim();

    private async Task<List<HomonymDto>> LoadHomonymsAsync(int entryId, CancellationToken ct) =>
        EntryTreeMapper.Read(await db.Segments.AsNoTracking().Where(s => s.EntryId == entryId).ToListAsync(ct)).Homonyms;

    private async Task<EntryDetail> BuildDetailAsync(
        Entry entry, List<HomonymDto> homonyms, EditorRole currentEditorRole, CancellationToken ct)
    {
        string? mainAuthorName = null;
        if (entry.MainAuthorEditorId is int mainAuthorId)
        {
            mainAuthorName = await db.Editors
                .Where(e => e.Id == mainAuthorId)
                .Select(e => e.DisplayName)
                .FirstOrDefaultAsync(ct);
        }

        var lastEditorName = await db.Editors
            .Where(e => e.Id == entry.LastEditorEditorId)
            .Select(e => e.DisplayName)
            .FirstOrDefaultAsync(ct) ?? string.Empty;

        var rowVersion = db.Entry(entry).Property<uint>("xmin").CurrentValue;

        var tree = EntryTreeMapper.Read(await db.Segments.AsNoTracking().Where(s => s.EntryId == entry.Id).ToListAsync(ct));
        var forms = EntryTreeMapper.ReadForms(entry);
        tree = EntryTreeMapper.AssignSinglePronunciation(tree, forms);
        homonyms = tree.Homonyms;
        return new EntryDetail(
            entry.Id,
            entry.Lemma,
            entry.Pinyin,
            entry.Status.ToString(),
            mainAuthorName,
            lastEditorName,
            entry.CreatedAtUtc,
            entry.UpdatedAtUtc,
            rowVersion,
            homonyms,
            new EntryCapabilities(
                EntryPermissionRules.CanEditContent(currentEditorRole, entry.Status),
                Enum.GetValues<EntryStatus>()
                    .Where(target => StatusTransitionRules.CanTransition(currentEditorRole, entry.Status, target))
                    .Select(target => target.ToString())
                    .ToList()))
        {
            Pinyins = forms.Pinyins, ComplexForms = forms.ComplexForms,
            MainAuthorEditorId = entry.MainAuthorEditorId, LastEditorEditorId = entry.LastEditorEditorId,
            Note = tree.Note, Markers = tree.Markers, CrossReferences = tree.CrossReferences,
            GramGroups = tree.GramGroups, DirectPoses = tree.DirectPoses, Senses = tree.Senses,
            ValidationIssues = await StructureIssuesAsync(tree, forms, ct)
        };
    }

    private async Task<List<EntryValidationIssue>> StructureIssuesAsync(SaveEntryContentRequest tree, LexicalForms forms, CancellationToken ct)
    {
        var vocabulary = await db.ControlledVocabularies.AsNoTracking().Where(v => v.IsActive).ToListAsync(ct);
        IEnumerable<CrossReferenceDto> References()
        {
            foreach (var r in tree.CrossReferences) yield return r;
            foreach (var h in tree.Homonyms) foreach (var r in h.CrossReferences) yield return r;
            var groups = tree.GramGroups.Concat(tree.Homonyms.SelectMany(h => h.GramGroups ?? [])).ToList();
            foreach (var g in groups) foreach (var r in g.CrossReferences) yield return r;
            foreach (var p in tree.DirectPoses) foreach (var r in p.CrossReferences) yield return r;
            foreach (var s in tree.Senses.Concat(tree.Homonyms.SelectMany(h => h.DirectSenses))
                .Concat(groups.SelectMany(g => g.Senses)).Concat(tree.DirectPoses.SelectMany(p => p.Senses)))
                foreach (var r in s.CrossReferences) yield return r;
        }
        var ids = References().SelectMany(r => r.Targets.Count > 0 ? r.Targets.Select(t => t.TargetEntryId) : [r.TargetEntryId])
            .Where(id => id.HasValue).Select(id => id!.Value).Distinct().ToList();
        var targets = (await db.Entries.AsNoTracking().Where(e => ids.Contains(e.Id)).Select(e => e.Id).ToListAsync(ct)).ToHashSet();
        return EntryPublicationValidator.Issues(tree, forms,
            vocabulary.Where(v => v.Category == VocabularyCategory.Pos).Select(v => v.Code).ToHashSet(),
            vocabulary.Where(v => v.Category == VocabularyCategory.Style).Select(v => v.Code).ToHashSet(), targets);
    }

    private async Task<Dictionary<int, string>> LoadDisplayNamesAsync(List<Entry> entries, CancellationToken ct)
    {
        var editorIds = entries
            .Select(e => e.LastEditorEditorId)
            .Concat(entries.Where(e => e.MainAuthorEditorId.HasValue).Select(e => e.MainAuthorEditorId!.Value))
            .Distinct()
            .ToList();

        return await db.Editors
            .Where(e => editorIds.Contains(e.Id))
            .ToDictionaryAsync(e => e.Id, e => e.DisplayName, ct);
    }

    private static EntrySummary ToSummary(Entry entry, Dictionary<int, string> names) => new(
        entry.Id,
        entry.Lemma,
        entry.Pinyin,
        entry.Status.ToString(),
        entry.MainAuthorEditorId is int id && names.TryGetValue(id, out var mainName) ? mainName : null,
        names.GetValueOrDefault(entry.LastEditorEditorId, string.Empty),
        entry.UpdatedAtUtc) { MainAuthorEditorId = entry.MainAuthorEditorId, LastEditorEditorId = entry.LastEditorEditorId };
}
