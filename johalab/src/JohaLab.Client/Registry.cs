using JohaLab.Client.Views;
namespace JohaLab.Client;

public static class Registry
{
    public static readonly Item Dash = new("dash", "Bosh sahifa", "activity", "", "", () => new Dash());
    /// <summary>Lavozim kirganda ochiladigan asosiy ish joyi.</summary>
    public static readonly Dictionary<string, string> Home = new() { ["reg"] = "neworder", ["cash"] = "cash", ["nurse"] = "samples", ["lab"] = "results", ["doctor"] = "results", ["micro"] = "micro", ["courier"] = "ships", ["stock"] = "stock", ["clindoc"] = "doctor", ["diag"] = "diag", ["procnurse"] = "proc", ["ward"] = "inpat", ["surgeon"] = "oper", ["ornurse"] = "oper", ["erdoc"] = "er", ["callop"] = "appt", ["quality"] = "qc", ["tech"] = "analyzers", ["market"] = "market", ["account"] = "orgfin" };
    /// <summary>Kabinet foydalanuvchisi ko'radigan bo'limlar: xodim oynalari unda umuman yo'q.</summary>
    public static Item CabDash => new("dash", "Buyurtmalarim", "clipboard-list", "", "", () => new CabOrders());
    public static Module[] Cab(string kind) => new Module[] { new("Kabinet", "clipboard-list", kind == "org" ? new Item[] { new("cabnew", "Yangi buyurtma", "clipboard-plus", "", "Bemor va tahlillar, yorliq darhol chiqadi", () => new CabNew()), new("cabship", "Namunalarni yuborish", "truck", "", "Laboratoriyaga yetib bormagan namunalar", () => new CabShip()), new("cabmoney", "Hisob-kitob", "wallet", "", "Qoldiq, to'lovlar va dalolatnomalar", () => new CabMoney()) } : Array.Empty<Item>()) };
    static readonly Dictionary<string, string> Lic_ = new() { ["orgfin"] = "finance", ["bonus"] = "finance", ["share"] = "finance", ["xp"] = "finance", ["tubes"] = "stock", ["stock"] = "stock", ["stockdocs"] = "stock", ["stockturn"] = "stock", ["qc"] = "qc", ["qcx"] = "qc", ["qce"] = "qc", ["micro"] = "micro", ["cube"] = "bi", ["forms"] = "bi", ["funcs"] = "bi", ["sqls"] = "bi", ["links"] = "links", ["api"] = "links", ["calls"] = "epay", ["appt"] = "clinic", ["doctor"] = "clinic", ["diag"] = "clinic", ["proc"] = "clinic", ["oper"] = "clinic", ["er"] = "clinic", ["inpat"] = "clinic" };
    /// <summary>Shu seans uchun oynalar: kabinet bo'lsa faqat unga tegishlisi, litsenziyaga kirmagan bo'limlar olib tashlanadi.</summary>
    public static Module[] For() { if (Net.Me.S("kind") is { Length: > 0 } k) return Cab(k).Where(m => m.Items.Length > 0).ToArray(); var off = Net.Boot.Arr("off").Select(Val.S).ToHashSet(); return off.Count == 0 ? All() : All().Select(m => m with { Items = m.Items.Where(i => !Lic_.TryGetValue(i.Key, out var l) || !off.Contains(l)).ToArray() }).Where(m => m.Items.Length > 0).ToArray(); }
    static DirPage D(string t, string? note = null) => new(t, note);
    public static Module[] All() => new Module[]
    {
        new("Qabul", "clipboard-list", new Item[] {
            new("neworder", "Yangi buyurtma", "clipboard-plus", "ord.new", "Bemor, tahlillar, to'lov — bitta oynada (F2)", () => new NewOrder()),
            new("orders", "Buyurtmalar", "clipboard-list", "ord.view", "Ro'yxat, holat, blank va cheklar", () => new Orders()),
            new("patients", "Bemorlar", "users-round", "pat.view", "Kartalar, tarix, natijalar dinamikasi", () => new Patients()),
            new("calls", "Qo'ng'iroqlar", "phone-call", "cl.appt|ord.new", "Kelgan, chiqqan va javobsiz qo'ng'iroqlar", () => new CallsPage()),
            new("outbox", "Yuborilgan xabarlar", "send", "res.send", "Telegram, SMS va e-mail holati", () => new Outbox()) }),
        new("Klinika", "stethoscope", new Item[] {
            new("appt", "Vaqtga yozish", "calendar-clock", "cl.appt", "Shifokor va xonalar kun jadvali", () => new ApptPage()),
            new("doctor", "Shifokor qabuli", "stethoscope", "cl.doctor", "Navbat, ko'rik matni, tashxis va tayinlovlar", () => new RoomWork(3)),
            new("diag", "Diagnostika xonalari", "scan-line", "cl.diag", "UZI, MSKT, EKG: navbat va xulosa shablonlari", () => new RoomWork(4)),
            new("proc", "Muolaja xonasi", "syringe", "cl.proc", "Kurslar, kunlik seanslar, kushetka va tomchi", () => new ProcPage()),
            new("oper", "Operatsiya bloki", "slice", "cl.oper", "Reja, xavfsizlik ro'yxati, bayon, sterilizatsiya", () => new OperPage()),
            new("er", "Qabul bo'limi", "ambulance", "cl.er", "Shoshilinch murojaat, triaj va qaror", () => new ErPage()),
            new("inpat", "Kunduzgi statsionar", "bed", "cl.inpat", "Koyka xaritasi, hamshira posti, epikriz", () => new InpatPage()) }),
        new("Namuna", "test-tubes", new Item[] {
            new("samples", "Namuna olish va qabul qilish", "test-tubes", "smp.collect|smp.receive", "Skaner bilan olish, qabul, rad etish, alikvot", () => new Samples()),
            new("ships", "Jo'natmalar", "truck", "smp.ship|smp.receive", "Punktdan laboratoriyaga va tashqariga", () => new Ships()),
            new("store", "Namuna arxivi", "grid-3x3", "smp.store", "Shtativ joylari, saqlash muddati, yo'q qilish", () => new Store()),
            new("tubes", "Hamkorlardagi probirkalar", "test-tube", "smp.store", "Berilgan, ishlatilgan va qolgan idishlar", () => new TubeBalance()) }),
        new("Natija", "flask-conical", new Item[] {
            new("results", "Natija kiritish", "flask-conical", "res.enter|res.valid|res.clinical|res.view", "Jurnal, ko'rsatkichlar va jonli blank bitta oynada", () => new Results()),
            new("issue", "Natija berish", "printer-check", "res.print|res.send", "Tayyor natijalarni chop etish, PDF va yuborish", () => new IssuePage()),
            new("runs", "Seriya va ish ro'yxatlari", "rows-3", "res.run", "Planshet, IFA, PZR, qo'lda bajariladigan ishlar", () => new Runs()),
            new("micro", "Mikrobiologiya", "biohazard", "res.micro", "Izolyatlar va antibiogramma", () => new MicroPage()),
            new("archive", "Eski natijalar arxivi", "archive", "res.archive", "Avvalgi dasturdan ko'chirilgan natijalar", () => new ArchivePage()),
            new("crit", "Kritik natijalar", "siren", "res.view", "Kimga, qachon xabar berildi", () => new CritPage()) }),
        new("Sifat", "chart-line", new Item[] {
            new("qc", "Ichki nazorat", "chart-line", "qc.view", "Levey-Jennings, Westgard, EWMA, Sigma", () => new QcPage()),
            new("qcx", "Solishtirish va takrorlanish", "chart-scatter", "qc.view", "Ikki analizator, dublikatlar, bemorlar o'rtachasi", () => new QcCompare()),
            new("qce", "Uskunalar jurnali", "wrench", "qc.view", "Servis, kalibrlash va nosozliklar", () => new QcEvents()),
            new("qms", "Sifat menejmenti", "clipboard-check", "qc.manage", "Nomuvofiqlik, SOP, malaka, EQA", () => D("qms")) }),
        new("Analizator", "cpu", new Item[] {
            new("analyzers", "Analizatorlar", "cpu", "an.view", "Ulanish holati, sozlash, kodlar", () => new Analyzers()),
            new("anmsgs", "Kelgan xabarlar", "message-square", "an.view", "Biriktirilmaganlarini qo'lda bog'lash", () => new AnalyzerMsgs()) }),
        new("Moliya", "wallet", new Item[] {
            new("cash", "Kassa", "wallet", "fin.pay|fin.shift", "Smena, to'lovlar, xarajat, X va Z hisobot", () => new Cash()),
            new("xp", "Xarajat va rentabellik", "trending-up", "rep.fin|fin.manage", "Moddalar, oldingi davr bilan solishtirish, yillik jadval", () => new ExpensePage()),
            new("orgfin", "Tashkilotlar hisobi", "handshake", "fin.org", "Qoldiq, to'lov, dalolatnoma, hisob-faktura", () => new OrgFin()),
            new("bonus", "Shifokor bonuslari", "percent", "fin.bonus", "Davr bo'yicha hisob va to'lash", () => new BonusPage()),
            new("share", "Mutaxassislar ulushi", "hand-coins", "rep.share", "Bajargan xizmatidan foiz hisobi", () => new SharePage()),
            new("money", "Pul harakati", "arrow-left-right", "fin.all|rep.fin", "Hamma kassa va hisoblar", () => new Money()),
            new("prices", "Narxlar", "tags", "dir.prices", "Narx turlari va ommaviy o'zgartirish", () => new Prices()) }),
        new("Ombor", "package", new Item[] {
            new("stock", "Qoldiq va xarid rejasi", "package", "inv.view", "Necha kunga yetadi, nimani buyurtma qilish kerak", () => new Stock()),
            new("stockdocs", "Hujjatlar", "file-text", "inv.view", "Kirim, ko'chirish, chiqim, inventarizatsiya", () => new StockDocs()),
            new("stockturn", "Aylanma-saldo", "scale", "inv.view", "Davr boshi, kirim, chiqim, davr oxiri", () => new StockTurn()) }),
        new("Hisobot", "chart-column", new Item[] {
            new("control", "Tahlil va nazorat", "gauge", "rep.control", "Davr oldingisi bilan, filial va xodimlar", () => new ControlPage()),
            new("tatpage", "Bajarilish vaqti", "alarm-clock", "rep.lab", "Vaqtida tayyor bo'lish, bosqichlar", () => new TatPage()),
            new("market", "Marketing", "megaphone", "rep.market", "Yo'llovchi shifokorlar va marketologlar", () => new MarketPage()),
            new("reports", "Tayyor hisobotlar", "chart-column", "rep.lab|rep.fin|rep.staff|inv.view|fin.pay", "Laboratoriya, moliya, xodim, ombor", () => new Reports()),
            new("cube", "Ko'p o'lchamli tahlil", "chart-pie", "rep.builder", "Kub: istalgan kesim, ichki jamilar, ulush va filtr", () => new CubePage()),
            new("forms", "Hisobot shakllari", "file-text", "rep.builder|rep.lab", "Excel shaklni davr bo'yicha to'ldirish", () => new FormsPage()),
            new("funcs", "Maxsus so'rovlar", "square-function", "@funcs", "Administrator tayyorlagan ro'yxat va so'rovlar", () => new FuncsPage()) }),
        new("Boshqaruv", "settings", new Item[] {
            new("tasks", "Vazifalar", "list-checks", "", "Kim, nima, qachongacha", () => new Tasks()),
            new("tests", "Tahlillar katalogi", "library-big", "dir.catalog", "Ko'rsatkichlar, me'yorlar, formulalar", () => new Catalog()),
            new("dirs", "Ma'lumotnomalar", "book-open", "dir.catalog|dir.partners|dir.micro|dir.org|dir.prices|inv.manage|fin.manage|smp.store|qc.manage", "Filial, shifokor, idish, sabab va boshqalar", () => new Dirs()),
            new("blanks", "Blank va yorliq dizayni", "layout-template", "dir.blanks", "Natija blanki va probirka yorlig'i", () => new Designer()),
            new("users", "Xodimlar va huquqlar", "user-cog", "sys.users", "Profillar, lavozimlar, faol seanslar", () => new Users()),
            new("settings", "Sozlamalar", "settings", "sys.settings", "Laboratoriya, qoidalar, xabar kanallari", () => new SettingsPage()),
            new("sqls", "Qo'shimcha ustun va so'rovlar", "columns-3", "sys.sql", "SQL bilan ustun, shart va parametrli so'rov", () => new SqlPage()),
            new("links", "Tashqi ulanishlar", "plug", "sys.api", "Klinika dasturi, 1C, davlat tizimi, CRM, oraliq baza", () => new LinksPage()),
            new("health", "Tizim holati", "heart-pulse", "sys.settings|sys.backup", "Server, analizator, xavfsizlik va ma'lumot tekshiruvi", () => new HealthPage()),
            new("db", "Baza va zaxira", "database", "sys.backup|sys.settings", "Hajm, prognoz, zaxira nusxalar", () => new DbPage()),
            new("audit", "O'zgarishlar jurnali", "history", "sys.audit", "Kim, nimani, qachon o'zgartirgan", () => new AuditPage()),
            new("translate", "Tarjimon", "languages", "sys.settings", "Oynalar matnini ruscha va inglizchaga", () => new Translate()),
            new("lic", "Litsenziya", "key-round", "sys.settings", "Muddat, kompyuterlar soni va bo'limlar", () => new LicPage()),
            new("help", "Yordam markazi", "life-buoy", "", "Qo'llanmadan qidirish va muallifga yozish", () => new HelpPage()),
            new("api", "Tashqi tizimlar", "webhook", "sys.api", "Klinika dasturi bilan bog'lanish kalitlari", () => new ApiPage()) }),
    };
}
