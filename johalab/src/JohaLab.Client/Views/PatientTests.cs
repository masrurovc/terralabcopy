using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;

namespace JohaLab.Client.Views;

/// <summary>Bemor topshirgan tahlillar, kichik oynada. Chiqqan natija yashil, chiqmagani qizil chiziqda. Keraklisi belgilanib, natijasi JohaLAB ichidagi PDF oynasida ochiladi.</summary>
public sealed class TestsWin : View, ISub
{
    public override string Topics => "orders results finance"; public override (double w, double h)? Least => (560, 300); readonly long order, patient; readonly JGrid g; readonly Ribbon rib = new(); readonly TextBlock fio = U.Tx("", "h2"), sub = U.Tx("", "sub"); readonly Border note = new() { Margin = new(10, 8, 10, 0) }; Rec p = new(); string lang = "";
    /// <summary>Bitta buyurtma yoki (order = 0) bemorning hamma kelishlari.</summary>
    public static void Open(long order, long patient, string fio) => Shell.Sub(new TestsWin(order, patient, fio), 960, 520);
    public void Again(View v) => U.Go(Reload, this);
    TestsWin(long order, long patient, string name)
    {
        this.order = order; this.patient = patient; Vid = order > 0 ? "tests:o" + order : "tests:p" + patient; Title = (order > 0 ? Tr.T("Tahlillari: ") : Tr.T("Barcha tahlillari: ")) + name; Icon = "test-tubes"; bool can = Net.Can("res.print|res.view");
        g = new JGrid(order > 0 ? "pt-tests" : "pt-all", new GCol("name", "Tahlil", 215) { Flex = true, Bold = true, Pin = 'l', Foot = L => Tr.F($"{L.Count} ta tahlil"), Text = r => Til.Q(r.S("name")), Paint = (c, r, d, gr) => { if (d.I("kind") >= 3) Ico.Draw(c, "file-text", new Rect(r.X - 2, r.Y + r.Height / 2 - 7, 14, 14), gr.Br("Accent"), 1.9); else Dw.Tube(c, r.X, r.Y + r.Height / 2 - 8, 16, d.S("ccolor", "#A3ACBA"), d.I("sstatus"), gr.Br("Glass"), gr.Br("Crit")); Dw.Txt(c, Til.Q(d.S("name")), new Rect(r.X + 16, r.Y, r.Width - 16, r.Height), Dw.Tb, 13, gr.Br("Ink")); } },
            new GCol("line", "Natija", 136) { Text = r => Tr.T(r.B("ready") ? "Chiqqan" : "Chiqmagan"), Sort = r => r.B("ready") ? 1 : 0, Paint = (c, r, d, gr) => Dw.Line(c, r, d.B("ready") ? 1 : 0, gr), Foot = L => Tr.F($"{L.Count(r => r.B("ready"))} / {L.Count} chiqqan") }, new GCol("status", "Holat", 112) { Keep = true, Sort = r => r.I("status"), Text = r => Tr.T(r.B("auto") && r.B("ready") ? "Avtomatik" : r.I("kind") >= 5 && r.B("ready") ? "Bajarildi" : Schema.ItemStatus[Math.Clamp(r.I("status"), 0, 9)]), Fg = r => r.B("ready") ? "Ok" : Looks.Late(r) },
            new GCol("val", "Qiymat", 92) { Bold = true, Fg = r => Flag.IsAbn(r.I("flag")) ? "Crit" : null, Hidden = !Net.Can("res.view") }, new GCol("no", "Buyurtma", 112) { Hidden = order > 0 }, new GCol("at", "Topshirgan", 96) { Hidden = order > 0, Text = r => Dt.Short(r.L("at")), Sort = r => r.L("at") }, new GCol("done", "Tayyor", 96) { Keep = true, Text = r => Dt.Short(r.B("ready") ? r.L("clin_at") : r.L("due_at")), Fg = r => r.B("ready") ? null : Looks.Late(r) ?? "Ink3", Sort = r => r.B("ready") ? r.L("clin_at") : r.L("due_at") }, new GCol("barcode", "Probirka", 100) { Keep = true, Fg = _ => "Ink2" }, new GCol("dept", "Bo'lim", 130) { Hidden = true }, new GCol("price", "Narxi", 96, "money") { Foot = L => Fmt.Money(L.Sum(r => r.L("price"))) }) { Checks = true, Sticky = true, Nums = true, Foot = true, RowH = 32, Empty = "Bu bemorda tahlil yo'q", Open = _ => View_(), Tip = r => r.B("ready") ? "" : Tr.F($"Reja: {Dt.Full(r.L("due_at"))}") };
        bool Any() => Pick().Any(r => r.B("doc")); g.Pick = _ => rib.Refresh();
        rib.Add("Natija", "printer-search", can ? new Cmd("Natijani ko'rish", "printer-search", "Belgilangan tahlillar natijasini PDF oynasida ochadi. Belgilanmasa, kursor turgani ochiladi (Enter)", View_, Any, true, "go") : null, Net.Can("res.print") ? new Cmd("Chop etish", "printer", "Belgilangan natijalarni darhol natija printeriga yuboradi (F9)", Print, Any) : null, can ? new Cmd("PDF saqlash", "file-down", "Belgilangan natijalarni bitta PDF faylga saqlaydi", async () => await Printer.SaveAs(await Pdf(), $"{Tr.T("Natija")} {p.S("fio")}.pdf"), Any) : null, Net.Can("res.send") ? new Cmd("Yuborish", "send", "Natijani bemorning Telegrami, SMS yoki pochtasiga yuboradi", Send, Any) : null)
            .Add("Belgilash", "copy-check", new Cmd("Chiqqanlarini", "copy-check", "Natijasi chiqqan hamma tahlilni belgilaydi", () => Mark(r => r.B("doc"))), new Cmd("Hammasini", "square-check", "Ro'yxatdagi hamma tahlilni belgilaydi", () => Mark(_ => true)), new Cmd("Belgini olish", "square", "Hamma belgini olib tashlaydi", () => Mark(_ => false), () => g.Marked.Count > 0))
            .Add("Yana", "ellipsis", new Cmd("Ma'lumotnoma berish", "file-text", "Topshirgan tahlillari, holati va qachon tayyor bo'lishi: bemorga berish uchun qog'oz", Info), order > 0 && Net.Can("ord.new|smp.collect|smp.aliquot") ? new Cmd("Yorliqlar", "tag", "Probirka yorliqlarini tanlab chiqaradi", () => Orders.Labels(order)) : null, order > 0 ? new Cmd("Buyurtma kartasi", "clipboard-list", "Buyurtma tafsiloti: namunalar, to'lovlar va o'zgarishlar tarixi", () => OrderCard.Open(order)) : null, can ? new Cmd("Natija tili", "languages", "PDF qaysi tilda chiqishini tanlaydi", Lang) : null, new Cmd("Ustunlar", "columns-3", "Qaysi ustunlar ko'rinishini tanlaydi", () => g.ColMenu(rib)), Net.Can("res.view") ? new Cmd("Dinamika", "trending-up", "Shu ko'rsatkichning oldingi natijalari grafikda", () => new Dlg("Natijalar dinamikasi", new Trend(p.L("id")) { Height = 520 }, 980).Open()) : null);
        Content = U.Rows("auto,auto,auto,*", rib, new Border { Padding = new(14, 9, 14, 0), Child = U.Cols("auto,*", fio, sub.M(16)) }, note, new Border { Margin = new(10, 8, 10, 10), Child = U.Sheet(g) });
    }
    public override async Task Load()
    {
        g.Busy = true; var d = await Net.R("ord.tests", "order", order, "patient", patient); p = d.R("patient")!; var L = d.Rs("items"); fio.Text = p.S("fio"); sub.Text = string.Join("     ", new[] { order > 0 && L.Count > 0 ? "№ " + L[0].S("no") + ", " + Dt.Full(L[0].L("at")) : "", Til.M(p.S("age")) + ", " + (p.I("sex") == 1 ? Tr.T("erkak") : Tr.T("ayol")), p.S("phone") == "" || p.S("phone").StartsWith("•") ? p.S("phone") : Fmt.PhoneNice(p.S("phone")) }.Where(s => s != "")); g.Items = L; int rd = L.Count(r => r.B("ready")), left = L.Count - rd; bool lock_ = L.Any(r => r.B("locked") && r.B("ready"));
        void N(string ic, string key, string h, string t) => note.Child = U.Box(U.Cols("auto,*", new Ico(ic, 20).Res(Ico.FillProperty, key).At(HorizontalAlignment.Left), U.V(1, U.Tx(h, "h3"), U.Tx(t, "sub wrap")).M(11)), key + "Bg", 9); note.IsVisible = L.Count > 0; if (L.Count == 0) return;
        if (lock_) N("wallet", "Crit", Tr.T("To'lov tugallanmagan"), Tr.T("Natija to'lovdan keyin beriladi. Bemorni kassaga yuboring.")); else if (left > 0) N("file-clock", "Warn", Tr.T("To'liq bajarilmagan tahlillar bor"), rd == 0 ? Tr.F($"{L.Count} ta tahlildan hali birortasi tayyor emas. Eng kech tayyor bo'ladigan vaqt: {Dt.Full(L.Max(r => r.L("due_at")))}.") : Tr.F($"{L.Count} ta tahlildan {rd} tasi tayyor. Yashil chiziqlilarini belgilab, hozir ko'rish va chop etish mumkin.")); else N("circle-check", "Ok", Tr.T("Hamma natija tayyor"), Tr.T("Keraklisini belgilang va «Natijani ko'rish»ni bosing. Belgilanmasa, kursor turgan tahlil ochiladi.")); rib.Refresh();
    }
    List<Rec> Pick() => g.Marked.Count > 0 ? g.Shown.Where(g.Marked.Contains).ToList() : g.Current is { } c ? new() { c } : new(); void Mark(Func<Rec, bool> f) { g.Marked.Clear(); foreach (var r in g.Shown.Where(f)) g.Marked.Add(r); g.Redraw(); rib.Refresh(); }
    /// <summary>Belgilanganlardan chiqqanlarini oladi, chiqmaganlari haqida aytadi.</summary>
    List<Rec> Ready() { var P = Pick(); if (P.Count == 0) throw new JohaException("Tahlilni tanlang"); var ok = P.Where(r => r.B("doc")).ToList(); var no = P.Where(r => !r.B("ready")).ToList(); if (ok.Count == 0) throw new JohaException(no.Count > 0 ? Tr.F($"Natijasi hali chiqmagan: {string.Join(", ", no.Take(4).Select(r => Til.Q(r.S("name"))))}") : "Bu xizmat uchun natija qog'ozi yo'q, bajarilgani belgilangan"); if (no.Count > 0) Shell.Say(Tr.F($"{ok.Count} ta natija ochildi. Hali chiqmagan: {string.Join(", ", no.Take(4).Select(r => Til.Q(r.S("name"))))}")); return ok; }
    static Task<byte[]> Pdf(List<Rec> L, string lang, string fio) => Results_.Pdf(L.GroupBy(r => r.L("order_id")).Select(q => (q.Key, q.Where(r => r.I("kind") < 3).Select(r => r.L("id")).ToList(), q.Where(r => r.L("proto") > 0).Select(r => r.L("proto")).Distinct().ToList())).ToList(), lang, Tr.T("Natija ") + fio); Task<byte[]> Pdf() => Pdf(Ready(), lang, p.S("fio"));
    Task View_() { var L = Ready(); var nm = p.S("fio"); return PdfWin.Open("pdf:t" + (order > 0 ? "o" + order : "p" + patient), Tr.T("Natija: ") + nm, new PdfView { Name_ = Tr.T("Natija ") + nm, Lang = l => Pdf(L, l, nm), Printed = () => Issued(L), SendTo = Net.Can("res.send") ? Send : null }, () => Pdf(L, lang, nm), Net.Can("res.print")); }
    static async Task Issued(List<Rec> L) { if (!Net.Can("res.print")) return; foreach (var q in L.GroupBy(r => r.L("order_id"))) await Net.C("res.issued", "order", q.Key, "items", q.Where(r => r.I("kind") < 3).Select(r => (object?)r.L("id")).ToList(), "protos", q.Any(r => r.L("proto") > 0)); }
    async Task Print() { var L = Ready(); using (var f = new PdfFile(await Pdf(L, lang, p.S("fio")))) { var r = Printer.For("blank"); await Printer.Print(f, "blank", Tr.T("Natija ") + p.S("fio"), Math.Max(1, r.Copies), r, null); } await Issued(L); Shell.Say(Tr.F($"{L.Count} ta natija chop etishga yuborildi, berildi deb belgilandi")); }
    async Task Send() { long n = 0; foreach (var o in Ready().Select(r => r.L("order_id")).Distinct()) n += Val.L(await Net.C("send.order", "id", o)); Shell.Say(Tr.F($"{n} ta manzilga navbatga qo'yildi")); }
    async Task Info() { var L = g.Shown.ToList(); await Printer.Table(new TableDoc { Title = Tr.T("Ma'lumotnoma: topshirilgan tahlillar"), Sub = p.S("fio") + ", " + Dt.YmdStr(p.L("dob")) + (order > 0 && L.Count > 0 ? "\n№ " + L[0].S("no") + ", " + Dt.Full(L[0].L("at")) : "") + "\n" + Tr.F($"{L.Count} ta tahlildan {L.Count(r => r.B("ready"))} tasi tayyor"), Cols = { ("name", Tr.T("Tahlil"), "", 290), ("st", Tr.T("Holat"), "", 130), ("at", Tr.T("Tayyor bo'ladi"), "", 130) }, Rows = L.Select(r => Rec.Of("name", Til.Q(r.S("name")), "st", Tr.T(r.B("ready") ? "Tayyor" : Schema.ItemStatus[Math.Clamp(r.I("status"), 0, 9)]), "at", Dt.Full(r.B("ready") ? r.L("clin_at") : r.L("due_at")))).ToList() }); }
    void Lang() { var m = new ContextMenu(); foreach (var (k, n) in new[] { ("", IssuePage.Main_()), ("uz", "O'zbekcha"), ("ru", "Русский"), ("en", "English") }) { var i = new MenuItem { Header = Tr.T(n), Icon = lang == k ? new Ico("check", 14) : null }; i.Click += (_, _) => lang = k; m.Items.Add(i); } m.Open(rib); }
    public override bool Hot(KeyEventArgs e) { if (e.Key == Key.F9 && Net.Can("res.print")) { U.Go(Print, this); return true; } return false; }
}

