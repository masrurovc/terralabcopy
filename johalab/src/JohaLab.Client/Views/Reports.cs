using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;

namespace JohaLab.Client.Views;

public sealed class Reports : View
{
    readonly ContentControl host = new(); readonly Period per = new("30 kun"); readonly ComboBox br, dept; readonly StackPanel nav = new() { Width = 270 }; Rec? def; JGrid? g; readonly TextBlock title = U.Tx("", "h1"); readonly Chart ch = new() { Height = 190 }; Button? on; readonly Border chb;
    public Reports() { br = Drop("Hamma filial", Net.B("branches"), Go, 170); dept = Drop("Hamma bo'lim", Net.B("departments"), Go, 180); br.IsVisible = Net.Me.B("allBranches") && Net.B("branches").Count > 1; per.Changed = Go; chb = U.Sheet(ch, 8).M(0, 0, 0, 8); Content = new Border { Padding = new(12, 10), Child = U.Cols("auto,8,*", U.Sheet(new ScrollViewer { Content = new Border { Padding = new(4, 0, 4, 10), Child = nav } }), null, U.Rows("auto,auto,*", U.Cols("*,auto", title, U.H(8, br, dept, per, Printer.ExportBtn(() => g!.Doc(title.Text ?? "", per.Label)))).M(0, 0, 0, 10), chb, host)) }; } void Go() => U.Go(Run);
    public override async Task Load() { if (nav.Children.Count > 0) { await Run(); return; } var L = await Net.L("rep.defs"); foreach (var q in L.GroupBy(r => r.S("group"))) { nav.Children.Add(U.T(q.Key, "h3").M(10, 12, 0, 4)); foreach (var r in q) { var b = new Button { Content = U.H(9, new Ico(r.S("icon"), 16).Res(Ico.FillProperty, "Ink3"), U.T(r.S("title"))), Height = 32 }; b.Classes.Add("menu"); b.Click += (_, _) => { def = r; Mk(b); Go(); }; nav.Children.Add(b); def ??= r; } } Mk(nav.Children.OfType<Button>().First()); await Run(); void Mk(Button b) { on?.ClearValue(BackgroundProperty); on = b; b.Res(BackgroundProperty, "Sel"); } }
    async Task Run()
    {
        if (def == null) return; var r = await Net.R("rep.run", "key", def.S("key"), "from", per.From, "to", per.To, "branch", DropId(br), "dept", DropId(dept)); title.Text = Tr.T(r.S("title")); (g, var ok) = Grid(r, Tr.T("rep-") + def.S("key"), ch); host.Content = U.Sheet(g); chb.IsVisible = ok;
    }
    public static (JGrid, bool) Grid(Rec r, string id, Chart ch)
    {
        var cols = r.Rs("cols"); var g = new JGrid(id, cols.Select((c, i) => new GCol(c.S("k"), c.S("t"), c.D("w"), c.S("f")) { Bold = i == 0 || c.S("k") == "name", Flex = c.D("w") >= 200 || i == 0 && cols.All(q => q.D("w") < 200) }).ToArray()) { Empty = "Bu davr uchun ma'lumot yo'q" }; var rows = r.Rs("rows"); g.Items = rows; g.Total = r.R("total"); var lab = cols.FirstOrDefault(c => c.S("f") == "" && c.S("k") is "name" or "day" or "d0" or "org") ?? cols.First(); var num = cols.FirstOrDefault(c => c.S("f") is "money" or "int" or "pct" or "num" && c.S("k") is "sum" or "total" or "n" or "m0" or "c0_0" or "qty") ?? cols.FirstOrDefault(c => c.S("f") is "money" or "int"); var P = rows.Take(lab.S("k") == "day" ? 62 : 24).ToList(); bool ok = P.Count > 1 && num != null && lab.S("f") == ""; if (ok) { string S(Rec x) => x.S(lab.S("k")); ch.S = new() { new Series { Bars = true, P = P.Select((x, i) => ((double)i, x.D(num!.S("k")), $"{S(x)}\n{num.S("t")}: {Export.Text(x[num.S("k")], num.S("f"))}", 0)).ToList() } }; ch.XF = v => { int i = (int)Math.Round(v); if (i < 0 || i >= P.Count) return ""; var s = S(P[i]); return s.Length > 11 ? s[..10] + "…" : s; }; ch.YF = v => v >= 1e6 ? Fmt.Num(v / 1e6, 1) + Tr.T(" mln") : v >= 1e4 ? Fmt.Num(v / 1e3, 0) + Tr.T(" ming") : Fmt.Num(v, 0); ch.Update(); } return (g, ok);
    }
}

