using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;

namespace JohaLab.Client.Views;

/// <summary>Qaysi probirkaga yorliq chiqishini tanlash: hammasi belgilangan ochiladi, Probel belgini oladi, Enter chop etadi.</summary>
public static class LabelDlg
{
    public static async Task Open(List<Rec> L, Rec lay, double dpi)
    {
        var img = new Image { HorizontalAlignment = HorizontalAlignment.Center }; var cnt = U.Tx("", "h2"); var dn = L.Select(r => r.I("copies", 1)).ToList(); var g = new JGrid("", new GCol("tube", "Probirka", 150) { Bold = true, Paint = (c, r, d, gr) => { Dw.Tube(c, r.X, r.Y + r.Height / 2 - 10, 20, d.S("color", "#A3ACBA"), 4, gr.Br("Glass"), gr.Br("Crit")); Dw.Txt(c, d.S("cont", d.S("tube")), new Rect(r.X + 18, r.Y, r.Width - 18, r.Height), Dw.Tb, 13, gr.Br("Ink")); } }, new GCol("barcode", "Shtrix-kod", 110) { Fg = _ => "Ink2" }, new GCol("tests", "Tahlillar", 150) { Flex = true, Fg = _ => "Ink2" }, new GCol("copies", "Nusxa", 66, "int") { Edit = true }) { Checks = true, Sticky = true, RowH = 34, Items = L.Select((r, i) => new Rec(r) { ["id"] = i + 1 }).ToList() };
        foreach (var r in g.Items) g.Marked.Add(r); List<Rec> Sel() => g.Shown.Where(g.Marked.Contains).Where(r => r.I("copies", 1) > 0).ToList(); void Up() { int n = Sel().Sum(r => Math.Max(1, r.I("copies", 1))); cnt.Text = n == 0 ? Tr.T("Yorliq tanlanmagan") : Tr.F($"{n} ta yorliq chiqadi"); if (g.Current is { } c) { using var d = Docs.Label(lay, new[] { new Rec(c) { ["copies"] = 1 } }, dpi); img.Source = Printer.Img(d, 0, dpi * 2); img.Width = Math.Min(330, d.W * 2.2); img.Height = img.Width * d.H / d.W; } }
        g.Pick = _ => Up(); g.Edited = (r, c, t) => { r["copies"] = Math.Clamp(Val.L(t), 0, 20); Up(); return true; }; var rt = Printer.For("label"); var to = U.T("", "dim"); to.Text = rt.Printer == "" ? Tr.T("Yorliq printeri tanlanmagan") : rt.Printer + (rt.St > 0 ? $" ({rt.StName})" : ""); var d0 = new Dlg("Probirka yorliqlari", U.V(12, U.T("Kerak bo'lmagan probirkadan belgini oling. Probel belgilaydi, Enter chop etadi.", "sub wrap"), U.Cols("*,14,350", new Border { Child = g, Height = Math.Clamp(L.Count * 34 + 34, 150, 380), CornerRadius = new(4), ClipToBounds = true }.Ln("Line", new Thickness(1)), null, U.V(10, new Border { Child = img, Padding = new(8), CornerRadius = new(4) }.Bg("Tray"), cnt, to))), 900, 0, icon: "barcode");
        async Task<bool> Go() { var s = Sel(); if (s.Count == 0) throw new JohaException("Birorta probirka belgilanmagan"); using var d = Docs.Label(lay, s, dpi); await Printer.Print(d, "label", "Yorliq"); return true; }
        g.Open = async _ => { if (await Go()) d0.Close(true); }; d0.Side(U.Btn("Printerlar", "settings-2", () => MyPrinters.Open("label"), "flat")); d0.Cancel("Kerak emas").Main("Chop etish", Go, "printer"); d0.Opened += (_, _) => U.Later(g.FocusGrid, 80); Up(); await d0.Open();
    }
}
