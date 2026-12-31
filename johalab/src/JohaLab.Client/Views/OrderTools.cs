using Avalonia.Controls;

namespace JohaLab.Client.Views;

/// <summary>Bemorlar ro'yxati, kassa va natija berish oynalaridagi umumiy tugmalar: hammasi ro'yxatda tanlangan bemorga tegishli, ruxsati yo'q amal chiqmaydi.</summary>
public sealed class OrderTools(View view, JGrid g, Func<Task> reload)
{
    Rec? R => g.Current; Rec Need() => g.Current ?? throw new JohaException("Avval ro'yxatdan bemorni tanlang"); bool Has() => R != null; bool Live() => R is { } r && r.I("status") != 5; bool Ready() => R is { } r && (r.I("nd") > 0 || r.I("status") is 2 or 3 or 4) && r.I("status") != 5; bool Debt() => Live() && R!.L("debt") > 0 && !R.B("pay_org");
    async Task Then(Func<Rec, Task> f) { await f(Need()); await reload(); } static string Fio(Rec r) => r.S("fio");
    static void New(long patient) => Shell.Go("neworder", v => { if (patient > 0) U.Go(() => ((NewOrder)v).Take(patient), v); });

    public Ribbon Patient(Ribbon b) => b.Add("Bemor", "user-round",
        Net.Can("ord.new") ? new Cmd("Yangi bemor", "user-plus", "Yangi bemorni ro'yxatga olish oynasini ochadi (F2)", () => New(0), null, true, "go") : null,
        Net.Can("pat.view") ? new Cmd("Bemor kartasi", "id-card", "Bemorning hamma ma'lumoti, buyurtmalari va tarixi", () => PatientCard.Open(Need().L("patient_id")), Has) : null,
        Net.Can("pat.edit") ? new Cmd("Ma'lumotini tuzatish", "user-pen", "Ism, tug'ilgan sana, telefon va manzilni o'zgartirish", () => Then(r => PatientCard.Edit(r.L("patient_id"))), Has) : null,
        Net.Can("ord.new") ? new Cmd("Yana yozish", "clipboard-plus", "Shu bemorga yangi buyurtma ochadi: ma'lumoti tayyor turadi, faqat tahlil tanlanadi", () => New(Need().L("patient_id")), Has) : null,
        Net.Me.S("ext") != "" ? new Cmd("Qo'ng'iroq qilish", "phone-call", "Bemorning raqamiga ichki telefoningizdan qo'ng'iroq qiladi", async () => { var r = Need(); if (r.S("phone") == "") throw new JohaException("Bemorning telefoni yozilmagan"); await Net.C("call.make", "phone", r.S("phone")); Shell.Say(Tr.F($"{Fio(r)}: qo'ng'iroq qilinmoqda")); }, Has) : null,
        Net.Can("pat.contacts") ? new Cmd("Telefonini nusxalash", "copy", "Bemor telefonini xotiraga oladi, boshqa joyga Ctrl+V bilan qo'yiladi", async () => { var ph = Fmt.PhoneNice(Need().S("phone")); if (ph == "") throw new JohaException("Bemorning telefoni yozilmagan"); if (TopLevel.GetTopLevel(view)?.Clipboard is { } c) await c.SetTextAsync(ph); Shell.Say(Tr.F($"Nusxalandi: {ph}")); }, () => R?.S("phone") is { Length: > 0 }) : null,
        Net.Can("ord.new|res.send") ? new Cmd("Telegramga ulash", "qr-code", "Ekranda QR kod chiqadi: bemor telefoni bilan skanerlasa, natijasi Telegramiga o'zi keladi", () => Telegram(Need()), Has) : null);

    public Ribbon Tests(Ribbon b) => b.Add("Tahlillar", "test-tubes",
        new Cmd("Tahlillari", "test-tubes", "Bemor shu safar topshirgan tahlillar kichik oynada: chiqqani yashil, chiqmagani qizil (Enter)", () => TestsWin.Open(Need().L("id"), 0, Fio(R!)), Has, true),
        new Cmd("Barcha tahlillari", "history", "Bemorning hamma kelishlaridagi tahlillari bitta ro'yxatda", () => TestsWin.Open(0, Need().L("patient_id"), Fio(R!)), Has),
        Net.Can("ord.edit") ? new Cmd("Tahlil qo'shish", "list-plus", "Shu buyurtmaga yana tahlil qo'shadi, summa o'zi qayta hisoblanadi", () => Then(r => OrderCard.AddTests(r.L("id"))), Live) : null);

