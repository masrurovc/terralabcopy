using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace JohaLab.Client;

/// <summary>Lentadagi bitta tugma: nomi, belgisi, nima qilishi (sichqoncha ustiga borganda chiqadi) va qachon bosish mumkinligi.</summary>
public sealed record Cmd(string Text, string Icon, string Tip, Func<Task> Go, Func<bool>? On = null, bool Big = false, string Cls = "")
{
    public Cmd(string t, string ic, string tip, Action go, Func<bool>? on = null, bool big = false, string cls = "") : this(t, ic, tip, () => { go(); return Task.CompletedTask; }, on, big, cls) { }
}

/// <summary>Excel'dagi kabi lenta: tugmalar vazifasi bo'yicha guruhlangan, asosiysi yirik. Joy yetmasa guruhlar o'ngdan boshlab bitta tugmaga yig'iladi, hech bir tugma oynadan tushib qolmaydi.</summary>
public sealed class Ribbon : Border
{
    sealed class Grp { public string Title = "", Icon = ""; public List<Cmd> C = new(); public Control Full = null!, Mini = null!, Slim = null!; public double W; }
    readonly List<Grp> gs = new(); readonly StackPanel row = new() { Orientation = Orientation.Horizontal }; readonly List<(Button b, Cmd c)> all = new(); readonly Button fold; static bool Min { get => Cfg.S("rib_min") == "1"; set => Cfg.Put("rib_min", value ? "1" : "0"); }
    public Ribbon()
    {
        fold = new Button { Width = 24, Height = 24, Padding = new(0), VerticalAlignment = VerticalAlignment.Bottom, HorizontalContentAlignment = HorizontalAlignment.Center, Margin = new(0, 0, 4, 3) }; fold.Classes.Add("flat"); fold.Click += (_, _) => { Min = !Min; Fit(); }; Child = U.Cols("*,auto", row, fold); ClipToBounds = true; this.Bg("Paper").Ln("Line", new Thickness(0, 0, 0, 1)); SizeChanged += (_, e) => { if (e.WidthChanged) Fit(); }; AttachedToVisualTree += (_, _) => U.Later(Fit);
    }
    /// <summary>Guruh qo'shadi; null tugmalar (ruxsati yo'q amallar) tashlab ketiladi, bo'sh guruh chiqmaydi.</summary>
    public Ribbon Add(string title, string icon, params Cmd?[] c)
    {
        var L = c.OfType<Cmd>().ToList(); if (L.Count == 0) return this; var g = new Grp { Title = title, Icon = icon, C = L }; g.Full = Full(g, true); g.Mini = MiniB(g); g.Slim = Slim(g); gs.Add(g); foreach (var x in new[] { g.Full, g.Slim, g.Mini }) row.Children.Add(x); g.Mini.IsVisible = g.Slim.IsVisible = false; return this;
    }
    Button One(Cmd c, int mode)
    {
        Control body = mode == 0 ? new StackPanel { Spacing = 4, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, Children = { new Ico(c.Icon, 25).At(HorizontalAlignment.Center), new TextBlock { Text = Tr.T(c.Text), FontSize = 12, FontWeight = FontWeight.Medium, TextWrapping = TextWrapping.Wrap, TextAlignment = TextAlignment.Center, MaxWidth = 78, LineHeight = 14 } } } : mode == 1 ? U.H(7, new Ico(c.Icon, 15).Res(Ico.FillProperty, c.Cls == "bad" ? "Crit" : "Accent"), new TextBlock { Text = Tr.T(c.Text), FontSize = 12.5, VerticalAlignment = VerticalAlignment.Center }) : new Ico(c.Icon, 17);
        var b = new Button { Content = body, Height = mode == 0 ? 70 : mode == 1 ? 23 : 30, MinHeight = 0, Width = mode == 0 ? 84 : mode == 2 ? 34 : double.NaN, Padding = mode == 1 ? new(6, 0, 8, 0) : new(0), HorizontalContentAlignment = mode == 1 ? HorizontalAlignment.Left : HorizontalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Stretch, Margin = mode == 2 ? new(0, 0, 1, 0) : new(0) }; b.Classes.Add("rib"); if (c.Cls != "") b.Classes.Add("rib" + c.Cls); if (mode == 0) b.Classes.Add("ribbig"); ToolTip.SetTip(b, U.V(2, U.T(c.Text, "h3"), new TextBlock { Text = Tr.T(c.Tip), MaxWidth = 280, TextWrapping = TextWrapping.Wrap })); ToolTip.SetShowOnDisabled(b, true); ToolTip.SetPlacement(b, PlacementMode.Bottom); ToolTip.SetShowDelay(b, 500);
        b.Click += async (_, _) => { b.IsEnabled = false; try { await U.Run(c.Go, b); } finally { b.IsEnabled = c.On?.Invoke() ?? true; Refresh(); } }; all.Add((b, c)); return b;
    }
    Control Full(Grp g, bool title)
    {
        var body = U.H(2); foreach (var c in g.C.Where(c => c.Big)) body.Children.Add(One(c, 0)); foreach (var part in g.C.Where(c => !c.Big).Chunk(3)) { var col = new StackPanel { Spacing = .5, VerticalAlignment = VerticalAlignment.Top }; foreach (var c in part) col.Children.Add(One(c, 1)); body.Children.Add(col); } if (!title) return body;
        var cap = U.T(g.Title, "dim"); cap.FontSize = 11; cap.HorizontalAlignment = HorizontalAlignment.Center; return new Border { Padding = new(6, 4, 6, 2), Child = U.Rows("*,auto", body, cap.M(0, 1, 0, 0)) }.Ln("Line2", new Thickness(0, 0, 1, 0));
    }
    Control Slim(Grp g) { var p = U.H(0); foreach (var c in g.C) p.Children.Add(One(c, 2)); return new Border { Padding = new(5, 3), Child = p }.Ln("Line2", new Thickness(0, 0, 1, 0)); }
    /// <summary>Yig'ilgan guruh: bosilsa ichidagi hamma tugma ochiladi.</summary>
    Control MiniB(Grp g)
    {
        var b = new Button { Width = 78, Height = 86, Padding = new(0), HorizontalContentAlignment = HorizontalAlignment.Center, Content = new StackPanel { Spacing = 4, HorizontalAlignment = HorizontalAlignment.Center, Children = { new Ico(g.Icon, 22).Res(Ico.FillProperty, "Accent").At(HorizontalAlignment.Center), new TextBlock { Text = Tr.T(g.Title), FontSize = 12, FontWeight = FontWeight.Medium, TextWrapping = TextWrapping.Wrap, TextAlignment = TextAlignment.Center, MaxWidth = 72 }, new Ico("chevron-down", 12).Res(Ico.FillProperty, "Ink3").At(HorizontalAlignment.Center) } } }; b.Classes.Add("rib"); b.Tip(g.Title);
        b.Click += (_, _) => { int n = all.Count; var fl = new Flyout { Content = Full(g, false), Placement = PlacementMode.BottomEdgeAlignedLeft }; Refresh(); foreach (var (x, _) in all.Skip(n).ToList()) x.Click += (_, _) => fl.Hide(); fl.Closed += (_, _) => all.RemoveRange(n, Math.Max(0, all.Count - n)); fl.ShowAt(b); }; return new Border { Padding = new(4, 2), Child = b }.Ln("Line2", new Thickness(0, 0, 1, 0));
    }
    /// <summary>Tanlov o'zgarganda qaysi tugma ishlashini yangilaydi.</summary>
    public void Refresh() { foreach (var (b, c) in all) b.IsEnabled = c.On?.Invoke() ?? true; }
    void Fit()
    {
        double w = Bounds.Width - 32; if (w < 60) return; bool min = Min; fold.Content = new Ico(min ? "chevron-down" : "chevron-up", 14); fold.Tip(min ? "Tugmalarni nomi bilan ko'rsatish" : "Lentani yig'ish: faqat belgilar qoladi"); double M(Control c) { bool v = c.IsVisible; c.IsVisible = true; c.Measure(Size.Infinity); double x = c.DesiredSize.Width; c.IsVisible = v; return x; }
        var full = gs.Select(g => M(min ? g.Slim : g.Full)).ToList(); var mini = gs.Select(g => M(g.Mini)).ToList(); var small = new bool[gs.Count]; double sum = full.Sum(); if (!min) for (int i = gs.Count - 1; i >= 0 && sum > w; i--) if (full[i] > mini[i]) { small[i] = true; sum += mini[i] - full[i]; }
        for (int i = 0; i < gs.Count; i++) { gs[i].Slim.IsVisible = min; gs[i].Full.IsVisible = !min && !small[i]; gs[i].Mini.IsVisible = !min && small[i]; } Refresh();
    }
}
