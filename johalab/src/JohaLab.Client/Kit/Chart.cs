using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;

namespace JohaLab.Client;

public sealed class Series { public string Name = "", Color = "Accent"; public List<(double x, double y, string tip, int st)> P = new(); public bool Line = true, Dots = true, Bars; }

/// <summary>Nazorat va dinamika grafigi: gorizontal chegaralar, nuqtalar ustida izoh.</summary>
public sealed class Chart : Control
{
    public List<Series> S = new();
    /// <summary>Yozuv har nuqtaning o'z ostida turadi (oylar, nomlar).</summary>
    public bool XInt;
    public List<(double y, string label, string color, bool dash)> Lines = new(); public (double lo, double hi)? Band; public List<(double lo, double hi, string color)> Zones = new(); public Func<double, string> XF = v => Fmt.Num(v), YF = v => Fmt.Num(v, 2); public double? Y0, Y1; public string Empty = "Ma'lumot yo'q"; public Action<int, int>? Click; int hs = -1, hp = -1; public bool Diagonal;
    Rect Plot => new(56, 12, Math.Max(10, Bounds.Width - (Lines.Count > 0 ? 132 : 72)), Math.Max(10, Bounds.Height - 40)); (double a, double b, double c, double d) Rng() { var xs = S.SelectMany(s => s.P.Select(p => p.x)).DefaultIfEmpty(0); var ys = S.SelectMany(s => s.P.Select(p => p.y)).Concat(Lines.Select(l => l.y)).Concat(Band is { } b ? new[] { b.lo, b.hi } : Array.Empty<double>()).DefaultIfEmpty(0); double a = xs.Min(), z = xs.Max(), lo = Y0 ?? ys.Min(), hi = Y1 ?? ys.Max(); if (S.Any(s => s.Bars)) { lo = Math.Min(0, lo); a -= .6; z += .6; if (hi < 5 && lo == 0 && ys.All(v => v == Math.Floor(v))) hi = 5; } if (a == z) { a -= 1; z += 1; } if (lo == hi) { lo -= 1; hi += 1; } double pad = (hi - lo) * .07; if (Y0 == null && !(S.Any(s => s.Bars) && lo == 0)) lo -= pad; if (Y1 == null) hi += pad; return (a, z, lo, hi); }
    public void Update() { hs = hp = -1; InvalidateVisual(); }
    public override void Render(DrawingContext c)
    {
        IBrush ink = this.Br("Ink"), i2 = this.Br("Ink2"), ln = this.Br("Line2"); c.FillRectangle(this.Br("Paper"), new Rect(Bounds.Size)); var p = Plot; if (S.All(s => s.P.Count == 0)) { Dw.Txt(c, Tr.T(Empty), new Rect(20, 0, Bounds.Width - 40, Bounds.Height), Dw.Tf, 13, i2, 'c'); return; }
        var (x0, x1, y0, y1) = Rng(); double X(double v) => p.X + (v - x0) / (x1 - x0) * p.Width; double Y(double v) => p.Bottom - (v - y0) / (y1 - y0) * p.Height; using (c.PushClip(p.Inflate(6))) { foreach (var z in Zones) c.FillRectangle(new SolidColorBrush(((ISolidColorBrush)this.Br(z.color)).Color, .5), new Rect(p.X, Y(Math.Min(z.hi, y1)), p.Width, Math.Max(0, Y(Math.Max(z.lo, y0)) - Y(Math.Min(z.hi, y1))))); if (Band is { } b) c.FillRectangle(new SolidColorBrush(((ISolidColorBrush)this.Br("Cyan")).Color, .13), new Rect(p.X, Y(b.hi), p.Width, Math.Max(0, Y(b.lo) - Y(b.hi)))); }
        if (Lines.Count == 0) { double st = Nice((y1 - y0) / 5); for (double v = Math.Ceiling(y0 / st) * st; v <= y1; v += st) { c.DrawLine(new Pen(ln, 1), new Point(p.X, Math.Round(Y(v)) + .5), new Point(p.Right, Math.Round(Y(v)) + .5)); Dw.Txt(c, YF(v), new Rect(0, Y(v) - 9, 50, 18), Dw.Tf, 11, i2, 'r'); } }
        foreach (var l in Lines) { double y = Math.Round(Y(l.y)) + .5; c.DrawLine(new Pen(this.Br(l.color), 1, l.dash ? new DashStyle(new[] { 4.0, 4 }, 0) : null), new Point(p.X, y), new Point(p.Right, y)); Dw.Txt(c, YF(l.y), new Rect(0, y - 9, 50, 18), Dw.Tf, 11, i2, 'r'); Dw.Txt(c, l.label, new Rect(p.Right + 8, y - 9, 66, 18), Dw.Tm, 11, this.Br(l.color == "Line" ? "Ink3" : l.color)); }
        if (Diagonal) { double a = Math.Max(x0, y0), b = Math.Min(x1, y1); c.DrawLine(new Pen(this.Br("Ink3"), 1, new DashStyle(new[] { 5.0, 4 }, 0)), new Point(X(a), Y(a)), new Point(X(b), Y(b))); } int nx = S.SelectMany(s => s.P.Select(q => q.x)).Distinct().Take(3).Count(); int nt = nx == 1 ? 1 : Math.Clamp((int)(p.Width / 110), 2, 9); if (S.Any(s => s.Bars)) { var q = S[0].P; int k = Math.Max(1, (int)Math.Ceiling(q.Count * 58 / p.Width)); for (int i = 0; i < q.Count; i += k) Dw.Txt(c, XF(q[i].x), new Rect(X(q[i].x) - 40, p.Bottom + 6, 80, 18), Dw.Tf, 11, i2, 'c'); } else if (XInt) { var q = S.First(s => s.P.Count > 0).P; int k = Math.Max(1, (int)Math.Ceiling(q.Count * 80 / p.Width)); for (int i = 0; i < q.Count; i += k) Dw.Txt(c, XF(q[i].x), new Rect(X(q[i].x) - 40, p.Bottom + 6, 80, 18), Dw.Tf, 11, i2, 'c'); } else for (int i = nx == 1 ? 1 : 0; i <= nt; i++) { double v = nx == 1 ? S.First(s => s.P.Count > 0).P[0].x : x0 + (x1 - x0) * i / nt; Dw.Txt(c, XF(v), new Rect(X(v) - 50, p.Bottom + 6, 100, 18), Dw.Tf, 11, i2, 'c'); }
        using (c.PushClip(p.Inflate(7))) for (int si = 0; si < S.Count; si++)
            {
                var s = S[si]; var br = this.Br(s.Color); if (s.Bars) { double bw = Math.Max(2, p.Width / (x1 - x0) * .62 / S.Count); for (int i = 0; i < s.P.Count; i++) { var q = s.P[i]; double x = X(q.x) - bw * S.Count / 2 + si * bw; c.DrawRectangle(hs == si && hp == i ? this.Br("AccentDeep") : br, null, new Rect(x, Y(Math.Max(0, q.y)), bw - 1, Math.Max(0, Y(0) - Y(q.y))), 1.5, 1.5); } continue; }
                if (s.Line && s.P.Count > 1) { var g = new StreamGeometry(); using (var k = g.Open()) { k.BeginFigure(new Point(X(s.P[0].x), Y(s.P[0].y)), false); foreach (var q in s.P.Skip(1)) k.LineTo(new Point(X(q.x), Y(q.y))); k.EndFigure(false); } c.DrawGeometry(null, new Pen(br, 1.6, null, PenLineCap.Round, PenLineJoin.Round), g); }
                if (s.Dots) for (int i = 0; i < s.P.Count; i++) { var q = s.P[i]; bool h = hs == si && hp == i; var f = q.st switch { 2 => this.Br("Crit"), 1 => this.Br("Warn"), 3 => this.Br("Ink3"), _ => br }; c.DrawEllipse(q.st == 3 ? this.Br("Paper") : f, new Pen(q.st == 3 ? f : this.Br("Paper"), 1.5), new Point(X(q.x), Math.Clamp(Y(q.y), p.Y - 4, p.Bottom + 4)), h ? 6 : 4.2, h ? 6 : 4.2); }
            }
        if (S.Count > 1 && S.All(s => s.Name != "")) { double x = p.X; foreach (var s in S) { c.DrawRectangle(this.Br(s.Color), null, new Rect(x, 0, 10, 4), 2, 2); var t = Dw.Ft(s.Name, Dw.Tm, 11, i2); c.DrawText(t, new Point(x + 14, -5)); x += t.Width + 32; } }
    }
    static double Nice(double v) { if (v <= 0) return 1; double e = Math.Pow(10, Math.Floor(Math.Log10(v))), m = v / e; return (m < 1.5 ? 1 : m < 3.5 ? 2 : m < 7.5 ? 5 : 10) * e; }
    protected override void OnPointerMoved(PointerEventArgs e) { if (S.All(s => s.P.Count == 0)) return; var m = e.GetPosition(this); var p = Plot; var (x0, x1, y0, y1) = Rng(); double best = 200; int a = -1, b = -1; for (int i = 0; i < S.Count; i++) for (int j = 0; j < S[i].P.Count; j++) { var q = S[i].P[j]; double dx = p.X + (q.x - x0) / (x1 - x0) * p.Width - m.X, dy = S[i].Bars ? 0 : p.Bottom - (q.y - y0) / (y1 - y0) * p.Height - m.Y, d = dx * dx + dy * dy; if (d < best) { best = d; a = i; b = j; } } if ((a, b) == (hs, hp)) return; (hs, hp) = (a, b); ToolTip.SetIsOpen(this, false); ToolTip.SetTip(this, a >= 0 && S[a].P[b].tip != "" ? S[a].P[b].tip : null); if (a >= 0) ToolTip.SetIsOpen(this, true); InvalidateVisual(); }
    protected override void OnPointerPressed(PointerPressedEventArgs e) { if (hs >= 0) Click?.Invoke(hs, hp); }
}