    public Ribbon Order(Ribbon b) => b.Add("Buyurtma", "clipboard-list",
        new Cmd("Buyurtma kartasi", "clipboard-list", "Namunalar, to'lovlar va o'zgarishlar tarixi bilan to'liq karta", () => Then(r => OrderCard.Open(r.L("id"))), Has),
        Net.Can("ord.edit") ? new Cmd("Buyurtmani tuzatish", "clipboard-pen", "Shifokor, tashkilot, shoshilinch belgisi, tashxis va izoh", () => Then(async r => await OrderCard.Edit(await Net.R("ord.get", "id", r.L("id")))), Live) : null,
        Net.Can("ord.edit") ? new Cmd("Izoh yozish", "sticky-note", "Buyurtmaga izoh: laborant va shifokor ham ko'radi", () => Then(async r => { if (await Dlg.Text("Buyurtma izohi", Fio(r), r.S("note"), null, true, "Saqlash", false) is { } t) await OrderCard.Patch(r.L("id"), "note", t); }), Live) : null,
        Net.Can("ord.edit") ? new Cmd("Shoshilinch (CITO)", "zap", "Buyurtmani shoshilinch qiladi yoki oddiyga qaytaradi", () => Then(r => OrderCard.Patch(r.L("id"), "cito", !r.B("cito"))), Live) : null,
        new Cmd("O'zgarishlari", "file-clock", "Shu buyurtmada kim, qachon nimani o'zgartirgani", () => Audit(Need()), Has),
        Net.Can("ord.cancel") ? new Cmd("Bekor qilish", "clipboard-x", "Buyurtmani sababi bilan bekor qiladi", () => Then(r => OrderCard.Cancel(r.L("id"))), Live, false, "bad") : null,
        Net.Can("ord.restore") ? new Cmd("Tiklash", "archive-restore", "Bekor qilingan buyurtmani qaytaradi", () => Then(r => Net.C("ord.restore", "id", r.L("id"))), () => R?.I("status") == 5) : null);

    public Ribbon Result(Ribbon b) { bool can = Net.Can("res.print|res.view"); return b.Add("Natija", "printer-search",
        can ? new Cmd("Natijani ko'rish", "printer-search", "Chiqqan natijalarini JohaLAB ichidagi PDF oynasida ochadi. Bir qismini ko'rish uchun «Tahlillari»dan tanlang", View, Ready, true) : null,
        Net.Can("res.print") ? new Cmd("Chop etish", "printer", "Belgilangan bemorlar natijasini ketma-ket chop etadi, belgilanmasa tanlanganini", Print, () => g.Marked.Count > 0 || Ready()) : null,
        can ? new Cmd("PDF saqlash", "file-down", "Tanlangan bemor natijasini PDF faylga saqlaydi", async () => { var r = Need(); await Printer.SaveAs(await Pdf(r, ""), $"{Tr.T("Natija")} {r.S("no")} {Fio(r)}.pdf"); }, Ready) : null,
        Net.Can("res.send") ? new Cmd("Yuborish", "send", "Natijani bemorning Telegrami, SMS yoki pochtasiga yuboradi", async () => Shell.Say(Tr.F($"{Val.L(await Net.C("send.order", "id", Need().L("id")))} ta manzilga navbatga qo'yildi")), Ready) : null,
        new Cmd("Ma'lumotnoma berish", "file-text", "Topshirgan tahlillari va qachon tayyor bo'lishi yozilgan qog'oz", () => Info(Need()), Has),
        Net.Can("res.view") ? new Cmd("Dinamika", "trending-up", "Ko'rsatkichlarning oldingi natijalari grafikda", () => new Dlg("Natijalar dinamikasi", new Trend(Need().L("patient_id")) { Height = 520 }, 980).Open(), Has) : null,
        Net.Can("res.enter") ? new Cmd("Natija kiritish", "flask-conical", "Shu buyurtmaning natija kiritish oynasini ochadi", () => { long id = Need().L("id"); Shell.Go("results", v => ((Results)v).Focus(id)); }, Live) : null); }

