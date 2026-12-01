using System.Text.Json;
using System.Text.Json.Nodes;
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

if (args.Length != 3 || args[0] is not ("--apply" or "--check"))
    throw new ArgumentException("Usage: LegacyRepair --check|--apply source.json report.json");
var json = new JsonSerializerOptions(JsonSerializerDefaults.Web) { WriteIndented = true };
var rows = JsonSerializer.Deserialize<List<LegacyArticle>>(await File.ReadAllTextAsync(args[1]), json)!;
using var services = new ServiceCollection().AddInfrastructure(new ConfigurationBuilder().AddEnvironmentVariables().Build()).BuildServiceProvider();
await using var scope = services.CreateAsyncScope();
var db = scope.ServiceProvider.GetRequiredService<ChiniseDbContext>();
await using var tx = await db.Database.BeginTransactionAsync();
await db.Database.ExecuteSqlRawAsync("SELECT pg_advisory_xact_lock(712403120)");
var outcomes = new List<object>();
var targetEntries = await db.Entries.AsNoTracking().Select(e => new { e.Id, e.Lemma }).ToListAsync();
var prepared = new List<(Entry Entry, SaveEntryContentRequest Tree, List<Segment> Nodes, string SourceId)>();
var conflicts = false;
foreach (var source in rows)
{
    var key = $"legacy-import:chinese-ge-116-203-24-175:{source.SourceId}";
    var audit = await db.AuditLogEntries.SingleOrDefaultAsync(a => a.EntityType == "LegacyImport" && a.Notes == key);
    if (audit is null) { outcomes.Add(new { source.Word, action = "not-imported" }); continue; }
    var entry = await db.Entries.SingleAsync(e => e.Id == audit.EntityId);
    await db.Database.ExecuteSqlInterpolatedAsync($"SELECT id FROM entries WHERE id={entry.Id} FOR UPDATE");
    await db.Entry(entry).ReloadAsync();
    var nodes = await db.Segments.Where(s => s.EntryId == entry.Id).ToListAsync();
    var current = EntryTreeMapper.Read(nodes);
    using var snapshot = JsonDocument.Parse(audit.NewValue!);
    var baseline = snapshot.RootElement.GetProperty("content").Deserialize<SaveEntryContentRequest>(json)!;
    var differences = new List<string>();
    var before = JsonSerializer.SerializeToNode(baseline, json)!;
    var after = JsonSerializer.SerializeToNode(current, json)!;
    Compare(before, after, "", differences);
    var parsed = LegacySemanticParser.Parse(source, true);
    if (differences.Count > 0 || parsed.ProposedContent is null)
    {
        conflicts = true;
        outcomes.Add(new { source.Word, entry.Id, action = "conflict", differences,
            issues = parsed.Issues });
        continue;
    }
    CrossReferenceDto Resolve(CrossReferenceDto reference) => reference with
    {
        Targets = reference.Targets.Select(t =>
        {
            var target = targetEntries.SingleOrDefault(e => e.Lemma == t.Target);
            return t with { TargetEntryId = target?.Id, TargetEntryLemma = target?.Lemma };
        }).ToList()
    };
    var tree = MapReferences(PreserveIdentities(parsed.ProposedContent!, current), Resolve);
    var oldForms = EntryTreeMapper.ReadForms(entry);
    List<FormItemDto> Forms(List<FormItemDto> wanted, List<FormItemDto> existing) => wanted.Select(f =>
        f with { Id = existing.SingleOrDefault(old => old.Value == f.Value)?.Id }).ToList();
    EntryTreeMapper.SaveForms(entry, Forms(tree.Pinyins ?? [], oldForms.Pinyins), Forms(tree.ComplexForms ?? [], oldForms.ComplexForms));
    tree = EntryTreeMapper.LinkPronunciations(tree, EntryTreeMapper.ReadForms(entry));
    var previewNodes = nodes.Select(n => new Segment { Id = n.Id, EntryId = n.EntryId,
        ParentSegmentId = n.ParentSegmentId, SegmentType = n.SegmentType, Value = n.Value,
        Attributes = n.Attributes, Content = n.Content, OrderIndex = n.OrderIndex, Number = n.Number,
        Placement = n.Placement, CreatedAtUtc = n.CreatedAtUtc, UpdatedAtUtc = n.UpdatedAtUtc }).ToList();
    var preview = new EntryTreeMapper(entry.Id, previewNodes, DateTime.UtcNow);
    preview.Apply(tree);
    EntryMediaRules.EnsureSegmentsCanBeRemoved(entry.Id, preview.Removed.Select(n => n.Id).ToHashSet(),
        await db.MediaAssets.Where(m => m.EntryId == entry.Id).ToListAsync());
    var removedIds = preview.Removed.Select(n => n.Id).ToList();
    if (await db.Comments.AnyAsync(c => c.EntryId == entry.Id && c.TargetSegmentId != null && removedIds.Contains(c.TargetSegmentId.Value)))
        throw new InvalidDataException($"Entry {entry.Id} has comments attached to a replaced segment; review its mapping first.");
    prepared.Add((entry, tree, nodes, source.SourceId));
    outcomes.Add(new { source.Word, entry.Id, action = "ready", homographs = tree.Homonyms.Count,
        senses = Senses(tree).Count(), examples = Senses(tree).Sum(s => s.Examples.Count) });
}
if (args[0] == "--apply" && !conflicts)
{
    foreach (var item in prepared)
    {
        var oldContent = EntryTreeMapper.Read(item.Nodes);
        var mapper = new EntryTreeMapper(item.Entry.Id, item.Nodes, DateTime.UtcNow);
        mapper.Apply(item.Tree);
        var media = await db.MediaAssets.Where(m => m.EntryId == item.Entry.Id).ToListAsync();
        EntryMediaRules.EnsureSegmentsCanBeRemoved(item.Entry.Id, mapper.Removed.Select(n => n.Id).ToHashSet(), media);
        db.Segments.AddRange(mapper.Nodes.Where(n => n.Id == 0));
        await db.SaveChangesAsync();
        db.Segments.RemoveRange(mapper.Removed);
        item.Entry.UpdatedAtUtc = DateTime.UtcNow;
        db.AuditLogEntries.Add(new AuditLogEntry { EntityType = nameof(Entry), EntityId = item.Entry.Id,
            Action = AuditAction.ContentEdited, PerformedByEditorId = 1, PerformedAtUtc = DateTime.UtcNow,
            Notes = $"Legacy parser correction 2026-11-10, source {item.SourceId}",
            OldValue = JsonSerializer.Serialize(new { schemaVersion = 1, content = oldContent }, json),
            NewValue = JsonSerializer.Serialize(new { schemaVersion = 1, item.Entry.Id, item.Entry.Lemma,
                item.Entry.Status, content = EntryTreeMapper.Read(mapper.Nodes), forms = EntryTreeMapper.ReadForms(item.Entry) }, json) });
        await db.SaveChangesAsync();
    }
    var manifestPath = Environment.GetEnvironmentVariable("LEGACY_MEDIA_MANIFEST");
    if (!string.IsNullOrWhiteSpace(manifestPath))
    {
        using var manifest = JsonDocument.Parse(await File.ReadAllTextAsync(manifestPath));
        var directory = Environment.GetEnvironmentVariable("LEGACY_MEDIA_DIRECTORY")
            ?? throw new InvalidOperationException("LEGACY_MEDIA_DIRECTORY is required.");
        foreach (var image in manifest.RootElement.EnumerateArray())
        {
            var name = image.GetProperty("name").GetString()!;
            var key = image.GetProperty("key").GetString()!;
            if (name is not ("太极图" or "十二生肖") || !Guid.TryParseExact(key, "N", out _))
                throw new InvalidDataException("Unexpected illustration.");
            var bytes = await File.ReadAllBytesAsync(Path.Combine(directory, key));
            if (bytes.Length < 8 || !bytes.AsSpan(0, 8).SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }) ||
                Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes)) != image.GetProperty("sha256").GetString())
                throw new InvalidDataException("Illustration checksum or PNG header failed.");
            var owner = name == "太极图" ? "太极" : "十二生肖";
            var entry = await db.Entries.SingleAsync(e => e.Lemma == owner);
            if (await db.MediaAssets.AnyAsync(m => m.EntryId == entry.Id && m.SafeStorageName == key)) continue;
            if (await db.MediaAssets.AnyAsync(m => m.EntryId == entry.Id && m.DisplayName == name))
                throw new InvalidDataException("A manually added illustration with the same name requires review.");
            var nodes = await db.Segments.Where(n => n.EntryId == entry.Id).ToListAsync();
            var target = name == "太极图"
                ? nodes.Single(n => n.SegmentType == SegmentType.Example && nodes.Any(c => c.ParentSegmentId == n.Id && c.SegmentType == SegmentType.ZhSegment && c.Value == name))
                : nodes.Where(n => n.SegmentType == SegmentType.Sense).OrderBy(n => n.OrderIndex).ThenBy(n => n.Id).First();
            var media = new MediaAsset { EntryId = entry.Id, InsertedIntoSegmentId = target.Id,
                OriginalFilename = name + ".png", DisplayName = name, SafeStorageName = key, FileType = MediaFileType.Image,
                MimeType = "image/png", Placement = (target.SegmentType == SegmentType.Example ? "example:" : "sense:") + target.Id,
                UploadedByEditorId = 1, UploadedAtUtc = DateTime.UtcNow };
            db.MediaAssets.Add(media);
            await db.SaveChangesAsync();
            media.StorageUrl = $"/media/{media.Id}/content";
            await db.SaveChangesAsync();
            outcomes.Add(new { owner, illustration = name, media.Id, targetId = target.Id });
        }
    }
}
if (args[0] == "--apply" && !conflicts)
{
    foreach (var item in prepared)
    {
        var saved = EntryTreeMapper.Read(await db.Segments.AsNoTracking().Where(n => n.EntryId == item.Entry.Id).ToListAsync());
        var forms = EntryTreeMapper.ReadForms(item.Entry);
        var detail = new EntryDetail(item.Entry.Id, item.Entry.Lemma, item.Entry.Pinyin, item.Entry.Status.ToString(),
            null, "Migration operator", item.Entry.CreatedAtUtc, item.Entry.UpdatedAtUtc, 0, saved.Homonyms, new(true, []))
        { Pinyins = forms.Pinyins, ComplexForms = forms.ComplexForms, Markers = saved.Markers,
            CrossReferences = saved.CrossReferences, GramGroups = saved.GramGroups, Senses = saved.Senses, DirectPoses = saved.DirectPoses };
        var media = await db.MediaAssets.AsNoTracking().Where(m => m.EntryId == item.Entry.Id).ToListAsync();
        _ = EntryExportSerializer.DictionaryContent(detail, media);
    }
}
await File.WriteAllTextAsync(args[2], JsonSerializer.Serialize(new { conflicts, mode = args[0], outcomes }, json));
if (args[0] == "--apply" && !conflicts) await tx.CommitAsync(); else await tx.RollbackAsync();
Console.WriteLine($"Prepared {prepared.Count}; conflicts={conflicts}; mode={args[0]}");
return conflicts ? 2 : 0;

