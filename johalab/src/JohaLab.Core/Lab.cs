using System.Globalization;
using System.Text.RegularExpressions;

namespace JohaLab;

/// <summary>Me'yor tanlash uchun bemor holati.</summary>
public sealed record Subject(int Sex, int AgeDays, int Phase = 0, int PregWeek = 0, string Icd = "", long Method = 0);

/// <summary>Bayroq: natijaning me'yorga nisbatan holati.</summary>
public static class Flag
{
    public const int None = 0, Low = 1, High = 2, CritLow = 3, CritHigh = 4, Abn = 5, Norm = 6, CritAbn = 7;
    public static bool IsCrit(int f) => f is CritLow or CritHigh or CritAbn;
    public static bool IsAbn(int f) => f is Low or High or Abn || IsCrit(f);
    public static bool IsLow(int f) => f is Low or CritLow; public static bool IsHigh(int f) => f is High or CritHigh;
    public static string Mark(int f) => f switch { Low => "↓", High => "↑", CritLow => "↓↓", CritHigh => "↑↑", Abn => "*", CritAbn => "!!", _ => "" };
}

public static class Lab
{
    public static double? Interp(List<(double x, double y)> p, double v) { if (p.Count == 0 || v < p[0].x || v > p[^1].x) return null; for (int i = 0; i < p.Count; i++) { if (p[i].x == v) return p[i].y; if (p[i].x > v) { var (a, b) = (p[i - 1], p[i]); return a.y + (b.y - a.y) * (v - a.x) / (b.x - a.x); } } return null; }
    /// <summary>Eng mos me'yor: shartlar ko'proq mos kelgani, keyin yosh oralig'i tor bo'lgani ustun.</summary>
    public static Rec? PickRef(IEnumerable<Rec> refs, Subject s)
    {
        Rec? best = null; double bs = double.MinValue;
        foreach (var r in refs)
        {
            int sex = r.I("sex"); if (sex != 0 && sex != s.Sex) continue;
            int phase = r.I("phase"); if (phase != 0 && phase != s.Phase) continue;
            bool preg = r.B("preg"); if (preg && s.PregWeek <= 0) continue;
            var w0 = r.Ln("w0"); var w1 = r.Ln("w1"); if (w0 is { } a && s.PregWeek < a) continue; if (w1 is { } b && s.PregWeek > b) continue;
            var a0 = r.Ln("a0"); var a1 = r.Ln("a1");
            if ((a0 != null || a1 != null) && s.AgeDays < 0) { if (a1 is { } y && y <= 6574) continue; }
            else { if (a0 is { } lo && s.AgeDays < lo) continue; if (a1 is { } hi && s.AgeDays >= hi) continue; }
            var icd = r.S("icd"); if (icd != "" && !icd.Split(',', ';').Any(x => x.Trim() != "" && s.Icd.StartsWith(x.Trim(), StringComparison.OrdinalIgnoreCase))) continue;
            long m = r.L("method_id"); if (m != 0 && m != s.Method) continue;
            double sc = (icd != "" ? 64 : 0) + (m != 0 ? 32 : 0) + (preg ? 16 : 0) + (phase != 0 ? 8 : 0) + (sex != 0 ? 2 : 0) + (w0 != null || w1 != null ? 4 : 0);
            if (a0 != null || a1 != null) sc += 1 + 1.0 / (1 + ((a1 ?? 45000) - (a0 ?? 0)) / 365.0);
            if (sc > bs) { bs = sc; best = r; }
        }
        return best;
    }

    public static string RefText(Rec? r, int dec = -1)
    {
        if (r == null) return ""; var t = r.S("text"); if (t != "") return t;
        var lo = r.Dn("lo"); var hi = r.Dn("hi"); int d = dec;
        if (d >= 0) { bool Ok(double? v) => v == null || Math.Abs(v.Value - Math.Round(v.Value, d)) < 1e-9; if (!Ok(lo) || !Ok(hi)) d = -1; }
        return (lo, hi) switch { ({ } a, { } b) => Fmt.Num(a, d) + " – " + Fmt.Num(b, d), ({ } a, null) => "≥ " + Fmt.Num(a, d), (null, { } b) => "≤ " + Fmt.Num(b, d), _ => "" };
    }

