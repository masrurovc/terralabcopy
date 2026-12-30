using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace JohaLab.Client;

/// <summary>Ish maydoni: oynalar Windows'dagidek ustma-ust, yonma-yon yoki to'liq turadi. To'liq oyna ostidagilari chizilmaydi.</summary>
public sealed class Desk : Panel
{
    int z = 10; readonly Border ghost = new() { IsHitTestVisible = false, IsVisible = false, CornerRadius = new(6), BorderThickness = new(2), Opacity = .55, ZIndex = 1_000_000 }; readonly Control empty; Rect gr;
    public Desk(Control empty) { this.empty = empty; ClipToBounds = true; empty.ZIndex = 0; Children.Add(empty); ghost.Bg("Sel").Ln("Accent", new Thickness(2)); Children.Add(ghost); }
    public IEnumerable<Mdi> Wins => Children.OfType<Mdi>(); public Mdi? Top => Wins.Where(w => !w.Mini).OrderByDescending(w => w.ZIndex).FirstOrDefault(); public int Order(Mdi w) => w.ZIndex;
    public void Front(Mdi w) { w.ZIndex = ++z; Lay(); }
    /// <summary>Qaysi oyna ko'rinishini hisoblaydi: to'liq ochilgan oyna ostidagilar yashirin turadi, xotira va chizish tejaladi.</summary>
    public void Lay() { bool cover = false; Mdi? first = null; foreach (var w in Wins.OrderByDescending(w => w.ZIndex).ToList()) { if (w.Mini) { w.IsVisible = false; continue; } first ??= w; w.IsVisible = !cover; w.Look(w == first); if (w.St == "m") cover = true; } empty.IsVisible = first == null; InvalidateMeasure(); InvalidateArrange(); }
    public Rect Place(string st, Rect r, Size s) { double w = s.Width, h = s.Height, a = Math.Round(w / 2), b = Math.Round(h / 2); return st switch { "m" => new(0, 0, w, h), "l" => new(0, 0, a, h), "r" => new(a, 0, w - a, h), "tl" => new(0, 0, a, b), "tr" => new(a, 0, w - a, b), "bl" => new(0, b, a, h - b), "br" => new(a, b, w - a, h - b), _ => Fit(r, s) }; }
    static Rect Fit(Rect r, Size s) { double w = Math.Min(Math.Max(r.Width, Mdi.MinW), Math.Max(200, s.Width)), h = Math.Min(Math.Max(r.Height, Mdi.MinH), Math.Max(120, s.Height)); return new(Math.Clamp(r.X, -(w - 140), Math.Max(0, s.Width - 140)), Math.Clamp(r.Y, 0, Math.Max(0, s.Height - 36)), w, h); }
    protected override Size MeasureOverride(Size s) { var f = new Size(double.IsFinite(s.Width) ? s.Width : 1200, double.IsFinite(s.Height) ? s.Height : 700); foreach (var c in Children) if (c is Mdi w) w.Measure(Place(w.St, w.R, f).Size); else c.Measure(c == ghost ? gr.Size : f); return f; }
    protected override Size ArrangeOverride(Size s) { foreach (var c in Children) c.Arrange(c is Mdi w ? Place(w.St, w.R, s) : c == ghost ? gr : new Rect(s)); return s; }
    public void Ghost(string? st) { ghost.IsVisible = st != null; if (st != null) { var r = Place(st, default, Bounds.Size); gr = r.Deflate(5); InvalidateMeasure(); InvalidateArrange(); } }
}