static IEnumerable<SenseDto> Senses(SaveEntryContentRequest tree) => tree.Senses.Concat(tree.GramGroups.SelectMany(g => g.Senses))
    .Concat(tree.Homonyms.SelectMany(h => h.DirectSenses.Concat((h.GramGroups ?? []).SelectMany(g => g.Senses))));

static SaveEntryContentRequest MapReferences(SaveEntryContentRequest tree, Func<CrossReferenceDto, CrossReferenceDto> map)
{
    SenseDto Sense(SenseDto s) => s with { CrossReferences = s.CrossReferences.Select(map).ToList(),
        Examples = s.Examples.Select(e => e with { CrossReferences = e.CrossReferences.Select(map).ToList() }).ToList() };
    GramGroupDto Group(GramGroupDto g) => g with { CrossReferences = g.CrossReferences.Select(map).ToList(), Senses = g.Senses.Select(Sense).ToList() };
    return tree with { CrossReferences = tree.CrossReferences.Select(map).ToList(), Senses = tree.Senses.Select(Sense).ToList(),
        GramGroups = tree.GramGroups.Select(Group).ToList(), Homonyms = tree.Homonyms.Select(h => h with
        { CrossReferences = h.CrossReferences.Select(map).ToList(), GramGroups = h.GramGroups?.Select(Group).ToList(),
            DirectSenses = h.DirectSenses.Select(Sense).ToList() }).ToList() };
}

