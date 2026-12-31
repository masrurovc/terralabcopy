using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace JohaLab.Client;

/// <summary>Laboratoriya tiliga xos chizmalar: probirka, holat idishi, me'yor chizig'i.</summary>
public static class Dw
{
    public static Typeface Tf, Tm, Tb; static Dw() => Use(new FontFamily(Skin.Own)); public static void Use(FontFamily f) { Tf = new(f); Tm = new(f, weight: FontWeight.Medium); Tb = new(f, weight: FontWeight.SemiBold); }
    public static readonly Typeface Td = new("avares://JohaLAB/Assets/Fonts#Joha Display");
    public static FormattedText Ft(string s, Typeface f, double size, IBrush b, double max = 0) { var t = new FormattedText(s, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, f, size, b); if (max > 0) { t.MaxTextWidth = max; t.MaxLineCount = 1; t.Trimming = TextTrimming.CharacterEllipsis; } return t; }
    public static void Txt(DrawingContext c, string s, Rect r, Typeface f, double size, IBrush b, char al = 'l') { if (s == "" || r.Width < 4) return; var t = Ft(s, f, size, b, r.Width); double x = al == 'r' ? r.Right - Math.Min(t.Width, r.Width) : al == 'c' ? r.X + (r.Width - Math.Min(t.Width, r.Width)) / 2 : r.X; c.DrawText(t, new Point(x, r.Y + (r.Height - t.Height) / 2)); }
    static readonly Dictionary<string, (IBrush cap, IBrush liq)> cc = new(); static (IBrush, IBrush) Col(string h) { if (!cc.TryGetValue(h, out var v)) { var c = U.C(h); cc[h] = v = (new SolidColorBrush(c), new SolidColorBrush(c, .62)); } return v; }
    public static double Fill(int st) => st switch { 0 => 0, 1 => .38, 2 => .38, 3 => .7, 4 or 5 => 1, _ => 0 };
    /// <summary>Probirka: qopqoq rangi — idish turi, suyuqlik balandligi — namuna qayergacha yetgani.</summary>
    public static void Tube(DrawingContext c, double x, double y, double h, string color, int st, IBrush glass, IBrush bad, double lv = -1)
    {
        double w = h * .4, capH = h * .24, r = w / 2 - .5; var (cap, liq) = Col(color); double bx = x + w * .1, bw = w * .8, by = y + capH, bh = h - capH; var g = new StreamGeometry(); using (var k = g.Open()) { k.BeginFigure(new Point(bx, by), true); k.LineTo(new Point(bx, y + h - bw / 2)); k.ArcTo(new Point(bx + bw, y + h - bw / 2), new Size(bw / 2, bw / 2), 0, false, SweepDirection.CounterClockwise); k.LineTo(new Point(bx + bw, by)); k.EndFigure(true); }
        double f = lv >= 0 ? lv : Fill(st); if (f > 0) { double top = y + h - bh * f * .96; using (c.PushClip(new Rect(bx, top, bw, h))) c.DrawGeometry(liq, null, g); } c.DrawGeometry(null, new Pen(st == 6 ? bad : glass, 1), g); c.DrawRectangle(st == 0 ? null : st == 6 ? bad : cap, st == 0 ? new Pen(cap, 1.3) : null, new Rect(x + .5, y + .5, w - 1, capH - .5), 1.5, 1.5); if (st == 6) c.DrawLine(new Pen(bad, 1.5), new Point(x, y + h), new Point(x + w, y + capH));
    }
    /// <summary>"rang:holat|rang:holat" ko'rinishidagi probirkalar qatori.</summary>
    public static void Tubes(DrawingContext c, Rect r, string s, Control o) { double h = 18, x = r.X; foreach (var p in s.Split('|', StringSplitOptions.RemoveEmptyEntries)) { var i = p.LastIndexOf(':'); if (i < 0 || x + 8 > r.Right) break; Tube(c, x, r.Y + (r.Height - h) / 2, h, p[..i], int.TryParse(p[(i + 1)..], out var st) ? st : 0, o.Br("Glass"), o.Br("Crit")); x += h * .4 + 4; } }
    public static (string key, double lv) ItemLook(int st) => st switch { 0 => ("Ink3", 0), 1 => ("Ink3", .2), 2 => ("Cyan", .4), 3 => ("Cyan", .5), 4 => ("Accent", .65), 5 => ("Accent", .85), 6 or 7 => ("Ok", 1), 8 => ("Warn", 0), _ => ("Ink3", 0) };
    /// <summary>Tahlil holati: gorizontal idish va matn.</summary>
    public static void Status(DrawingContext c, Rect r, string text, string key, double lv, Control o, bool strike = false) { double w = 26, h = 8, y = r.Y + (r.Height - h) / 2; var b = o.Br(key); c.DrawRectangle(null, new Pen(lv > 0 ? b : o.Br("Glass"), 1), new Rect(r.X + .5, y + .5, w, h - 1), 4, 4); if (lv > 0) { using (c.PushClip(new Rect(r.X, y, 1 + w * lv, h))) c.DrawRectangle(b, null, new Rect(r.X + .5, y + .5, w, h - 1), 4, 4); } Txt(c, text, new Rect(r.X + w + 8, r.Y, r.Width - w - 8, r.Height), Tm, 12, key is "Ink3" ? o.Br("Ink2") : key == "Cyan" ? o.Br("Ink") : b); }
    /// <summary>Uzun holat chizig'i: bajarilgan qismi yashil, qolgani qizil. To'lov va natija ro'yxatlarida bir qarashda ko'rinadi.</summary>
    public static void Line(DrawingContext c, Rect r, double k, Control o, string ok = "Ok", string bad = "Crit") { double h = 9, y = r.Y + (r.Height - h) / 2; var q = new Rect(r.X, y, Math.Max(10, r.Width), h); k = Math.Clamp(k, 0, 1); if (k is > 0 and < 1) k = Math.Clamp(k, 14 / q.Width, 1 - 14 / q.Width); if (k < 1) c.DrawRectangle(o.Br(bad), null, q, h / 2, h / 2); if (k >= 1) c.DrawRectangle(o.Br(ok), null, q, h / 2, h / 2); else if (k > 0) { double w = q.Width * k; using (c.PushClip(new Rect(q.X, y, w, h))) c.DrawRectangle(o.Br(ok), null, q, h / 2, h / 2); c.FillRectangle(o.Br("Paper"), new Rect(q.X + w - 1, y, 2, h)); } }
    /// <summary>Qiymatning me'yor oralig'idagi o'rni.</summary>
    public static void Range(DrawingContext c, Rect r, double? v, double? lo, double? hi, int flag, Control o) { if (v is not { } n || lo is not { } a || hi is not { } b || b <= a) return; double y = r.Y + r.Height / 2, s = b - a, p0 = a - s * .5, p1 = b + s * .5, t = Math.Clamp((n - p0) / (p1 - p0), .03, .97); c.DrawRectangle(o.Br("Line"), null, new Rect(r.X, y - 1.5, r.Width, 3), 1.5, 1.5); c.DrawRectangle(o.Br("Cyan"), null, new Rect(r.X + r.Width * .25, y - 1.5, r.Width * .5, 3), 1.5, 1.5); c.DrawEllipse(Flag.IsAbn(flag) ? o.Br("Crit") : o.Br("Ink"), new Pen(o.Br("Paper"), 1.5), new Point(r.X + r.Width * t, y), 4.5, 4.5); }
}