/// <summary>Bitta ish oynasi: sarlavhasidan ushlab suriladi, chetidan tortib o'lchami o'zgaradi, chetga olib borilsa yarim yoki chorak ekranga joylashadi.</summary>
public sealed class Mdi : Border
{
    public const double MinW = 440, MinH = 230, Bar = 36; public readonly View V; public string St = "m"; public bool Mini; public Rect R; readonly ScrollViewer body = new() { HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto, VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto, AllowAutoHide = false }; readonly Desk d; readonly Border bar; readonly Button max; readonly Panel grips = new(); readonly TextBlock title; readonly Border top; public Action? Act, Hide, Shut, Changed; public Func<ContextMenu>? Menu; Point p0; Rect r0; bool down, moving; string? snap;
    public Mdi(Desk d, View v, string hint)
    {
        this.d = d; V = v; ClipToBounds = true; Button B(string ic, string tip, Action go, bool red = false) { var i = new Ico(ic, 14); var b = new Button { Content = i, Width = 42, Height = Bar - 1, Padding = new(0), CornerRadius = new(0), HorizontalContentAlignment = HorizontalAlignment.Center }; b.Classes.Add("flat"); b.Height = Bar - 1; b.Tip(tip); b.Click += (_, _) => go(); if (red) { b.PointerEntered += (_, _) => { b.Resources["ButtonBackgroundPointerOver"] = new SolidColorBrush(Color.Parse("#D3203F")); b.Background = new SolidColorBrush(Color.Parse("#D3203F")); i.Fill = Brushes.White; }; b.PointerExited += (_, _) => { b.ClearValue(Button.BackgroundProperty); i.ClearValue(Ico.FillProperty); }; } return b; }
        title = new TextBlock { Text = Tr.T(v.Title), FontSize = 13.5, FontWeight = FontWeight.SemiBold, VerticalAlignment = VerticalAlignment.Center }; var h = U.T(hint, "dim"); h.VerticalAlignment = VerticalAlignment.Center; h.TextTrimming = TextTrimming.CharacterEllipsis; max = B("square", "Kattalashtirish", () => Toggle()); var btns = U.H(0, B("minus", "Yig'ish", () => Hide?.Invoke()), max, B("x", "Yopish (Ctrl+W)", () => Shut?.Invoke(), true)); top = new Border { Height = 2, IsVisible = false }.Bg("Accent");
        bar = new Border { Height = Bar, Background = Brushes.Transparent, Child = U.Cols("auto,auto,*,auto", new Ico(v.Icon, 16).Res(Ico.FillProperty, "Accent").M(13, 0, 9, 0), title, h.M(14, 0, 10, 0), btns) }.Bg("Paper").Ln("Line2", new Thickness(0, 0, 0, 1)); Host(true); body.SizeChanged += (_, _) => Room(); Child = new Panel { Children = { U.Rows("auto,*", bar, body), top.At(HorizontalAlignment.Stretch, VerticalAlignment.Top), grips } }; this.Bg("Bench"); Grips(); AddHandler(PointerPressedEvent, (_, _) => Act?.Invoke(), RoutingStrategies.Tunnel, true);
        bar.PointerPressed += (_, e) => { if (e.Source is Visual q && (q is Button || q.FindAncestorOfType<Button>() != null)) return; var pr = e.GetCurrentPoint(bar).Properties; if (pr.IsRightButtonPressed) { Menu?.Invoke().Open(bar); return; } if (!pr.IsLeftButtonPressed) return; if (e.ClickCount == 2) { Toggle(); return; } down = true; moving = false; p0 = e.GetPosition(d); r0 = Now; e.Pointer.Capture(bar); }; bar.PointerMoved += (_, e) => { if (down) Move(e.GetPosition(d)); }; bar.PointerReleased += (_, e) => { if (!down) return; down = false; e.Pointer.Capture(null); d.Ghost(null); if (moving) { if (snap != null) Set(snap); else Changed?.Invoke(); } snap = null; }; bar.PointerCaptureLost += (_, _) => { down = false; d.Ghost(null); };
    }
    /// <summary>Oyna juda kichraytirilsa, ichidagi narsa siqilib buzilmaydi: eng kichik o'lchamida qoladi va aylantirish chizig'i chiqadi.</summary>
    static readonly Dictionary<string, (double w, double h)> Least = new() { ["neworder"] = (1020, 640), ["cash"] = (900, 560), ["results"] = (940, 540), ["issue"] = (960, 520), ["micro"] = (940, 560), ["samples"] = (860, 440), ["doctor"] = (980, 520), ["diag"] = (980, 520), ["dash"] = (1080, 560), ["stations"] = (900, 460), ["cube"] = (1080, 520), ["blanks"] = (960, 520), ["settings"] = (820, 460), ["orgfin"] = (860, 440), ["qc"] = (920, 500), ["appt"] = (1080, 440), ["proc"] = (1020, 460), ["inpat"] = (820, 460), ["reports"] = (820, 460), ["runs"] = (860, 460), ["forms"] = (820, 460), ["links"] = (880, 440), ["tests"] = (900, 460), ["market"] = (820, 460), ["cabnew"] = (900, 560), ["analyzers"] = (1000, 420), ["bonus"] = (960, 420), ["dirs"] = (1020, 420), ["patients"] = (1040, 420), ["prices"] = (1200, 420), ["archive"] = (960, 420), ["qcx"] = (1000, 460), ["users"] = (980, 440), ["sqls"] = (940, 400), ["translate"] = (940, 400), ["money"] = (980, 420), ["tatpage"] = (900, 480), ["ships"] = (900, 420), ["anmsgs"] = (900, 400), ["store"] = (900, 460), ["stockdocs"] = (860, 460), ["share"] = (900, 420), ["funcs"] = (860, 400), ["control"] = (860, 480), ["xp"] = (900, 460), ["help"] = (800, 420) };
    public void Host(bool on) { if (on) { body.Content = V; Room(); } else { body.Content = null; V.Width = V.Height = double.NaN; } }
    bool fullWas; void Room() { if (body.Content != V || body.Bounds.Width < 20) return; var (w, h) = St == "m" ? (640, 360) : Least.GetValueOrDefault(V.Vid, (700, 380)); double W = body.Bounds.Width, H = body.Bounds.Height; bool sx = w > W, sy = h > H - (sx ? 12 : 0); if (!sx && sy) sx = w > W - 12; if (sx) H -= 12; if (sy) W -= 12; body.HorizontalScrollBarVisibility = sx ? Avalonia.Controls.Primitives.ScrollBarVisibility.Visible : Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled; body.VerticalScrollBarVisibility = sy ? Avalonia.Controls.Primitives.ScrollBarVisibility.Visible : Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled; V.Width = Math.Max(W, w); V.Height = Math.Max(H, h); }
    public Rect Now => d.Place(St, R, d.Bounds.Size); public void Rename(string t) => title.Text = Tr.T(t);
    void Move(Point p)
    {
        if (!moving) { if (Math.Abs(p.X - p0.X) + Math.Abs(p.Y - p0.Y) < 7) return; moving = true; if (St != "n") { double k = (p0.X - r0.X) / Math.Max(1, r0.Width); St = "n"; r0 = new(p0.X - R.Width * k, Math.Max(0, p0.Y - Bar / 2), R.Width, R.Height); } } R = new(r0.X + p.X - p0.X, Math.Max(0, r0.Y + p.Y - p0.Y), r0.Width, r0.Height); double W = d.Bounds.Width, H = d.Bounds.Height; bool l = p.X <= 8, r = p.X >= W - 8, t = p.Y <= 3; snap = l ? p.Y < H * .2 ? "tl" : p.Y > H * .8 ? "bl" : "l" : r ? p.Y < H * .2 ? "tr" : p.Y > H * .8 ? "br" : "r" : t ? "m" : null; d.Ghost(snap); d.Lay();
    }
    public void Toggle() => Set(St == "m" ? "n" : "m");
    public void Set(string st) { St = st; Mini = false; d.Lay(); Changed?.Invoke(); }
    /// <summary>Faol oynaning sarlavhasi ustida rangli chiziq bo'ladi; to'liq ochilganda ramka va soya kerak emas.</summary>
    public void Look(bool on)
    {
        bool f = St == "m"; CornerRadius = new(f ? 0 : 6); BorderThickness = new(f ? 0 : 1); this.Ln(on ? "Ink3" : "Line", BorderThickness); BoxShadow = f ? default : BoxShadows.Parse(on ? "0 8 28 0 #38000A30" : "0 2 10 0 #20000A30"); top.IsVisible = on && !f; title.Opacity = on ? 1 : .62; grips.IsVisible = !f; if (fullWas != f) { fullWas = f; Room(); } max.Content = new Ico(f ? "copy" : "square", 13); ToolTip.SetTip(max, Tr.T(f ? "Oldingi o'lchamga qaytarish" : "Kattalashtirish"));
    }
    void Grips()
    {
        void G(HorizontalAlignment h, VerticalAlignment v, int dx, int dy, StandardCursorType c)
        {
            bool cor = dx != 0 && dy != 0; var g = new Border { Background = Brushes.Transparent, HorizontalAlignment = h, VerticalAlignment = v, Width = cor ? 12 : dx != 0 ? 6 : double.NaN, Height = cor ? 12 : dy != 0 ? 6 : double.NaN, Cursor = new Cursor(c) }; bool on = false; Point a = default; Rect b = default; g.PointerPressed += (_, e) => { if (!e.GetCurrentPoint(g).Properties.IsLeftButtonPressed) return; on = true; a = e.GetPosition(d); b = Now; e.Pointer.Capture(g); e.Handled = true; }; g.PointerMoved += (_, e) => { if (!on) return; var p = e.GetPosition(d); double x = b.X, y = b.Y, w = b.Width, q = b.Height; if (dx > 0) w = Math.Max(MinW, b.Width + p.X - a.X); if (dx < 0) { w = Math.Max(MinW, b.Width - (p.X - a.X)); x = b.Right - w; } if (dy > 0) q = Math.Max(MinH, b.Height + p.Y - a.Y); if (dy < 0) { q = Math.Max(MinH, b.Height - (p.Y - a.Y)); y = b.Bottom - q; if (y < 0) { q += y; y = 0; } } St = "n"; R = new(x, y, w, q); d.Lay(); }; g.PointerReleased += (_, e) => { if (!on) return; on = false; e.Pointer.Capture(null); Changed?.Invoke(); }; grips.Children.Add(g);
        }
        var H = HorizontalAlignment.Stretch; var V_ = VerticalAlignment.Stretch; G(HorizontalAlignment.Left, V_, -1, 0, StandardCursorType.SizeWestEast); G(HorizontalAlignment.Right, V_, 1, 0, StandardCursorType.SizeWestEast); G(H, VerticalAlignment.Top, 0, -1, StandardCursorType.SizeNorthSouth); G(H, VerticalAlignment.Bottom, 0, 1, StandardCursorType.SizeNorthSouth);
        G(HorizontalAlignment.Left, VerticalAlignment.Top, -1, -1, StandardCursorType.TopLeftCorner); G(HorizontalAlignment.Right, VerticalAlignment.Top, 1, -1, StandardCursorType.TopRightCorner); G(HorizontalAlignment.Left, VerticalAlignment.Bottom, -1, 1, StandardCursorType.BottomLeftCorner); G(HorizontalAlignment.Right, VerticalAlignment.Bottom, 1, 1, StandardCursorType.BottomRightCorner);
    }
}
