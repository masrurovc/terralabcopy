using JohaLab.Client.Views;
namespace JohaLab.Client;

public static class Registry
{
    public static readonly Item Dash = new("dash", "Bosh sahifa", "activity", "", "Bugungi ish va e'tibor talab qiladigan narsalar", () => new Dash());
    /// <summary>Lavozim kirganda ochiladigan asosiy ish joyi.</summary>
    public static readonly Dictionary<string, string> Home = new() { ["reg"] = "neworder", ["cash"] = "cash", ["nurse"] = "samples", ["lab"] = "results", ["doctor"] = "results", ["micro"] = "micro", ["courier"] = "ships", ["stock"] = "stock", ["clindoc"] = "doctor", ["diag"] = "diag", ["procnurse"] = "proc", ["ward"] = "inpat", ["surgeon"] = "oper", ["ornurse"] = "oper", ["erdoc"] = "er", ["callop"] = "appt", ["quality"] = "qc", ["tech"] = "analyzers", ["market"] = "market", ["account"] = "orgfin" };
    /// <summary>Kabinet foydalanuvchisi ko'radigan bo'limlar: xodim oynalari unda umuman yo'q.</summary>
    public static Item CabDash => new("dash", "Buyurtmalarim", "clipboard-list", "", "", () => new CabOrders());
    public static Module[] Cab(string kind) => new Module[] { new("Kabinet", "clipboard-list", kind == "org" ? new Item[] { new("cabnew", "Yangi buyurtma", "clipboard-plus", "", "Bemor va tahlillar, yorliq darhol chiqadi", () => new CabNew()), new("cabship", "Namunalarni yuborish", "truck", "", "Laboratoriyaga yetib bormagan namunalar", () => new CabShip()), new("cabmoney", "Hisob-kitob", "wallet", "", "Qoldiq, to'lovlar va dalolatnomalar", () => new CabMoney()) } : Array.Empty<Item>()) };
    static readonly Dictionary<string, string> Lic_ = new() { ["orgfin"] = "finance", ["bonus"] = "finance", ["share"] = "finance", ["xp"] = "finance", ["tubes"] = "stock", ["stock"] = "stock", ["stockdocs"] = "stock", ["stockturn"] = "stock", ["qc"] = "qc", ["qcx"] = "qc", ["qce"] = "qc", ["micro"] = "micro", ["cube"] = "bi", ["forms"] = "bi", ["funcs"] = "bi", ["sqls"] = "bi", ["links"] = "links", ["api"] = "links", ["calls"] = "epay", ["appt"] = "clinic", ["doctor"] = "clinic", ["diag"] = "clinic", ["proc"] = "clinic", ["oper"] = "clinic", ["er"] = "clinic", ["inpat"] = "clinic" };
    /// <summary>Hozircha foydasi yo'q oyna ko'rsatilmaydi: masalan bitta filialda jo'natma, telefoniya ulanmaganda qo'ng'iroqlar.</summary>
    static bool Useful(string k, bool only) => k switch { "calls" => Net.Set("ami_on") == "1", "ships" or "tubes" => only || Net.B("branches").Count > 1, "archive" => Net.Me.S("role_code") == "admin" || Net.Boot.L("archive") > 0, _ => true };
    /// <summary>Lavozimning o'z ro'yxati bo'lsa (registrator, kassir, laborant…), faqat shu oynalar, bitta ro'yxatda. Administratorga bo'limlar bo'yicha hammasi.</summary>
    public static bool Flat => Shell.Modules.Length == 1 && Shell.Modules[0].Title == "";
    /// <summary>Shu seans uchun oynalar: lavozim ro'yxati, huquq, litsenziya va kerakligi hisobga olinadi.</summary>
    public static Module[] For()
    {
        if (Net.Me.S("kind") is { Length: > 0 } kd) return Cab(kd).Where(m => m.Items.Length > 0).ToArray(); var off = Net.Boot.Arr("off").Select(Val.S).ToHashSet(); var wins = Net.Me.S("wins").Split(' ', StringSplitOptions.RemoveEmptyEntries); var extra = Net.Me.Arr("extra").Select(Val.S).ToHashSet(); var all = All();
        bool Ok(Item i) => Net.Can(i.Perm) && (!Lic_.TryGetValue(i.Key, out var l) || !off.Contains(l)) && Useful(i.Key, wins.Length < 3) && (wins.Length == 0 || wins.Contains(i.Key) || i.Perm != "" && i.Perm.Split('|').Any(extra.Contains)); var S = all.Select(m => m with { Items = m.Items.Where(Ok).ToArray() }).Where(m => m.Items.Length > 0).ToArray(); int n = S.Sum(m => m.Items.Length); if (wins.Length == 0 || n > 10) return S;
        var L = S.SelectMany(m => m.Items).OrderBy(i => Array.IndexOf(wins, i.Key) is var x && x < 0 ? 99 : x).ToArray(); return new[] { new Module("", "", L) };
    }
    public static bool DashOn => Net.Me.S("wins") is var w && (w == "" || w.Split(' ').Contains("dash"));
    static DirPage D(string t, string? note = null) => new(t, note);
    public static Module[] All() => new Module[]
    {
        new("Qabul", "clipboard-list", new Item[] {
            new("neworder", "Yangi buyurtma", "clipboard-plus", "ord.new", "Bemorni toping yoki yozing, tahlillarni belgilang va saqlang. Chek o'zi chiqadi", () => new NewOrder()),
            new("orders", "Buyurtmalar", "clipboard-list", "ord.view", "Yozilgan buyurtmalar: holati, cheki va yorlig'i", () => new Orders()),
            new("patients", "Bemorlar", "users-round", "pat.view", "Bemorni toping: tarixi, natijalari, ma'lumotini tuzatish", () => new Patients()),
            new("appt", "Vaqtga yozish", "calendar-clock", "cl.appt", "Shifokor va xonalarga yozish", () => new ApptPage()),
            new("calls", "Qo'ng'iroqlar", "phone-call", "cl.appt|ord.new", "Kelgan va javobsiz qo'ng'iroqlar", () => new CallsPage()) }),
        new("Kassa", "wallet", new Item[] {
            new("cash", "Kassa", "wallet", "fin.pay|fin.shift", "Bemorni tanlang yoki chekini skanerlang, pulni qabul qiling. To'landi cheki o'zi chiqadi", () => new Cash()) }),
        new("Laboratoriya", "flask-conical", new Item[] {
            new("results", "Natija kiritish", "flask-conical", "res.enter|res.valid|res.clinical|res.view", "Probirkani skanerlang yoki ro'yxatdan tanlang, natijani yozing va tasdiqlang", () => new Results()),
            new("samples", "Namuna olish va qabul qilish", "test-tubes", "smp.collect|smp.receive", "Probirkani skanerlang: olindi yoki laboratoriyaga qabul qilindi", () => new Samples()),
            new("issue", "Natija berish", "printer-check", "res.print|res.send", "Tayyor natijani tanlang, ko'ring, chop eting yoki yuboring", () => new IssuePage()),
            new("micro", "Mikrobiologiya", "biohazard", "res.micro", "Ekma natijasi: mikroorganizm va antibiotiklar", () => new MicroPage()),
            new("runs", "Seriya va ish ro'yxatlari", "rows-3", "res.run", "Planshet va qo'lda bajariladigan ishlar ro'yxati", () => new Runs()),
            new("crit", "Kritik natijalar", "siren", "res.view", "Xavfli natijalar: kimga va qachon xabar berildi", () => new CritPage()),
            new("store", "Namuna arxivi", "grid-3x3", "smp.store", "Saqlanayotgan namunalar joyi", () => new Store()),
            new("ships", "Jo'natmalar", "truck", "smp.ship|smp.receive", "Namunalarni boshqa punkt yoki laboratoriyaga yuborish", () => new Ships()),
            new("tubes", "Hamkorlardagi probirkalar", "test-tube", "smp.store", "Berilgan, ishlatilgan va qolgan idishlar", () => new TubeBalance()),
            new("archive", "Eski natijalar arxivi", "archive", "res.archive", "Avvalgi dasturdan ko'chirilgan natijalar", () => new ArchivePage()) }),
        new("Shifokorlar", "stethoscope", new Item[] {
            new("doctor", "Shifokor qabuli", "stethoscope", "cl.doctor", "Navbatdagi bemorni chaqiring, ko'rik va tashxisni yozing", () => new RoomWork(3)),
            new("diag", "Diagnostika xonalari", "scan-line", "cl.diag", "UZI, MSKT, EKG: navbat va xulosa", () => new RoomWork(4)),
            new("proc", "Muolaja xonasi", "syringe", "cl.proc", "Bugungi muolajalar: kim, nima, qaysi joyda", () => new ProcPage()),
            new("oper", "Operatsiya bloki", "slice", "cl.oper", "Reja, xavfsizlik ro'yxati, bayon, sterilizatsiya", () => new OperPage()),
            new("er", "Qabul bo'limi", "ambulance", "cl.er", "Shoshilinch murojaat, triaj va qaror", () => new ErPage()),
            new("inpat", "Kunduzgi statsionar", "bed", "cl.inpat", "Koyka xaritasi, hamshira posti, epikriz", () => new InpatPage()) }),
        new("Analizator va sifat", "cpu", new Item[] {
            new("analyzers", "Analizatorlar", "cpu", "an.view", "Analizatorlar ulanishi va sozlamasi", () => new Analyzers()),
            new("anmsgs", "Kelgan xabarlar", "message-square", "an.view", "Analizatordan kelib, bemorga bog'lanmagan natijalar", () => new AnalyzerMsgs()),
            new("qc", "Ichki nazorat", "chart-line", "qc.view", "Kunlik nazorat o'lchovlari va grafigi", () => new QcPage()),
            new("qcx", "Solishtirish va takrorlanish", "chart-scatter", "qc.view", "Ikki analizator, dublikatlar, bemorlar o'rtachasi", () => new QcCompare()),
            new("qce", "Uskunalar jurnali", "wrench", "qc.view", "Servis, kalibrlash va nosozliklar", () => new QcEvents()),
            new("qms", "Sifat menejmenti", "clipboard-check", "qc.manage", "Nomuvofiqlik, SOP, malaka, EQA", () => D("qms")) }),
        new("Moliya", "hand-coins", new Item[] {
            new("orgfin", "Tashkilotlar hisobi", "handshake", "fin.org", "Qoldiq, to'lov, dalolatnoma, hisob-faktura", () => new OrgFin()),
            new("money", "Pul harakati", "arrow-left-right", "fin.all|rep.fin", "Hamma kassa va hisoblar", () => new Money()),
            new("xp", "Xarajat va rentabellik", "trending-up", "rep.fin|fin.manage", "Moddalar, oldingi davr bilan solishtirish, yillik jadval", () => new ExpensePage()),
            new("prices", "Narxlar", "tags", "dir.prices", "Narx turlari va ommaviy o'zgartirish", () => new Prices()),
            new("bonus", "Shifokor bonuslari", "percent", "fin.bonus", "Davr bo'yicha hisob va to'lash", () => new BonusPage()),
            new("share", "Mutaxassislar ulushi", "hand-coins", "rep.share", "Bajargan xizmatidan foiz hisobi", () => new SharePage()) }),
        new("Ombor", "package", new Item[] {
            new("stock", "Qoldiq va xarid rejasi", "package", "inv.view", "Necha kunga yetadi, nimani buyurtma qilish kerak", () => new Stock()),
            new("stockdocs", "Hujjatlar", "file-text", "inv.view", "Kirim, ko'chirish, chiqim, inventarizatsiya", () => new StockDocs()),
            new("stockturn", "Aylanma-saldo", "scale", "inv.view", "Davr boshi, kirim, chiqim, davr oxiri", () => new StockTurn()) }),
        new("Hisobotlar", "chart-column", new Item[] {
            new("control", "Tahlil va nazorat", "gauge", "rep.control", "Davr oldingisi bilan, filial va xodimlar", () => new ControlPage()),
            new("reports", "Tayyor hisobotlar", "chart-column", "rep.lab|rep.fin|rep.staff|inv.view|fin.pay", "Laboratoriya, moliya, xodim, ombor", () => new Reports()),
            new("tatpage", "Bajarilish vaqti", "alarm-clock", "rep.lab", "Vaqtida tayyor bo'lish, bosqichlar", () => new TatPage()),
            new("market", "Marketing", "megaphone", "rep.market", "Yo'llovchi shifokorlar va marketologlar", () => new MarketPage()),
            new("cube", "Ko'p o'lchamli tahlil", "chart-pie", "rep.builder", "Kub: istalgan kesim, ichki jamilar, ulush va filtr", () => new CubePage()),
            new("forms", "Hisobot shakllari", "file-text", "rep.builder|rep.lab", "Excel shaklni davr bo'yicha to'ldirish", () => new FormsPage()),
            new("funcs", "Maxsus so'rovlar", "square-function", "@funcs", "Administrator tayyorlagan ro'yxat va so'rovlar", () => new FuncsPage()) }),
        new("Sozlash", "settings", new Item[] {
            new("stations", "Kompyuterlar va printerlar", "monitor", "sys.settings|sys.users", "Qaysi kompyuter nima uchun, qaysi qog'oz qaysi printerdan chiqadi", () => new StationsPage()),
            new("users", "Xodimlar va huquqlar", "user-cog", "sys.users", "Xodim qo'shish, lavozim va huquqlari", () => new Users()),
            new("tests", "Tahlillar katalogi", "library-big", "dir.catalog", "Tahlillar, narxi, me'yorlari", () => new Catalog()),
            new("dirs", "Ma'lumotnomalar", "book-open", "dir.catalog|dir.partners|dir.micro|dir.org|dir.prices|inv.manage|fin.manage|smp.store|qc.manage", "Filial, shifokor, idish, sabab va boshqalar", () => new Dirs()),
            new("blanks", "Blank va yorliq dizayni", "layout-template", "dir.blanks", "Natija blanki va probirka yorlig'i", () => new Designer()),
            new("settings", "Sozlamalar", "settings", "sys.settings", "Laboratoriya nomi, logotip, chek, Telegram va qoidalar", () => new SettingsPage()),
            new("links", "Tashqi ulanishlar", "plug", "sys.api", "Klinika dasturi, 1C, davlat tizimi, CRM, oraliq baza", () => new LinksPage()),
            new("db", "Baza va zaxira", "database", "sys.backup|sys.settings", "Hajm, prognoz, zaxira nusxalar", () => new DbPage()) }),
        new("Tizim", "heart-pulse", new Item[] {
            new("health", "Tizim holati", "heart-pulse", "sys.settings|sys.backup", "Server, analizator, xavfsizlik va ma'lumot tekshiruvi", () => new HealthPage()),
            new("audit", "O'zgarishlar jurnali", "history", "sys.audit", "Kim, nimani, qachon o'zgartirgan", () => new AuditPage()),
            new("tasks", "Vazifalar", "list-checks", "", "Kim, nima, qachongacha", () => new Tasks()),
            new("outbox", "Yuborilgan xabarlar", "send", "res.send", "Telegram, SMS va e-mail holati", () => new Outbox()),
            new("sqls", "Qo'shimcha ustun va so'rovlar", "columns-3", "sys.sql", "SQL bilan ustun, shart va parametrli so'rov", () => new SqlPage()),
            new("translate", "Tarjimon", "languages", "sys.settings", "Oynalar matnini ruscha va inglizchaga", () => new Translate()),
            new("lic", "Litsenziya", "key-round", "sys.settings", "Muddat, kompyuterlar soni va bo'limlar", () => new LicPage()),
            new("api", "Tashqi tizimlar", "webhook", "sys.api", "Klinika dasturi bilan bog'lanish kalitlari", () => new ApiPage()),
            new("help", "Yordam markazi", "life-buoy", "", "Qo'llanmadan qidirish va muallifga yozish", () => new HelpPage()) }),
    };
}