    /// <summary>Raqamli natija bayrog'i. "&lt;0,5" kabi qiymatlar ham tushuniladi.</summary>
    public static int NumFlag(double v, Rec? rf, Rec p)
    {
        var cl = rf?.Dn("cl") ?? p.Dn("cl"); var ch = rf?.Dn("ch") ?? p.Dn("ch");
        if (cl is { } a && v < a) return Flag.CritLow;
        if (ch is { } b && v > b) return Flag.CritHigh;
        var lo = rf?.Dn("lo"); var hi = rf?.Dn("hi"); if (lo == null && hi == null) return Flag.None;
        if (lo is { } l && v < l) return Flag.Low;
        if (hi is { } h && v > h) return Flag.High;
        return Flag.Norm;
    }
    static readonly HashSet<string> Neg = new() { "otritsatelno", "ne obnarujeno", "abs", "manfiy", "topilmadi", "aniqlanmadi", "negative", "not detected", "neg", "yoq", "net" };
    static readonly HashSet<string> Pos = new() { "polojitelno", "obnarujeno", "musbat", "topildi", "aniqlandi", "positive", "detected", "pos" };
    public static bool IsNeg(string s) => s.Trim() is "-" or "−" || !s.Trim().StartsWith('+') && Neg.Contains(Fmt.Key(s));
    public static bool IsPos(string s) => s.Trim().StartsWith('+') || Pos.Contains(Fmt.Key(s));
    public static int TextFlag(string v, Rec? rf)
    {
        var norm = rf?.S("text") ?? ""; if (v.Trim() == "" || norm == "") return Flag.None;
        if (v.Trim() == norm.Trim() || Fmt.Key(v) is { Length: > 0 } k && k == Fmt.Key(norm)) return Flag.Norm;
        if (IsNeg(norm)) return IsNeg(v) ? Flag.Norm : Flag.Abn;
        if (IsPos(norm)) return IsPos(v) ? Flag.Norm : Flag.Abn;
        return Flag.None;
    }
    static readonly Regex Cmp = new(@"^\s*([<>≤≥])\s*(-?\d+(?:[.,]\d+)?)\s*$");
    public static (double? num, string? txt, int cmp) ParseValue(string s)
    {
        s = s.Trim(); if (s == "") return (null, null, 0);
        var m = Cmp.Match(s); if (m.Success) return (Val.D(m.Groups[2].Value), s, m.Groups[1].Value is "<" or "≤" ? -1 : 1);
        return Regex.IsMatch(s, @"^-?\d{1,12}([.,]\d+)?$") && Val.D(s) is { } d ? (d, null, 0) : (null, s, 0);
    }
    /// <summary>Kiritilgan matnni ko'rsatkich qoidasiga ko'ra saqlanadigan ko'rinishga keltiradi.</summary>
    public static (double? num, string? txt, int flag) Eval(string input, Rec p, Rec? rf)
    {
        var (n, t, c) = ParseValue(input);
        if (p.S("type") is "c" or "t" || n == null) { var s = input.Trim(); return (null, s == "" ? null : s, TextFlag(s, rf)); }
        double v = n.Value; int dec = p.I("dec", -1);
        if (c == 0)
        {
            if (p.Dn("loq_lo") is { } a && v < a) return (v, "< " + Fmt.Num(a), NumFlag(v, rf, p));
            if (p.Dn("loq_hi") is { } b && v > b) return (v, "> " + Fmt.Num(b), NumFlag(v, rf, p));
            if (dec >= 0) v = Math.Round(v, Math.Min(dec, 10), MidpointRounding.AwayFromZero);
            return (v, null, NumFlag(v, rf, p));
        }
        return (v, t, NumFlag(c < 0 ? v - 1e-9 : v + 1e-9, rf, p));
    }
    public static string Show(Rec res, int dec) => res.S("txt") is { Length: > 0 } t ? t : res.Dn("num") is { } d ? Fmt.Num(d, dec) : "";

    /// <summary>Delta tekshiruvi: oldingi natijadan necha foiz farq qiladi.</summary>
    public static double? Delta(double? now, double? prev) => now is { } a && prev is { } b && Math.Abs(b) > 1e-12 ? Math.Round((a - b) / Math.Abs(b) * 100, 1) : null;

