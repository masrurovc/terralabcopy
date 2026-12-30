using System.Globalization;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Input.TextInput;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Styling;
using Avalonia.Threading;
namespace JohaLab.Mobile;

/// <summary>24×24 vektor belgi.</summary>
public sealed class Ico : Control
{
    static readonly Lazy<Dictionary<string, Geometry>> All = new(() => { using var r = new StreamReader(AssetLoader.Open(new Uri("avares://JohaLab.Mobile/Assets/icons.txt"))); return r.ReadToEnd().Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(l => l.Trim().Split('\t')).ToDictionary(p => p[0], p => (Geometry)StreamGeometry.Parse(p[1])); });
    public static readonly StyledProperty<IBrush?> FillProperty = AvaloniaProperty.Register<Ico, IBrush?>("Fill"); public IBrush? Fill { get => GetValue(FillProperty); set => SetValue(FillProperty, value); } readonly string n; static Ico() => AffectsRender<Ico>(FillProperty); public Ico(string name, double s = 20, string fill = "Ink2") { n = name; Width = Height = s; VerticalAlignment = VerticalAlignment.Center; IsHitTestVisible = false; if (fill != "") this[!FillProperty] = new DynamicResourceExtension(fill); }
    public override void Render(DrawingContext c) { if (!All.Value.TryGetValue(n, out var g)) return; double k = Bounds.Width / 24; using (c.PushTransform(Matrix.CreateScale(k, k))) c.DrawGeometry(null, new Pen(Fill, 1.8, null, PenLineCap.Round, PenLineJoin.Round), g); }
}

/// <summary>Kolba belgisi: suyuqlik darajasi ulanish yoki tayyorlikni ko'rsatadi.</summary>
public sealed class Mark : Control
{
    static readonly Lazy<Dictionary<string, Geometry>> G = new(() => { using var r = new StreamReader(AssetLoader.Open(new Uri("avares://JohaLab.Mobile/Assets/mark.txt"))); return r.ReadToEnd().Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(l => l.Trim().Split('\t')).ToDictionary(p => p[0], p => (Geometry)StreamGeometry.Parse(p[1])); }); public static readonly StyledProperty<double> LevelProperty = AvaloniaProperty.Register<Mark, double>("Level", 1); public double Level { get => GetValue(LevelProperty); set => SetValue(LevelProperty, value); } static Mark() => AffectsRender<Mark>(LevelProperty); public Mark(double h) { Height = h; Width = h * 1000 / 700; IsHitTestVisible = false; }
    static readonly IBrush Liq = new LinearGradientBrush { StartPoint = new(0, 0, RelativeUnit.Relative), EndPoint = new(.3, 1, RelativeUnit.Relative), GradientStops = { new(Color.Parse("#19C8FF"), 0), new(Color.Parse("#0A3BE8"), 1) } }, Orb = new LinearGradientBrush { StartPoint = new(0, .8, RelativeUnit.Relative), EndPoint = new(1, .2, RelativeUnit.Relative), GradientStops = { new(Color.Parse("#0A6BFF"), 0), new(Color.Parse("#10D2FF"), 1) } };
    public override void Render(DrawingContext c) { double k = Bounds.Height / 700; using var _ = c.PushTransform(Matrix.CreateTranslation(-140, -250) * Matrix.CreateScale(k, k)); foreach (var n in new[] { "cap", "bowl", "jay", "foot" }) c.DrawGeometry(Brushes.White, null, G.Value[n]); double lv = Math.Clamp(Level, 0, 1); if (lv > 0) using (c.PushClip(new Rect(380, 805 - 190 * lv, 240, 400))) c.DrawGeometry(Liq, null, G.Value["liquid"]); c.DrawGeometry(Orb, null, G.Value["orbit"]); }
}

/// <summary>Tayyorlik kolbasi: gorizontal idish, ichidagi suyuqlik — tayyor tahlillar ulushi.</summary>
public sealed class Tube(double v, string key) : Control
{
    public override void Render(DrawingContext c) { var r = new Rect(.5, .5, Bounds.Width - 1, Bounds.Height - 1); double q = r.Height / 2; IBrush B(string k) => M.Br(this, k); c.DrawRectangle(B("Line2"), new Pen(B("Glass"), 1), r, q, q); if (v > 0) using (c.PushClip(new RoundedRect(r.Deflate(1.5), q))) c.FillRectangle(B(key), new Rect(0, 0, r.Width * Math.Clamp(v, .06, 1), Bounds.Height)); }
}

