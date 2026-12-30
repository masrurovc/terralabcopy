using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Styling;
using Avalonia.Threading;

namespace JohaLab.Client;

/// <summary>SVG ikon: 24×24 vektor yo'l, matn rangida chiziladi.</summary>
public sealed class Ico : Control
{
    static readonly Lazy<Dictionary<string, Geometry>> All = new(() => { using var r = new StreamReader(AssetLoader.Open(new Uri("avares://JohaLAB/Assets/icons.txt"))); var d = new Dictionary<string, Geometry>(); foreach (var l in r.ReadToEnd().Split('\n', StringSplitOptions.RemoveEmptyEntries)) { var p = l.Trim().Split('\t'); d[p[0]] = StreamGeometry.Parse(p[1]); } return d; });
    public static readonly StyledProperty<string> NameKeyProperty = AvaloniaProperty.Register<Ico, string>("NameKey", ""); public static readonly StyledProperty<IBrush?> FillProperty = AvaloniaProperty.Register<Ico, IBrush?>("Fill");
    public string NameKey { get => GetValue(NameKeyProperty); set => SetValue(NameKeyProperty, value); } public IBrush? Fill { get => GetValue(FillProperty); set => SetValue(FillProperty, value); }
    static Ico() { AffectsRender<Ico>(NameKeyProperty, FillProperty, TextElement.ForegroundProperty); }
    public Ico(string n, double s = 16) { NameKey = n; Width = Height = s; VerticalAlignment = VerticalAlignment.Center; IsHitTestVisible = false; }
    public override void Render(DrawingContext c) => Draw(c, NameKey, new Rect(Bounds.Size), Fill ?? GetValue(TextElement.ForegroundProperty));
    public static void Draw(DrawingContext c, string n, Rect r, IBrush? b, double w = 1.7) { if (n == "" || !All.Value.TryGetValue(n, out var g)) return; double k = r.Width / 24; using (c.PushTransform(Matrix.CreateScale(k, k) * Matrix.CreateTranslation(r.X, r.Y))) c.DrawGeometry(null, new Pen(b, w, null, PenLineCap.Round, PenLineJoin.Round), g); }
}

/// <summary>JohaLAB belgisi: kolba suyuqligi darajasi ish jarayonini ko'rsatadi (0..1).</summary>
public sealed class Mark : Control
{
    static readonly Lazy<Dictionary<string, Geometry>> G = new(() => { using var r = new StreamReader(AssetLoader.Open(new Uri("avares://JohaLAB/Assets/mark.txt"))); return r.ReadToEnd().Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(l => l.Trim().Split('\t')).ToDictionary(p => p[0], p => (Geometry)StreamGeometry.Parse(p[1])); });
    public static readonly StyledProperty<double> LevelProperty = AvaloniaProperty.Register<Mark, double>("Level", 1); public double Level { get => GetValue(LevelProperty); set => SetValue(LevelProperty, value); } readonly bool light; static Mark() => AffectsRender<Mark>(LevelProperty);
    public Mark(double h, bool onDark = true) { Height = h; Width = h * 1000 / 700; light = onDark; IsHitTestVisible = false; }
    static readonly IBrush Liq = new LinearGradientBrush { StartPoint = new(0, 0, RelativeUnit.Relative), EndPoint = new(.3, 1, RelativeUnit.Relative), GradientStops = { new(Color.Parse("#19C8FF"), 0), new(Color.Parse("#0A3BE8"), 1) } }, Orb = new LinearGradientBrush { StartPoint = new(0, .8, RelativeUnit.Relative), EndPoint = new(1, .2, RelativeUnit.Relative), GradientStops = { new(Color.Parse("#10D2FF"), 0), new(Color.Parse("#0A6BFF"), .55), new(Color.Parse("#14C4FF"), 1) } }, Wh = new LinearGradientBrush { StartPoint = new(0, 0, RelativeUnit.Relative), EndPoint = new(0, 1, RelativeUnit.Relative), GradientStops = { new(Colors.White, 0), new(Color.Parse("#CDD6F2"), 1) } }, Dk = new SolidColorBrush(Color.Parse("#0A1747"));
    public override void Render(DrawingContext c)
    {
        double k = Bounds.Height / 700; using var _ = c.PushTransform(Matrix.CreateTranslation(-140, -250) * Matrix.CreateScale(k, k)); var w = light ? Wh : Dk; foreach (var n in new[] { "cap", "bowl", "jay", "foot" }) c.DrawGeometry(w, null, G.Value[n]); double lv = Math.Clamp(Level, 0, 1);
        if (lv > 0) { double top = 805 - 190 * lv; using (c.PushClip(new Rect(380, top, 240, 400))) c.DrawGeometry(Liq, null, G.Value["liquid"]); if (lv > .6) foreach (var (x, y, r) in new[] { (552.0, 546.0, 20.0), (517.0, 599.0, 16.0) }) c.DrawEllipse(new SolidColorBrush(Color.Parse("#3FC8FF")), null, new Point(x, y), r, r); }
        c.DrawGeometry(Orb, null, G.Value["orbit"]);
    }
}

