using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
namespace JohaLab.Mobile;

/// <summary>Kirish: bemor va shifokor telefon raqami bilan, xodim va hamkor login bilan.</summary>
public sealed class LoginPage : UserControl
{
    string kind = Api.Cfg.S("tur", "pat"); readonly ContentControl body = new(); readonly TextBox host = M.Box("lab.example.uz", Api.Cfg.S("manzil")), phone = M.Box("90 123 45 67", "", true), code = M.Box("5 ta raqam", "", true), user = M.Box("Login"), pass = M.Box("Parol"); readonly Mark mark = new(150) { Level = .15, HorizontalAlignment = HorizontalAlignment.Center }; bool sent; readonly DispatcherTimer tm; double want = .3;
    public LoginPage()
    {
        pass.PasswordChar = '•'; user.Text = Api.Cfg.S("login"); phone.Text = Api.Cfg.S("tel"); tm = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) }; tm.Tick += (_, _) => { if (Math.Abs(mark.Level - want) > .003) mark.Level += (want - mark.Level) * .12; else tm.Stop(); }; Lev(.3); var name = new TextBlock { FontFamily = M.Head, FontSize = 26, Foreground = Brushes.White, HorizontalAlignment = HorizontalAlignment.Center, Inlines = { new Avalonia.Controls.Documents.Run("Joha"), new Avalonia.Controls.Documents.Run("LAB") { Foreground = new SolidColorBrush(Color.Parse("#3FC0FF")) } } };
        Content = new ScrollViewer { Content = M.V(0, new Border { Child = M.V(14, mark, name), Padding = new(0, 64, 0, 30), CornerRadius = new(0, 0, 26, 26) }.Bg("Nav"), body.Mg(18, 18, 18, 30)) }; Draw(); if (Api.Cfg.R("kirish")?.S("p") is { Length: > 0 } && Api.Cfg.S("manzil") != "") { body.IsVisible = false; Lev(.7); App.Go(async () => { Api.Connect(Api.Cfg.S("manzil")); try { if (await Api.Resume()) { Lev(1); await Task.Delay(260); App.View!.Open(); return; } } finally { body.IsVisible = true; Lev(.3); } }); }
    }
    void Lev(double v) { want = v; tm.Start(); }
    void Draw()
    {
        foreach (var x in new[] { host, phone, code, user, pass }) M.Off(x);
        var seg = M.Seg(new[] { ("pat", "Bemor"), ("doc", "Shifokor"), ("x", "Xodim") }, kind, k => { kind = k; sent = false; Draw(); }); var p = M.V(10, seg, M.T("Laboratoriya manzili", 13, "Ink2").Mg(0, 6), host); if (kind == "x") { p.Children.Add(M.T("Login va parol", 13, "Ink2")); p.Children.Add(user); p.Children.Add(pass); p.Children.Add(M.Btn("Kirish", "", Staff).Mg(0, 8)); }
        else { p.Children.Add(M.T("Laboratoriyada yozdirgan telefon raqamingiz", 13, "Ink2")); p.Children.Add(phone); phone.IsEnabled = !sent; if (!sent) p.Children.Add(M.Btn("Kod olish", "message-square", Send).Mg(0, 8)); else { p.Children.Add(M.T("Telegram yoki SMS orqali kelgan kod", 13, "Ink2")); p.Children.Add(code); p.Children.Add(M.Btn("Kirish", "", Enter).Mg(0, 8)); p.Children.Add(M.Btn("Raqamni o'zgartirish", "", () => { sent = false; Draw(); return Task.CompletedTask; }, false)); } p.Children.Add(M.T("Manzil laboratoriyada beriladi. Natijalar faqat shu laboratoriya serverida saqlanadi.", 13, "Ink2").Mg(0, 8)); } body.Content = p;
    }
    void Host() { if ((host.Text ?? "").Trim() == "") throw new ApiError("Laboratoriya manzilini yozing"); Api.Connect(host.Text!); Api.Put("manzil", host.Text!.Trim()); Api.Put("tur", kind); }
    async Task Send() { Host(); var t = Val.S(await Api.C("cab.code", "phone", phone.Text, "kind", kind)); Api.Trust(); Api.Put("tel", phone.Text); sent = true; code.Text = ""; Lev(.55); Draw(); App.Say(Til.M(t)); code.Focus(); }
    async Task Enter() { await Api.Enter(kind, phone.Text ?? "", code.Text ?? ""); await Done(); } async Task Staff() { Host(); await Api.Login((user.Text ?? "").Trim(), pass.Text ?? ""); Api.Put("login", user.Text!.Trim()); if (Api.Me.B("must")) { await Api.Out(); throw new ApiError("Avval kompyuterdagi dasturda vaqtinchalik parolni almashtiring"); } await Done(); }
    async Task Done() { Lev(1); await Task.Delay(280); App.View!.Open(); }
}

