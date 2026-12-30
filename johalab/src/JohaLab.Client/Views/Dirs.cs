using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace JohaLab.Client.Views;

/// <summary>Ma'lumotnoma jadvali: ustunlar va forma ta'rifdan quriladi.</summary>
public sealed class DirPage : View
{
    readonly JGrid g; readonly Tbl t; readonly TextBox q; readonly Avalonia.Controls.Primitives.ToggleButton act; public override string Topics => "dirs"; List<Rec> all = new();
    public DirPage(string table, string? note = null)
    {
        t = Schema.By[table]; g = new JGrid("dir-" + table, t.Cols.Where(c => c.Grid || c.Name == "at" && t.Order.StartsWith("at")).Select((c, i) => Col(c, i == 0)).ToArray()) { Open = r => Edit(r), Empty = "Hali yozuv yo'q" }; q = Search("Qidirish", Filter, 240); act = Tog("Nofaollari ham", Filter); act.IsVisible = t["active"] != null; bool can = Net.Can(t.Perm); g.Menu = r => can ? new() { ("Tahrirlash", "pencil", () => Edit(r)), ("Nusxa olish", "copy", () => Edit(r, true)), ("O'chirish", "trash-2", () => Del(r)) } : new(); Control? ex = table == "breakpoints" ? U.Btn("CSV dan yuklash", "upload", Bp) : null; Page(Bar(U.H(8, can ? U.Btn("Qo'shish", "plus", () => Edit(null), "go") : null, can ? U.Btn("O'chirish", "trash-2", async () => { if (g.Current is { } r) await Del(r); }) : null, q, act, table == "qms" ? U.Btn("Fayllar", "files", () => g.Current is { } r ? FileBox.Open("qms", r.L("id"), r.S("name")) : throw new JohaException("Yozuvni tanlang"), "", "SOP, bayonnoma, sertifikat va boshqa hujjatlar") : null, ex, note != null ? U.T(note, "sub") : null), Printer.ExportBtn(() => g.Doc(t.Title))), U.Sheet(g));
    }
    public static GCol Col(Col c, bool first) { double w = c.Type switch { "B" => 90, "D" => 100, "M" => 110, "N" or "I" => c.Ref != "" ? 170 : 96, "E" => 140, "C" => 70, "X" => 260, _ => c.Name is "name" ? 240 : c.Name is "code" or "no" ? 100 : 160 }; var g = new GCol(c.Name, c.Title == "" ? "Vaqt" : c.Title.Split('(')[0].Trim(), w, c.Type switch { "M" => "money", "D" => "ymd", "S" => "dt", "N" => "num", "I" when c.Ref == "" => "int", _ => "" }) { Bold = first || c.Name == "name", Flex = c.Name is "name" or "text" or "note" }; if (c.Ref != "") { g.Text = r => r.S(c.Name + "~"); g.Al = 'l'; } if (c.Type == "B") g.Text = r => r.B(c.Name) ? Tr.T("ha") : ""; if (c.Type == "E") g.Text = r => Tr.T(c.Opt.FirstOrDefault(o => o.v == r.S(c.Name)).t ?? r.S(c.Name)); if (c.Type == "C") g.Paint = (d, b, r, gr) => d.DrawRectangle(new SolidColorBrush(U.C(r.S(c.Name))), new Pen(gr.Br("Line"), 1), new Rect(b.X, b.Y + 7, 30, b.Height - 14), 3, 3); return g; }
    public override async Task Load() { all = await Net.L("dir.list", "t", t.Name); Filter(); } void Filter() { var k = Fmt.Key(q.Text); g.Items = all.Where(r => (act.IsChecked == true || t["active"] == null || r.B("active")) && (k == "" || t.Cols.Any(c => c.Title != "" && Fmt.Key(r.S(c.Name) + " " + r.S(c.Name + "~")).Contains(k)))).ToList(); }
    async Task Edit(Rec? r, bool copy = false) { if (!Net.Can(t.Perm)) return; if (await DirEdit.Open(t.Name, r, copy)) await Reload(); } async Task Del(Rec r) { if (!await Dlg.Ask("O'chirish", $"«{r.S("name", r.S("code"))}» o'chirilsinmi? Ishlatilgan bo'lsa, u faqat nofaol qilinadi.", "O'chirish", true)) return; var x = Val.S(await Net.C("dir.del", "t", t.Name, "id", r.L("id"))); Shell.Say(x == "off" ? "Yozuv ishlatilgan, nofaol qilindi" : "O'chirildi"); await Reload(); }
    async Task Bp() { if (await Printer.OpenFile("Talqin chegaralari", "csv", "txt") is not { } f) return; var std = await Dlg.Text("Standart nomi", "Masalan: EUCAST 2027 yoki CLSI M100 2027"); if (std == null) return; var rep = await Dlg.Ask("Yuklash", "Shu standartning eski qatorlari almashtirilsinmi?", "Almashtirish"); Shell.Say(Val.L(await Net.C("bp.import", "std", std, "csv", System.Text.Encoding.UTF8.GetString(f.data), "replace", rep)) + " ta chegara yuklandi. Ishlatishdan oldin bakteriolog tekshirsin."); await Reload(); }
}
public static class DirEdit
{
    public static Form Make(Tbl t, int cols) { var f = new Form(cols); foreach (var c in t.Cols.Where(c => c.Title != "")) { int sp = c.Type == "X" || c.Name is "name" or "text" ? cols : 1; switch (c.Type) { case "B": f.Check(c.Name, c.Title); break; case "E": f.Combo(c.Name, c.Title, c.Opt, 1, c.Req); break; case "X": f.Multi(c.Name, c.Title, cols, 64, c.Req); break; case "C": f.Color(c.Name, c.Title); break; case "D": f.Date(c.Name, c.Title, 1, c.Req); break; case "M": f.Money(c.Name, c.Title, 1, c.Req); break; case "N": f.Num(c.Name, c.Title, 1, c.Req); break; case "I" when c.Ref != "": f.Ref(c.Name, c.Title, c.Ref, sp, c.Req); break; case "I": f.Num(c.Name, c.Title, 1, c.Req); break; default: f.Text(c.Name, c.Title, sp, c.Req); break; } } return f; }
    public static async Task<bool> Open(string table, Rec? r, bool copy = false)
    {
        var t = Schema.By[table]; int n = t.Cols.Count(c => c.Title != ""); var f = Make(t, n > 5 ? 2 : 1); TestPicker? tp = null; if (r != null) f.Set(r); else foreach (var c in t.Cols.Where(c => c.Def != null && c.Title != "")) f.Set(c.Name, c.Def); if (r == null && t["at"] == null && t["day"] is { Type: "D" }) f.Set("day", Dt.Ymd(DateTime.Today)); Control body = f; if (table == "profiles") { tp = new TestPicker { Height = 420 }; if (r != null) tp.Set((J.Any(r.S("tests", "[]")) as List<object?>)!.Select(v => Val.L(v))); body = U.V(12, f, U.T("Paketdagi tahlillar", "h3"), tp); }
        var d = new Dlg((r == null || copy ? "Yangi: " : "") + Tr.T(t.Title), body, table == "profiles" ? 900 : n > 5 ? 660 : 440, icon: t.Icon); d.Cancel().Main("Saqlash", async () => { var o = f.Get(); if (r != null && !copy) o["id"] = r.L("id"); if (tp != null) { if (tp.On.Count == 0) throw new JohaException("Paketga tahlil qo'shing"); o["tests"] = tp.On.Cast<object?>().ToList(); } await Net.C("dir.save", "t", table, "r", o); }); return await d.Open();
    }
}