    public Ribbon Money(Ribbon b) => b.Add("To'lov", "banknote",
        Net.Can("fin.pay") ? new Cmd("To'lov olish", "banknote", "Naqd, karta, o'tkazma yoki aralash to'lov (F6)", () => Then(TakePay), Debt, true) : null,
        new Cmd("To'lovlari", "receipt", "Bu buyurtma uchun qachon, qancha va kim pul olgani", () => Payments(Need()), Has),
        Net.Can("fin.pay") ? new Cmd("Qarzga ruxsat", "hand-heart", "Pul olinmaydi, natija beriladi, qarz yozilib turadi", () => Then(OnCredit), () => Debt() && R!.L("debt_ok") == 0) : null,
        Net.Can("fin.refund") ? new Cmd("Pul qaytarish", "banknote-x", "To'langan pulni to'liq yoki qisman qaytaradi", () => Then(async r => await Pay.Back(await Net.R("ord.get", "id", r.L("id")))), () => R?.L("paid") > 0, false, "bad") : null);
    static async Task TakePay(Rec r) => await Pay.Take(await Net.R("ord.get", "id", r.L("id")));
    public static async Task OnCredit(Rec o) { if (await Dlg.Text("Qarzga ruxsat", Tr.F($"{o.S("fio")}, {Fmt.Money(o["debt"])} so'm. Kim ruxsat berdi va qachon to'laydi?"), "", null, false, "Ruxsat berish") is not { } t) return; await Net.C("fin.debt", "order_id", o.L("id"), "note", t); Shell.Say("Qarzga ruxsat berildi, natija berilaveradi"); await Orders.Receipt(o.L("id"), true); }
    public static async Task Payments(Rec r) { var o = await Net.R("ord.get", "id", r.L("id")); var pg = new JGrid("ot-pay", new GCol("at", "Vaqt", 130, "dt"), new GCol("kind", "Turi", 100) { Text = x => Tr.T(x.I("kind") == 1 ? "Qaytarish" : "To'lov") }, new GCol("method", "Usul", 110) { Text = x => Schema.PayMethods[Math.Clamp(x.I("method"), 0, 5)] }, new GCol("amount", "Summa", 130, "money") { Bold = true, Foot = L => Fmt.Money(L.Sum(x => x.L("amount"))) }, new GCol("who", "Kassir", 150), new GCol("note", "Izoh", 140) { Flex = true }) { Height = 260, Nums = true, Foot = true, Items = o.Rs("payments"), Empty = "Hali to'lov qilinmagan" }; long due = o.L("total") - o.L("disc"); Control K(string k, long v, string fg = "") => U.V(1, U.T(k, "dim"), U.Tx(Fmt.Money(v) + " UZS", "h2", fg)); var d = new Dlg(Tr.T("To'lovlar: ") + o.S("fio"), U.V(12, U.H(34, K("To'lashi kerak", due), K("To'lagan", o.L("paid"), "Ok"), K("Qoldiq", Math.Max(0, due - o.L("paid")), due > o.L("paid") ? "Crit" : "")), U.Sheet(pg)), 780, icon: "receipt"); await d.Open(); }

    public Ribbon Paper(Ribbon b) => b.Add("Chek va yorliq", "receipt-text",
        Net.Can("ord.new|fin.pay") ? new Cmd("Chek", "receipt-text", "Bemor chekini va navbat talonini ko'rsatadi, qaytadan chiqarish mumkin (F9)", () => Orders.Receipt(Need().L("id")), Has, true) : null,
        Net.Can("ord.new|smp.collect|smp.aliquot") ? new Cmd("Probirka yorlig'i", "tag", "Qaysi probirkalarga yorliq chiqishini tanlaysiz (F8)", () => Orders.Labels(Need().L("id")), Live) : null,
        Net.Can("ord.new") ? new Cmd("Bo'sh yo'llanma", "file-plus", "Shifokorlar qo'lda to'ldiradigan varaq", Orders.Referral) : null);

