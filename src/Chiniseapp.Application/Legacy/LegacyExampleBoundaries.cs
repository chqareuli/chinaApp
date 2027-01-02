using System.Text.RegularExpressions;

namespace Chiniseapp.Application.Legacy;

internal static class LegacyExampleBoundaries
{
    private static Regex Rx(string pattern) => new(pattern, RegexOptions.CultureInvariant, TimeSpan.FromSeconds(2));
    // A Chinese run can contain ASCII punctuation, digits and Latin letters internally.
    // Supplementary CJK characters consist of two UTF-16 code units.
    private const string Chinese = @"(?:[\u3400-\u9fff\u3000-\u303f\uff01-\uff65]|[\ud840-\ud8bf][\udc00-\udfff])";
    private static readonly Regex Run = Rx("(?:(?<![^\\s(（\"“])|(?<=——)|(?<=(?<!\\S)\\.{3}))" + Chinese + @"(?:[^\s\u10a0-\u10ff]*" + Chinese + @")?[!?.,;]*");

    public static List<(int Index, int Length)> Find(string text, Regex links)
    {
        var mask = links.Replace(text, m => new string(' ', m.Length));
        mask = Rx(LegacySemanticParser.MarkerPattern).Replace(mask, m => new string(' ', m.Length));
        var chars = mask.ToCharArray();
        // Parenthetical Georgian notes (including neutralized XR variants) belong to
        // the translation. Chinese-only parenthetical variants remain part of zh.
        var stack = new Stack<int>();
        for (var i = 0; i < text.Length; i++)
        {
            if (text[i] is '(' or '（' or '[') stack.Push(i);
            if (text[i] is ')' or '）' or ']' && stack.TryPop(out var start) &&
                (Rx(@"[\u10a0-\u10ff]").IsMatch(text[start..(i + 1)]) ||
                 Rx(@"[\u10a0-\u10ff][^\u3400-\u9fff]*$").IsMatch(text[..start])))
                Array.Fill(chars, ' ', start, i + 1 - start);
        }
        mask = new string(chars);
        // Only a leading underscore suppresses the following entire Chinese token.
        // Embedded neutralizers such as 成40_度 stay inside a Chinese run.
        mask = Rx(@"(?<!\S)_[^\s]+").Replace(mask, m => new string(' ', m.Length));
        var runs = new List<(int Index, int Length)>();
        foreach (Match match in Run.Matches(mask))
        {
            var start = match.Index;
            var end = start + match.Length;
            if (start > 0 && text[start - 1] is '(' or '（' or '《' or '"' or '“') start--;
            else if (start >= 3 && text[(start - 3)..start] == "..." && (start == 3 || char.IsWhiteSpace(text[start - 4]))) start -= 3;
            if (end < text.Length && text[end] is ')' or '）' or '"' or '”') end++;
            while (end < text.Length && text[end] is '.' or '!' or '?' or '。' or '！' or '？') end++;
            if (runs.Count > 0)
            {
                var previous = runs[^1];
                var previousEnd = previous.Index + previous.Length;
                if (previousEnd <= start && (string.IsNullOrWhiteSpace(text[previousEnd..start]) ||
                    Rx(@"^\s*——\s*$").IsMatch(text[previousEnd..start])))
                {
                    runs[^1] = (previous.Index, end - previous.Index);
                    continue;
                }
            }
            runs.Add((start, end - start));
        }
        return runs;
    }
}
