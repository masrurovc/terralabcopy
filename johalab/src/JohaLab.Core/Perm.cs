namespace JohaLab;

/// <summary>Huquqlar ro'yxati. Tekshiruv FAQAT serverda bajariladi, oyna esa shu ro'yxat bo'yicha tugmalarni yashiradi.</summary>
public static class Perm
{
    public static readonly (string group, (string key, string title)[] items)[] Groups =
    {
        ("Buyurtma", new[] { ("ord.view", "Buyurtmalarni ko'rish"), ("ord.new", "Buyurtma yaratish"), ("ord.edit", "Buyurtmani tahrirlash"), ("ord.cancel", "Buyurtma va tahlilni bekor qilish"), ("ord.restore", "Bekor qilinganini tiklash"), ("ord.price", "Narxni qo'lda o'zgartirish"), ("ord.discount", "Chegirma berish"), ("ord.old", "Muddati o'tgan buyurtmani tahrirlash"), ("ord.allbranch", "Hamma filial buyurtmalari") }),
        ("Bemor", new[] { ("pat.view", "Bemorlarni ko'rish"), ("pat.edit", "Bemor ma'lumotini o'zgartirish"), ("pat.merge", "Takror kartalarni birlashtirish"), ("pat.contacts", "Telefon va manzilni ko'rish") }),
        ("Namuna", new[] { ("smp.collect", "Namuna olish"), ("smp.receive", "Laboratoriyaga qabul qilish"), ("smp.reject", "Namunani rad etish"), ("smp.aliquot", "Alikvot tayyorlash"), ("smp.ship", "Jo'natma yuborish va qabul qilish"), ("smp.store", "Saqlash va yo'q qilish") }),
        ("Natija", new[] { ("res.view", "Natijalarni ko'rish"), ("res.enter", "Natija kiritish"), ("res.edit", "Kiritilgan natijani o'zgartirish"), ("res.valid", "Laborant tasdig'i"), ("res.clinical", "Shifokor tasdig'i"), ("res.reopen", "Tasdiqlangan natijani qayta ochish"), ("res.restricted", "Maxfiy natijalarni ko'rish (OIV va boshqalar)"), ("res.noresult", "Natija chiqmadi deb belgilash"), ("res.critical", "Kritik natija bo'yicha xabar berish"), ("res.qcoverride", "QC rad etilganda ham tasdiqlash"), ("res.print", "Natijani chop etish"), ("res.send", "Natijani yuborish"), ("res.run", "Seriya va ish ro'yxatlari"), ("res.micro", "Mikrobiologiya natijalari"), ("res.archive", "Eski natijalar arxivi") }),
        ("Klinika", new[] { ("cl.queue", "Navbat va tablo"), ("cl.appt", "Vaqtga yozish"), ("cl.doctor", "Shifokor qabuli"), ("cl.diag", "Diagnostika xonalari"), ("cl.proc", "Muolaja xonasi"), ("cl.oper", "Operatsiya bloki"), ("cl.er", "Qabul bo'limi (shoshilinch)"), ("cl.inpat", "Kunduzgi statsionar"), ("cl.setup", "Xona, ish jadvali va shablonlar") }),
        ("Sifat nazorati", new[] { ("qc.view", "Nazoratni ko'rish"), ("qc.enter", "Nazorat o'lchovini kiritish"), ("qc.manage", "Nazorat materiallari va sifat jurnallari") }),
        ("Analizator", new[] { ("an.view", "Analizatorlar holati va xabarlari"), ("an.manage", "Analizatorni sozlash"), ("an.apply", "Xabarni qo'lda biriktirish") }),
        ("Moliya", new[] { ("fin.pay", "To'lov qabul qilish"), ("fin.refund", "Pul qaytarish"), ("fin.shift", "Smena ochish va yopish"), ("fin.expense", "Xarajat va ko'chirish"), ("fin.org", "Tashkilotlar hisob-kitobi"), ("fin.manage", "Kassa va moddalarni sozlash"), ("fin.all", "Hamma kassalarni ko'rish"), ("fin.bonus", "Shifokor bonuslari") }),
        ("Ombor", new[] { ("inv.view", "Qoldiqni ko'rish"), ("inv.in", "Kirim va ko'chirish"), ("inv.out", "Hisobdan chiqarish"), ("inv.count", "Inventarizatsiya"), ("inv.manage", "Material va sarf me'yorlari") }),
        ("Hisobot", new[] { ("rep.lab", "Laboratoriya hisobotlari"), ("rep.fin", "Moliyaviy hisobotlar"), ("rep.staff", "Xodimlar hisoboti"), ("rep.control", "Tahlil va nazorat"), ("rep.market", "Marketing"), ("rep.share", "Mutaxassislar ulushi"), ("rep.builder", "Hisobot tuzuvchi"), ("rep.export", "Faylga chiqarish") }),
        ("Ma'lumotnoma", new[] { ("dir.catalog", "Tahlillar katalogi"), ("dir.prices", "Narxlar"), ("dir.partners", "Shifokor va tashkilotlar"), ("dir.micro", "Mikrobiologiya ma'lumotnomalari"), ("dir.org", "Filial va bo'limlar"), ("dir.blanks", "Blank va yorliq dizayni") }),
        ("Boshqaruv", new[] { ("sys.users", "Xodimlar va huquqlar"), ("sys.settings", "Tizim sozlamalari"), ("sys.audit", "O'zgarishlar jurnali"), ("sys.backup", "Zaxira nusxa"), ("sys.api", "Tashqi tizimlar bilan bog'lanish"), ("sys.sql", "Qo'shimcha ustun, shart va so'rov (SQL) yozish"), ("sys.tasks", "Vazifa berish"), ("sys.timesheet", "Tabelni ko'rish") }),
    };
    public static readonly HashSet<string> All = Groups.SelectMany(g => g.items.Select(i => i.key)).ToHashSet();
    public static string Title(string k) => Groups.SelectMany(g => g.items).FirstOrDefault(i => i.key == k).title ?? k;

