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

/// <summary>Excel'dagi kabi lenta: tugmalar vazifasi bo'yicha guruhlangan, asosiysi yirik. Joy yetmasa guruhning yirik tugmasi ko'rinib turadi, mayda tugmalari yonidagi belgiga yig'iladi. Hech bir tugma oynadan tushib qolmaydi.</summary>
public sealed class Ribbon : Border
{
    sealed class Grp { public string Title = "", Icon = ""; public List<Cmd> C = new(); public Control Full = null!, Mid = null!, Mini = null!, Slim = null!; public bool First; }
    readonly List<Grp> gs = new(); readonly StackPanel row = new() { Orientation = Orientation.Horizontal }; readonly List<(Button b, Cmd c)> all = new(); readonly Button fold; static bool Min { get => Cfg.S("rib_min") == "1"; set => Cfg.Put("rib_min", value ? "1" : "0"); }
    public Ribbon()
    {
        fold = new Button { Width = 24, Height = 24, Padding = new(0), VerticalAlignment = VerticalAlignment.Bottom, HorizontalContentAlignment = HorizontalAlignment.Center, Margin = new(0, 0, 4, 3) }; fold.Classes.Add("flat"); fold.Click += (_, _) => { Min = !Min; Fit(); }; Child = U.Cols("*,auto", row, fold); ClipToBounds = true; this.Bg("Paper").Ln("Line", new Thickness(0, 0, 0, 1)); SizeChanged += (_, e) => { if (e.WidthChanged) Fit(); }; AttachedToVisualTree += (_, _) => U.Later(Fit);
    }
    /// <summary>Guruh qo'shadi; null tugmalar (ruxsati yo'q amallar) tashlab ketiladi, bo'sh guruh chiqmaydi.</summary>
    public Ribbon Add(string title, string icon, params Cmd?[] c)
    {
        var L = c.OfType<Cmd>().ToList(); if (L.Count == 0) return this; var g = new Grp { Title = title, Icon = icon, C = L }; g.Full = Full(g, true); g.Mini = MiniB(g); g.Mid = L.Any(x => x.Big) && L.Count > 1 ? MidB(g) : g.Mini; g.Slim = Slim(g); gs.Add(g); foreach (var x in new[] { g.Full, g.Mid, g.Slim, g.Mini }.Distinct()) { x.IsVisible = x == g.Full; row.Children.Add(x); } return this;
    }
    /// <summary>Oxirgi qo'shilgan guruh eng kerakligi: joy yetmasa ham birinchi bo'lib to'liq ochiladi.</summary>
    public Ribbon First() { if (gs.Count > 0) gs[^1].First = true; return this; }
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
        Drop(b, g); return new Border { Padding = new(4, 2), Child = b }.Ln("Line2", new Thickness(0, 0, 1, 0));
    }
    /// <summary>Yirik tugmasi joyida qolgan guruh: qolganlari yonidagi pastga belgisi ostida.</summary>
    Control MidB(Grp g)
    {
        var p = U.H(1); foreach (var c in g.C.Where(c => c.Big)) p.Children.Add(One(c, 0)); var b = new Button { Width = 22, Height = 70, MinHeight = 0, Padding = new(0), HorizontalContentAlignment = HorizontalAlignment.Center, Content = new Ico("chevron-down", 14).Res(Ico.FillProperty, "Ink2") }; b.Classes.Add("rib"); b.Tip(Tr.T(g.Title) + ": " + string.Join(", ", g.C.Where(c => !c.Big).Select(c => Tr.T(c.Text)))); Drop(b, g); p.Children.Add(b);
        var cap = U.T(g.Title, "dim"); cap.FontSize = 11; cap.HorizontalAlignment = HorizontalAlignment.Center; return new Border { Padding = new(6, 4, 4, 2), Child = U.Rows("*,auto", p, cap.M(0, 1, 0, 0)) }.Ln("Line2", new Thickness(0, 0, 1, 0));
    }
    void Drop(Button b, Grp g)
    {
        b.Click += (_, _) => { int n = all.Count; var fl = new Flyout { Content = Full(g, false), Placement = PlacementMode.BottomEdgeAlignedLeft }; Refresh(); foreach (var (x, _) in all.Skip(n).ToList()) x.Click += (_, _) => fl.Hide(); fl.Closed += (_, _) => all.RemoveRange(n, Math.Max(0, all.Count - n)); fl.ShowAt(b); };
    }
    /// <summary>Tanlov o'zgarganda qaysi tugma ishlashini yangilaydi.</summary>
    public void Refresh() { foreach (var (b, c) in all) b.IsEnabled = c.On?.Invoke() ?? true; }
    void Fit()
    {
        double w = Bounds.Width - 32; if (w < 60) return; bool min = Min; fold.Content = new Ico(min ? "chevron-down" : "chevron-up", 14); fold.Tip(min ? "Tugmalarni nomi bilan ko'rsatish" : "Lentani yig'ish: faqat belgilar qoladi"); double M(Control c) { bool v = c.IsVisible; c.IsVisible = true; c.Measure(Size.Infinity); double x = c.DesiredSize.Width; c.IsVisible = v; return x; }
        var W = gs.Select(g => min ? new[] { M(g.Slim), 0, 0 } : new[] { M(g.Full), M(g.Mid), M(g.Mini) }).ToList(); var m = new int[gs.Count]; double Sum() => W.Select((x, i) => x[m[i]]).Sum();
        if (!min && Sum() > w)
        {
            for (int i = 0; i < m.Length; i++) m[i] = W[i][1] < W[i][0] ? 1 : 0; for (int i = m.Length - 1; i >= 0 && Sum() > w; i--) if (!gs[i].First && W[i][2] < W[i][m[i]]) m[i] = 2;
            foreach (int i in Enumerable.Range(0, m.Length).OrderBy(i => gs[i].First ? 0 : 1)) for (int to = 0; to < m[i]; to++) { int was = m[i]; m[i] = to; if (Sum() <= w) break; m[i] = was; }
        }
        for (int i = 0; i < gs.Count; i++) { var g = gs[i]; var on = min ? g.Slim : m[i] == 0 ? g.Full : m[i] == 1 ? g.Mid : g.Mini; foreach (var x in new[] { g.Full, g.Mid, g.Mini, g.Slim }) x.IsVisible = x == on; } Refresh();
    }
}