/// <summary>Buyurtmalar: kartada tayyorlik kolbasi. Bemorda o'ziniki, shifokor va hamkorda yuborganlari.</summary>
public sealed class CabList : Page
{
    readonly StackPanel list = new() { Spacing = 10 }; readonly TextBox q; string st = "", people = ""; readonly ContentControl seg = new(), head = new(); List<Rec> L = new();
    public CabList() { q = M.Box(Api.Kind == "pat" ? "Tahlil nomi" : "Bemor yoki buyurtma raqami"); DispatcherTimer? t = null; q.TextChanged += (_, _) => { t?.Stop(); t = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(350) }; t.Tick += (_, _) => { t.Stop(); if (Api.Kind == "pat") Draw(); else App.Go(Load); }; t.Start(); }; Seg(); Content = Sc(M.V(12, head, q, seg, list)); }
    void Seg() => seg.Content = M.Seg(new[] { ("", "Hammasi"), ("ready", "Tayyor"), ("work", "Ishda") }, st, k => { st = k; Seg(); App.Go(Load); });
    public override Control Tool => M.Tap(new Border { Child = new Ico("refresh-cw", 21, "NavInk"), Width = 50, Height = 52 }, () => App.Go(Load));
    public override async Task Load() { var h = await Api.R("cab.home"); L = await Api.L("cab.orders", "from", Dt.Now - (Api.Kind == "pat" ? 3650 : 120) * 86400L, "to", Dt.Now + 60, "q", Api.Kind == "pat" ? "" : q.Text, "st", st); Head(h); Draw(); }
    void Head(Rec h) { if (Api.Kind == "pat") { var P = h.Rs("people"); if (P.Count < 2) { head.Content = null; return; } head.Content = M.Seg(P.Take(4).Select(p => (p.S("id"), p.S("first"))).Prepend(("", Til.T("Hammasi"))).ToArray(), people, k => { people = k; Head(h); Draw(); }); return; } Control N(string t, string v, string c = "Ink") => M.V(0, M.B(v, 20, c), M.T(t, 12.5, "Ink2")); head.Content = M.Card(M.Cols("*,*,*", N("Ishda", h.S("work", "0")), N("7 kunda tayyor", h.S("ready", "0"), "Ok"), h.ContainsKey("balance") ? N(h.L("balance") < 0 ? "Qarz, so'm" : "Hisobda, so'm", Fmt.Money(Math.Abs(h.L("balance"))), h.L("balance") < 0 ? "Warn" : "Ink") : h.R("bonus") is { } b ? N("Shu oy bonusi", Fmt.Money(b["sum"])) : N("Bugun", h.S("today", "0")))); }
    void Draw()
    {
        list.Children.Clear(); var w = Fmt.Key(q.Text); foreach (var o in L.Where(o => (people == "" || o.S("patient_id") == people) && (Api.Kind != "pat" || w == "" || Fmt.Key(o.S("tests")).Contains(w)))) list.Children.Add(Card(o)); if (list.Children.Count == 0) list.Children.Add(M.Empty("flask-conical", Api.Kind == "pat" ? "Hali natija yo'q. Tahlil topshirganingizdan keyin shu yerda ko'rinadi." : "Buyurtma topilmadi"));
    }
    public static (string t, string c, double v) State(Rec o) => o.L("bad") > 0 ? ("Namunani qayta topshirish kerak", "Crit", .1) : o.I("status") switch { >= 3 => ("Tayyor", "Ok", 1), 2 => ("Qisman tayyor", "Accent", Math.Max(.2, o.D("ok") / Math.Max(1, o.D("n")))), 1 => ("Tayyorlanmoqda", "Cyan", .35), _ => ("Qabul qilindi", "Glass", .1) };
    static Border Card(Rec o) { var (t, c, v) = State(o); bool pat = Api.Kind == "pat"; var a = M.V(9, M.Cols("*,auto", M.B(pat ? Dt.Loc(o.L("at")).ToString("dd.MM.yyyy") : o.S("fio"), 16.5), M.Tx(pat ? "№ " + o.S("no") : Dt.Loc(o.L("at")).ToString("dd.MM.yy"), 13, "Ink2")), M.Tx(Til.QL(o.S("tests")), 14, "Ink2"), M.Cols("84,10,*,auto", new Tube(v, c) { Height = 12, VerticalAlignment = VerticalAlignment.Center }, null, M.T(t, 13.5, c is "Cyan" or "Glass" ? "Ink2" : c, FontWeight.SemiBold), o.L("debt") > 0 ? M.Tx($"{Til.T("Qarz")} {Fmt.Money(o["debt"])}", 13, "Warn") : null)); ((TextBlock)a.Children[1]).MaxLines = 2; ((TextBlock)a.Children[1]).TextTrimming = TextTrimming.CharacterEllipsis; return M.Card(a, () => App.View!.Push(new CabOne(o.L("id"), pat ? "№ " + o.S("no") : o.S("fio")))); }
}