    static string[] P(string s) => s.Split(' ', StringSplitOptions.RemoveEmptyEntries).SelectMany(x => x.EndsWith(".*") ? All.Where(a => a.StartsWith(x[..^1])) : new[] { x }).Distinct().ToArray();
    /// <summary>Har lavozim: huquqlari va menyuda ko'rinadigan oynalari. Oynalar bo'sh bo'lsa, huquqi yetadigan hammasi ko'rinadi.
    /// Qoida: registrator yozadi, kassir pul oladi, laborant natija kiritadi. Hech kimga boshqaning ishi qo'shilmaydi.</summary>
    public static readonly (string code, string name, string[] perms, string wins)[] Roles =
    {
        ("admin", "Administrator", All.ToArray(), ""),
        ("reg", "Registrator", P("ord.view ord.new ord.edit ord.cancel pat.view pat.edit pat.contacts res.print res.send cl.appt"), "neworder orders patients issue appt calls"),
        ("cash", "Kassir", P("ord.view pat.contacts fin.pay fin.refund fin.shift fin.expense"), "cash"),
        ("nurse", "Namuna oluvchi", P("ord.view smp.collect smp.ship"), "samples ships"),
        ("courier", "Kuryer", P("smp.ship"), "ships"),
        ("lab", "Laborant", P("ord.view pat.view smp.receive smp.reject smp.aliquot smp.store res.view res.enter res.edit res.valid res.noresult res.critical res.run res.print qc.view qc.enter an.view an.apply inv.out"), "results samples runs qc anmsgs"),
        ("micro", "Bakteriolog", P("ord.view pat.view smp.receive smp.reject smp.store res.view res.enter res.edit res.valid res.clinical res.noresult res.critical res.run res.print res.micro qc.view qc.enter dir.micro"), "micro samples qc"),
        ("doctor", "Shifokor-laborant", P("ord.view ord.allbranch pat.view res.view res.enter res.edit res.valid res.clinical res.reopen res.restricted res.noresult res.critical res.print res.send res.run res.micro qc.view qc.enter an.view an.apply smp.receive smp.reject"), "results issue micro crit qc"),
        ("head", "Laboratoriya mudiri", P("ord.view ord.edit ord.cancel ord.restore ord.allbranch pat.* smp.* res.* qc.* an.* inv.* rep.lab rep.staff rep.builder rep.export dir.catalog dir.micro dir.blanks sys.tasks sys.timesheet sys.audit"), "dash results samples issue crit micro runs store archive qc qcx qce qms analyzers anmsgs stock stockdocs tests dirs blanks reports tatpage"),
        ("clindoc", "Qabul shifokori", P("ord.view ord.new pat.view pat.edit pat.contacts res.view res.print res.archive cl.queue cl.appt cl.doctor cl.proc cl.inpat"), "doctor appt patients"),
        ("diag", "Diagnostika shifokori", P("ord.view pat.view res.view res.print cl.queue cl.diag"), "diag"),
        ("procnurse", "Muolaja hamshirasi", P("ord.view pat.view smp.collect cl.queue cl.proc inv.out"), "proc samples"),
        ("ward", "Post hamshirasi", P("ord.view pat.view smp.collect cl.inpat cl.proc inv.out"), "inpat proc"),
        ("surgeon", "Jarroh", P("ord.view pat.view res.view res.print cl.queue cl.doctor cl.oper cl.inpat"), "oper doctor inpat"),
        ("ornurse", "Operatsiya hamshirasi", P("ord.view pat.view smp.collect cl.oper cl.inpat inv.out"), "oper"),
        ("erdoc", "Qabul bo'limi shifokori", P("ord.view ord.new pat.view pat.edit pat.contacts res.view res.print cl.queue cl.er cl.doctor cl.inpat"), "er inpat"),
        ("chief", "Bosh shifokor", P("ord.view ord.allbranch pat.* res.view res.valid res.clinical res.reopen res.restricted res.critical res.print res.send res.archive qc.* cl.* inv.view rep.lab rep.staff rep.control rep.share dir.catalog sys.tasks sys.audit"), "dash patients results crit doctor inpat control tatpage share"),
        ("callop", "Operator", P("ord.view pat.view pat.edit pat.contacts cl.appt"), "appt patients calls"),
        ("stock", "Omborchi", P("inv.* rep.export"), "stock stockdocs stockturn"),
        ("account", "Buxgalter", P("ord.view ord.allbranch pat.view fin.org fin.all fin.bonus fin.expense fin.manage inv.view rep.fin rep.export dir.partners dir.prices"), "orgfin money xp bonus prices reports"),
        ("director", "Rahbar", P("ord.view ord.allbranch pat.view pat.contacts res.view qc.view an.view fin.org fin.all fin.bonus inv.view rep.* sys.tasks sys.timesheet sys.audit"), "dash control reports money xp market cube tasks"),
        ("manager", "Klinika menejeri", P("ord.view ord.edit ord.cancel ord.restore ord.price ord.discount ord.old ord.allbranch pat.* res.view res.print res.send fin.org fin.all fin.bonus cl.queue cl.appt cl.setup inv.view rep.* dir.prices dir.partners sys.tasks sys.timesheet"), "dash orders patients appt prices orgfin money bonus stock control reports market tasks"),
        ("market", "Marketolog", P("ord.view ord.allbranch fin.bonus rep.market rep.builder rep.export dir.partners"), "market bonus dirs"),
        ("quality", "Sifat menejeri", P("qc.* an.view rep.lab sys.audit sys.tasks"), "qc qcx qce qms"),
        ("tech", "Texnik administrator", P("an.* sys.settings sys.backup sys.audit sys.api dir.blanks"), "stations analyzers anmsgs links health db settings blanks"),
        ("partner", "Hamkor yoki shifokor kabineti", Array.Empty<string>(), ""),
    };
    /// <summary>1.1.0 dagi standart huquqlar: administrator o'zgartirmagan lavozimlar yangisiga o'tadi.</summary>
    public static readonly Dictionary<string, string[]> Old = new()
    {
        ["head"] = P("ord.view ord.edit ord.cancel ord.restore ord.allbranch pat.* smp.* res.* qc.* an.* inv.* rep.lab rep.staff rep.builder rep.export dir.catalog dir.micro dir.blanks sys.tasks sys.timesheet sys.audit"),
        ["doctor"] = P("ord.view ord.allbranch pat.view res.view res.enter res.edit res.valid res.clinical res.reopen res.restricted res.noresult res.critical res.print res.send res.run res.micro qc.view qc.enter an.view an.apply smp.receive smp.reject rep.lab"),
        ["lab"] = P("ord.view pat.view smp.receive smp.reject smp.aliquot smp.store res.archive res.view res.enter res.edit res.valid res.noresult res.critical res.run res.print qc.view qc.enter an.view an.apply inv.view inv.out rep.lab"),
        ["micro"] = P("ord.view pat.view smp.receive smp.reject smp.store res.view res.enter res.edit res.valid res.clinical res.noresult res.critical res.run res.print res.micro qc.view qc.enter an.view dir.micro rep.lab"),
        ["reg"] = P("ord.view ord.new ord.edit ord.cancel ord.discount pat.view pat.edit pat.contacts smp.collect smp.ship fin.pay fin.shift res.view res.print res.send res.archive cl.queue cl.appt"),
        ["cash"] = P("ord.view pat.view pat.contacts fin.pay fin.refund fin.shift fin.expense res.print"),
        ["nurse"] = P("ord.view pat.view smp.collect smp.ship"),
        ["courier"] = P("smp.ship"),
        ["stock"] = P("inv.* rep.export"),
        ["account"] = P("ord.view ord.allbranch pat.view fin.* inv.view rep.fin rep.export dir.partners dir.prices"),
        ["director"] = P("ord.view ord.allbranch pat.view pat.contacts res.view qc.view an.view fin.org fin.all fin.bonus inv.view rep.* sys.tasks sys.timesheet sys.audit"),
        ["market"] = P("ord.view ord.allbranch fin.bonus rep.market rep.builder rep.export dir.partners"),
        ["chief"] = P("ord.view ord.allbranch pat.* res.view res.valid res.clinical res.reopen res.restricted res.critical res.print res.send res.archive qc.* cl.* inv.view rep.lab rep.staff rep.control rep.share dir.catalog sys.tasks sys.audit"),
        ["clindoc"] = P("ord.view ord.new pat.view pat.edit pat.contacts res.view res.print res.archive cl.queue cl.appt cl.doctor cl.proc cl.inpat"),
        ["diag"] = P("ord.view pat.view res.view res.print cl.queue cl.diag"),
        ["procnurse"] = P("ord.view pat.view smp.collect cl.queue cl.proc inv.view inv.out"),
        ["ward"] = P("ord.view pat.view smp.collect cl.inpat cl.proc inv.view inv.out"),
        ["surgeon"] = P("ord.view pat.view res.view res.print cl.queue cl.doctor cl.oper cl.inpat"),
        ["ornurse"] = P("ord.view pat.view smp.collect cl.oper cl.inpat inv.view inv.out"),
        ["erdoc"] = P("ord.view ord.new pat.view pat.edit pat.contacts res.view res.print cl.queue cl.er cl.doctor cl.inpat"),
        ["callop"] = P("ord.view pat.view pat.edit pat.contacts cl.appt cl.queue"),
        ["quality"] = P("qc.* an.view rep.lab sys.audit sys.tasks"),
        ["tech"] = P("an.* sys.settings sys.backup sys.audit sys.api dir.blanks"),
        ["manager"] = P("ord.* pat.* res.view res.print res.send fin.pay fin.org fin.bonus cl.* inv.view rep.* dir.prices dir.partners sys.tasks sys.timesheet"),
    };
}