    /// <summary>Ro'yxatning o'zi: eksport, chop etish, ustunlar, filtr, belgilash.</summary>
    public Ribbon List(Ribbon b, Func<TableDoc> doc, Action? clear = null) => ListCmds(b, g, doc, reload, clear);
    public static Ribbon ListCmds(Ribbon b, JGrid g, Func<TableDoc> doc, Func<Task> reload, Action? clear = null) => b.Add("Ro'yxat", "table",
        Net.Can("rep.export") ? new Cmd("Excel faylga", "file-spreadsheet", "Ko'rinib turgan ro'yxatni «Jami» qatori bilan Excel faylga saqlaydi", async () => { var d = doc(); await Printer.SaveAs(Export.Make(d, "xlsx"), $"{d.Title}_{DateTime.Now:yyyyMMdd}.xlsx"); }) : null,
        new Cmd("Ro'yxatni chop etish", "printer", "Ko'rinib turgan ro'yxatni qog'ozga chiqaradi", () => Printer.Table(doc())),
        new Cmd("Ustunlar", "columns-3", "Qaysi ustunlar ko'rinishini tanlaydi. Sarlavhani sudrab joyini, chetidan tortib enini o'zgartirasiz", () => g.ColMenu(b)),
        new Cmd("Filtrni tozalash", "funnel-x", "Qidiruv va hamma filtrni olib tashlaydi", () => { g.ClearFilter(); clear?.Invoke(); }, () => clear != null || g.Filtered),
        g.Checks ? new Cmd("Hammasini belgilash", "copy-check", "Ro'yxatdagi hammasini belgilaydi, yana bosilsa belgini oladi (Ctrl+A)", () => { var A = g.Shown.ToList(); if (A.All(g.Marked.Contains)) g.Marked.Clear(); else foreach (var r in A) g.Marked.Add(r); g.Redraw(); b.Refresh(); }) : null,
        new Cmd("Yangilash", "refresh-cw", "Ro'yxatni serverdan qayta o'qiydi (F5)", reload));