/// <summary>Qiymatning me'yor oralig'idagi o'rni yoki vaqt bo'yicha chizig'i.</summary>
public sealed class Spark(List<Rec> P, double lo, double hi) : Control
{
    public override void Render(DrawingContext c) { double w = Bounds.Width, h = Bounds.Height - 18; if (P.Count == 0) return; IBrush B(string k) => M.Br(this, k); var v = P.Select(p => p.D("num")).ToList(); double a = v.Min(), b = v.Max(); if (hi > lo) { a = Math.Min(a, lo); b = Math.Max(b, hi); } double pad = (b - a) * .12; if (pad == 0) pad = Math.Max(1, Math.Abs(a) * .1); a -= pad; b += pad; double X(int i) => P.Count == 1 ? w / 2 : 14 + i * (w - 28) / (P.Count - 1); double Y(double q) => 4 + (b - q) / (b - a) * (h - 8); if (hi > lo) { c.FillRectangle(B("OkBg"), new Rect(0, Y(hi), w, Math.Max(1, Y(lo) - Y(hi)))); } var pen = new Pen(B("Accent"), 2); for (int i = 1; i < P.Count; i++) c.DrawLine(pen, new Point(X(i - 1), Y(v[i - 1])), new Point(X(i), Y(v[i]))); for (int i = 0; i < P.Count; i++) c.DrawEllipse(B(P[i].B("abn") ? "Crit" : "Accent"), new Pen(B("Paper"), 2), new Point(X(i), Y(v[i])), 5, 5); foreach (var i in new[] { 0, P.Count - 1 }.Distinct()) { var t = new FormattedText(Dt.Loc(P[i].L("at")).ToString("dd.MM.yy"), CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface(M.Body), 12, B("Ink2")); c.DrawText(t, new Point(i == 0 ? 0 : w - t.Width, h + 2)); } }
}

