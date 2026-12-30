namespace JohaLab;

/// <summary>Pasport va ID-kartaning pastidagi kod qatorlari (ICAO 9303). Skaner matn qilib yuboradi, bu yerda maydonlarga ajratiladi.</summary>
public static class Mrz
{
    static int Sum(string s) { int[] w = { 7, 3, 1 }; int t = 0; for (int i = 0; i < s.Length; i++) { char c = s[i]; t += (c == '<' ? 0 : char.IsDigit(c) ? c - '0' : c is >= 'A' and <= 'Z' ? c - 'A' + 10 : 0) * w[i % 3]; } return t % 10; }
    static bool Ok(string s, char c) => c == '<' && s.All(z => z == '<') || char.IsDigit(c) && Sum(s) == c - '0';
    static int Date(string s, bool birth) { if (!s.All(char.IsDigit)) return 0; int y = int.Parse(s[..2]), cur = DateTime.Today.Year % 100, full = birth ? y > cur ? 1900 + y : 2000 + y : 2000 + y; return full * 10000 + int.Parse(s[2..]); }
    static string Nm(string s) { var t = s.Replace('<', ' ').Trim().ToLowerInvariant(); return string.Join(" ", t.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(w => char.ToUpperInvariant(w[0]) + w[1..])); }
    /// <summary>Kod to'g'ri bo'lsa bemor maydonlari, aks holda null. Nazorat raqamlari tekshiriladi.</summary>
    public static Rec? Parse(string? raw)
    {
        var s = new string((raw ?? "").ToUpperInvariant().Where(c => c is >= 'A' and <= 'Z' or >= '0' and <= '9' or '<').ToArray()); string doc, dob, sex, opt, names; char cd, cb;
        if (s.Length == 88 && s[0] == 'P') { names = s[5..44]; var b = s[44..]; doc = b[..9]; cd = b[9]; dob = b[13..19]; cb = b[19]; sex = b[20..21]; opt = b[28..42]; }
        else if (s.Length == 90 && s[0] is 'I' or 'A' or 'C' && s.Length == 90) { doc = s[5..14]; cd = s[14]; opt = s[15..30]; dob = s[30..36]; cb = s[36]; sex = s[37..38]; names = s[60..90]; }
        else return null;
        if (!Ok(doc, cd) || !Ok(dob, cb)) return null; var n = names.Split("<<", 2); var pin = new string(opt.Where(char.IsDigit).ToArray());
        return Rec.Of("last", Nm(n[0]), "first", n.Length > 1 ? Nm(n[1]) : "", "dob", Date(dob, true), "sex", sex == "F" ? "2" : sex == "M" ? "1" : "", "doc", doc.Replace("<", ""), "pinfl", pin.Length == 14 ? pin : "");
    }
}
