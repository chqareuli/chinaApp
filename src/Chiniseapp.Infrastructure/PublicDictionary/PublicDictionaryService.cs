using Chiniseapp.Application.PublicDictionary;
using Chiniseapp.Domain.Entities;
using Chiniseapp.Domain.Enums;
using Chiniseapp.Domain.Rules;
using Chiniseapp.Infrastructure.Entries;
using Chiniseapp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Chiniseapp.Infrastructure.PublicDictionary;

public class PublicDictionaryService(ChiniseDbContext db) : IPublicDictionaryService
{
    private const int MaxQueryLength = 100;

    // Readable article text only; marker codes and link targets are not search content.
    private static readonly SegmentType[] TextSegments =
        [SegmentType.Homonym, SegmentType.Definition, SegmentType.ZhSegment, SegmentType.KaSegment];

    private IQueryable<Entry> PublishedEntries =>
        db.Entries.AsNoTracking().Where(entry => entry.Status == EntryStatus.Published);

    public async Task<IReadOnlyList<PublicDictionarySearchItem>> SearchAsync(
        string query, PublicSearchMode mode, int limit, CancellationToken ct = default)
    {
        var term = query.Trim();
        if (term.Length is 0 or > MaxQueryLength)
        {
            return [];
        }

        limit = Math.Clamp(limit, 1, 50);
        var prefix = mode == PublicSearchMode.Word ? string.Empty : "%";
        var pattern = prefix + EscapeLikePattern(term) + "%";
        var titlePattern = prefix + EscapeLikePattern(TitleNormalizer.Normalize(term)) + "%";

        // Additional pronunciations and traditional forms live in the lexical_forms jsonb column.
        var formMatches = await db.Database.SqlQuery<int>($"""
            SELECT DISTINCT e.id AS "Value"
            FROM entries e
            CROSS JOIN LATERAL jsonb_path_query(e.lexical_forms, '$.*[*]') AS form(item)
            WHERE e.status = 'published' AND form.item ->> 'value' ILIKE {pattern}
            """).ToListAsync(ct);

        if (mode == PublicSearchMode.Word)
        {
            var words = await PublishedEntries
                .Where(entry =>
                    EF.Functions.ILike(entry.SearchNormalizedTitle, titlePattern, "\\") ||
                    (entry.Pinyin != null && EF.Functions.ILike(entry.Pinyin, pattern, "\\")) ||
                    formMatches.Contains(entry.Id))
                .OrderBy(entry => entry.Lemma.Length)
                .ThenBy(entry => entry.Lemma)
                .ThenBy(entry => entry.Id)
                .Take(limit)
                .ToListAsync(ct);
            return words.Select(entry => ToSearchItem(entry, string.Empty)).ToList();
        }

        var matches = await PublishedEntries
            .Where(entry =>
                EF.Functions.ILike(entry.SearchNormalizedTitle, titlePattern, "\\") ||
                (entry.Pinyin != null && EF.Functions.ILike(entry.Pinyin, pattern, "\\")) ||
                formMatches.Contains(entry.Id) ||
                db.Segments.Any(segment =>
                    segment.EntryId == entry.Id &&
                    TextSegments.Contains(segment.SegmentType) &&
                    segment.Value != null &&
                    EF.Functions.ILike(segment.Value, pattern, "\\")))
            .OrderByDescending(entry => entry.UpdatedAtUtc)
            .ThenBy(entry => entry.Id)
            .Take(limit)
            .ToListAsync(ct);

        var ids = matches.Select(entry => entry.Id).ToList();
        var values = await db.Segments
            .AsNoTracking()
            .Where(segment =>
                ids.Contains(segment.EntryId) &&
                TextSegments.Contains(segment.SegmentType) &&
                segment.Value != null &&
                EF.Functions.ILike(segment.Value, pattern, "\\"))
            .OrderBy(segment => segment.Id)
            .Select(segment => new { segment.EntryId, segment.Value })
            .ToListAsync(ct);
        var snippets = values
            .GroupBy(item => item.EntryId)
            .ToDictionary(group => group.Key, group => BuildSnippet(group.First().Value!, term));

        return matches
            .Select(entry => ToSearchItem(entry, snippets.GetValueOrDefault(entry.Id, string.Empty)))
            .ToList();
    }

    public async Task<PublicDictionaryEntry?> GetEntryAsync(int id, CancellationToken ct = default)
    {
        var entry = await PublishedEntries.FirstOrDefaultAsync(item => item.Id == id, ct);
        if (entry is null)
        {
            return null;
        }

        var tree = EntryTreeMapper.Read(
            await db.Segments.AsNoTracking().Where(segment => segment.EntryId == id).ToListAsync(ct));
        var linkedIds = PublicEntryMapper.LinkedEntryIds(tree).ToList();
        var publishedLemmas = await PublishedEntries
            .Where(item => linkedIds.Contains(item.Id))
            .ToDictionaryAsync(item => item.Id, item => item.Lemma, ct);
        var labels = (await db.ControlledVocabularies.AsNoTracking().ToListAsync(ct))
            .ToDictionary(item => (item.Category.ToString(), item.Code), item => item.DisplayZh);

        return PublicEntryMapper.Map(entry, tree, publishedLemmas, labels);
    }

    public async Task<PublicDictionaryStats> GetStatsAsync(CancellationToken ct = default) =>
        new(await PublishedEntries.CountAsync(ct));

    private static PublicDictionarySearchItem ToSearchItem(Entry entry, string snippet) =>
        new(entry.Id, entry.Lemma, entry.Pinyin, snippet);

    private static string BuildSnippet(string value, string term)
    {
        const int maxLength = 180;
        if (value.Length <= maxLength)
        {
            return value;
        }

        var index = value.IndexOf(term, StringComparison.OrdinalIgnoreCase);
        var start = Math.Min(Math.Max(0, index - 65), value.Length - maxLength);
        var snippet = value.Substring(start, maxLength).Trim();
        return $"{(start > 0 ? "…" : string.Empty)}{snippet}{(start + maxLength < value.Length ? "…" : string.Empty)}";
    }

    private static string EscapeLikePattern(string value) =>
        value.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
}
