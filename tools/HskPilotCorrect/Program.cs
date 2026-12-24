using System.Text.Encodings.Web;
using System.Text.Json;
using System.Xml.Linq;
using Chiniseapp.Application.Entries;
using Chiniseapp.Application.Legacy;
using Chiniseapp.Domain.Entities;
using Chiniseapp.Domain.Enums;
using Chiniseapp.Infrastructure;
using Chiniseapp.Infrastructure.Entries;
using Chiniseapp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

// Re-parses the source snapshots of explicitly listed imported entries with the current parser and
// replaces their content in place. Entry IDs, status and authors are kept; every other row must stay
// identical. An entry edited, commented on or illustrated since its import is refused, never overwritten.
if (args.Length != 3 || args[0] != "--apply")
    throw new ArgumentException("Usage: HskPilotCorrect --apply manifest.json report.json (rehearse on a database copy first)");
var json = new JsonSerializerOptions(JsonSerializerDefaults.Web) { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
var plan = JsonSerializer.Deserialize<Plan>(await File.ReadAllTextAsync(args[1]), json)!;
if (plan.Entries.Count == 0 || plan.Entries.Select(e => e.Id).Distinct().Count() != plan.Entries.Count)
    throw new InvalidDataException("Manifest must list distinct entries");

using var provider = new ServiceCollection().AddInfrastructure(new ConfigurationBuilder().AddEnvironmentVariables().Build()).BuildServiceProvider();
await using var scope = provider.CreateAsyncScope();
var db = scope.ServiceProvider.GetRequiredService<ChiniseDbContext>();
var service = scope.ServiceProvider.GetRequiredService<IEntryService>();
await using var tx = await db.Database.BeginTransactionAsync();
await db.Database.ExecuteSqlRawAsync("SELECT pg_advisory_xact_lock(712403120)");
await db.Database.ExecuteSqlRawAsync("LOCK TABLE entries, segments, comments, media_assets IN SHARE ROW EXCLUSIVE MODE");
if (await db.AuditLogEntries.AnyAsync(a => a.EntityType == "LegacyHskCorrection" && a.Notes == plan.Batch))
    throw new InvalidDataException("Batch already applied");
if (!await db.Editors.AnyAsync(e => e.Id == 1 && e.IsActive && e.Role == EditorRole.SuperAdmin))
    throw new InvalidDataException("Expected active editor 1");

var ids = plan.Entries.Select(e => e.Id).ToList();
var others = await Others();
var titles = await db.Entries.AsNoTracking().Select(e => new { e.Id, e.Lemma }).ToListAsync();
var report = new List<object>();
var unresolved = new List<object>();
foreach (var item in plan.Entries)
{
    var entry = await db.Entries.SingleOrDefaultAsync(e => e.Id == item.Id && e.Lemma == item.Lemma)
        ?? throw new InvalidDataException($"Entry {item.Id} {item.Lemma} not found");
    var audit = await db.AuditLogEntries.AsNoTracking().SingleAsync(a => a.EntityType == "LegacyHskPilot" && a.EntityId == item.Id && a.Notes == plan.ImportBatch);
    using var snapshot = JsonDocument.Parse(audit.NewValue!);
    var source = snapshot.RootElement.GetProperty("source").Deserialize<LegacyArticle>(json)!;
    if (source.SourceId != item.SourceId) throw new InvalidDataException("Source identity mismatch: " + item.Lemma);

    var existing = await db.Segments.Where(s => s.EntryId == item.Id).ToListAsync();
    var before = EntryTreeMapper.Read(existing);
    var formsBefore = EntryTreeMapper.ReadForms(entry);
    if (entry.Status != EntryStatus.ZhReview || entry.UpdatedAtUtc != audit.PerformedAtUtc ||
        !Same(before, snapshot.RootElement.GetProperty("content")) || !Same(formsBefore, snapshot.RootElement.GetProperty("forms")) ||
        await db.Comments.AnyAsync(c => c.EntryId == item.Id) || await db.MediaAssets.AnyAsync(m => m.EntryId == item.Id))
        throw new InvalidDataException("Entry changed since import; review by hand: " + item.Lemma);

    var parsed = LegacySemanticParser.Parse(source, true);
    var tree = parsed.ProposedContent ?? throw new InvalidDataException("Parser blocked: " + item.Lemma);
    // Merge equivalent pronunciations as the importer does, retaining existing form identities.
    var pinyins = new List<FormItemDto>(); var orders = new Dictionary<int, int>();
    foreach (var form in tree.Pinyins ?? [])
    {
        var index = pinyins.FindIndex(f => Equivalent(f.Value, form.Value));
        if (index < 0) { index = pinyins.Count; pinyins.Add(new(formsBefore.Pinyins.FirstOrDefault(f => Equivalent(f.Value, form.Value))?.Id, form.Value.Trim(), index)); }
        orders[form.Order] = index;
    }
    var complexForms = (tree.ComplexForms ?? []).Select(f => f with { Id = formsBefore.ComplexForms.FirstOrDefault(o => Equivalent(o.Value, f.Value))?.Id }).ToList();
    CrossReferenceDto Resolve(CrossReferenceDto r) => r with { Targets = r.Targets.Select(t =>
    {
        var target = titles.SingleOrDefault(e => e.Lemma == t.Target);
        if (target is null) unresolved.Add(new { from = item.Lemma, target = t.Target });
        return t with { TargetEntryId = target?.Id, TargetEntryLemma = target?.Lemma };
    }).ToList() };
    List<CrossReferenceDto> References(List<CrossReferenceDto> r) => r.Select(Resolve).ToList();
    SenseDto Sense(SenseDto s) => s with { CrossReferences = References(s.CrossReferences),
        Examples = s.Examples.Select(e => e with { CrossReferences = References(e.CrossReferences) }).ToList() };
    GramGroupDto Group(GramGroupDto g) => g with { CrossReferences = References(g.CrossReferences), Senses = g.Senses.Select(Sense).ToList() };
    tree = tree with
    {
        CrossReferences = References(tree.CrossReferences), GramGroups = tree.GramGroups.Select(Group).ToList(), Senses = tree.Senses.Select(Sense).ToList(),
        Homonyms = tree.Homonyms.Select(h => h with
        {
            PinyinOrder = h.PinyinOrder is int order ? orders[order] : null, PinyinOrders = h.PinyinOrders.Select(o => orders[o]).Distinct().ToList(),
            CrossReferences = References(h.CrossReferences), GramGroups = h.GramGroups?.Select(Group).ToList(), DirectSenses = h.DirectSenses.Select(Sense).ToList()
        }).ToList()
    };

    entry.UpdatedAtUtc = DateTime.UtcNow; entry.LastEditorEditorId = 1;
    EntryTreeMapper.SaveForms(entry, pinyins, complexForms);
    tree = EntryTreeMapper.LinkPronunciations(tree, EntryTreeMapper.ReadForms(entry));
    var mapper = new EntryTreeMapper(entry.Id, [], entry.UpdatedAtUtc); mapper.Apply(tree);
    db.Segments.AddRange(mapper.Nodes);
    db.Segments.RemoveRange(existing);
    await db.SaveChangesAsync();

    var after = EntryTreeMapper.Read(await db.Segments.AsNoTracking().Where(s => s.EntryId == entry.Id).ToListAsync());
    var (linesBefore, linesAfter) = (Lines(before, formsBefore), Lines(after, EntryTreeMapper.ReadForms(entry)));
    if (linesBefore.SequenceEqual(linesAfter)) throw new InvalidDataException("Nothing to correct in " + item.Lemma);
    db.AuditLogEntries.Add(new() { EntityType = "LegacyHskCorrection", EntityId = entry.Id, Action = AuditAction.ContentEdited, PerformedByEditorId = 1,
        PerformedAtUtc = entry.UpdatedAtUtc, Notes = plan.Batch,
        OldValue = JsonSerializer.Serialize(new { schemaVersion = 1, forms = formsBefore, content = before }, json),
        NewValue = JsonSerializer.Serialize(new { schemaVersion = 1, forms = EntryTreeMapper.ReadForms(entry), content = after, issues = parsed.Issues }, json) });
    report.Add(new { item.Id, item.SourceId, item.Lemma, before = linesBefore, after = linesAfter, issues = parsed.Issues.Select(i => i.Code) });
}
await db.SaveChangesAsync();
if (await Others() != others) throw new InvalidDataException("Unrelated data changed");
var details = new List<EntryDetail>();
foreach (var id in ids) details.Add((await service.GetAsync(id, EditorRole.SuperAdmin))!);
_ = details.Select(d => JsonSerializer.Serialize(EntryExportSerializer.DictionaryContent(d, []), json)).ToList();
_ = XDocument.Parse(EntryExportSerializer.Xml(details, []));
await File.WriteAllTextAsync(args[2], JsonSerializer.Serialize(new { plan.Batch, total = report.Count, entries = report, unresolved }, json));
await tx.CommitAsync();
Console.WriteLine($"HSK_CORRECTION_SUCCESS total={report.Count}");

static bool Equivalent(string a, string b) => string.Equals(a.Trim().Normalize(), b.Trim().Normalize(), StringComparison.OrdinalIgnoreCase);
bool Same<T>(T value, JsonElement saved) => JsonElement.DeepEquals(JsonSerializer.SerializeToElement(value, json), saved);
// Digest of every row this run must not touch.
Task<string> Others() => db.Database.SqlQueryRaw<string>("""
    SELECT concat_ws('/',
      (SELECT md5(string_agg(md5(e::text), '' ORDER BY id)) FROM entries e WHERE NOT id = ANY({0})),
      (SELECT md5(string_agg(md5(s::text), '' ORDER BY id)) FROM segments s WHERE NOT entry_id = ANY({0})),
      (SELECT md5(string_agg(md5(r::text), '' ORDER BY id)) FROM reference_materials r),
      (SELECT count(*) FROM comments), (SELECT count(*) FROM score_entries), (SELECT count(*) FROM media_assets)) AS "Value"
    """, ids.ToArray()).SingleAsync();

static List<string> Lines(SaveEntryContentRequest tree, LexicalForms forms)
{
    var lines = new List<string> { "pinyin: " + string.Join("; ", forms.Pinyins.Select(p => p.Value)) };
    void Notes(string at, List<MarkerDto> markers, List<CrossReferenceDto> references)
    {
        foreach (var m in markers) lines.Add($"{at} marker {m.Value}");
        foreach (var r in references) lines.Add($"{at} link {r.Type} → {string.Join(" | ", r.Targets.Select(t => t.Target + (t.TargetEntryId is null ? "" : $" #{t.TargetEntryId}")))}");
    }
    void Senses(string at, List<SenseDto> senses)
    {
        foreach (var s in senses)
        {
            var here = $"{at}/{s.Number}"; lines.Add($"{here} def: {s.Definition}"); Notes(here, s.Markers, s.CrossReferences);
            foreach (var e in s.Examples) { lines.Add($"{here} ex: {e.Zh} ⇒ {e.Ka}"); Notes(here + " ex", e.Markers, e.CrossReferences); }
        }
    }
    void Groups(string at, List<GramGroupDto> groups)
    {
        foreach (var g in groups) { var here = $"{at}/{g.Number}{g.Pos}"; lines.Add(here); Notes(here, g.Markers, g.CrossReferences); Senses(here, g.Senses); }
    }
    Notes("", tree.Markers, tree.CrossReferences); Groups("", tree.GramGroups); Senses("", tree.Senses);
    foreach (var (h, i) in tree.Homonyms.Select((h, i) => (h, i)))
    {
        var here = $"H{i + 1}"; lines.Add($"{here} {h.Text}"); Notes(here, h.Markers, h.CrossReferences); Groups(here, h.GramGroups ?? []); Senses(here, h.DirectSenses);
    }
    return lines;
}
record Plan(string Batch, string ImportBatch, List<Item> Entries);
record Item(int Id, string SourceId, string Lemma);