    // ---- birliklar ----
    static readonly Dictionary<string, (string dim, double k)> Units = new();
    static void U(string dim, double k, params string[] n) { foreach (var x in n) Units[UNorm(x)] = (dim, k); }
    static Lab()
    {
        U("mass", 1, "g/l", "г/л"); U("mass", 10, "g/dl", "г/дл"); U("mass", 0.01, "mg/dl", "мг/дл"); U("mass", 1e-3, "mg/l", "мг/л", "ug/ml", "мкг/мл"); U("mass", 1e-6, "ug/l", "мкг/л", "ng/ml", "нг/мл"); U("mass", 1e-9, "ng/l", "нг/л", "pg/ml", "пг/мл"); U("mass", 1e-8, "ng/dl", "нг/дл"); U("mass", 1e-5, "ug/dl", "мкг/дл");
        U("mol", 1, "mol/l", "моль/л"); U("mol", 1e-3, "mmol/l", "ммоль/л"); U("mol", 1e-6, "umol/l", "мкмоль/л"); U("mol", 1e-9, "nmol/l", "нмоль/л"); U("mol", 1e-12, "pmol/l", "пмоль/л");
        U("act", 1, "u/l", "iu/l", "ед/л", "е/л", "ме/л"); U("act", 1000, "u/ml", "iu/ml", "ме/мл", "ед/мл"); U("act", 1e-3, "miu/l", "мме/л"); U("act", 1, "miu/ml", "мме/мл"); U("act", 1e-3, "uiu/ml", "мкме/мл"); U("act", 1000, "kiu/l", "ku/l");
        U("cnt", 1e9, "10^9/l", "10^9/л", "10*9/l", "k/ul", "10^3/ul", "10*3/ul", "x10^9/l", "г/л*"); U("cnt", 1e12, "10^12/l", "10^12/л", "10*12/l", "m/ul", "10^6/ul", "10*6/ul"); U("cnt", 1e6, "/ul", "cells/ul", "кл/мкл");
        U("frac", 1, "l/l", "л/л"); U("frac", 0.01, "%"); U("vol", 1, "fl", "фл"); U("vol", 1, "um3", "мкм3"); U("pg", 1, "pg", "пг"); U("rate", 1, "mm/h", "mm/hr", "мм/ч"); U("sec", 1, "s", "sec", "сек", "с", "soniya");
    }
    public static string UNorm(string? u) => (u ?? "").Trim().ToLowerInvariant().Replace("µ", "u").Replace("μ", "u").Replace("мк", "мк").Replace(" ", "").Replace("³", "^3").Replace("⁹", "^9").Replace("¹²", "^12").Replace("×", "x");
    /// <summary>Birlikni o'tkazadi. O'lchov turi mos kelmasa null (natija qabul qilinmaydi).</summary>
    public static double? Convert(double v, string from, string to)
    {
        var a = UNorm(from); var b = UNorm(to); if (a == "" || b == "" || a == b) return v;
        if (!Units.TryGetValue(a, out var x) || !Units.TryGetValue(b, out var y)) return a.Replace("л", "l") == b.Replace("л", "l") ? v : null;
        if (x.dim != y.dim) return null; var r = v * x.k / y.k; return Math.Round(r, 10);
    }
    public static bool KnownUnit(string u) => Units.ContainsKey(UNorm(u));

