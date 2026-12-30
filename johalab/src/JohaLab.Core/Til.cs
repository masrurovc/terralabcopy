using System.Collections.Concurrent;
using System.Text.RegularExpressions;
namespace JohaLab;

/// <summary>Interfeys tili. Asl matn o'zbekcha (lotin), kirill avtomatik o'giriladi, ruscha va inglizcha til.tsv faylidan olinadi. {0} li qatorlar shablon: server xabari ham shu shablon bo'yicha tarjima qilinadi.</summary>
public static class Til
{
    public static readonly (string k, string n)[] All = { ("uz", "O'zbekcha (lotin)"), ("cyr", "Ўзбекча (кирилл)"), ("ru", "Русский"), ("en", "English") }; public static string Lang = "uz";
    static readonly Lazy<Dictionary<string, (string ru, string en)>> D = new(() => { var d = new Dictionary<string, (string, string)>(); using var s = typeof(Til).Assembly.GetManifestResourceStream("til.tsv"); if (s == null) return d; using var r = new StreamReader(s); while (r.ReadLine() is { } l) { var p = l.Split('\t'); if (p.Length >= 3) d[Un(p[0])] = (Un(p[1]), Un(p[2])); } return d; }); static string Un(string s) => s.Replace("\\n", "\n").Replace("\\t", "\t");
    /// <summary>Laboratoriya o'zi kiritgan tarjima (Tarjimon oynasi) dasturnikidan ustun.</summary>
    public static Dictionary<string, (string ru, string en)> Own = new(); /// <summary>Bazadagi nomlar (tahlil, bo'lim, guruh, ko'rsatkich): katalogda ruscha yoki inglizcha nomi yozilgan bo'lsa, ekranda shu chiqadi.</summary>
    public static Dictionary<string, string> Names = new(); public static readonly HashSet<string> Seen = new(); public static int Count => D.Value.Count; public static IEnumerable<string> Keys => D.Value.Keys; public static (string ru, string en) Built(string s) => D.Value.GetValueOrDefault(s, ("", ""));
    static string? Find(string s) { string P((string ru, string en) v) => Lang == "ru" ? v.ru : v.en; if (Names.TryGetValue(s, out var nm)) return nm; if (Own.TryGetValue(s, out var o) && P(o) is { Length: > 0 } a) return a; return D.Value.TryGetValue(s, out var d) && P(d) is { Length: > 0 } b ? b : null; }
    public static string T(string s) { if (s.Length > 1) lock (Seen) if (Seen.Count < 20000) Seen.Add(s); return Lang == "uz" || s == "" ? s : Lang == "cyr" ? Cyr.To(s) : Find(s) ?? Loose(s) ?? s; }
    /// <summary>Tinish belgisi yoki bosh harfi farq qiladigan matn uchun: «Nomi:» → «Nomi» tarjimasi va «:».</summary>
    static string? Loose(string s) { int i = 0, j = s.Length; while (i < j && (char.IsWhiteSpace(s[i]) || s[i] is ',' or '.' or '(' or '—' or '-' or '+')) i++; while (j > i && (char.IsWhiteSpace(s[j - 1]) || s[j - 1] is ':' or '.' or ',' or '…' or ')')) j--; if (j - i < 2 || j - i == s.Length) return null; foreach (var (a, b) in new[] { (s[i..j], s[j..]), (s[i..].TrimEnd(), s[s.TrimEnd().Length..]) }) if (Find(a) is { } t) return s[..i] + t + b; return null; }
    /// <summary>Jadval katagi va yorliq: faqat interfeysda bor so'zning o'zi bo'lsa tarjima qilinadi, bemor ismi va boshqa ma'lumotga tegilmaydi.</summary>
    /// <summary>Vergul bilan yozilgan nomlar ro'yxati: har biri alohida qidiriladi, topilmagani o'zicha qoladi.</summary>
    public static string QL(string s) => Lang == "uz" || s == "" ? s : string.Join(", ", s.Split(", ").Select(Q));
    public static string Q(string s) => Lang == "uz" || s.Length < 2 || !Names.ContainsKey(s) && !D.Value.ContainsKey(s) && !Own.ContainsKey(s) ? s : T(s);
    /// <summary>Qiymatli matn: Til.F($"{n} ta yozuv") — «{0} ta yozuv» shabloni tarjima qilinadi, matnli qiymatlarning o'zi ham.</summary>
    public static string F(FormattableString f) { var a = f.GetArguments(); if (Lang == "uz") return string.Format(System.Globalization.CultureInfo.InvariantCulture, f.Format, a); var t = T(f.Format); try { return string.Format(System.Globalization.CultureInfo.InvariantCulture, t, a); } catch (FormatException) { return string.Format(System.Globalization.CultureInfo.InvariantCulture, f.Format, a); } }
    static readonly ConcurrentDictionary<string, string> msg = new(); static readonly Lazy<List<(Regex r, string src, int len)>> Pat = new(() => D.Value.Keys.Where(k => k.Contains("{0")).Select(k => { var parts = Regex.Split(k, @"(\{\d+(?:[:,][^}]*)?\})"); var seen = new HashSet<string>(); var rx = "^" + string.Concat(parts.Select(p => Regex.Match(p, @"^\{(\d+)") is { Success: true } m ? seen.Add(m.Groups[1].Value) ? $"(?<g{m.Groups[1].Value}>.*?)" : $"\\k<g{m.Groups[1].Value}>" : Regex.Escape(p))) + "$"; int lit = parts.Where(p => !p.StartsWith('{')).Sum(p => p.Count(char.IsLetter)); return (new Regex(rx, RegexOptions.Singleline | RegexOptions.CultureInvariant), k, lit); }).Where(x => x.lit >= 4).OrderByDescending(x => x.lit).ToList());
    /// <summary>Tayyor matn (server xabari): avval aynan, keyin shablon bo'yicha, keyin bo'laklab tarjima qilinadi.</summary>
    public static string M(string s)
    {
        if (Lang == "uz" || s == "") return s; if (Lang == "cyr") return Cyr.To(s); if (Find(s) is { } e) return e; if (msg.Count > 4000) msg.Clear(); return msg.GetOrAdd(Lang + s, _ =>
        {
            foreach (var (r, src, _) in Pat.Value) { var m = r.Match(s); if (!m.Success) continue; var t = Find(src); if (t == null) continue; return Regex.Replace(t, @"\{(\d+)(?:[:,][^}]*)?\}", q => { var v = m.Groups["g" + q.Groups[1].Value].Value; return Find(v) ?? v; }); }
            if (s.Contains('\n')) { var p = s.Split('\n'); var o = p.Select(M).ToArray(); if (o.Zip(p).Any(z => z.First != z.Second)) return string.Join("\n", o); } int i = s.IndexOf(": ", StringComparison.Ordinal); if (i > 2 && i < s.Length - 2) { var a = Find(s[..i]) ?? Find(s[..(i + 1)]); if (a != null) return a.TrimEnd(':') + ": " + M(s[(i + 2)..]); } i = s.IndexOf(". ", StringComparison.Ordinal); if (i > 2) { var a = M(s[..(i + 1)]); var b = M(s[(i + 2)..]); if (a != s[..(i + 1)] || b != s[(i + 2)..]) return a + " " + b; } return Loose(s) ?? s;
        });
    }
    public static void Reset() => msg.Clear();
}
