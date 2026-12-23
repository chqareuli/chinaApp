using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Encodings.Web;
using System.Xml.Linq;
using Chiniseapp.Application.Entries;
using Chiniseapp.Application.Legacy;
using Chiniseapp.Domain.Entities;
using Chiniseapp.Domain.Enums;
using Chiniseapp.Domain.Rules;
using Chiniseapp.Infrastructure;
using Chiniseapp.Infrastructure.Entries;
using Chiniseapp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

// --replace-all deletes EVERY destination entry (with its comments, scores, media rows) and
// reimports the batch in the same transaction. The manifest pins the expected row counts.
var replaceAll = args.Length == 4 && args[0] == "--replace-all";
if (args.Length != 4 || (args[0] != "--apply" && !replaceAll))
    throw new ArgumentException("Usage: HskPilotImport --apply|--replace-all source.json manifest.json report.json (rehearse on a database copy first)");
var json = new JsonSerializerOptions(JsonSerializerDefaults.Web) { WriteIndented=true, Encoder=JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
var bytes = await File.ReadAllBytesAsync(args[1]);
var plan = JsonSerializer.Deserialize<Plan>(await File.ReadAllTextAsync(args[2]),json)!;
if (!Convert.ToHexString(SHA256.HashData(bytes)).Equals(plan.SourceSha256,StringComparison.OrdinalIgnoreCase))
    throw new InvalidDataException("Source snapshot hash does not match committed manifest");
var sources = JsonSerializer.Deserialize<List<LegacyArticle>>(bytes,json)!;
if (sources.Count!=301 || sources.Select(s=>s.SourceId).Distinct().Count()!=301 || sources.Select(s=>s.Word).Distinct().Count()!=301 ||
    plan.Reuse.Count!=(replaceAll?0:7) || (plan.Delete is not null)!=replaceAll || plan.Supporting.Count!=6 || !plan.Supporting.All(w=>sources.Any(s=>s.Word==w)))
    throw new InvalidDataException("Expected 295 HSK sources plus six unique supporting articles");
var parsed=sources.Select(s=>LegacySemanticParser.Parse(s,true)).ToList();
if(parsed.Any(p=>p.ProposedContent is null)) throw new InvalidDataException("Blocked source: "+string.Join(',',parsed.Where(p=>p.ProposedContent is null).Select(p=>p.Source.Word)));
parsed=parsed.Select(p=>
{
    var tree=p.ProposedContent!;
    var unique=new List<FormItemDto>();var orders=new Dictionary<int,int>();
    foreach(var form in tree.Pinyins??[])
    {
        var index=unique.FindIndex(f=>string.Equals(f.Value.Normalize(),form.Value.Trim().Normalize(),StringComparison.OrdinalIgnoreCase));
        if(index<0){index=unique.Count;unique.Add(new(null,form.Value.Trim(),index));}
        else p.Issues.Add(new("EquivalentPinyinMerged","migration",0,form.Value));
        orders[form.Order]=index;
    }
    tree=tree with {Pinyins=unique,Homonyms=tree.Homonyms.Select(h=>h with {
        PinyinOrder=h.PinyinOrder is int order?orders[order]:null,
        PinyinOrders=h.PinyinOrders.Select(o=>orders[o]).Distinct().ToList()}).ToList()};
    var probe=new Entry();
    try{EntryTreeMapper.SaveForms(probe,tree.Pinyins,tree.ComplexForms);_ = EntryTreeMapper.LinkPronunciations(tree,EntryTreeMapper.ReadForms(probe));}
    catch(Exception error){throw new InvalidDataException("Lexical-form preflight failed: "+p.Source.Word,error);}
    return p with {ProposedContent=tree};
}).ToList();
if(sources.Any(s=>s.SourceMetadata is { } m && m.TryGetProperty("pictureBytes",out var p) && p.GetInt64()!=0))
    throw new InvalidDataException("Binary source media requires a separate reviewed mapping");
using var provider=new ServiceCollection().AddInfrastructure(new ConfigurationBuilder().AddEnvironmentVariables().Build()).BuildServiceProvider();
await using var scope=provider.CreateAsyncScope();
var db=scope.ServiceProvider.GetRequiredService<ChiniseDbContext>();
var service=scope.ServiceProvider.GetRequiredService<IEntryService>();
await using var tx=await db.Database.BeginTransactionAsync();
await db.Database.ExecuteSqlRawAsync("SELECT pg_advisory_xact_lock(712403120)");
await db.Database.ExecuteSqlRawAsync("LOCK TABLE entries IN EXCLUSIVE MODE");
var batch=replaceAll?"hsk1-reimport-20261223-replace-all-301":"hsk1-pilot-20261223-295-plus-6";
if(await db.AuditLogEntries.AnyAsync(a=>a.EntityType=="LegacyHskPilot" && a.Notes==batch))
    throw new InvalidDataException("Batch already applied; inspect prior receipt instead of repeating");
if(!await db.Editors.AnyAsync(e=>e.Id==1&&e.IsActive&&e.Role==EditorRole.SuperAdmin))throw new InvalidDataException("Expected active editor 1");
DeleteCounts? deleted=null;
if(replaceAll)
{
    deleted=await Counts();
    if(deleted!=plan.Delete)throw new InvalidDataException($"Destination changed since approval: expected {plan.Delete}, found {deleted}");
    var retained=await Retained();
    // Audit history, editors, direct messages and vocabularies are retained. Media files stay on disk.
    await db.Database.ExecuteSqlRawAsync("DELETE FROM media_assets WHERE entry_id IS NOT NULL");
    await db.Database.ExecuteSqlRawAsync("DELETE FROM comments");
    await db.Database.ExecuteSqlRawAsync("DELETE FROM entries");
    if(await Counts()!=new DeleteCounts(0,0,0,0,0))throw new InvalidDataException("Deletion incomplete");
    if(await Retained()!=retained)throw new InvalidDataException("Deletion touched retained data");
}
var initial=await db.Entries.AsNoTracking().OrderBy(e=>e.Id).ToListAsync();
var preserved=JsonSerializer.Serialize(initial.Where(e=>!plan.Reuse.Values.Contains(e.Id)),json);
var dependenciesBefore=await Dependencies();
var vocab=await db.ControlledVocabularies.Where(v=>v.IsActive).ToListAsync();
var items=new List<(LegacyParseResult Parsed,Entry Entry,bool Reused,string? Before)>();
foreach(var p in parsed)
{
    var source=p.Source; var tree=p.ProposedContent!;
    var existing=await db.Entries.SingleOrDefaultAsync(e=>e.SearchNormalizedTitle==TitleNormalizer.Normalize(source.Word.Trim()));
    var reused=plan.Reuse.TryGetValue(source.Word,out var expectedId);
    if(reused && (existing is null || existing.Id!=expectedId ||
        existing.Status!=(source.Word=="大" ? EntryStatus.NewEntry : EntryStatus.Archived)))
        throw new InvalidDataException("Existing reuse identity/status changed: "+source.Word);
    if(!reused&&existing is not null)throw new InvalidDataException("Unexpected title conflict: "+source.Word);
    if(reused)
    {
        // Explicitly retain the edited destination article. Never replace its segment IDs or content.
        var nodes=await db.Segments.AsNoTracking().Where(s=>s.EntryId==expectedId).ToListAsync();
        var before=JsonSerializer.Serialize(new {schemaVersion=1,status=existing!.Status.ToString(),existing.Id,existing.Lemma,
            forms=EntryTreeMapper.ReadForms(existing),content=EntryTreeMapper.Read(nodes)},json);
        if(existing.Status==EntryStatus.NewEntry && existing.MainAuthorEditorId is null) existing.MainAuthorEditorId=1;
        existing.Status=EntryStatus.ZhReview; existing.StatusPriority=4; existing.LastEditorEditorId=1; existing.UpdatedAtUtc=DateTime.UtcNow;
        items.Add((p,existing,true,before));
        continue;
    }
    var groups=tree.GramGroups.Concat(tree.Homonyms.SelectMany(h=>h.GramGroups??[])).ToList();
    var senses=tree.Senses.Concat(groups.SelectMany(g=>g.Senses)).Concat(tree.Homonyms.SelectMany(h=>h.DirectSenses)).ToList();
    var markers=tree.Markers.Concat(tree.Homonyms.SelectMany(h=>h.Markers)).Concat(groups.SelectMany(g=>g.Markers))
        .Concat(senses.SelectMany(s=>s.Markers.Concat(s.Examples.SelectMany(e=>e.Markers))));
    foreach(var marker in markers)if(!vocab.Any(v=>v.Category.ToString()==marker.Category&&v.Code==marker.Value))
        // A review-stage import preserves the source's exact marker instead of
        // inventing a controlled-vocabulary mapping or silently dropping it.
        p.Issues.Add(new("UnknownVocabularyNeedsReview","migration",0,$"{marker.Category}:{marker.Value}"));
    foreach(var group in groups)if(!vocab.Any(v=>v.Category==VocabularyCategory.Pos&&v.Code==group.Pos))throw new InvalidDataException("Unknown POS "+source.Word);
    var now=DateTime.UtcNow;
    var entry=new Entry { Lemma=source.Word.Trim(),Pinyin=source.Transcription,SearchNormalizedTitle=TitleNormalizer.Normalize(source.Word.Trim()),
        Status=EntryStatus.ZhReview,StatusPriority=4,CreatedByEditorId=1,MainAuthorEditorId=1,LastEditorEditorId=1,
        CreatedAtUtc=now,UpdatedAtUtc=now,IsFlaggedForRepair=true,RepairNotes=$"HSK pilot {source.SourceId}; editorial review required; see migration snapshot",
        LegacyRawCommentBlob=source.Comment };
    EntryTreeMapper.SaveForms(entry,tree.Pinyins,tree.ComplexForms);
    db.Entries.Add(entry);await db.SaveChangesAsync();items.Add((p,entry,false,null));
}
var targets=await db.Entries.AsNoTracking().Select(e=>new {e.Id,e.Lemma}).ToListAsync();
var unresolved=new List<object>(); var linked=new List<Link>();
foreach(var item in items)
{
    var (p,entry,reused,before)=item;
    if(!reused)
    {
        CrossReferenceDto Resolve(CrossReferenceDto r)=>r with {Targets=r.Targets.Select(t=>{
            var target=targets.SingleOrDefault(e=>e.Lemma==t.Target);
            if(target is null)unresolved.Add(new{from=entry.Lemma,target=t.Target});
            else linked.Add(new(entry.Lemma,entry.Id,target.Lemma,target.Id));
            return t with {TargetEntryId=target?.Id,TargetEntryLemma=target?.Lemma};}).ToList()};
        SenseDto Sense(SenseDto s)=>s with {CrossReferences=s.CrossReferences.Select(Resolve).ToList(),Examples=s.Examples.Select(e=>e with{CrossReferences=e.CrossReferences.Select(Resolve).ToList()}).ToList()};
        GramGroupDto Group(GramGroupDto g)=>g with{CrossReferences=g.CrossReferences.Select(Resolve).ToList(),Senses=g.Senses.Select(Sense).ToList()};
        var t=p.ProposedContent!;
        var tree=t with{CrossReferences=t.CrossReferences.Select(Resolve).ToList(),GramGroups=t.GramGroups.Select(Group).ToList(),Senses=t.Senses.Select(Sense).ToList(),
            Homonyms=t.Homonyms.Select(h=>h with{CrossReferences=h.CrossReferences.Select(Resolve).ToList(),GramGroups=h.GramGroups?.Select(Group).ToList(),DirectSenses=h.DirectSenses.Select(Sense).ToList()}).ToList()};
        tree=EntryTreeMapper.LinkPronunciations(tree,EntryTreeMapper.ReadForms(entry));
        var mapper=new EntryTreeMapper(entry.Id,[],entry.UpdatedAtUtc);mapper.Apply(tree);db.Segments.AddRange(mapper.Nodes);
        var r=p.ReferenceMaterial;db.ReferenceMaterials.Add(new(){EntryId=entry.Id,G1=r.G1,G2=r.G2,G3=r.G3,G4=r.G4,G5=r.G5,
            OriginalRawReferenceMaterial=p.Source.WorkingSet??"",CreatedAtUtc=entry.CreatedAtUtc,UpdatedAtUtc=entry.UpdatedAtUtc});
        await db.SaveChangesAsync();
    }
    var content=EntryTreeMapper.Read(await db.Segments.AsNoTracking().Where(s=>s.EntryId==entry.Id).ToListAsync());
    if(content.GramGroups.Count+content.Homonyms.Count+content.Senses.Count==0)throw new InvalidDataException("Empty article "+entry.Lemma);
    db.AuditLogEntries.Add(new(){EntityType="LegacyHskPilot",EntityId=entry.Id,Action=reused?AuditAction.StatusChanged:AuditAction.Created,
        PerformedByEditorId=1,PerformedAtUtc=entry.UpdatedAtUtc,Notes=batch,OldValue=before,
        NewValue=JsonSerializer.Serialize(new{schemaVersion=1,status=entry.Status.ToString(),entry.Id,entry.Lemma,source=p.Source,issues=p.Issues,
            existingEditedContentPreserved=reused,forms=EntryTreeMapper.ReadForms(entry),content},json)});
}
await db.SaveChangesAsync();
var ids=items.Select(i=>i.Entry.Id).ToList();
if(await db.Entries.CountAsync(e=>ids.Contains(e.Id)&&e.Status==EntryStatus.ZhReview&&e.LastEditorEditorId==1)!=301)
    throw new InvalidDataException("Batch stage/editor check failed");
var after=await db.Entries.AsNoTracking().Where(e=>!ids.Contains(e.Id)).OrderBy(e=>e.Id).ToListAsync();
if(JsonSerializer.Serialize(after,json)!=preserved||await Dependencies()!=dependenciesBefore)throw new InvalidDataException("Unrelated data changed");
// Verify exact data through the same export serializers before committing the transaction.
var details=new List<EntryDetail>();
foreach(var id in ids)details.Add((await service.GetAsync(id,EditorRole.SuperAdmin))!);
var media=await db.MediaAssets.AsNoTracking().Where(m=>m.EntryId!=null&&ids.Contains(m.EntryId.Value)).ToListAsync();
var exported=JsonSerializer.SerializeToUtf8Bytes(details.Select(d=>EntryExportSerializer.DictionaryContent(d,media)),json);
if(JsonDocument.Parse(exported).RootElement.GetArrayLength()!=301)throw new InvalidDataException("JSON export count failed");
var xml=EntryExportSerializer.Xml(details,media);var doc=XDocument.Parse(xml);
XNamespace tei="http://www.tei-c.org/ns/1.0";
if(doc.Root?.Element(tei+"text")?.Element(tei+"body")?.Elements(tei+"entryFree").Count()!=301)throw new InvalidDataException("TEI export count failed");
foreach(var word in plan.Supporting)if(!linked.Any(l=>l.To==word))throw new InvalidDataException("No verified incoming test link for "+word);
var report=new {batch,mode="apply",total=301,newEntries=items.Count(i=>!i.Reused),preservedExisting=items.Where(i=>i.Reused).Select(i=>new{i.Entry.Id,i.Entry.Lemma}),
    sourceSha256=plan.SourceSha256,sourceRows=items.Select(i=>new{i.Parsed.Source.SourceId,i.Entry.Id,i.Entry.Lemma,reused=i.Reused}),
    testLinks=linked.Where(l=>plan.Supporting.Contains(l.To)).Distinct().ToList(),unresolved,deleted,
    jsonExportCount=301,teiExportCount=301,initialTotal=initial.Count,finalTotal=await db.Entries.CountAsync()};
await File.WriteAllTextAsync(args[3],JsonSerializer.Serialize(report,json));
await File.WriteAllBytesAsync(args[3]+".json-export.json",exported);await File.WriteAllTextAsync(args[3]+".tei.xml",xml);
await tx.CommitAsync();Console.WriteLine($"HSK_PILOT_SUCCESS total=301 new={items.Count(i=>!i.Reused)} preserved={items.Count(i=>i.Reused)}");
async Task<DeleteCounts> Counts()=>new(await db.Entries.CountAsync(),await db.Segments.CountAsync(),await db.Comments.CountAsync(),
    await db.ScoreEntries.CountAsync(),await db.MediaAssets.CountAsync());
async Task<string> Retained()=>$"{await db.AuditLogEntries.CountAsync()}/{await db.Editors.CountAsync()}/{await db.ControlledVocabularies.CountAsync()}/{await db.DirectMessages.CountAsync()}";
async Task<string> Dependencies()=>JsonSerializer.Serialize(new {segments=await db.Segments.AsNoTracking().Where(s=>plan.Reuse.Values.Contains(s.EntryId)).OrderBy(s=>s.Id).ToListAsync(),
    comments=await db.Comments.AsNoTracking().OrderBy(c=>c.Id).ToListAsync(),media=await db.MediaAssets.AsNoTracking().OrderBy(m=>m.Id).ToListAsync(),
    scores=await db.ScoreEntries.AsNoTracking().OrderBy(s=>s.Id).ToListAsync()},json);
record Plan(string SourceSha256,Dictionary<string,int> Reuse,List<string> Supporting,DeleteCounts? Delete=null);
record DeleteCounts(int Entries,int Segments,int Comments,int Scores,int Media);
record Link(string From,int FromId,string To,int ToId);