    // ---- probirka hisobi ----
    /// <summary>Tahlillarni idishlarga taqsimlaydi: bir xil idish va bo'lim birlashadi, hajm yoki son yetmasa yangi idish ochiladi.</summary>
    public static List<(long container, List<Rec> tests)> Tubes(IEnumerable<Rec> tests, Dictionary<long, Rec> conts)
    {
        var res = new List<(long, List<Rec>)>();
        foreach (var g in tests.GroupBy(t => (c: t.L("container_id"), sep: t.B("aliquot") ? t.L("id") : 0)))
        {
            conts.TryGetValue(g.Key.c, out var c); double cap = Math.Max(0, (c?.D("volume") ?? 0) - (c?.D("dead") ?? 0)); int max = c?.I("max_tests") ?? 0;
            var cur = new List<Rec>(); double used = 0;
            foreach (var t in g)
            {
                double need = t.D("min_vol");
                if (cur.Count > 0 && ((max > 0 && cur.Count >= max) || (cap > 0 && need > 0 && used + need > cap + 1e-9))) { res.Add((g.Key.c, cur)); cur = new(); used = 0; }
                cur.Add(t); used += need;
            }
            if (cur.Count > 0) res.Add((g.Key.c, cur));
        }
        return res;
    }
    /// <summary>Reja sanasi: ish kunlari va tahlil qo'yiladigan kunlar hisobga olinadi.</summary>
    public static long Due(DateTime from, int hours, string runDays, HashSet<int> off, bool cito)
    {
        if (cito) return Dt.Unix(from.AddHours(Math.Max(1, Math.Min(hours, 24) / 2.0)));
        var d = from; var rd = (runDays ?? "").Where(char.IsDigit).Select(c => c - '0').ToHashSet();
        if (rd.Count > 0) for (int i = 0; i < 14; i++) { int wd = d.DayOfWeek == 0 ? 7 : (int)d.DayOfWeek; if (rd.Contains(wd) && !off.Contains(Dt.Ymd(d))) break; d = d.Date.AddDays(1).AddHours(9); }
        d = d.AddHours(hours); if (hours >= 24) for (int i = 0; i < 14 && off.Contains(Dt.Ymd(d)); i++) d = d.AddDays(1);
        return Dt.Unix(d);
    }
    public static string Numerate(Rec num, string prefix, DateTime now, out string stamp)
    {
        stamp = num.I("period") switch { 1 => now.ToString("yyyyMMdd"), 2 => now.ToString("yyyyMM"), 3 => now.ToString("yyyy"), _ => "" };
        long n = num.S("last") == stamp || num.I("period") == 0 ? Math.Max(1, num.L("next", 1)) : 1; num["next"] = n + 1; num["last"] = stamp;
        return Regex.Replace(num.S("format", "{n}"), @"\{(\w+)(?::(\d+))?\}", m => m.Groups[1].Value switch { "yy" => now.ToString("yy"), "yyyy" => now.ToString("yyyy"), "MM" => now.ToString("MM"), "dd" => now.ToString("dd"), "b" => prefix, "n" => n.ToString().PadLeft(m.Groups[2].Success ? int.Parse(m.Groups[2].Value) : 1, '0'), _ => "" });
    }
}

