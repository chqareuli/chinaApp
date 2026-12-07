using System.Text.Json;

namespace Chiniseapp.Infrastructure.Entries;

/// <summary>Summarizes saved audit snapshots without exposing their full contents.</summary>
public static class EntryHistoryDescription
{
    public static string? Describe(string? before, string? after)
    {
        if (before is null || after is null) return null;
        try
        {
            using var oldDocument = JsonDocument.Parse(before);
            using var newDocument = JsonDocument.Parse(after);
            var fields = new SortedSet<string>(StringComparer.Ordinal);
            void Changed(string path)
            {
                fields.Add(path switch
                {
                    var p when p.Contains("lemma") => "Headword · 词目",
                    var p when p.Contains("pinyin") => "Pinyin · 拼音",
                    var p when p.Contains("complexforms") => "Traditional forms · 繁体字",
                    var p when p.Contains("crossreferences") => "Links · 链接",
                    var p when p.Contains("markers") => "Style / Domain / annotations · 语体/领域/标记",
                    var p when p.EndsWith(".definition") => "Definitions · 释义",
                    var p when p.EndsWith(".zh") => "Chinese examples · 中文例句",
                    var p when p.EndsWith(".ka") => "Georgian translations · 格文译文",
                    var p when p.Contains("reference") => "Reference materials · 参考资料",
                    var p when p.Contains("media") => "Media · 媒体",
                    var p when p.EndsWith(".pos") => "POS · 词性",
                    _ => "Entry structure · 词目结构",
                });
            }
            void Compare(JsonElement left, JsonElement right, string path)
            {
                if (left.ValueKind != right.ValueKind) { Changed(path); return; }
                if (left.ValueKind == JsonValueKind.Object)
                {
                    var a = left.EnumerateObject().ToDictionary(p => p.Name.ToLowerInvariant(), p => p.Value);
                    var b = right.EnumerateObject().ToDictionary(p => p.Name.ToLowerInvariant(), p => p.Value);
                    foreach (var key in a.Keys.Union(b.Keys))
                    {
                        if (key is "id" or "definitionid" or "zhsegmentid" or "kasegmentid" or "possegmentid" or "schemaversion") continue;
                        if (!a.TryGetValue(key, out var av) || !b.TryGetValue(key, out var bv)) Changed(path + "." + key);
                        else Compare(av, bv, path + "." + key);
                    }
                }
                else if (left.ValueKind == JsonValueKind.Array)
                {
                    var a = left.EnumerateArray().ToArray();
                    var b = right.EnumerateArray().ToArray();
                    if (a.Length != b.Length) Changed(path);
                    for (var i = 0; i < Math.Min(a.Length, b.Length); i++) Compare(a[i], b[i], path);
                }
                else if (left.GetRawText() != right.GetRawText()) Changed(path);
            }
            Compare(oldDocument.RootElement, newDocument.RootElement, "");
            return fields.Count == 0 ? null : string.Join("; ", fields);
        }
        catch (JsonException) { return null; }
    }
}