public static class M
{
    public static readonly FontFamily Body = new("avares://JohaLab.Mobile/Assets/Fonts#Joha Text"), Head = new("avares://JohaLab.Mobile/Assets/Fonts#Joha Display");
    public static IBrush Br(Control c, string k) => c.TryFindResource(k, c.ActualThemeVariant, out var v) && v is IBrush b ? b : Brushes.Magenta;
    public static T Res<T>(this T c, AvaloniaProperty p, string k) where T : StyledElement { c[!p] = new DynamicResourceExtension(k); return c; } public static Border Bg(this Border b, string k) => b.Res(Border.BackgroundProperty, k); public static T Mg<T>(this T c, double l, double t = 0, double r = 0, double b = 0) where T : Layoutable { c.Margin = new(l, t, r, b); return c; }
    public static TextBlock Tx(string s, double size = 15, string fg = "Ink", FontWeight w = FontWeight.Normal) { var t = new TextBlock { Text = s, FontSize = size, FontWeight = w, TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center }; return t.Res(TextBlock.ForegroundProperty, fg); } public static TextBlock T(string s, double size = 15, string fg = "Ink", FontWeight w = FontWeight.Normal) => Tx(Til.T(s), size, fg, w); public static TextBlock B(string s, double size = 15, string fg = "Ink") => Tx(s, size, fg, FontWeight.SemiBold);
    /// <summary>Kiritish maydoni qayta chizilgan sahifaga o'tganda avvalgi joyidan uziladi: ikki ota-onali element ilovani qulatardi.</summary>
    public static T Off<T>(T x) where T : Control { switch (x.Parent) { case Panel p: p.Children.Remove(x); break; case Decorator d: d.Child = null; break; case ContentControl k: k.Content = null; break; } return x; }
    public static StackPanel V(double gap, params Control?[] c) { var p = new StackPanel { Spacing = gap }; foreach (var x in c) if (x != null) p.Children.Add(Off(x)); return p; } public static StackPanel H(double gap, params Control?[] c) { var p = V(gap, c); p.Orientation = Orientation.Horizontal; return p; }
    public static Grid Cols(string cols, params Control?[] c) { var g = new Grid { ColumnDefinitions = new(cols) }; for (int i = 0; i < c.Length; i++) if (c[i] != null) { Grid.SetColumn(c[i]!, i); g.Children.Add(Off(c[i]!)); } return g; } public static Grid Rows(string rows, params Control?[] c) { var g = new Grid { RowDefinitions = new(rows) }; for (int i = 0; i < c.Length; i++) if (c[i] != null) { Grid.SetRow(c[i]!, i); g.Children.Add(Off(c[i]!)); } return g; }
    public static Border Card(Control c, Action? tap = null, double pad = 14) { var b = new Border { Child = c, Padding = new(pad), CornerRadius = new(8) }.Bg("Paper"); if (tap != null) Tap(b, tap); return b; }
    /// <summary>Bosish: barmoq siljimagan bo'lsa ishlaydi, shunda ro'yxatni surish bosish deb olinmaydi.</summary>
    public static T Tap<T>(T b, Action go) where T : Border { b.Cursor = new Cursor(StandardCursorType.Hand); b.Background ??= Brushes.Transparent; b.Tapped += (_, _) => { b.Opacity = .6; DispatcherTimer.RunOnce(() => b.Opacity = 1, TimeSpan.FromMilliseconds(120)); go(); }; return b; }
    public static Button Btn(string t, string icon, Func<Task> go, bool main = true) { var b = new Button { Content = H(8, icon == "" ? null : new Ico(icon, 19, main ? "White" : "Accent"), T(t, 16, main ? "White" : "Accent", FontWeight.SemiBold)), Height = 50, HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Center, VerticalContentAlignment = VerticalAlignment.Center, CornerRadius = new(8), BorderThickness = new(main ? 0 : 1) }; b.Res(Button.BackgroundProperty, main ? "Go" : "Paper").Res(Button.BorderBrushProperty, "Line"); b.Classes.Add(main ? "go" : "sec"); b.Click += async (_, _) => { if (!b.IsEnabled) return; b.IsEnabled = false; try { await App.Run(go); } finally { b.IsEnabled = true; } }; return b; }
    public static TextBox Box(string hint, string val = "", bool num = false) { var t = new TextBox { Watermark = Til.T(hint), Text = val, Height = 50, FontSize = 17, Padding = new(12, 0), VerticalContentAlignment = VerticalAlignment.Center, CornerRadius = new(8) }; if (num) TextInputOptions.SetContentType(t, TextInputContentType.Digits); return t; }
    /// <summary>Segment: bir-birini istisno qiluvchi tanlov.</summary>
    public static Border Seg((string k, string t)[] o, string cur, Action<string> go, bool raw = false) { var g = new UniformGrid { Rows = 1 }; foreach (var (k, t) in o) { bool on = k == cur; var b = new Border { Child = (raw ? (Func<string, double, string, FontWeight, TextBlock>)((a, b2, c2, d2) => Tx(a, b2, c2, d2)) : (a, b2, c2, d2) => T(a, b2, c2, d2))(t, 14, on ? "Ink" : "Ink2", on ? FontWeight.SemiBold : FontWeight.Normal), CornerRadius = new(7), Height = 36, Margin = new(2) }; ((TextBlock)b.Child).HorizontalAlignment = HorizontalAlignment.Center; ((TextBlock)b.Child).TextWrapping = TextWrapping.NoWrap; if (on) b.Bg("Paper"); g.Children.Add(Tap(b, () => { if (k != cur) go(k); })); } return new Border { Child = g, CornerRadius = new(9) }.Bg("Line2"); }
    public static Control Empty(string icon, string t) => V(10, new Ico(icon, 34, "Ink3") { HorizontalAlignment = HorizontalAlignment.Center }, Center(T(t, 15, "Ink2"))).Mg(24, 60, 24, 0); public static TextBlock Center(TextBlock t) { t.TextAlignment = TextAlignment.Center; t.HorizontalAlignment = HorizontalAlignment.Center; return t; }
}