/// <summary>Hisoblanadigan ko'rsatkichlar formulasi: [KOD], + - * / ^, solishtirish, if, min, max, ln, log, exp, sqrt, round, abs, age, sex.</summary>
public sealed class Formula
{
    readonly string s; int i; readonly Func<string, double?> v; const double NA = double.NaN;
    Formula(string src, Func<string, double?> vars) { s = src; v = vars; }
    public static double? Run(string src, Func<string, double?> vars)
    {
        if (string.IsNullOrWhiteSpace(src)) return null;
        var f = new Formula(src, vars); var r = f.Cmp(); f.Ws(); if (f.i < f.s.Length) throw new JohaException("Formulada xato: «" + f.s[f.i..] + "»"); return double.IsFinite(r) ? r : null;
    }
    public static List<string> Codes(string? src) => Regex.Matches(src ?? "", @"\[([^\]]+)\]").Select(m => m.Groups[1].Value).Distinct().ToList();
    void Ws() { while (i < s.Length && char.IsWhiteSpace(s[i])) i++; }
    bool Eat(string t) { Ws(); if (string.CompareOrdinal(s, i, t, 0, t.Length) != 0) return false; i += t.Length; return true; }
    static double Bo(bool b) => b ? 1 : 0;
    double Cmp()
    {
        var a = Add();
        while (true)
        {
            if (Eat("<=")) { var b = Add(); a = double.IsNaN(a) || double.IsNaN(b) ? NA : Bo(a <= b); }
            else if (Eat(">=")) { var b = Add(); a = double.IsNaN(a) || double.IsNaN(b) ? NA : Bo(a >= b); }
            else if (Eat("<>")) { var b = Add(); a = Bo(a != b); }
            else if (Eat("<")) { var b = Add(); a = double.IsNaN(a) || double.IsNaN(b) ? NA : Bo(a < b); }
            else if (Eat(">")) { var b = Add(); a = double.IsNaN(a) || double.IsNaN(b) ? NA : Bo(a > b); }
            else if (Eat("=")) { var b = Add(); a = double.IsNaN(a) || double.IsNaN(b) ? NA : Bo(a == b); }
            else return a;
        }
    }
    double Add() { var a = Mul(); while (true) { if (Eat("+")) a += Mul(); else if (Eat("-") || Eat("−")) a -= Mul(); else return a; } }
    double Mul() { var a = Pow(); while (true) { if (Eat("*")) a *= Pow(); else if (Eat("/")) { var b = Pow(); a = b == 0 ? NA : a / b; } else return a; } }
    double Pow() { var a = Un(); return Eat("^") ? Math.Pow(a, Pow()) : a; }
    double Un() { if (Eat("-")) return -Un(); return Prim(); }
    double Prim()
    {
        Ws(); if (i >= s.Length) throw new JohaException("Formula tugallanmagan");
        if (Eat("(")) { var a = Cmp(); if (!Eat(")")) throw new JohaException("Formulada «)» yetishmaydi"); return a; }
        if (s[i] == '[') { int e = s.IndexOf(']', i); if (e < 0) throw new JohaException("Formulada «]» yetishmaydi"); var c = s[(i + 1)..e]; i = e + 1; return v(c) ?? NA; }
        if (char.IsDigit(s[i])) { int b = i; while (i < s.Length && (char.IsDigit(s[i]) || s[i] == '.')) i++; return double.Parse(s[b..i], CultureInfo.InvariantCulture); }
        if (char.IsLetter(s[i]))
        {
            int b = i; while (i < s.Length && char.IsLetterOrDigit(s[i])) i++; var f = s[b..i].ToLowerInvariant();
            if (f == "na") return NA; if (f == "pi") return Math.PI;
            if (!Eat("(")) return v(f) ?? NA;
            var a = new List<double>(); if (!Eat(")")) { do a.Add(Cmp()); while (Eat(",")); if (!Eat(")")) throw new JohaException("Formulada «)» yetishmaydi"); }
            double A(int k) => k < a.Count ? a[k] : NA;
            return f switch { "if" => double.IsNaN(A(0)) ? NA : A(0) != 0 ? A(1) : A(2), "min" => a.Min(), "max" => a.Max(), "ln" => Math.Log(A(0)), "log" => Math.Log10(A(0)), "exp" => Math.Exp(A(0)), "sqrt" => Math.Sqrt(A(0)), "abs" => Math.Abs(A(0)), "pow" => Math.Pow(A(0), A(1)), "round" => Math.Round(A(0), a.Count > 1 ? (int)A(1) : 0, MidpointRounding.AwayFromZero), "sum" => a.Sum(), "avg" => a.Average(), _ => throw new JohaException("Noma'lum funksiya: " + f) };
        }
        throw new JohaException("Formulada tushunarsiz belgi: " + s[i]);
    }
}

/// <summary>Mikrobiologiya: chegaralar bo'yicha S/I/R va ekspert qoidalari.</summary>
public static class Micro
{
    public static string Sir(double? mic, double? zone, Rec? bp)
    {
        if (bp == null) return "";
        if (mic is { } m && (bp.Dn("mic_s") != null || bp.Dn("mic_r") != null)) { if (bp.Dn("mic_s") is { } s && m <= s) return "S"; if (bp.Dn("mic_r") is { } r && m > r) return "R"; return "I"; }
        if (zone is { } z && (bp.Dn("zone_s") != null || bp.Dn("zone_r") != null)) { if (bp.Dn("zone_s") is { } s && z >= s) return "S"; if (bp.Dn("zone_r") is { } r && z < r) return "R"; return "I"; }
        return "";
    }
    public static double? Mic(string s) => Val.D(Regex.Replace(s ?? "", @"[<>=≤≥\s]", ""));
    public static Rec? Find(IEnumerable<Rec> bps, string org, string grp, string abx, string std) =>
        bps.Where(b => b.S("abx") == abx && (std == "" || b.S("std") == std) && (b.S("grp") == org || b.S("grp") == grp)).OrderByDescending(b => b.S("grp") == org).FirstOrDefault();
}