public static class U
{
    public static T Res<T>(this T c, AvaloniaProperty p, string key) where T : StyledElement { c[!p] = new DynamicResourceExtension(key); return c; }
    public static TextBlock Fg(this TextBlock t, string k) => t.Res(TextBlock.ForegroundProperty, k); public static Border Bg(this Border b, string k) => b.Res(Border.BackgroundProperty, k); public static T Bgp<T>(this T b, string k) where T : Panel => b.Res(Panel.BackgroundProperty, k); public static Border Ln(this Border b, string k, Thickness t) { b.BorderThickness = t; return b.Res(Border.BorderBrushProperty, k); }
    public static IBrush Br(this Control c, string k) => c is JGrid { Inv: true } && JGrid.InvBr.TryGetValue(k, out var iv) ? iv : c.TryFindResource(k, c.ActualThemeVariant, out var v) && v is IBrush b ? b : Brushes.Magenta;
    public static TextBlock T(string s, string cls = "", string fg = "") { var t = new TextBlock { Text = Tr.T(s), VerticalAlignment = VerticalAlignment.Center }; foreach (var c in cls.Split(' ', StringSplitOptions.RemoveEmptyEntries)) t.Classes.Add(c); if (fg != "") t.Fg(fg); return t; }
    public static TextBlock Tx(string s, string cls = "", string fg = "") { var t = T("", cls, fg); t.Text = Til.Q(s); return t; }
    public static StackPanel H(double gap, params Control?[] c) { var p = new StackPanel { Orientation = Orientation.Horizontal, Spacing = gap }; foreach (var x in c) if (x != null) p.Children.Add(x); return p; }
    public static StackPanel V(double gap, params Control?[] c) { var p = new StackPanel { Spacing = gap }; foreach (var x in c) if (x != null) p.Children.Add(x); return p; }
    public static WrapPanel W(double gap, params Control?[] c) { var p = new WrapPanel(); foreach (var x in c) if (x != null) { x.Margin = new Thickness(0, 0, gap, gap); p.Children.Add(x); } return p; }
    /// <summary>Grid: ustunlar "auto,*,200", bolalar tartib bilan joylanadi (bitta qator) yoki rows berilsa ustun bo'ylab.</summary>
    public static Grid Cols(string cols, params Control?[] c) { var g = new Grid { ColumnDefinitions = new ColumnDefinitions(cols) }; for (int i = 0; i < c.Length; i++) if (c[i] != null) { Grid.SetColumn(c[i]!, i); g.Children.Add(c[i]!); } return g; }
    public static Grid Rows(string rows, params Control?[] c) { var g = new Grid { RowDefinitions = new RowDefinitions(rows) }; for (int i = 0; i < c.Length; i++) if (c[i] != null) { Grid.SetRow(c[i]!, i); g.Children.Add(c[i]!); } return g; }
    public static Control Split(string cols, Control a, Control b, bool vert = false) { var g = vert ? new Grid { RowDefinitions = new RowDefinitions(cols) } : new Grid { ColumnDefinitions = new ColumnDefinitions(cols) }; var s = new GridSplitter { ResizeDirection = vert ? GridResizeDirection.Rows : GridResizeDirection.Columns }; if (vert) { Grid.SetRow(s, 1); Grid.SetRow(b, 2); s.HorizontalAlignment = HorizontalAlignment.Stretch; s.Height = 6; } else { Grid.SetColumn(s, 1); Grid.SetColumn(b, 2); s.Width = 6; } g.Children.Add(a); g.Children.Add(s); g.Children.Add(b); return g; }
    public static Border Sheet(Control c, double pad = 0) => new Border { Child = c, Padding = new Thickness(pad), CornerRadius = new CornerRadius(4), ClipToBounds = true }.Bg("Paper").Ln("Line", new Thickness(1));
    public static Border Box(Control c, string bg, double pad = 10, double r = 3) => new Border { Child = c, Padding = new Thickness(pad), CornerRadius = new CornerRadius(r) }.Bg(bg);
    public static Border Hr(double m = 8) => new Border { Height = 1, Margin = new Thickness(0, m) }.Bg("Line2");
    public static ScrollViewer Scroll(Control c) => new() { Content = c, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled };
    public static T At<T>(this T c, HorizontalAlignment h = HorizontalAlignment.Stretch, VerticalAlignment v = VerticalAlignment.Center) where T : Layoutable { c.HorizontalAlignment = h; c.VerticalAlignment = v; return c; }
    public static T M<T>(this T c, double l, double t = 0, double r = 0, double b = 0) where T : Layoutable { c.Margin = new Thickness(l, t, r, b); return c; } public static T Wd<T>(this T c, double w) where T : Layoutable { c.Width = w; return c; } public static T Ht<T>(this T c, double w) where T : Layoutable { c.Height = w; return c; } public static T Tip<T>(this T c, string s) where T : Control { ToolTip.SetTip(c, Tr.T(s)); return c; }
    public static Control Lbl(string icon, string text, double s = 16) => icon == "" ? T(text) : text == "" ? new Ico(icon, s) : H(7, new Ico(icon, s), T(text));
    public static Button Btn(string text, string icon, Func<Task> go, string cls = "", string tip = "") { var b = new Button { Content = Lbl(icon, text) }; foreach (var c in cls.Split(' ', StringSplitOptions.RemoveEmptyEntries)) b.Classes.Add(c); if (tip != "") b.Tip(tip); if (text == "") b.Padding = new Thickness(7, 0); b.Click += async (_, _) => { b.IsEnabled = false; try { await Run(go, b); } finally { b.IsEnabled = true; } }; return b; }
    public static Button Btn(string text, string icon, Action go, string cls = "", string tip = "") => Btn(text, icon, () => { go(); return Task.CompletedTask; }, cls, tip);
    /// <summary>Amalni bajaradi, xatoni foydalanuvchiga tushunarli ko'rsatadi.</summary>
    public static async Task Run(Func<Task> f, Control? at = null) { try { await f(); } catch (NetError e) { if (e.Code == "must") { await Views.Login.ChangePass(at, true); return; } Shell.Say(e.Message, true); } catch (JohaException e) { Shell.Say(e.Message, true); } catch (OperationCanceledException) { } catch (Exception e) { App.LogErr(e); Shell.Say(Tr.T("Dasturda xato: ") + e.Message, true); } }
    public static void Go(Func<Task> f, Control? at = null) => _ = Run(f, at);
    public static void Later(Action a, int ms = 0) { if (ms == 0) Dispatcher.UIThread.Post(a, DispatcherPriority.Background); else DispatcherTimer.RunOnce(a, TimeSpan.FromMilliseconds(ms)); }
    /// <summary>Yozish to'xtagach ishlaydigan qidiruv.</summary>
    public static Action Debounce(Action a, int ms = 260) { DispatcherTimer? t = null; return () => { t?.Stop(); t = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(ms) }; t.Tick += (_, _) => { t.Stop(); a(); }; t.Start(); }; }
    public static Color C(string hex, string def = "#A3ACBA") => Color.TryParse(hex, out var c) || Color.TryParse(def, out c) ? c : Colors.Gray;
}
