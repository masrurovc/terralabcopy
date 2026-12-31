namespace JohaLab;

/// <summary>Yozish paytidagi yordam: ismlar bosh harf bilan, sana nuqtalari o'zi qo'yiladi. Bir xil qoida oynada ham, serverda ham ishlaydi.</summary>
public static class Yozish
{
    static readonly HashSet<string> Kin = new() { "o'g'li", "ogli", "o'gli", "og'li", "qizi", "ugli", "kizi", "угли", "кизи", "ўғли", "қизи", "огли" }; static string Low(string w) => w.ToLowerInvariant().Replace('’', '\'').Replace('‘', '\'').Replace('ʻ', '\'').Replace('`', '\'');
    /// <summary>Saqlashdan oldin: ortiqcha bo'shliqlar olinadi, KARIMOV va karimov Karimov bo'ladi, «o'g'li» va «qizi» kichik harfda qoladi.</summary>
    public static string Ism(string s) { s = string.Join(" ", s.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries)); return s == "" ? s : string.Join(" ", s.Split(' ').Select(w => Kin.Contains(Low(w)) ? w.ToLowerInvariant() : w.Length > 1 && (w == w.ToUpperInvariant() || w == w.ToLowerInvariant()) ? string.Join("-", w.Split('-').Select(q => q == "" ? q : char.ToUpperInvariant(q[0]) + q[1..].ToLowerInvariant())) : w.Length == 1 ? w.ToUpperInvariant() : w)); }
    /// <summary>Yozilayotganda: har so'zning birinchi harfi katta bo'ladi. Matn uzunligi o'zgarmaydi, kursor joyida qoladi.</summary>
    public static string IsmJonli(string s) { var b = s.ToCharArray(); for (int i = 0; i < b.Length; i++) if (char.IsLetter(b[i]) && (i == 0 || b[i - 1] is ' ' or '-')) b[i] = char.ToUpperInvariant(b[i]); int a = 0; for (int i = 0; i <= b.Length; i++) if (i == b.Length || b[i] == ' ') { if (i > a) { var w = new string(b, a, i - a); if (Kin.Contains(Low(w))) for (int k = a; k < i; k++) b[k] = char.ToLowerInvariant(b[k]); } a = i + 1; } return new string(b); }
    /// <summary>Terilgan raqamlarni kk.oo.yyyy ga joylaydi: 1403 dan keyin nuqtalar o'zi qo'yiladi, 5.3. ham 05.03. bo'ladi.</summary>
    public static string Sana(string s)
    {
        var o = new System.Text.StringBuilder(); int part = 0; var cur = ""; foreach (var c in s) { if (char.IsAsciiDigit(c)) { if (part == 2 && cur.Length == 4) break; cur += c; if (part < 2 && cur.Length == 2) { o.Append(cur).Append('.'); part++; cur = ""; } } else if (c is '.' or ',' or '/' or '-' or ' ' && cur != "" && part < 2) { o.Append(cur.PadLeft(2, '0')).Append('.'); part++; cur = ""; } } return o.Append(cur).ToString();
    }
    /// <summary>Telefon +998 xx xxx xx xx ko'rinishida: raqam qanday terilsa ham (901234567, 998901234567, 90 123-45-67) o'zi joylashadi. Chet el raqami (+7, +82) va bir nechta raqam yozilgan matnga tegilmaydi.</summary>
    public static string Telefon(string? s)
    {
        s = (s ?? "").TrimStart(); if (s == "") return ""; if (s.Any(c => char.IsLetter(c) || c is ',' or ';' or '/')) return s; var d = new string(s.Where(char.IsAsciiDigit).ToArray()); if (s[0] == '+') { if (d.Length < 3 && "998".StartsWith(d)) return "+" + d; if (!d.StartsWith("998")) return "+" + d[..Math.Min(d.Length, 15)]; d = d[3..]; } else if (d.Length > 9 && d.StartsWith("998")) d = d[3..]; else if (d.Length == 10 && d[0] == '8') d = d[1..];
        if (d.Length > 9 && d.StartsWith("998")) d = d[3..]; if (d.Length > 9) d = d[..9]; if (d == "") return s[0] == '+' ? "+998 " : ""; var o = "+998 " + d[..Math.Min(2, d.Length)]; if (d.Length > 2) o += " " + d[2..Math.Min(5, d.Length)]; if (d.Length > 5) o += " " + d[5..Math.Min(7, d.Length)]; if (d.Length > 7) o += " " + d[7..]; return o;
    }
}