    static async Task Audit(Rec r) { var g = new JGrid("ot-aud", new GCol("at", "Vaqt", 130, "dt"), new GCol("who", "Kim", 160) { Bold = true }, new GCol("act", "Amal", 170) { Text = x => AuditPage.Act(x) }, new GCol("data", "Tafsilot", 300) { Flex = true, Text = x => AuditPage.Data(x) }) { Height = 380, Nums = true, Items = await Net.L("audit.of", "id", r.L("id")), Empty = "O'zgarish yo'q" }; await new Dlg(Tr.T("O'zgarishlari: ") + r.S("no") + " " + Fio(r), U.Sheet(g), 860, icon: "file-clock").Open(); }
    /// <summary>Chekini yo'qotgan bemor uchun: Telegramga ulanish QR kodi katta qilib ekranda.</summary>
    static async Task Telegram(Rec r)
    {
        var d = (await Net.R("rcp.data", "id", r.L("id"))).R("data")!; if (d.B("botless") || d.S("bot") == "") throw new JohaException("Telegram bot hali ulanmagan. Administrator Sozlamalar oynasining «Natija yuborish» bo'limida bot kalitini yozsin"); using var q = new Doc(64, 64); q.Begin(); Docs.Qr(q.C, d.S("bot"), 2 * Doc.Mm, 2 * Doc.Mm, 60 * Doc.Mm); q.End();
        await new Dlg(Tr.T("Telegramga ulash: ") + Fio(r), U.V(12, new Image { Source = Printer.Img(q, 0, 300), Width = 300, Height = 300 }, U.T("Bemor telefon kamerasi bilan kodni skanerlaydi va Start tugmasini bosadi. Natija tayyor bo'lishi bilan o'zi boradi.", "sub wrap")), 420, icon: "qr-code").Open();
    }
    // ---- natija ----
    static async Task<List<Rec>> Done(Rec r) { var L = (await Net.R("ord.tests", "order", r.L("id"))).Rs("items"); var ok = L.Where(x => x.B("doc")).ToList(); if (ok.Count == 0) throw new JohaException("Bu bemorda hali chiqqan natija yo'q"); if (L.Count(x => !x.B("ready")) is > 0 and var n) Shell.Say(Tr.F($"To'liq bajarilmagan tahlillar bor: {n} tasi hali chiqmagan")); return ok; }
    static Task<byte[]> Pdf(Rec r, List<Rec> L, string lang) => Results_.Pdf(new() { (r.L("id"), L.Where(x => x.I("kind") < 3).Select(x => x.L("id")).ToList(), L.Where(x => x.L("proto") > 0).Select(x => x.L("proto")).Distinct().ToList()) }, lang, Tr.T("Natija ") + Fio(r)); static async Task<byte[]> Pdf(Rec r, string lang) => await Pdf(r, await Done(r), lang);
    public async Task View()
    {
        var r = Need(); var L = await Done(r); var t = $"{r.S("no")} {Fio(r)}"; await PdfWin.Open("pdf:r" + r.S("id"), Tr.T("Natija: ") + t, new PdfView { Name_ = Tr.T("Natija ") + t, Lang = l => Pdf(r, L, l), Printed = async () => { if (Net.Can("res.print")) await Net.C("res.issued", "order", r.L("id"), "items", L.Where(x => x.I("kind") < 3).Select(x => (object?)x.L("id")).ToList(), "protos", L.Any(x => x.L("proto") > 0)); }, SendTo = Net.Can("res.send") ? async () => Shell.Say(Tr.F($"{Val.L(await Net.C("send.order", "id", r.L("id")))} ta manzilga navbatga qo'yildi")) : null }, () => Pdf(r, L, ""), Net.Can("res.print"));
    }
    async Task Print() { var p = g.Picked.Where(r => r.I("status") is 2 or 3 or 4).ToList(); if (p.Count == 0) throw new JohaException("Tayyor natijasi bor bemorni tanlang"); if (p.Count > 1 && !await Dlg.Ask("Ommaviy chop etish", Tr.F($"{p.Count} ta bemor natijasi «{Printer.For("blank").Printer}» printeriga yuboriladi."), "Chop etish")) return; await Orders.PrintMany(p); g.Marked.Clear(); await reload(); }
    static async Task Info(Rec r) { var d = await Net.R("ord.tests", "order", r.L("id")); var L = d.Rs("items"); var p = d.R("patient")!; await Printer.Table(new TableDoc { Title = Tr.T("Ma'lumotnoma: topshirilgan tahlillar"), Sub = p.S("fio") + ", " + Dt.YmdStr(p.L("dob")) + "\n№ " + r.S("no") + ", " + Dt.Full(r.L("at")) + "\n" + Tr.F($"{L.Count} ta tahlildan {L.Count(x => x.B("ready"))} tasi tayyor"), Cols = { ("name", Tr.T("Tahlil"), "", 290), ("st", Tr.T("Holat"), "", 130), ("at", Tr.T("Tayyor bo'ladi"), "", 130) }, Rows = L.Select(x => Rec.Of("name", Til.Q(x.S("name")), "st", Tr.T(x.B("ready") ? "Tayyor" : Schema.ItemStatus[Math.Clamp(x.I("status"), 0, 9)]), "at", Dt.Full(x.B("ready") ? x.L("clin_at") : x.L("due_at")))).ToList() }); }
    /// <summary>Uchala oynada bir xil klavishlar.</summary>
    public bool Hot(Avalonia.Input.KeyEventArgs e) { if (R is not { } r) return false; switch (e.Key) { case Avalonia.Input.Key.F9 when Net.Can("ord.new|fin.pay"): U.Go(() => Orders.Receipt(r.L("id")), view); return true; case Avalonia.Input.Key.F8 when Net.Can("ord.new|smp.collect|smp.aliquot"): U.Go(() => Orders.Labels(r.L("id")), view); return true; case Avalonia.Input.Key.F6 when Net.Can("fin.pay") && Debt(): U.Go(() => Then(TakePay), view); return true; case Avalonia.Input.Key.F4: TestsWin.Open(r.L("id"), 0, Fio(r)); return true; } return false; }
    public List<(string, string, Func<Task>)> Menu(Rec r) { var L = new List<(string, string, Func<Task>)> { ("Tahlillari", "test-tubes", () => { TestsWin.Open(r.L("id"), 0, Fio(r)); return Task.CompletedTask; }) }; if (Net.Can("res.print|res.view") && Ready()) L.Add(("Natijani ko'rish", "printer-search", View)); L.Add(("Buyurtma kartasi", "clipboard-list", () => Then(x => OrderCard.Open(x.L("id"))))); if (Net.Can("pat.view")) L.Add(("Bemor kartasi", "id-card", () => PatientCard.Open(r.L("patient_id")))); L.Add(("-", "", () => Task.CompletedTask)); if (Net.Can("fin.pay") && Debt()) L.Add(("To'lov olish", "banknote", () => Then(TakePay))); L.Add(("To'lovlari", "receipt", () => Payments(r))); if (Net.Can("ord.new|fin.pay")) L.Add(("Chek", "receipt-text", () => Orders.Receipt(r.L("id")))); if (Net.Can("ord.new|smp.collect|smp.aliquot")) L.Add(("Probirka yorlig'i", "tag", () => Orders.Labels(r.L("id")))); return L; }
}
