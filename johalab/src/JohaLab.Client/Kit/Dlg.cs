using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform;

namespace JohaLab.Client;

/// <summary>Alohida Windows oynasi ko'rinishidagi muloqot.</summary>
public class Dlg : Window
{
    readonly StackPanel left = new() { Orientation = Orientation.Horizontal, Spacing = 8 }, right = new() { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right }; public bool Ok; Func<Task<bool>>? main; readonly Border foot;
    public Dlg(string title, Control body, double w = 560, double h = 0, double pad = 18, string icon = "")
    {
        Title = Tr.T(title); Width = w; if (h > 0) Height = h; else SizeToContent = SizeToContent.Height; MaxHeight = 940; WindowStartupLocation = WindowStartupLocation.CenterOwner; ShowInTaskbar = false; ExtendClientAreaToDecorationsHint = true; ExtendClientAreaChromeHints = ExtendClientAreaChromeHints.NoChrome; ExtendClientAreaTitleBarHeightHint = 42; CanResize = h > 0;
        var x = new Button { Content = new Ico("x", 15), Width = 42, HorizontalContentAlignment = HorizontalAlignment.Center }; x.Classes.Add("chrome"); x.Classes.Add("x"); x.Height = 42; x.Click += (_, _) => Close(); var bar = new Border { Height = 42, Child = U.Cols("*,auto", U.H(9, icon == "" ? null : new Ico(icon, 16) { Fill = new SolidColorBrush(Color.Parse("#5FD0FF")) }, new TextBlock { Text = Tr.T(title), Foreground = Brushes.White, FontWeight = FontWeight.SemiBold, VerticalAlignment = VerticalAlignment.Center }).M(16), x) }.Bg("Nav"); bar.PointerPressed += (_, e) => { if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) BeginMoveDrag(e); };
        foot = new Border { Padding = new Thickness(18, 11), Child = U.Cols("auto,*", left, right), IsVisible = false }.Bg("Tray").Ln("Line", new Thickness(0, 1, 0, 0)); Control inner = pad > 0 ? new ScrollViewer { Content = new Border { Padding = new Thickness(pad), Child = body }, HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled } : body; strip = new Border { Background = new SolidColorBrush(Color.Parse("#A3152E")), Padding = new Thickness(18, 8), Child = msg, IsVisible = false }; strip.PointerPressed += (_, _) => strip.IsVisible = false; Content = new Border { Child = U.Rows("auto,auto,*,auto", bar, strip, inner, foot) }.Bg("Paper").Ln("Line", new Thickness(1));
        AddHandler(KeyDownEvent, (_, e) => { if (e.Key == Key.Escape && !e.Handled) { Close(); e.Handled = true; } if (main != null && (e.Key == Key.Enter && e.KeyModifiers == KeyModifiers.Control || e.Key == Key.F10)) { U.Go(async () => { if (await main()) { Ok = true; Close(); } }, this); e.Handled = true; } }); Opened += (_, _) => { if (Content is Control root) Anim.Pop(root); }; Opened += (_, _) => U.Later(() => (body as Form ?? Find<Form>(body))?.FocusFirst());
    }
    static T? Find<T>(Control c) where T : class { if (c is T t) return t; foreach (var k in Avalonia.LogicalTree.LogicalExtensions.GetLogicalChildren(c).OfType<Control>()) if (Find<T>(k) is { } r) return r; return null; }
    /// <summary>Asosiy tugma: true qaytarsa oyna yopiladi. Ctrl+Enter yoki F10 ham ishlaydi.</summary>
    public Dlg Main(string text, Func<Task<bool>> go, string icon = "check") { main = go; foot.IsVisible = true; right.Children.Add(U.Btn(text, icon, async () => { if (strip != null) strip.IsVisible = false; if (await go()) { Ok = true; Close(); } }, "go", "Ctrl+Enter")); return this; }
    public Dlg Main(string text, Func<Task> go, string icon = "check") => Main(text, async () => { await go(); return true; }, icon);
    public Dlg Cancel(string text = "Bekor qilish") { foot.IsVisible = true; var b = new Button { Content = Tr.T(text) }; b.Click += (_, _) => Close(); right.Children.Insert(0, b); return this; }
    public Dlg Side(Button b) { foot.IsVisible = true; left.Children.Add(b); return this; }
    public async Task<bool> Open(Control? from = null) { var o = from != null && TopLevel.GetTopLevel(from) is Window w ? w : Top; if (o != null) { Stack.Add(this); try { await ShowDialog(o); } finally { Stack.Remove(this); } } else { Show(); } return Ok; }
    public static Dlg? TopDlg => Stack.Count > 0 ? Stack[^1] as Dlg : null; readonly TextBlock msg = new() { TextWrapping = TextWrapping.Wrap, Foreground = Brushes.White, MaxWidth = 700 }; Border? strip; public void Flash(string t) { if (strip != null) { msg.Text = Tr.M(t); strip.IsVisible = true; } }
    static readonly List<Window> Stack = new(); public static IEnumerable<Window> Opened_ => Stack; static Window? Top => Stack.Count > 0 ? Stack[^1] : Shell.Front;
    public static async Task<bool> Ask(string title, string text, string yes = "Ha", bool bad = false) { var d = new Dlg(title, U.Tx(Tr.M(text), "wrap").Ht(double.NaN), 460); d.Cancel().Main(yes, () => Task.FromResult(true), bad ? "triangle-alert" : "check"); return await d.Open(); }
    public static async Task Info(string title, string text) { var d = new Dlg(title, U.Tx(Tr.M(text), "wrap"), 520); d.Main("Tushunarli", () => Task.FromResult(true)); await d.Open(); }
    /// <summary>Bitta matn so'rash; tayyor variantlar bilan.</summary>
    public static async Task<string?> Text(string title, string label, string val = "", IEnumerable<string>? opts = null, bool multi = false, string ok = "Saqlash", bool req = true) { var f = new Form(1); if (multi) f.Multi("v", label, 1, 90, req); else f.Text("v", label, 1, req); f.Set("v", val); Control body = f; if (opts != null) { var w = new WrapPanel(); foreach (var o in opts) { var b = new Button { Content = o, Margin = new(0, 8, 6, 0) }; b.Click += (_, _) => f.Set("v", o); w.Children.Add(b); } body = U.V(4, f, w); } var d = new Dlg(title, body, 480); string? r = null; d.Cancel().Main(ok, () => { r = f.Get().S("v"); return Task.FromResult(true); }); await d.Open(); return r; }
}
