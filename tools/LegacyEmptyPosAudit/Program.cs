using System.Text.Json;
using System.Text.Encodings.Web;
using System.Text.RegularExpressions;
using Chiniseapp.Application.Legacy;

if(args.Length!=2||Path.GetFullPath(args[0])==Path.GetFullPath(args[1]))
    throw new ArgumentException("Usage: LegacyEmptyPosAudit source.json report.json (source-only; no database connection)");
var json=new JsonSerializerOptions(JsonSerializerDefaults.Web){WriteIndented=true,Encoder=JavaScriptEncoder.UnsafeRelaxedJsonEscaping};
var rows=JsonSerializer.Deserialize<List<LegacyArticle>>(await File.ReadAllTextAsync(args[0]),json)!;
var slot=new Regex(@"(?<!\S)(?<pos>素|音)(?!\S)(?<body>.*?)(?=\{|｛|(?<!\S)(?:(?:VIII|VII|III|VI|IV|IX|II|V|X|I)\s+)?[名动形副代量数介连助叹象缀素音](?!\S)|$)",RegexOptions.Singleline|RegexOptions.CultureInvariant,TimeSpan.FromSeconds(2));
var findings=new List<object>();
foreach(var row in rows)
{
    var text=(row.Translation??"").Replace('\u00a0',' ').Replace('　',' ');
    foreach(Match match in slot.Matches(text))
    {
        var body=Regex.Replace(match.Groups["body"].Value,@"〈[^〈〉]*〉|【[^【】]*】","",RegexOptions.CultureInvariant,TimeSpan.FromSeconds(2));
        if(body.Trim(' ','\t','\r','\n',':','：','.')!="")continue;
        findings.Add(new{row.SourceId,row.Word,pos=match.Groups["pos"].Value,offset=match.Index,fragment=match.Value,
            context=text.Substring(Math.Max(0,match.Index-35),Math.Min(text.Length,match.Index+match.Length+35)-Math.Max(0,match.Index-35))});
    }
}
await File.WriteAllTextAsync(args[1],JsonSerializer.Serialize(new{mode="read-only",sourceCandidates=rows.Count,emptySlots=findings.Count,findings},json));
Console.WriteLine($"Read {rows.Count} source candidates; found {findings.Count} empty 素/音 slots. No database writes.");
