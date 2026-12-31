using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace JohaLab.Client;

/// <summary>Savol va to'ldirish oynasi. JohaLAB ichida ochiladi: Windows'da alohida oyna bo'lib ajralmaydi va dasturdan tashqariga chiqmaydi.</summary>
public class Dlg : ContentControl
{
    protected override Type StyleKeyOverride => typeof(ContentControl); readonly StackPanel left = new() { Orientation = Orientation.Horizontal, Spacing = 8 }, right = new() { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right }; public bool Ok; Func<Task<bool>>? main; readonly Border foot; readonly Control body; readonly TextBlock head = new() { Foreground = Brushes.White, FontWeight = FontWeight.SemiBold, VerticalAlignment = VerticalAlignment.Center }; readonly TranslateTransform at = new(); Panel? shade; Window? win; IInputElement? was; TaskCompletionSource? done; public event EventHandler? Opened, Closed; public string Title { get => head.Text ?? ""; set => head.Text = value; }
    public Dlg(string title, Control body, double w = 560, double h = 0, double pad = 18, string icon = "")
    {
        this.body = body; Focusable = true; Title = Tr.T(title); Width = w; if (h > 0) Height = h; HorizontalAlignment = HorizontalAlignment.Center; VerticalAlignment = VerticalAlignment.Center; HorizontalContentAlignment = HorizontalAlignment.Stretch; VerticalContentAlignment = VerticalAlignment.Stretch; RenderTransform = at; KeyboardNavigation.SetTabNavigation(this, KeyboardNavigationMode.Cycle);
        var x = new Button { Content = new Ico("x", 15), Width = 42, HorizontalContentAlignment = HorizontalAlignment.Center }; x.Classes.Add("chrome"); x.Classes.Add("x"); x.Height = 42; x.Click += (_, _) => Close(); var bar = new Border { Height = 42, CornerRadius = new(6, 6, 0, 0), ClipToBounds = true, Child = U.Cols("*,auto", U.H(9, icon == "" ? null : new Ico(icon, 16) { Fill = new SolidColorBrush(Color.Parse("#5FD0FF")) }, head).M(16), x) }.Bg("Nav"); Drag(bar, false);
        foot = new Border { Padding = new Thickness(18, 11), CornerRadius = new(0, 0, 6, 6), Child = U.Cols("auto,*", left, right), IsVisible = false }.Bg("Tray").Ln("Line", new Thickness(0, 1, 0, 0)); Control inner = pad > 0 ? new ScrollViewer { Content = new Border { Padding = new Thickness(pad), Child = body }, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled } : body; strip = new Border { Background = new SolidColorBrush(Color.Parse("#A3152E")), Padding = new Thickness(18, 8), Child = msg, IsVisible = false }; strip.PointerPressed += (_, _) => strip.IsVisible = false; Control all = U.Rows("auto,auto,*,auto", bar, strip, inner, foot);
        if (h > 0) { var grip = new Border { Width = 16, Height = 16, Background = Brushes.Transparent, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Bottom, Cursor = new Cursor(StandardCursorType.BottomRightCorner) }; Drag(grip, true); all = new Panel { Children = { all, grip } }; } Content = new Border { Child = all, CornerRadius = new(6), BoxShadow = BoxShadows.Parse("0 14 44 0 #55000A30") }.Bg("Paper").Ln("Line", new Thickness(1));
        AddHandler(KeyDownEvent, (_, e) => On(e)); Opened += (_, _) => { if (Content is Control root) Anim.Pop(root); U.Later(() => { if ((body as Form ?? Find<Form>(body)) is { } f) f.FocusFirst(); else if (!IsKeyboardFocusWithin) Focus(); }); };
    }
    void On(KeyEventArgs e) { if (e.Handled) return; if (e.Key == Key.Escape) { Close(); e.Handled = true; } else if (main != null && (e.Key == Key.Enter && e.KeyModifiers == KeyModifiers.Control || e.Key == Key.F10)) { U.Go(async () => { if (await main()) { Ok = true; Close(); } }, this); e.Handled = true; } }
    /// <summary>Klavish oyna ichidan kelmagan bo'lsa ham (fokus yo'qolgan) shu oynaga tegishli.</summary>
    internal void Route(KeyEventArgs e) { if (e.Source is Visual v && (v == this || this.IsVisualAncestorOf(v))) return; On(e); e.Handled = true; }
    /// <summary>Sarlavhasidan ushlab suriladi, burchagidan kattalashadi; ikkalasida ham dastur chegarasidan chiqmaydi.</summary>
    void Drag(Control c, bool size)
    {
        Point? p = null; double x0 = 0, y0 = 0, w0 = 0, h0 = 0; c.PointerPressed += (_, e) => { if (shade == null || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed || e.Source is Visual q && (q is Button || q.FindAncestorOfType<Button>() != null)) return; p = e.GetPosition(shade); x0 = at.X; y0 = at.Y; w0 = Bounds.Width; h0 = Bounds.Height; e.Pointer.Capture(c); };
        c.PointerMoved += (_, e) => { if (p is not { } s || shade == null) return; var d = e.GetPosition(shade) - s; if (size) { double w = Math.Clamp(w0 + d.X, 360, shade.Bounds.Width - 16), h = Math.Clamp(h0 + d.Y, 240, shade.Bounds.Height - 16); Width = w; Height = h; at.X = x0 + (w - w0) / 2; at.Y = y0 + (h - h0) / 2; } else { at.X = x0 + d.X; at.Y = y0 + d.Y; } Keep(); }; c.PointerReleased += (_, e) => { p = null; e.Pointer.Capture(null); };
    }
    void Keep() { if (shade == null) return; double x = Math.Max(0, (shade.Bounds.Width - Bounds.Width) / 2), y = Math.Max(0, (shade.Bounds.Height - Bounds.Height) / 2); at.X = Math.Clamp(at.X, -x, x); at.Y = Math.Clamp(at.Y, -y, y); }
    void Fill() { if (shade == null || win == null) return; double w = win.ClientSize.Width, h = win.ClientSize.Height; shade.Width = w; shade.Height = h; MaxWidth = Math.Max(320, w - 16); MaxHeight = Math.Max(240, Math.Min(940, h - 20)); Keep(); }
    static T? Find<T>(Control c) where T : class { if (c is T t) return t; foreach (var k in Avalonia.LogicalTree.LogicalExtensions.GetLogicalChildren(c).OfType<Control>()) if (Find<T>(k) is { } r) return r; return null; }
    /// <summary>Asosiy tugma: true qaytarsa oyna yopiladi. Ctrl+Enter yoki F10 ham ishlaydi.</summary>
    public Dlg Main(string text, Func<Task<bool>> go, string icon = "check") { main = go; foot.IsVisible = true; right.Children.Add(U.Btn(text, icon, async () => { if (strip != null) strip.IsVisible = false; if (await go()) { Ok = true; Close(); } }, "go", "Ctrl+Enter")); return this; }
    public Dlg Main(string text, Func<Task> go, string icon = "check") => Main(text, async () => { await go(); return true; }, icon);
    public Dlg Cancel(string text = "Bekor qilish") { foot.IsVisible = true; var b = new Button { Content = Tr.T(text) }; b.Click += (_, _) => Close(); right.Children.Insert(0, b); return this; }
    public Dlg Side(Button b) { foot.IsVisible = true; left.Children.Add(b); return this; }
    public async Task<bool> Open(Control? from = null) { var o = from != null && TopLevel.GetTopLevel(from) is Window w ? w : Top; if (o != null) await ShowDialog(o); return Ok; }
    /// <summary>Berilgan asosiy oyna ustida ochadi; ostidagi hamma narsa yopilguncha kutib turadi.</summary>
    public async Task ShowDialog(Window o)
    {
        if (OverlayLayer.GetOverlayLayer(o) is not { } layer) return; win = o; was = o.FocusManager?.GetFocusedElement(); done = new(); shade = new Panel { Background = new SolidColorBrush(Color.Parse("#66050B28")), Children = { this } }; shade.PointerPressed += (_, e) => { if (e.Source == shade && e.GetPosition(shade).Y < 44 && e.GetCurrentPoint(shade).Properties.IsLeftButtonPressed) o.BeginMoveDrag(e); }; o.SizeChanged += Sized; SizeChanged += (_, _) => Keep(); o.Closed += Gone; layer.Children.Add(shade); Stack.Add(this); Fill(); U.Later(() => Opened?.Invoke(this, EventArgs.Empty)); await done.Task;
    }
    public void Close(object? natija) => Close();
    void Sized(object? s, SizeChangedEventArgs e) => Fill(); void Gone(object? s, EventArgs e) => Close();
    public void Close() { if (done == null || done.Task.IsCompleted) return; Stack.Remove(this); if (win != null) { win.SizeChanged -= Sized; win.Closed -= Gone; } if (shade?.Parent is Panel p) p.Children.Remove(shade); (was as Control)?.Focus(); Closed?.Invoke(this, EventArgs.Empty); done.TrySetResult(); }
    /// <summary>Ekran qulflanganda ochiq savollar ham ko'rinmaydi.</summary>
    public static void Cover(bool on) { foreach (var d in Stack) if (d.shade != null) d.shade.IsVisible = !on; }
    public static Dlg? TopDlg => Stack.Count > 0 ? Stack[^1] : null; readonly TextBlock msg = new() { TextWrapping = TextWrapping.Wrap, Foreground = Brushes.White, MaxWidth = 700 }; Border? strip; public void Flash(string t) { if (strip != null) { msg.Text = Tr.M(t); strip.IsVisible = true; } }
    static readonly List<Dlg> Stack = new(); static Window? Top => Stack.Count > 0 ? Stack[^1].win : Shell.Front ?? (Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime)?.Windows.LastOrDefault(w => w.IsVisible);
    public static async Task<bool> Ask(string title, string text, string yes = "Ha", bool bad = false) { var d = new Dlg(title, U.Tx(Tr.M(text), "wrap").Ht(double.NaN), 460); d.Cancel().Main(yes, () => Task.FromResult(true), bad ? "triangle-alert" : "check"); return await d.Open(); }
    public static async Task Info(string title, string text) { var d = new Dlg(title, U.Tx(Tr.M(text), "wrap"), 520); d.Main("Tushunarli", () => Task.FromResult(true)); await d.Open(); }
    /// <summary>Bitta matn so'rash; tayyor variantlar bilan.</summary>
    public static async Task<string?> Text(string title, string label, string val = "", IEnumerable<string>? opts = null, bool multi = false, string ok = "Saqlash", bool req = true) { var f = new Form(1); if (multi) f.Multi("v", label, 1, 90, req); else f.Text("v", label, 1, req); f.Set("v", val); Control body = f; if (opts != null) { var w = new WrapPanel(); foreach (var o in opts) { var b = new Button { Content = o, Margin = new(0, 8, 6, 0) }; b.Click += (_, _) => f.Set("v", o); w.Children.Add(b); } body = U.V(4, f, w); } var d = new Dlg(title, body, 480); string? r = null; d.Cancel().Main(ok, () => { r = f.Get().S("v"); return Task.FromResult(true); }); await d.Open(); return r; }
}