public sealed class Dirs : View
{
    readonly ContentControl host = new(); readonly StackPanel nav = new() { Width = 252 }; readonly Dictionary<string, DirPage> pages = new(); Button? on;
    public Dirs() { foreach (var grp in Schema.All.Where(t => t.Dir && t.Name is not ("qms" or "tube_moves") && Net.Can(t.Perm)).GroupBy(t => t.Group)) { nav.Children.Add(U.T(grp.Key, "h3").M(10, 12, 0, 4)); foreach (var t in grp) { var b = new Button { Content = U.H(9, new Ico(t.Icon, 16).Res(Ico.FillProperty, "Ink3"), U.T(t.Title)), Height = 31 }; b.Classes.Add("menu"); b.Tag = t.Name; b.Click += (_, _) => Open(t.Name, b); nav.Children.Add(b); } } Content = new Border { Padding = new(12, 10, 0, 0), Child = U.Cols("auto,*", U.Sheet(new ScrollViewer { Content = new Border { Padding = new(4, 0, 4, 10), Child = nav } }).M(0, 0, 0, 10), host) }; var f = nav.Children.OfType<Button>().FirstOrDefault(); if (f != null) Open(Schema.All.First(t => t.Dir && t.Name is not ("qms" or "tube_moves") && Net.Can(t.Perm)).Name, f); }
    /// <summary>Boshqa oynadan kerakli ma'lumotnomani ochadi.</summary>
    public void Pick(string t) { if (nav.Children.OfType<Button>().FirstOrDefault(b => b.Tag as string == t) is { } b) { Open(t, b); b.BringIntoView(); } }
    void Open(string t, Button b) { if (on != null) on.ClearValue(BackgroundProperty); on = b; b.Res(BackgroundProperty, "Sel"); if (!pages.TryGetValue(t, out var p)) pages[t] = p = new DirPage(t); host.Content = p; U.Go(p.Reload); }
}