/// <summary>Bitta buyurtma: natijalar, me'yor, blank.</summary>
public sealed class CabOne : Page
{
    readonly long id; readonly StackPanel p = new() { Spacing = 10 }; Rec o = new(); public CabOne(long i, string t) { id = i; Title = t; Content = Sc(p); }
    public override async Task Load()
    {
        o = await Api.R("cab.order", "id", id); p.Children.Clear(); p.Children.Add(M.V(2, M.B(o.S("fio"), 18), M.Tx($"№ {o.S("no")}, {Dt.Full(o.L("at"))}", 13.5, "Ink2"))); if (o.L("debt") > 0) p.Children.Add(new Border { Child = M.Tx($"{Til.T("To'lanmagan")}: {Fmt.Money(o["debt"])} {Til.T("so'm")}", 14.5, "Warn", FontWeight.SemiBold), Padding = new(12, 9), CornerRadius = new(8) }.Bg("WarnBg")); foreach (var s in o.Rs("samples").Where(s => s.I("status") == 6)) p.Children.Add(new Border { Child = M.Tx($"{Til.T("Namunani qayta topshirish kerak")}: {s.S("reject")}", 14.5, "Crit"), Padding = new(12, 9), CornerRadius = new(8) }.Bg("CritBg"));
        if (o.I("open") > 0) p.Children.Add(M.Btn("Blankni PDF da ochish", "file-text", async () => { var b = await Api.R("cab.blank", "id", id, "lang", Til.Lang is "ru" or "en" ? Til.Lang : ""); await Api.Plat.OpenPdf(Convert.FromBase64String(b.S("data")), "natija_" + b.S("name")); }));
        foreach (var g in o.Rs("items").GroupBy(i => i.S("dept"))) { p.Children.Add(M.Tx(g.Key, 14, "Ink2", FontWeight.SemiBold).Mg(2, 8)); foreach (var i in g) p.Children.Add(M.Card(Item(i), null, 13)); } if (o.Rs("items").Any(i => i.Rs("res").Any(r => r.B("abn")))) p.Children.Add(M.T("Qizil raqam me'yordan tashqari degani. Tashxisni faqat shifokor qo'yadi.", 13, "Ink2").Mg(2, 4));
    }
    Control Item(Rec i)
    {
        var v = M.V(8); var rs = i.Rs("res"); if (rs.Count != 1) v.Children.Add(M.B(Til.Q(i.S("name")), 15.5)); if (i.S("hid") != "") v.Children.Add(M.T(i.S("hid"), 14, "Ink2")); else if (i.I("st") == 8) v.Children.Add(M.Tx(Til.T("Natija chiqmadi") + (i.S("reason") != "" ? ": " + i.S("reason") : ""), 14, "Warn")); else if (i.I("st") is not (6 or 7)) v.Children.Add(M.Tx(i.L("due_at") > 0 ? $"{Til.T("Tayyor bo'ladi")}: {Dt.Short(i.L("due_at"))}" : Til.T("Tayyorlanmoqda"), 14, "Ink2")); foreach (var r in rs) v.Children.Add(Row(rs.Count == 1 ? Til.Q(i.S("name")) : Til.Q(r.S("name")), r)); foreach (var z in i.Rs("iso")) v.Children.Add(M.V(3, M.B(Til.Q(z.S("name")) + " " + z.S("cfu"), 14.5), M.Tx(string.Join(", ", z.Rs("sens").Select(x => x.S("abx") + " " + x.S("sir"))), 13.5, "Ink2"))); if (i.S("comment") != "") v.Children.Add(M.Tx(i.S("comment"), 13.5, "Ink2")); return v;
    }
    Control Row(string n, Rec r) { bool num = Val.D(r["num"]) != null; var c = M.Cols("*,auto,auto", M.V(1, M.Tx(n, 14.5), r.S("ref") != "" ? M.Tx($"{Til.T("me'yor")} {r.S("ref")}", 12.5, "Ink3") : null), M.V(0, M.B(r.S("val"), 18, r.B("abn") ? "Crit" : "Ink"), r.S("unit") != "" ? M.Tx(r.S("unit"), 12, "Ink3") : null).Mg(10), num ? new Ico("chevron-right", 18, "Ink3").Mg(4) : null); ((StackPanel)c.Children[1]).HorizontalAlignment = HorizontalAlignment.Right; foreach (var t in ((StackPanel)c.Children[1]).Children.OfType<TextBlock>()) t.HorizontalAlignment = HorizontalAlignment.Right; return num ? M.Tap(new Border { Child = c }, () => App.View!.Push(new TrendPage(o.L("patient_id"), r))) : c; }
}

/// <summary>Ko'rsatkichning vaqt bo'yicha o'zgarishi.</summary>
public sealed class TrendPage : Page
{
    readonly long pat; readonly Rec r; readonly StackPanel p = new() { Spacing = 10 }; public TrendPage(long patient, Rec x) { pat = patient; r = x; Title = x.S("name"); Content = Sc(p); }
    static (double, double) Ref(string s) { var m = System.Text.RegularExpressions.Regex.Match(s.Replace(',', '.'), @"^\s*(-?\d+(?:\.\d+)?)\s*[-–]\s*(-?\d+(?:\.\d+)?)"); return m.Success ? (Val.D(m.Groups[1].Value) ?? 0, Val.D(m.Groups[2].Value) ?? 0) : (0, 0); }
    public override async Task Load() { var L = await Api.L("cab.trend", "patient", pat, "param", r.L("pid")); p.Children.Clear(); var P = L.Where(x => Val.D(x["num"]) != null).Reverse().ToList(); var (lo, hi) = Ref(r.S("ref")); p.Children.Add(M.Card(M.V(8, M.H(8, M.B(r.S("val"), 28, r.B("abn") ? "Crit" : "Ink"), M.Tx(r.S("unit"), 15, "Ink2")), r.S("ref") != "" ? M.Tx($"{Til.T("me'yor")} {r.S("ref")}", 13.5, "Ink2") : null, P.Count > 1 ? new Spark(P, lo, hi) { Height = 170 }.Mg(0, 6) : M.T("Taqqoslash uchun oldingi natija yo'q", 14, "Ink2")))); foreach (var x in L) p.Children.Add(M.Card(M.Cols("*,auto", M.Tx(Dt.Loc(x.L("at")).ToString("dd.MM.yyyy"), 15), M.B($"{x.S("val")} {x.S("unit")}", 15.5, x.B("abn") ? "Crit" : "Ink")), null, 12)); }
}

public sealed class PricePage : Page
{
    List<Rec> all = new(); readonly StackPanel list = new() { Spacing = 8 }; readonly TextBox q = M.Box("Tahlil nomi yoki kodi"); public PricePage() { q.TextChanged += (_, _) => Draw(); Content = Sc(M.V(12, q, list)); } public override async Task Load() { if (all.Count == 0) all = await Api.L("cab.tests"); Draw(); }
    void Draw() { list.Children.Clear(); var w = Fmt.Key(q.Text).Split(' ', StringSplitOptions.RemoveEmptyEntries); foreach (var t in all.Where(t => w.All(z => t.S("skey").Contains(z))).Take(w.Length == 0 ? 40 : 80)) list.Children.Add(M.Card(M.V(3, M.Cols("*,auto", M.Tx(Til.Lang == "ru" ? t.S("name_ru", t.S("name")) : Til.Lang == "en" ? t.S("name_en", t.S("name")) : t.S("name"), 15), M.B(Fmt.Money(t["price"]), 15.5).Mg(10)), M.Tx((t.I("kind") < 3 ? t.I("tat") < 48 ? $"{t.S("tat")} {Til.T("soat")}" : $"{t.I("tat") / 24} {Til.T("kun")}" : t.S("grp")) + (t.S("prep") != "" ? ". " + t.S("prep") : ""), 13, "Ink2")), null, 12)); if (list.Children.Count == 0) list.Children.Add(M.Empty("search", "Bunday tahlil topilmadi")); }
}

/// <summary>Vaqtga yozilish: shifokor yoki xona, kun, bo'sh vaqt.</summary>
public sealed class BookPage : Page
{
    readonly StackPanel p = new() { Spacing = 10 }; public BookPage() => Content = Sc(p);
    public override async Task Load() { var A = await Api.L("cab.appts"); var R = await Api.L("cab.rooms"); p.Children.Clear(); if (A.Count > 0) { p.Children.Add(M.T("Yozuvlarim", 14, "Ink2", FontWeight.SemiBold)); foreach (var a in A) p.Children.Add(M.Card(M.V(8, M.B(Dt.Loc(a.L("at")).ToString("dd.MM.yyyy, HH:mm"), 17), M.Tx(Til.Q(a.S("room")) + (a.S("no") != "" ? $", {a.S("no")}-xona" : ""), 14, "Ink2"), a.I("status") < 2 ? M.Btn("Bekor qilish", "x", async () => { await Api.C("cab.unbook", "id", a.L("id")); App.Say(Til.T("Yozuv bekor qilindi")); await Load(); }, false) : null))); } p.Children.Add(M.T("Kimga yozilasiz", 14, "Ink2", FontWeight.SemiBold).Mg(0, 6)); foreach (var r in R) p.Children.Add(M.Card(M.Cols("*,auto", M.V(2, M.B(Til.Q(r.S("doctor", r.S("name"))), 16), (r.S("doctor") != "" ? r.S("spec", r.S("name")) : r.S("spec") == r.S("name") ? "" : r.S("spec")) is { Length: > 0 } sp ? M.Tx(sp, 14, "Ink2") : null), new Ico("chevron-right", 20)), () => App.View!.Push(new SlotPage(r)))); if (R.Count == 0) p.Children.Add(M.Empty("calendar-clock", "Hozircha yozilish ochilmagan")); }
}
public sealed class SlotPage : Page
{
    readonly Rec r; DateTime d = DateTime.Today; readonly StackPanel days = new() { Orientation = Orientation.Horizontal, Spacing = 8 }; readonly WrapPanel times = new(); public SlotPage(Rec x) { r = x; Title = x.S("doctor", x.S("name")); Content = Sc(M.V(14, new ScrollViewer { Content = days, HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden, VerticalScrollBarVisibility = ScrollBarVisibility.Disabled }, times)); } static readonly string[] W = { "Yak", "Dush", "Sesh", "Chor", "Pay", "Jum", "Shan" };
    public override async Task Load() { days.Children.Clear(); for (int i = 0; i < 21; i++) { var x = DateTime.Today.AddDays(i); bool on = x == d; days.Children.Add(M.Tap(new Border { Width = 58, Height = 62, CornerRadius = new(8), Child = M.V(1, M.Center(M.T(W[(int)x.DayOfWeek], 12, on ? "White" : "Ink2")), M.Center(M.B(x.ToString("dd.MM"), 15, on ? "White" : "Ink"))), Padding = new(0, 10) }.Bg(on ? "Go" : "Paper"), () => { d = x; App.Go(Load); })); } var S = (await Api.C("cab.slots", "room", r.L("id"), "day", Dt.Ymd(d)) as List<object?>)?.Select(v => Val.L(v)).ToList() ?? new(); times.Children.Clear(); foreach (var t in S) times.Children.Add(M.Tap(new Border { Width = 82, Height = 46, Margin = new(0, 0, 8, 8), CornerRadius = new(8), Child = M.Center(M.B(Dt.Loc(t).ToString("HH:mm"), 16, "Accent")) }.Bg("Paper"), () => App.Go(async () => { await Api.C("cab.book", "room", r.L("id"), "at", t); App.Say($"{Til.T("Yozildingiz")}: {Dt.Loc(t):dd.MM HH:mm}"); App.View!.Tab("book"); }))); if (S.Count == 0) times.Children.Add(M.T("Bu kunda bo'sh vaqt yo'q", 15, "Ink2")); }
}

public sealed class MoneyPage : Page { readonly StackPanel p = new() { Spacing = 8 }; public MoneyPage() => Content = Sc(p); public override async Task Load() { var r = await Api.R("cab.money", "from", Dt.Now - 92 * 86400L, "to", Dt.Now + 60); p.Children.Clear(); long b = r.L("balance"); p.Children.Add(M.Card(M.V(2, M.T(b < 0 ? "Qarzingiz" : "Hisobingizda", 14, "Ink2"), M.B(Fmt.Money(Math.Abs(b)) + " " + Til.T("so'm"), 26, b < 0 ? "Warn" : "Ink")))); p.Children.Add(M.T("Oxirgi 3 oy", 14, "Ink2", FontWeight.SemiBold).Mg(2, 8)); var L = r.Rs("rows").Count > 0 ? r.Rs("rows") : r.Rs("list"); foreach (var x in L.AsEnumerable().Reverse().Take(200)) p.Children.Add(M.Card(M.Cols("*,auto", M.V(1, M.Tx(Til.Q(x.S("name")), 15), M.Tx($"{Dt.Loc(x.L("at")):dd.MM.yyyy}, {x.S("doc")}", 12.5, "Ink3")), M.B((x.L("credit") > 0 ? "+" : "−") + Fmt.Money(x.L("credit") > 0 ? x["credit"] : x["debit"]), 15.5, x.L("credit") > 0 ? "Ok" : "Ink")), null, 12)); } }

// ---- xodimlar ----
public sealed class DashPage : Page
{
    readonly StackPanel p = new() { Spacing = 10 }; public DashPage() => Content = Sc(p); public override Control Tool => M.Tap(new Border { Child = new Ico("refresh-cw", 21, "NavInk"), Width = 50, Height = 52 }, () => App.Go(Load));
    public override async Task Load()
    {
        var r = await Api.R("sys.dash"); p.Children.Clear(); long n = r.L("orders"), y = r.L("yday"); Control N(string t, string v, string sub = "", string c = "Ink") => M.Card(M.V(1, M.T(t, 13.5, "Ink2"), M.B(v, 25, c), sub != "" ? M.Tx(sub, 12.5, "Ink3") : null)); void Two(Control a, Control? b) => p.Children.Add(M.Cols("*,10,*", a, null, b)); Two(N("Buyurtmalar", n.ToString(), Til.F($"kecha shu paytgacha {y}")), r.ContainsKey("cash") ? N("Tushum, so'm", Fmt.Money(r["cash"]), r.L("debt") > 0 ? Til.F($"30 kunlik qarz {Fmt.Money(r["debt"])}") : "") : N("Tasdiq kutmoqda", r.S("valid", "0"))); Two(N("Kechikkan tahlil", r.S("late", "0"), "", r.L("late") > 0 ? "Crit" : "Ok"), N("Kritik natija", r.S("crit", "0"), "", r.L("crit") > 0 ? "Crit" : "Ok"));
        var D = r.Rs("depts"); if (D.Count > 0) { var v = M.V(11, M.T("Bo'limlar", 15.5, "Ink", FontWeight.SemiBold)); foreach (var d in D) { double all = d.D("wait") + d.D("val") + d.D("done"); v.Children.Add(M.V(5, M.Cols("*,auto", M.Tx(Til.Q(d.S("name")), 14.5), M.Tx($"{d.L("done")} / {all:0}" + (d.L("late") > 0 ? $", {Til.F($"{d.L("late")} kechikkan")}" : ""), 13, d.L("late") > 0 ? "Crit" : "Ink2")), new Tube(all == 0 ? 0 : d.D("done") / all, "Ok") { Height = 9 })); } p.Children.Add(M.Card(v)); } var H = r.Arr("days").Select(v => Val.D(v) ?? 0).ToList(); if (H.Count == 14 && H.Max() > 0) { var g = new UniformGrid { Rows = 1, Height = 96 }; for (int i = 0; i < 14; i++) g.Children.Add(new Border { VerticalAlignment = VerticalAlignment.Bottom, Height = Math.Max(3, 92 * H[i] / H.Max()), Margin = new(2, 0), CornerRadius = new(3, 3, 0, 0) }.Bg(i == 13 ? "Accent" : "Glass")); p.Children.Add(M.Card(M.V(10, M.T("Buyurtmalar, 14 kun", 15.5, "Ink", FontWeight.SemiBold), g))); }
        var A = r.Rs("analyzers"); if (A.Count > 0) { var v = M.V(9, M.T("Analizatorlar", 15.5, "Ink", FontWeight.SemiBold)); foreach (var a in A) v.Children.Add(M.Cols("auto,*,auto", new Border { Width = 9, Height = 9, CornerRadius = new(5), VerticalAlignment = VerticalAlignment.Center }.Bg(a.S("state") is "on" or "ok" || a.B("on") ? "Ok" : "Glass"), M.Tx(Til.Q(a.S("name")), 14.5).Mg(10), M.Tx(a.L("last") > 0 ? Dt.Short(a.L("last")) : "", 13, "Ink2"))); p.Children.Add(M.Card(v)); }
    }
}

public sealed class StaffOrders : Page
{
    readonly StackPanel list = new() { Spacing = 8 }; readonly TextBox q = M.Box("Bemor, telefon, buyurtma, shtrix-kod"); public StaffOrders() { DispatcherTimer? t = null; q.TextChanged += (_, _) => { t?.Stop(); t = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(400) }; t.Tick += (_, _) => { t.Stop(); App.Go(Load); }; t.Start(); }; Content = Sc(M.V(12, q, list)); } public override Control Tool => M.Tap(new Border { Child = new Ico("scan-barcode", 22, "NavInk"), Width = 50, Height = 52 }, () => App.Go(async () => { if (await Api.Plat.Scan() is { Length: > 0 } c) q.Text = c; }));
    public override async Task Load() { var L = await Api.L("ord.list", "from", Dt.DayStart(DateTime.Today.AddDays(-2)), "to", Dt.Now + 60, "q", q.Text, "limit", 150); list.Children.Clear(); foreach (var o in L) { var (t, c, v) = CabList.State(o); if (o.I("status") is 1 or 2) v = o.I("status") == 2 ? .7 : .35; list.Children.Add(M.Card(M.V(6, M.Cols("*,auto", M.B(o.S("fio"), 15.5), M.Tx(Dt.Short(o.L("at")), 13, "Ink2")), M.Cols("70,10,*,auto", new Tube(v, c) { Height = 11, VerticalAlignment = VerticalAlignment.Center }, null, M.Tx($"{o.S("no")}, {Til.T(t).ToLowerInvariant()}", 13, "Ink2"), o.L("debt") > 0 ? M.Tx(Fmt.Money(o["debt"]), 13, "Crit") : null)), () => App.View!.Push(new StaffOne(o)), 12)); } if (L.Count == 0) list.Children.Add(M.Empty("clipboard-list", "Buyurtma topilmadi")); }
}
public sealed class StaffOne : Page
{
    readonly Rec o; readonly StackPanel p = new() { Spacing = 10 }; public StaffOne(Rec x) { o = x; Title = x.S("fio"); Content = Sc(p); }
    public override async Task Load()
    {
        var d = await Api.R("ord.get", "id", o.L("id")); p.Children.Clear(); p.Children.Add(M.V(2, M.B(o.S("fio"), 18), M.Tx($"№ {o.S("no")}, {Dt.Full(o.L("at"))}. {Dt.YmdStr(o.L("dob"))}", 13.5, "Ink2"), d.S("phone") != "" ? M.Tx(Fmt.PhoneNice(d.S("phone")), 14.5, "Accent") : null)); if (o.L("debt") > 0) p.Children.Add(new Border { Child = M.Tx($"{Til.T("Qarz")}: {Fmt.Money(o["debt"])} {Til.T("so'm")}", 14.5, "Warn", FontWeight.SemiBold), Padding = new(12, 9), CornerRadius = new(8) }.Bg("WarnBg")); Rec r = new(); if (Api.Can("res.view")) try { r = await Api.R("res.open", "order", o.L("id")); } catch (ApiError) { }
        if (r.Rs("sections").Count > 0) foreach (var s in r.Rs("sections")) { var v = M.V(7, M.Cols("*,auto", M.B(Til.Q(s.S("title", s.S("name"))), 15.5), M.T(Schema.ItemStatus.ElementAtOrDefault(s.I("status")) ?? "", 12.5, s.I("status") is 6 or 7 ? "Ok" : "Ink2"))); foreach (var q in s.Rs("rows").Where(q => !q.B("head") && q.S("val") != "")) { bool bad = Flag.IsAbn(q.I("flag")); v.Children.Add(M.Cols("*,auto", M.V(0, M.Tx(Til.Q(q.S("name")), 14.5), q.S("ref") != "" ? M.Tx(q.S("ref"), 12, "Ink3") : null), M.B($"{q.S("val")} {q.S("unit")}", 15.5, bad ? "Crit" : "Ink"))); } p.Children.Add(M.Card(v)); } else foreach (var i in d.Rs("items")) p.Children.Add(M.Card(M.Cols("*,auto", M.Tx(i.S("name", i.S("test")), 15), M.T(Schema.ItemStatus.ElementAtOrDefault(i.I("status")) ?? "", 13, "Ink2")), null, 12));
    }
}

/// <summary>Namuna olish: probirka shtrix-kodi o'qiladi, bemor va idish solishtiriladi, tasdiqlanadi.</summary>
public sealed class SamplePage : Page
{
    readonly TextBox code = M.Box("Shtrix-kod", "", true); readonly ContentControl body = new(); int done; public SamplePage() { code.KeyDown += (_, e) => { if (e.Key == Key.Enter) App.Go(() => Find(code.Text ?? "")); }; Content = Sc(M.V(12, M.Btn("Kamera bilan o'qish", "scan-barcode", async () => { if (await Api.Plat.Scan() is { Length: > 0 } c) await Find(c); }), M.Cols("*,10,96", code, null, M.Btn("Topish", "", () => Find(code.Text ?? ""), false)), body)); Hint(); } void Hint() => body.Content = M.Empty("test-tube", done > 0 ? Til.F($"Bugun {done} ta namuna belgilandi") : "Probirkadagi yorliqni kameraga ko'rsating yoki raqamini yozing");
    async Task Find(string c)
    {
        if (c.Trim() == "") return; var r = await Api.R("smp.scan", "code", c.Trim()); if (r.S("kind") != "sample") { body.Content = M.Empty("circle-alert", "Bunday namuna topilmadi"); return; } var s = r.R("sample")!; int st = s.I("status"); bool take = st == 0 && Api.Can("smp.collect"), rec = st is 1 or 2 && Api.Can("smp.receive"); body.Content = M.Card(M.V(10, M.B(s.S("fio"), 20), M.Tx($"{Dt.YmdStr(s.L("dob"))}, {(s.I("sex") == 1 ? Til.T("erkak") : Til.T("ayol"))}", 15, "Ink2"), M.H(10, new Border { Width = 18, Height = 18, CornerRadius = new(4), Background = new SolidColorBrush(Color.TryParse(s.S("color"), out var col) ? col : Colors.Gray) }, M.Tx(s.S("cont"), 15.5, "Ink", FontWeight.SemiBold)), M.Tx(s.S("codes"), 14, "Ink2"), M.Tx($"{s.S("barcode")}, {Til.T(Schema.SampleStatus[st])}", 14, "Ink2"), take ? M.T("Bemorning ismi va tug'ilgan sanasini o'zidan so'rang", 14, "Warn", FontWeight.SemiBold) : null, take ? M.Btn("Namuna olindi", "check", () => Mark("smp.collect", s)) : rec ? M.Btn("Laboratoriya qabul qildi", "check", () => Mark("smp.receive", s)) : null)); code.Text = "";
    }
    async Task Mark(string m, Rec s) { await Api.C(m, "ids", new List<object?> { s.L("id") }); done++; Api.Plat.Vibrate(); App.Say($"{s.S("fio")}: {Til.T("belgilandi")}"); Hint(); }
}

public sealed class BellPage : Page { readonly StackPanel p = new() { Spacing = 8 }; public BellPage() => Content = Sc(p); public override async Task Load() { var L = await Api.L("notice.list"); p.Children.Clear(); foreach (var n in L.Take(80)) p.Children.Add(M.Card(M.V(3, M.Tx(Til.M(n.S("text")), 15, "Ink", n.L("read") == 0 ? FontWeight.SemiBold : FontWeight.Normal), M.Tx(Dt.Short(n.L("at")), 12.5, "Ink3")), null, 12)); if (L.Count == 0) p.Children.Add(M.Empty("bell", "Hozircha xabar yo'q")); if (L.Any(n => n.L("read") == 0)) await Api.C("notice.read"); } }

public sealed class MePage : Page
{
    public MePage() => Draw(); void Draw()
    {
        var s = Api.Boot.R("settings") ?? new(); Control Lb(string t) => M.T(t, 13, "Ink2").Mg(2, 6); Content = Sc(M.V(10, M.Card(M.V(3, M.B(Api.Me.S("name"), 19), M.T(Api.Me.S("role", Api.Kind == "pat" ? "Bemor" : ""), 14, "Ink2"))), Lb("Laboratoriya"), M.Card(M.V(4, M.B(s.S("clinic_name"), 16), s.S("clinic_address") != "" ? M.Tx(s.S("clinic_address"), 14, "Ink2") : null, s.S("clinic_phone") != "" ? M.Tx(s.S("clinic_phone"), 15, "Accent") : null)), Lb("Til"), M.Seg(new[] { ("uz", "O'zbekcha"), ("cyr", "Ўзбекча"), ("ru", "Русский"), ("en", "English") }, Til.Lang, k => { Api.Put("til", k); App.Theme(); App.View!.Open(); App.View.Tab("me"); App.Go(Api.Names); }, true), Lb("Ko'rinish"), M.Seg(new[] { ("", "Telefondagidek"), ("l", "Yorug'"), ("d", "Tungi") }, Api.Cfg.S("mavzu"), k => { Api.Put("mavzu", k); App.Theme(); Draw(); }), M.Btn("Chiqish", "log-out", async () => { await Api.Out(); App.View!.Start(); }, false).Mg(0, 18), M.Center(M.Tx("JohaLAB " + typeof(App).Assembly.GetName().Version!.ToString(3) + ", Jahonbek Murodullayev", 12.5, "Ink3"))));
    }
}