static void Compare(JsonNode? before, JsonNode? after, string path, List<string> differences)
{
    if (before is JsonObject a && after is JsonObject b)
    {
        foreach (var key in a.Select(p => p.Key).Union(b.Select(p => p.Key)))
        {
            if (key is "id" or "definitionId" or "posSegmentId" or "zhSegmentId" or "kaSegmentId") continue;
            Compare(a[key], b[key], path + "/" + key, differences);
        }
        return;
    }
    if (before is JsonArray aa && after is JsonArray bb && aa.Count == bb.Count)
    {
        for (var i = 0; i < aa.Count; i++) Compare(aa[i], bb[i], path + "/" + i, differences);
        return;
    }
    // The tester documented entering 0 into otherwise empty definition fields.
    if (path.EndsWith("/definition") && before?.ToString() == "" && after?.ToString() == "0") return;
    if (!JsonNode.DeepEquals(before, after)) differences.Add(path);
}

static SaveEntryContentRequest PreserveIdentities(SaveEntryContentRequest wanted, SaveEntryContentRequest current)
{
    SenseDto Sense(SenseDto s, SenseDto? old) => s with
    {
        Id = old?.Id, DefinitionId = old?.DefinitionId,
        Definition = s.Definition.Length == 0 && old?.Definition == "0" ? "0" : s.Definition,
        Examples = s.Examples.Select(e =>
        {
            var matches = (old?.Examples ?? []).Where(o => o.Zh.Replace("_", "") == e.Zh && o.Ka.Replace("_", "") == e.Ka).ToList();
            var previous = matches.Count == 1 ? matches[0] : null;
            return e with { Id = previous?.Id, ZhSegmentId = previous?.ZhSegmentId, KaSegmentId = previous?.KaSegmentId };
        }).ToList()
    };
    List<SenseDto> MapSenses(List<SenseDto> senses, List<SenseDto> old) => senses.Select((s, i) => Sense(s, old.ElementAtOrDefault(i))).ToList();
    List<GramGroupDto> Groups(List<GramGroupDto> groups, List<GramGroupDto> old) => groups.Select((g, i) =>
        g with { Id = old.ElementAtOrDefault(i)?.Id, PosSegmentId = old.ElementAtOrDefault(i)?.PosSegmentId,
            Senses = MapSenses(g.Senses, old.ElementAtOrDefault(i)?.Senses ?? []) }).ToList();
    return wanted with { Senses = MapSenses(wanted.Senses, current.Senses), GramGroups = Groups(wanted.GramGroups, current.GramGroups),
        Homonyms = wanted.Homonyms.Select((h, i) => h with { Id = current.Homonyms.ElementAtOrDefault(i)?.Id,
            DirectSenses = MapSenses(h.DirectSenses, current.Homonyms.ElementAtOrDefault(i)?.DirectSenses ?? []),
            GramGroups = Groups(h.GramGroups ?? [], current.Homonyms.ElementAtOrDefault(i)?.GramGroups ?? []) }).ToList() };
}
