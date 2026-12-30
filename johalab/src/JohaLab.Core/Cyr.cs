using System.Collections.Concurrent;
using System.Text;
using System.Text.RegularExpressions;
namespace JohaLab;

/// <summary>O'zbek lotin yozuvini kirillga o'giradi: interfeysning kirill ko'rinishi shu yerdan olinadi. Atoqli nom, qisqartma, belgi va fayl nomlariga tegmaydi.</summary>
public static class Cyr
{
    static readonly ConcurrentDictionary<string, string> cache = new(); static readonly HashSet<string> Keep = new(StringComparer.OrdinalIgnoreCase) { "JohaLAB", "Windows", "Excel", "Telegram", "Payme", "Click", "Asterisk", "Westgard", "Sigma", "Levey", "Jennings", "WHONET", "TerraLab", "Eskiz", "PlayMobile", "Gmail", "Lucide", "Unbounded", "Golos", "MySQL", "PostgreSQL", "Oracle", "Firebird", "SELECT", "webhook", "Webhook", "online", "docx", "xlsx", "csv", "pdf", "Ctrl", "Enter", "Tab", "Esc", "Shift", "Linux" };
    static readonly Dictionary<string, string> Word = new() { ["yanvar"] = "январь", ["fevral"] = "февраль", ["aprel"] = "апрель", ["iyun"] = "июнь", ["iyul"] = "июль", ["sentabr"] = "сентябрь", ["oktabr"] = "октябрь", ["noyabr"] = "ноябрь", ["dekabr"] = "декабрь" };
    /// <summary>Yumshatish belgisi va o'zlashma so'zlar: so'z boshidan solishtiriladi, qo'shimchasi o'z holicha o'giriladi.</summary>
    static readonly (string l, string c)[] Stem = { ("konsentr", "концентр"), ("sitolog", "цитолог"), ("sentrifug", "центрифуг"), ("kompyuter", "компьютер"), ("parol", "пароль"), ("model", "модель"), ("tabel", "табель"), ("filtr", "фильтр"), ("rezultat", "результат"), ("kontrol", "контроль"), ("detal", "деталь"), ("yubiley", "юбилей"), ("obyekt", "объект"), ("subyekt", "субъект"), ("mikroorganizm", "микроорганизм"), ("medal", "медаль"), ("sekretar", "секретарь"), ("izolyat", "изолят"), ("simptom", "симптом") };
    static readonly Dictionary<char, char> Map = new() { ['a'] = 'а', ['b'] = 'б', ['d'] = 'д', ['e'] = 'е', ['f'] = 'ф', ['g'] = 'г', ['h'] = 'ҳ', ['i'] = 'и', ['j'] = 'ж', ['k'] = 'к', ['l'] = 'л', ['m'] = 'м', ['n'] = 'н', ['o'] = 'о', ['p'] = 'п', ['q'] = 'қ', ['r'] = 'р', ['s'] = 'с', ['t'] = 'т', ['u'] = 'у', ['v'] = 'в', ['x'] = 'х', ['y'] = 'й', ['z'] = 'з', ['c'] = 'к', ['w'] = 'в' };
    public static string To(string s) => s == "" ? s : cache.GetOrAdd(s, Run);
    static string Run(string s) => Regex.Replace(s, @"\{[^}]*\}|\b[Ee]-mail\b|https?://\S+|[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+|\.[a-z]{2,4}\b|/[a-z][\w/]*|[A-Za-z'’ʻ‘`]+(?=[0-9])[A-Za-z0-9]*|[0-9]+[A-Za-z]+[0-9A-Za-z]*|[A-Za-z][A-Za-z'’ʻ‘`]*", m => One(m.Value));
    static string One(string w)
    {
        if (!char.IsLetter(w[0]) || w.Any(char.IsDigit) || w.Contains('@') || w.Contains("://")) return w; var t = w.TrimEnd('\'', '’', '‘', '`', 'ʻ'); string tail = w[t.Length..]; if (tail != "" && t.Length > 0 && "ogOG".Contains(t[^1])) { t = w; tail = ""; } if (Keep.Contains(t)) return w; int up = t.Count(char.IsUpper); if (t.Length > 1 && up == t.Count(char.IsLetter) && t.Length <= 6 && !t.Contains('\'')) return w; if (up > 1 && up < t.Count(char.IsLetter)) return w;
        var low = t.ToLowerInvariant().Replace('’', '\'').Replace('‘', '\'').Replace('`', '\'').Replace('ʻ', '\''); string r; if (Word.TryGetValue(low, out var d)) r = d; else { r = ""; foreach (var (l, c) in Stem) if (low.StartsWith(l) && !low.StartsWith(l + "l") || low == l + "lar" || low.StartsWith(l + "lar")) { r = c + Letters(low[l.Length..], false); break; } if (r == "") r = Letters(low, true); }
        if (up == t.Count(char.IsLetter) && t.Length > 1) r = r.ToUpperInvariant(); else if (char.IsUpper(t[0])) r = char.ToUpperInvariant(r[0]) + r[1..]; return r + tail;
    }
    static bool Vow(char c) => "aeiou".Contains(c);
    static string Letters(string s, bool start)
    {
        var o = new StringBuilder(); for (int i = 0; i < s.Length; i++)
        {
            char c = s[i], n = i + 1 < s.Length ? s[i + 1] : '\0', n2 = i + 2 < s.Length ? s[i + 2] : '\0'; bool first = i == 0 && start, av = i > 0 && Vow(s[i - 1]);
            if (c is 'o' or 'g' && n == '\'') { o.Append(c == 'o' ? 'ў' : 'ғ'); i++; continue; } if (c == 's' && n == 'h') { o.Append('ш'); i++; continue; } if (c == 'c' && n == 'h') { o.Append('ч'); i++; continue; } if (c == 't' && n == 's' && n2 != 'h' && i > 0) { o.Append('ц'); i++; if (n2 == 'i' && i + 3 < s.Length && s[i + 2] == 'y' && s[i + 3] == 'a') { o.Append("ия"); i += 3; } continue; }
            if (c == 'y' && n == 'o' && n2 == '\'') { o.Append("йў"); i += 2; continue; } if (c == 'y' && n is 'a' or 'o' or 'u' && c == 'y') { o.Append(n == 'a' ? 'я' : n == 'o' ? 'ё' : 'ю'); i++; continue; } if (c == 'y' && n == 'e') { o.Append('е'); i++; continue; }
            if (c == 'e') { o.Append(first || av ? 'э' : 'е'); continue; } if (c == '\'') { o.Append('ъ'); continue; } o.Append(Map.GetValueOrDefault(c, c));
        }
        return o.ToString();
    }
}