/// <summary>Tanlangan natijalarni bitta PDF qiladi: laboratoriya blanki va imzolangan xulosalar ketma-ket.</summary>
public static class Results_
{
    public static async Task<byte[]> Pdf(List<(long order, List<long> items, List<long> protos)> L, string lang, string title)
    {
        var D = new List<Func<Doc>>(); foreach (var (o, it, pr) in L) { if (it.Count > 0) { var r = await Net.R("res.blank", "order", o, "items", it.Cast<object?>().ToList(), "lang", lang); D.Add(() => Docs.Blank(r.R("layout")!, r.R("data")!)); } foreach (var h in pr) { var x = await Net.R("proto.get", "id", h); D.Add(() => Docs.Protocol(x, lang)); } }
        if (D.Count == 0) throw new JohaException("Ko'rsatiladigan natija yo'q"); return await Task.Run(() => Doc.Join(title, D.Select(f => f()).ToList()));
    }
}

/// <summary>JohaLAB ichidagi PDF oynasi: natija, chek, hisobot va biriktirilgan fayllar shu yerda ochiladi. Suriladi, kattalashadi, yig'iladi va yopiladi.</summary>
public sealed class PdfWin : View, ISub, IDisposable
{
    public override (double w, double h)? Least => (440, 300); PdfView v; Func<Task<byte[]>> get;
    PdfWin(string vid, string title, PdfView v, Func<Task<byte[]>> get) { Vid = vid; Title = title; Icon = "file-text"; this.v = v; this.get = get; Content = v; }
    public override async Task Load() { v.Text("Tayyorlanmoqda"); try { await v.Load(await get()); } catch (NetError e) { v.Text(e.Message); } catch (JohaException e) { v.Text(e.Message); } }
    public void Again(View o) { var n = (PdfWin)o; v.Free(); v = n.v; get = n.get; n.Content = null; Content = v; U.Go(Load, this); } public void Dispose() => v.Free();
    public override bool Hot(KeyEventArgs e) => false; public override bool Scan(string c) => false;
    /// <summary>Oynani ochadi. Savol oynasi ochiq turganda yoki kirish ekranida PDF o'sha muloqot ustida ko'rsatiladi.</summary>
    public static async Task Open(string vid, string title, PdfView v, Func<Task<byte[]>> get, bool print = true, double w = 900, double h = 700) { v.CanPrint = print; if (Shell.Me == null || Dlg.TopDlg != null) { await v.Load(await get()); var d = new Dlg(title, v, w, 860, 0, "file-text"); v.Host = d; await d.Open(); return; } Shell.Sub(new PdfWin(vid, title, v, get), w, h); }
}
