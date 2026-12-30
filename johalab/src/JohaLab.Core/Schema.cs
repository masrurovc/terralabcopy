namespace JohaLab;

/// <summary>Ustun ta'rifi. Shu ta'rifdan baza jadvali ham, server tekshiruvi ham, oynadagi forma ham quriladi.</summary>
public sealed class Col
{
    public string Name = "", Type = "T", Title = "", Ref = ""; public bool Req, Grid; public string? Def; public List<(string v, string t)> Opt = new();
    public string Sql => Type is "T" or "X" or "J" or "C" || Type == "E" && Opt.Any(o => o.v != "" && !long.TryParse(o.v, out _)) ? "TEXT" : Type == "N" ? "REAL" : Type == "Z" ? "BLOB" : "INTEGER";
}
public sealed class Tbl
{
    public string Name = "", Title = "", Perm = "", Group = "", Icon = "", Pk = "", Order = ""; public bool Dir; public List<Col> Cols = new(); public List<string> Ix = new();
    public Col? this[string n] => Cols.Find(c => c.Name == n);
}

public static class Schema
{
    public static readonly List<Tbl> All = new();
    public static readonly Dictionary<string, Tbl> By = new();

    // "nom*:tur>ref:Sarlavha:variantlar"  * majburiy, + ro'yxatda ko'rinadi, =qiymat standart
    static Tbl T(string name, string title, params string[] cols)
    {
        var t = new Tbl { Name = name, Title = title };
        foreach (var s in cols)
        {
            var p = s.Split(':', 4); var c = new Col(); var n = p[0];
            if (n.Contains('*')) { c.Req = true; n = n.Replace("*", ""); }
            if (n.Contains('+')) { c.Grid = true; n = n.Replace("+", ""); }
            var eq = n.IndexOf('='); if (eq > 0) { c.Def = n[(eq + 1)..]; n = n[..eq]; }
            c.Name = n; var ty = p.Length > 1 ? p[1] : "T"; var gt = ty.IndexOf('>'); if (gt > 0) { c.Ref = ty[(gt + 1)..]; ty = ty[..gt]; }
            c.Type = ty; c.Title = p.Length > 2 ? p[2] : "";
            if (p.Length > 3) foreach (var o in p[3].Split(';')) { var k = o.IndexOf('='); c.Opt.Add(k <= 0 || k == o.Length - 1 ? (o, o) : (o[..k], o[(k + 1)..])); }
            t.Cols.Add(c);
        }
        All.Add(t); By[name] = t; return t;
    }
    static Tbl D(string name, string title, string group, string icon, string perm, string order, params string[] cols)
    { var t = T(name, title, cols); t.Dir = true; t.Group = group; t.Icon = icon; t.Perm = perm; t.Order = order; return t; }
    static Tbl Ix(this Tbl t, params string[] ix) { t.Ix.AddRange(ix); return t; }
    static Tbl Pk(this Tbl t, string pk) { t.Pk = pk; return t; }

    static Schema()
    {
        // ---- tashkilot ----
        D("branches", "Filial va punktlar", "Tashkilot", "building-2", "dir.org", "name", "name*+:T:Nomi", "kind+=0:E:Turi:0=Laboratoriya;1=Namuna olish punkti", "prefix+:T:Raqam prefiksi", "address+:T:Manzil", "phone+:T:Telefon", "lab_id:I>branches:Namunalar qaysi laboratoriyaga boradi", "price_list_id:I>price_lists:Narx turi", "active+=1:B:Faol");
        D("departments", "Laboratoriya bo'limlari", "Tashkilot", "layers", "dir.org", "sort,id", "code*+:T:Kod", "name*+:T:Nomi", "name_ru:T:Nomi (ruscha)", "color+:C:Rang", "two_step+=1:B:Shifokor tasdig'i shart", "autoverif+=0:B:Avtomatik tasdiqlash", "sort=0:I:Tartib", "active+=1:B:Faol");
        D("holidays", "Bayram va dam olish kunlari", "Tashkilot", "calendar-days", "dir.org", "day desc", "day*+:D:Sana", "name+:T:Nomi", "work+=0:B:Ish kuni (ko'chirilgan)");
        D("numerators", "Raqamlagichlar", "Tashkilot", "hash", "sys.settings", "id", "code*+:T:Kod", "name*+:T:Nomi", "format*+:T:Format ({yy} {MM} {dd} {b} {n:4})", "period+=0:E:Nolga tushish:0=Hech qachon;1=Har kuni;2=Har oy;3=Har yil", "next+=1:I:Keyingi raqam", "last:T:").Ix("u:code");
        // ---- katalog ----
        D("containers", "Probirka va idishlar", "Katalog", "test-tube", "dir.catalog", "sort,id", "code*+:T:Kod", "name*+:T:Nomi", "name_ru:T:Nomi (ruscha)", "short+:T:Yorliqdagi belgi", "color+:C:Qopqoq rangi", "volume+:N:Hajmi, ml", "dead=0.3:N:Yo'qotiladigan hajm, ml", "max_tests=0:I:Bitta idishga eng ko'p tahlil (0 = cheklanmagan)", "copies=1:I:Yorliq nusxasi", "item_id:I>inv_items:Ombordagi material", "sort=0:I:Tartib", "active+=1:B:Faol");
        D("cats", "Xizmat turlari", "Katalog", "layout-list", "dir.catalog", "sort,id", "name*+:T:Nomi", "name_ru+:T:Nomi (ruscha)", "kind*+=0:E:Ish tartibi:0=Laboratoriya (namuna olinadi);3=Shifokor qabuli (navbat);4=Diagnostika (navbat va xulosa);5=Muolaja (navbat);7=Operatsiya", "icon=layers:T:", "sort=0:I:Tartib", "active+=1:B:Faol");
        D("test_groups", "Tahlil guruhlari", "Katalog", "folder-tree", "dir.catalog", "sort,name", "name*+:T:Nomi", "name_ru+:T:Nomi (ruscha)", "parent_id+:I>test_groups:Yuqori guruh", "sort=0:I:Tartib", "active+=1:B:Faol");
        D("methods", "Metodikalar", "Katalog", "microscope", "dir.catalog", "name", "name*+:T:Nomi", "name_ru:T:Nomi (ruscha)", "analyzer_id+:I>analyzers:Analizator", "principle+:T:Usul", "note:X:Izoh", "active+=1:B:Faol");
        T("tests", "Tahlillar", "code*+", "name*+", "name_ru", "name_en", "group_id:I", "dept_id:I", "container_id:I", "method_id:I", "blank_id:I", "kind=0:I", "price=0:M", "cito_pct=0:I", "tat=24:I", "run_days:T", "min_vol=0:N", "store_days=7:I", "restricted=0:B", "aliquot=0:B", "outsource_id:I", "loinc:T", "cost=0:M", "sort=0:I", "active=1:B", "note:X", "prep:X", "skey:T", "cat_id:I", "room_id:I", "minutes=0:I", "share:N", "mxik:T", "pack:T", "vat:N").Ix("code", "group_id");
        T("params", "Ko'rsatkichlar", "test_id:I", "code:T", "name:T", "name_ru:T", "name_en:T", "unit:T", "type=n:T", "choices:J", "def:T", "formula:T", "dec=-1:I", "cl:N", "ch:N", "delta_pct:N", "delta_days=90:I", "loq_lo:N", "loq_hi:N", "loinc:T", "print=1:B", "sort=0:I", "active=1:B").Ix("test_id", "code");
        T("refs", "Me'yorlar", "param_id:I", "method_id:I", "sex=0:I", "a0:I", "a1:I", "phase=0:I", "preg=0:I", "w0:I", "w1:I", "icd:T", "lo:N", "hi:N", "cl:N", "ch:N", "text:T").Ix("param_id");
        T("medians", "Medianalar", "param_id:I", "week:I", "val:N").Ix("param_id");
        D("profiles", "Paketlar", "Katalog", "package", "dir.catalog", "name", "name*+:T:Nomi", "name_ru:T:Nomi (ruscha)", "price+:M:Paket narxi (bo'sh = tahlillar yig'indisi)", "tests:J:", "active+=1:B:Faol");
        D("templates", "Tayyor matnlar", "Katalog", "text-cursor-input", "dir.catalog", "kind,name", "kind+=0:E:Turi:0=Natija izohi;1=Tavsifiy natija;2=Bekor qilish sababi;3=Kritik xabar", "name*+:T:Nomi", "text*+:X:Matn", "test_id:I>tests:Faqat shu tahlil uchun");
        D("reject_reasons", "Namuna rad etish sabablari", "Katalog", "ban", "dir.catalog", "id", "name*+:T:Nomi", "pre+=1:B:Preanalitik xato", "notify+=1:B:Bemorga xabar berilsin", "active+=1:B:Faol");
        D("icd", "Tashxislar (XKT-10)", "Katalog", "stethoscope", "dir.catalog", "code", "code*+:T:Kod", "name*+:T:Nomi").Ix("code");
        D("autoverif", "Avtomatik tasdiqlash qoidalari", "Katalog", "badge-check", "dir.catalog", "id", "name*+:T:Nomi", "dept_id+:I>departments:Bo'lim (bo'sh = hammasi)", "test_id+:I>tests:Tahlil (bo'sh = hammasi)", "in_ref+=1:B:Hammasi me'yorda", "no_crit+=1:B:Kritik qiymat yo'q", "delta+=1:B:Delta tekshiruvidan o'tgan", "qc+=1:B:Nazorat (QC) joyida", "no_flag+=1:B:Analizator bayrog'i yo'q", "lo_pct=0:I:Me'yordan pastga ruxsat, %", "hi_pct=0:I:Me'yordan yuqoriga ruxsat, %", "active+=0:B:Yoqilgan");
        D("reflex", "Refleks qoidalari", "Katalog", "git-branch", "dir.catalog", "id", "name*+:T:Nomi", "param*+:T:Ko'rsatkich kodi", "op*+=>:E:Shart:>;<;>=;<=;=;<>", "value*+:T:Qiymat", "add_test_id*+:I>tests:Qo'shiladigan tahlil", "free+=1:B:Bemordan pul olinmaydi", "ask+=1:B:Avval so'ralsin", "active+=0:B:Yoqilgan");
        D("suggest", "Qo'shimcha tahlil tavsiyalari", "Katalog", "list-plus", "dir.catalog", "id", "test_id*+:I>tests:Tanlangan tahlil", "add_test_id*+:I>tests:Tavsiya etiladi", "note+:T:Sababi", "active+=1:B:Faol");
        T("blanks", "Blanklar", "name*", "kind=0:I", "layout:J", "is_def=0:B", "active=1:B", "ver=1:I");
        T("blank_vers", "Blank versiyalari", "blank_id:I", "ver:I", "layout:J", "by:I", "at:S").Ix("blank_id");
        // ---- mikrobiologiya ----
        D("organisms", "Mikroorganizmlar", "Mikrobiologiya", "biohazard", "dir.micro", "name", "code+:T:WHONET kodi", "name*+:T:Lotincha nomi", "grp+:T:Guruh (talqin uchun)", "gram+=0:E:Gram:0=—;1=Gram+;2=Gram−;3=Zamburug'", "active+=1:B:Faol").Ix("name");
        D("antibiotics", "Antibiotiklar", "Mikrobiologiya", "pill", "dir.micro", "sort,name", "code*+:T:WHONET kodi", "name*+:T:Nomi", "name_ru+:T:Nomi (ruscha)", "cls+:T:Sinf", "sort=0:I:Tartib", "active+=1:B:Faol").Ix("code");
        D("abx_panels", "Antibiotik to'plamlari", "Mikrobiologiya", "list-checks", "dir.micro", "name", "name*+:T:Nomi", "grp+:T:Organizm guruhi", "items+:X:Antibiotik kodlari (vergul bilan)");
        D("breakpoints", "Talqin chegaralari", "Mikrobiologiya", "ruler", "dir.micro", "std desc,grp,abx", "std*+:T:Standart va yil", "grp*+:T:Organizm yoki guruh", "abx*+:T:Antibiotik kodi", "mic_s+:N:MIC S ≤", "mic_r+:N:MIC R >", "zone_s+:N:Zona S ≥", "zone_r+:N:Zona R <", "disk:T:Disk", "site+:T:Material yoki tashxis", "note:T:Izoh", "active+=1:B:Faol").Ix("abx");
        D("expert", "Ekspert qoidalari", "Mikrobiologiya", "shield-alert", "dir.micro", "id", "name*+:T:Nomi", "grp*+:T:Organizm yoki guruh", "abx*+:T:Agar antibiotik", "sir*+=R:E:Natija:R;I;S", "mark+:T:Belgi qo'yiladi (MRSA, ESBL…)", "set_abx+:T:Boshqa antibiotiklar (vergul bilan)", "set_sir+:E:Ularga qo'yiladi:;R;I;S", "note:X:Izoh", "active+=0:B:Yoqilgan");
        T("isolates", "Izolyatlar", "item_id:I", "n:I", "organism_id:I", "cfu:T", "marks:T", "note:T", "phenotype:T").Ix("item_id", "organism_id");
        T("sens", "Sezgirlik", "isolate_id:I", "abx_id:I", "mic:T", "zone:N", "sir:T", "auto:T", "print=1:B").Ix("isolate_id");
        // ---- odamlar ----
        T("patients", "Bemorlar", "card:T", "last:T", "first:T", "middle:T", "sex=0:I", "dob:D", "phone:T", "phone2:T", "email:T", "pinfl:T", "doc:T", "address:T", "allergy:T", "note:X", "branch_id:I", "org_id:I", "card_id:I", "tg_chat:I", "tg_from:S", "consent=1:B", "recheck:D", "recheck_note:T", "skey:T", "pkey:T", "created:S", "by:I", "merged_to:I").Ix("skey", "pkey", "pinfl", "card");
        D("doctors", "Yo'llovchi shifokorlar", "Hamkorlar", "stethoscope", "dir.partners", "name", "name*+:T:F.I.O.", "spec+:T:Mutaxassisligi", "clinic+:T:Ish joyi", "phone+:T:Telefon", "email:T:E-mail", "org_id:I>orgs:Tashkilot", "bonus+=0:N:Bonus, %", "type_id+:I>bonus_types:Bonus turi", "manager_id:I>users:Marketolog", "tg_chat:I:", "active+=1:B:Faol");
        D("orgs", "Tashkilot va hamkorlar", "Hamkorlar", "handshake", "dir.partners", "name", "name*+:T:Nomi", "kind+=0:E:Turi:0=Mijoz;1=Yetkazib beruvchi;2=Tashqi laboratoriya;3=Sug'urta", "inn+:T:STIR", "contract:T:Shartnoma raqami", "contract_till:D:Shartnoma muddati", "price_list_id:I>price_lists:Narx turi", "credit+=0:M:Qarz chegarasi (0 = cheklanmagan)", "phone+:T:Telefon", "email:T:E-mail", "address:T:Manzil", "bank:X:Bank rekvizitlari", "send_results:B:Natijalar avtomatik yuborilsin", "tg_chat:I:", "active+=1:B:Faol");
        D("bonus_types", "Bonus turlari", "Hamkorlar", "badge-percent", "dir.partners", "name", "name*+:T:Nomi", "note+:T:Izoh", "active+=1:B:Faol");
        D("doctor_bonus", "Bonus qoidalari", "Hamkorlar", "percent", "dir.partners", "id", "doctor_id+:I>doctors:Shifokor (bo'sh = hammasi)", "type_id+:I>bonus_types:yoki bonus turi", "cat_id+:I>cats:Xizmat turi", "group_id+:I>test_groups:Tahlil guruhi", "test_id+:I>tests:Tahlil", "pct+:N:Foiz", "sum+:M:Yoki summa", "active+=1:B:Faol");
        D("price_lists", "Narx turlari", "Narxlar", "tags", "dir.prices", "id", "name*+:T:Nomi", "base_id+:I>price_lists:Asosiy narx turi", "coef+=100:N:Asosiydan foiz", "round=0:I:Yaxlitlash (so'm)", "currency+=UZS:T:Valyuta", "from+:D:Kuchga kiradi", "active+=1:B:Faol");
        T("prices", "Narxlar", "list_id:I", "test_id:I", "price:M").Ix("u:list_id,test_id");
        D("discounts", "Chegirma dasturlari", "Narxlar", "badge-percent", "dir.prices", "id", "name*+:T:Nomi", "pct+:N:Foiz", "min_sum+=0:M:Eng kam summa", "from+:D:Boshlanishi", "till+:D:Tugashi", "days:T:Hafta kunlari (1-7)", "birthday=0:B:Faqat tug'ilgan kunda", "group_id:I>test_groups:Faqat shu guruh", "auto+=0:B:O'zi qo'llansin", "active+=1:B:Faol");
        D("cards", "Chegirma kartalari", "Narxlar", "id-card", "dir.prices", "no", "no*+:T:Raqami", "owner+:T:Egasi", "phone+:T:Telefon", "pct+=0:N:Chegirma, %", "cashback+=0:N:Keshbek, %", "balance+=0:M:Jamg'arma", "till+:D:Muddati", "active+=1:B:Faol").Ix("no");
        D("currencies", "Valyuta kurslari", "Narxlar", "badge-dollar-sign", "dir.prices", "day desc", "code*+:T:Valyuta", "day*+:D:Sana", "rate*+:N:Kurs (so'm)");
        // ---- buyurtma va namuna ----
        T("orders", "Buyurtmalar", "no:T", "at:S", "branch_id:I", "lab_id:I", "patient_id:I", "doctor_id:I", "org_id:I", "pay_org=0:B", "price_list_id:I", "discount_id:I", "card_id:I", "disc_pct=0:N", "status=0:I", "cito=0:B", "icd:T", "phase=0:I", "preg_week=0:I", "age_days:I", "context:J", "ext_no:T", "ext_src:T", "note:X", "total=0:M", "disc=0:M", "wo=0:M", "wo_at:S", "wo_by:I", "wo_note:T", "paid=0:M", "debt_ok:S", "debt_by:I", "debt_note:T", "tg_chat:I", "due_at:S", "ready_at:S", "issued_at:S", "sent=0:I", "by:I", "cancel:T").Ix("at", "patient_id", "org_id,at", "doctor_id,at", "u:no", "ext_no", "status,at");
        T("order_items", "Buyurtma tahlillari", "order_id:I", "test_id:I", "sample_id:I", "dept_id:I", "price:M", "disc=0:M", "status=0:I", "cito=0:B", "due_at:S", "run_id:I", "run_pos:I", "method_id:I", "org_id:I", "reflex_of:I", "entered_by:I", "entered_at:S", "tech_by:I", "tech_at:S", "clin_by:I", "clin_at:S", "auto=0:B", "crit=0:I", "abn=0:I", "comment:T", "reason:T", "sig:T", "title:T", "extra:J", "an_note:T").Ix("order_id", "sample_id", "status,dept_id", "test_id", "run_id");
        T("samples", "Namunalar", "barcode:T", "how:T", "order_id:I", "container_id:I", "parent_id:I", "branch_id:I", "status=0:I", "at:S", "col_at:S", "col_by:I", "rec_at:S", "rec_by:I", "volume:N", "reject_id:I", "reject_note:T", "reject_at:S", "reject_by:I", "shipment_id:I", "rack_id:I", "pos:I", "store_till:S", "disposed:S", "note:T", "temp:N", "dept_id:I").Ix("u:barcode", "order_id", "status", "rack_id,pos", "shipment_id", "store_till");
        T("results", "Natijalar", "item_id:I", "param_id:I", "num:N", "txt:T", "flag=0:I", "ref_id:I", "src=0:I", "delta:N", "hide=0:I").Pk("item_id,param_id");
        T("ref_texts", "Me'yor matnlari", "txt:T").Ix("u:txt");
        T("measures", "Takroriy o'lchovlar", "item_id:I", "param_id:I", "val:T", "at:S", "by:I", "src:I", "dil:N", "note:T").Ix("item_id");
        T("crit_log", "Kritik natijalar jurnali", "at:S", "item_id:I", "param_id:I", "val:T", "lim:T", "status=0:I", "to:T", "how:T", "readback=0:B", "note:T", "by:I", "done_at:S").Ix("status", "item_id", "at");
        // ---- klinika: navbat, qabul, diagnostika, muolaja, operatsiya, shoshilinch, statsionar ----
        D("rooms", "Xona va navbatlar", "Klinika", "door-open", "cl.setup", "sort,id", "name*+:T:Nomi", "kind*+=3:E:Turi:3=Shifokor qabuli;4=Diagnostika;5=Muolaja;7=Operatsiya", "no+:T:Xona raqami", "prefix+:T:Navbat harfi", "user_id+:I>users:Shifokor", "spec+:T:Mutaxassisligi", "minutes+=15:I:Bir bemorga, daqiqa", "branch_id:I>branches:Filial", "sort=0:I:Tartib", "active+=1:B:Faol");
        D("places", "Kushetka va tomchi o'rinlari", "Klinika", "bed", "cl.setup", "sort,id", "name*+:T:Nomi", "kind+=0:E:Turi:0=Kushetka;1=Tomchi;2=Kreslo", "sort=0:I:Tartib", "active+=1:B:Faol");
        D("wards", "Palatalar", "Klinika", "bed-double", "cl.setup", "dept,name", "dept*+:T:Bo'lim", "name*+:T:Palata", "beds*+=2:I:O'rinlar soni", "sex+=0:E:Kimlar uchun:0=Farqi yo'q;1=Erkaklar;2=Ayollar;3=Bolalar", "price+=0:M:Kunlik narx", "active+=1:B:Faol");
        D("proto_tpl", "Ko'rik va xulosa shablonlari", "Klinika", "file-text", "cl.setup", "kind,name", "kind*+=4:E:Turi:3=Shifokor ko'rigi;4=Diagnostika xulosasi;7=Operatsiya bayoni;8=Epikriz;9=Tayyor xulosa iborasi", "name*+:T:Nomi", "room_id+:I>rooms:Faqat shu xona", "body:X:Matn (to'ldiriladigan joyga ___ yozing)", "concl:X:Xulosa", "active+=1:B:Faol");
        D("schedules", "Ish jadvali", "Klinika", "calendar-clock", "cl.setup", "room_id,wday", "room_id*+:I>rooms:Xona yoki shifokor", "wday*+=1:E:Hafta kuni:1=Dushanba;2=Seshanba;3=Chorshanba;4=Payshanba;5=Juma;6=Shanba;7=Yakshanba", "t0*+:T:Boshlanishi (09.00)", "t1*+:T:Tugashi (17.00)", "b0+:T:Tanaffus boshi", "b1+:T:Tanaffus oxiri").Ix("room_id");
        T("queue", "Navbat", "day:D", "room_id:I", "no:I", "order_id:I", "patient_id:I", "status=0:I", "at:S", "called:S", "start:S", "done:S", "by:I", "cito=0:B", "appt_id:I", "note:T").Ix("day,room_id", "order_id");
        T("appts", "Vaqtga yozilganlar", "at:S", "room_id:I", "minutes=15:I", "patient_id:I", "name:T", "phone:T", "note:T", "status=0:I", "order_id:I", "by:I", "made:S", "remind=0:I").Ix("at", "room_id,at");
        T("protocols", "Ko'rik va xulosalar", "at:S", "kind=3:I", "queue_id:I", "order_id:I", "patient_id:I", "room_id:I", "user_id:I", "title:T", "body:X", "concl:X", "icd:T", "patho=0:B", "status=0:I", "signed:S").Ix("patient_id", "queue_id", "order_id");
        T("uses", "Bemorga sarflangan material", "at:S", "ent:T", "ent_id:I", "patient_id:I", "item_id:I", "wh_id:I", "qty:N", "cost=0:M", "price=0:M", "by:I", "note:T").Ix("ent,ent_id", "at", "patient_id");
        T("courses", "Muolaja kurslari", "at:S", "patient_id:I", "order_id:I", "test_id:I", "name:T", "dose:T", "route:T", "count=1:I", "every=1:I", "times:T", "from:D", "by:I", "user_id:I", "doctor:T", "note:T", "prepaid=1:B", "price=0:M", "status=0:I", "ent:T", "ent_id:I").Ix("patient_id", "status");
        T("course_days", "Muolaja seanslari", "course_id:I", "day:D", "time:T", "status=0:I", "place_id:I", "start:S", "minutes:I", "done:S", "by:I", "order_id:I", "note:T").Ix("day", "course_id");
        T("opers", "Operatsiyalar", "at:S", "minutes=60:I", "room_id:I", "patient_id:I", "order_id:I", "test_id:I", "name:T", "diag:T", "urgent=0:B", "surgeon_id:I", "assist:T", "anest_id:I", "anest:T", "nurse_id:I", "status=0:I", "start:S", "finish:S", "check:J", "done_name:T", "post_diag:T", "protocol:X", "found:X", "histo:T", "blood:I", "compl:T", "after:X", "note:T", "cancel:T", "out_at:S", "by:I", "stay_id:I").Ix("at", "patient_id");
        T("vitals", "Kuzatuv ko'rsatkichlari", "ent:T", "ent_id:I", "at:S", "sys:I", "dia:I", "pulse:I", "spo2:I", "temp:N", "resp:I", "pain:I", "diur:I", "note:T", "by:I").Ix("ent,ent_id");
        T("steril", "Sterilizatsiya jurnali", "at:S", "name:T", "mode:T", "temp:N", "press:N", "minutes:I", "pack:T", "days=3:I", "till:S", "load:J", "indicator=1:I", "bio:T", "status=0:I", "note:T", "by:I").Ix("at");
        T("er_visits", "Qabul bo'limi", "at:S", "patient_id:I", "triage=3:I", "how:T", "car:T", "from:T", "complaint:X", "status=0:I", "seen:S", "user_id:I", "exam:X", "diag:T", "outcome:T", "dest:T", "advice:X", "done:S", "order_id:I", "stay_id:I", "by:I").Ix("at", "status");
        T("stays", "Statsionar", "at:S", "patient_id:I", "ward_id:I", "bed:I", "dept:T", "user_id:I", "diag:T", "urgent=0:B", "plan=5:I", "price=0:M", "status=0:I", "come:S", "out:S", "outcome:T", "out_diag:T", "epicrisis:X", "advice:X", "billed=0:I", "note:T", "by:I", "src:T").Ix("status", "patient_id");
        T("stay_orders", "Tayinlovlar", "stay_id:I", "at:S", "kind=0:I", "text:T", "dose:T", "route:T", "times:T", "prn=0:B", "from:D", "till:D", "item_id:I", "qty:N", "price=0:M", "status=0:I", "note:T", "by:I").Ix("stay_id");
        T("stay_marks", "Berilgan dorilar", "so_id:I", "stay_id:I", "day:D", "time:T", "status=1:I", "at:S", "by:I", "note:T", "billed=0:B").Ix("so_id,day", "stay_id");
        T("notes", "Kundalik yozuvlar", "ent:T", "ent_id:I", "at:S", "text:X", "by:I").Ix("ent,ent_id");
        T("feedback", "Bemor fikrlari", "at:S", "order_id:I", "patient_id:I", "score=0:I", "ans:S").Ix("patient_id,at", "order_id");
        T("archive", "Eski natijalar arxivi", "src:T", "no:T", "day:D", "patient:T", "dob:D", "sex:I", "phone:T", "skey:T", "test:T", "data:J", "patient_id:I").Ix("skey", "day", "patient_id");
        T("runs", "Seriyalar", "no:T", "at:S", "name:T", "test_id:I", "analyzer_id:I", "rows=8:I", "cols=12:I", "layout:J", "status=0:I", "by:I", "done_at:S", "note:T", "lot:T").Ix("at");
        D("racks", "Saqlash shtativlari", "Namuna", "grid-3x3", "smp.store", "name", "name*+:T:Nomi", "place+:T:Joyi (muzlatkich, tokcha)", "rows*+=10:I:Qatorlar", "cols*+=10:I:Ustunlar", "temp+:T:Harorat", "active+=1:B:Faol");
        T("shipments", "Jo'natmalar", "no:T", "at:S", "from_id:I", "to_id:I", "org_id:I", "status=0:I", "sent_at:S", "by:I", "courier:T", "temp_out:N", "temp_in:N", "rec_at:S", "rec_by:I", "note:T").Ix("u:no", "status");
        D("tube_moves", "Hamkorlardagi probirkalar", "Namuna", "test-tubes", "smp.store", "at desc", "at:S:", "org_id+:I>orgs:Hamkor", "branch_id+:I>branches:Punkt", "container_id*+:I>containers:Idish", "qty*+:I:Soni (− qaytgan)", "note+:T:Izoh");
        // ---- QC ----
        T("qc_mats", "Nazorat materiallari", "name*", "lot:T", "level:T", "maker:T", "exp:D", "opened:D", "sid:T", "analyzer_id:I", "note:T", "active=1:B").Ix("sid");
        T("qc_targets", "Nazorat maqsadlari", "mat_id:I", "code:T", "name:T", "unit:T", "mean:N", "sd:N", "tea:N", "bias:N", "dec=2:I", "rules:T", "calc=0:B").Ix("mat_id", "code");
        T("qc_runs", "Nazorat o'lchovlari", "target_id:I", "at:S", "val:N", "z:N", "st=0:I", "rule:T", "by:I", "src:I", "off=0:B", "note:T", "action:T", "run:T").Ix("target_id,at");
        T("qc_events", "Sifat hodisalari", "at:S", "analyzer_id:I", "kind:I", "name:T", "note:X", "by:I", "till:D", "done:S", "cost:M").Ix("at");
        D("qms", "Sifat menejmenti", "Sifat", "clipboard-check", "qc.manage", "at desc", "at:S:", "kind*+=0:E:Turi:0=Nomuvofiqlik;1=Tuzatuvchi chora;2=Xodim malakasi;3=Hujjat (SOP);4=Ichki audit;5=Tashqi baholash (EQA);6=Shikoyat", "name*+:T:Mavzu", "note:X:Tafsilot", "cause:X:Sababi", "action:X:Chora", "resp_id+:I>users:Mas'ul", "due+:D:Muddat", "status+=0:E:Holat:0=Ochiq;1=Bajarilmoqda;2=Yopildi");
        // ---- analizator ----
        T("analyzers", "Analizatorlar", "name*", "model:T", "maker:T", "serial:T", "dept_id:I", "branch_id:I", "proto=auto:T", "conn=server:T", "host:T", "port:I", "com:T", "baud=9600:I", "bits=8:I", "parity=N:T", "stop=1:I", "folder:T", "bidir=0:B", "agent:T", "sid_field:T", "only_ip:T", "opts:J", "enc=utf-8:T", "auto_rec=1:B", "active=1:B");
        T("analyzer_map", "Analizator kodlari", "analyzer_id:I", "ext:T", "code:T", "factor=1:N", "offset=0:N", "send:T").Ix("analyzer_id,ext");
        T("analyzer_msgs", "Analizator xabarlari", "at:S", "analyzer_id:I", "sid:T", "status=0:I", "n=0:I", "note:T", "item_ids:T", "hash:I", "raw:Z", "data:J").Ix("at", "sid", "status", "hash");
        // ---- moliya ----
        D("cashes", "Kassalar", "Moliya", "wallet", "fin.manage", "id", "name*+:T:Nomi", "branch_id+:I>branches:Filial", "kind+=0:E:Turi:0=Kassa;1=Seyf;2=Bank hisobi", "active+=1:B:Faol");
        D("articles", "Kirim va xarajat moddalari", "Moliya", "list-ordered", "fin.manage", "kind,name", "kind+=1:E:Turi:0=Kirim;1=Xarajat", "name*+:T:Nomi", "active+=1:B:Faol");
        T("shifts", "Smenalar", "cash_id:I", "by:I", "at:S", "closed:S", "open_sum=0:M", "calc_sum:M", "fact_sum:M", "note:T", "no:I").Ix("cash_id,closed");
        T("payments", "To'lovlar", "at:S", "shift_id:I", "cash_id:I", "order_id:I", "org_id:I", "kind=0:I", "method=0:I", "amount:M", "article_id:I", "by:I", "note:T", "to_cash:I", "cur:T", "rate:N", "ref_id:I", "ext:T", "fisc:I").Ix("order_id", "shift_id", "at", "org_id");
        T("acts", "Dalolatnoma va hisob-fakturalar", "no:T", "at:S", "org_id:I", "kind=0:I", "d0:D", "d1:D", "sum:M", "status=0:I", "by:I", "note:T", "data:J").Ix("org_id");
        // ---- ombor ----
        D("warehouses", "Omborlar", "Ombor", "warehouse", "inv.manage", "id", "name*+:T:Nomi", "branch_id+:I>branches:Filial", "dept_id+:I>departments:Bo'lim", "is_def+=0:B:Tahlil sarfi shu yerdan", "active+=1:B:Faol");
        D("inv_items", "Reagent va materiallar", "Ombor", "flask-round", "inv.manage", "name", "name*+:T:Nomi", "kind+=0:E:Turi:0=Reagent;1=Nazorat va kalibrator;2=Idish;3=Sarf materiali", "unit*+=dona:T:Birlik", "barcode+:T:Shtrix-kod", "maker+:T:Ishlab chiqaruvchi", "min+=0:N:Eng kam qoldiq", "pack:N:Qadoqda", "supplier_id:I>orgs:Yetkazib beruvchi", "lead=7:I:Yetkazish kuni", "active+=1:B:Faol").Ix("barcode");
        T("lots", "Partiyalar", "item_id:I", "lot:T", "exp:D", "price:N", "supplier_id:I", "at:S", "cert:T").Ix("item_id");
        T("inv_docs", "Ombor hujjatlari", "no:T", "at:S", "kind:I", "wh_id:I", "to_wh:I", "org_id:I", "sum:M", "by:I", "note:T", "status=1:I").Ix("at");
        T("inv_moves", "Ombor harakatlari", "at:S", "doc_id:I", "kind:I", "wh_id:I", "item_id:I", "lot_id:I", "qty:N", "price:N", "order_item_id:I", "by:I").Ix("item_id,wh_id", "doc_id", "at", "lot_id");
        T("stock", "Qoldiq", "wh_id:I", "lot_id:I", "item_id:I", "qty:N").Pk("wh_id,lot_id");
        T("norms", "Sarf me'yorlari", "test_id:I", "item_id:I", "qty:N", "per_run=0:B").Ix("test_id");
        // ---- xodim va tizim ----
        T("users", "Xodimlar", "login*", "name*", "pos:T", "role_id:I", "branch_id:I", "all_branches=0:B", "depts:J", "extra:J", "deny:J", "salt:T", "hash:T", "must=0:I", "phone:T", "tg_chat:I", "sign:T", "active=1:B", "last:S", "fails=0:I", "locked:S", "pass_at:S", "prefs:J", "spec:T", "share=0:N", "ext:T", "org_id:I", "doctor_id:I").Ix("u:login");
        T("cab_devs", "Kabinet qurilmalari", "at:S", "last:S", "kind:T", "phone:T", "hash:T", "name:T").Ix("hash");
        T("roles", "Lavozimlar", "code:T", "name*", "perms:J", "wins:T", "sys=0:B");
        T("stations", "Kompyuterlar", "uid:T", "host:T", "name:T", "place:T", "cash_id:I", "printers:J", "found:J", "ip:T", "user:T", "ver:T", "last:S", "note:T", "active=1:B").Ix("u:uid");
        T("print_rules", "Qaysi qog'oz qayerdan chiqadi", "scope:T", "ref:I", "ref2:I", "kind:T", "station_id:I", "printer:T", "mode:T", "copies=1:I", "by:I", "at:S").Ix("scope,ref");
        T("cash_staff", "Kassa xodimlari", "cash_id:I", "user_id:I").Ix("cash_id", "user_id");
        T("timesheet", "Tabel", "user_id:I", "day:D", "in_at:S", "out_at:S", "note:T", "kind=0:I").Ix("u:user_id,day");
        T("tasks", "Vazifalar", "at:S", "text*", "note:X", "from_id:I", "to_id:I", "check_id:I", "due:S", "status=0:I", "done:S", "order_id:I").Ix("to_id,status");
        T("notices", "Bildirishnomalar", "at:S", "user_id:I", "kind:T", "text:T", "link:T", "read:S").Ix("user_id,read");
        T("outbox", "Yuboriladigan xabarlar", "at:S", "channel:T", "addr:T", "text:T", "order_id:I", "status=0:I", "tries=0:I", "err:T", "sent:S", "kind:T", "next:S").Ix("status,next", "order_id");
        T("files", "Biriktirilgan fayllar", "at:S", "ent:T", "ent_id:I", "name:T", "size:I", "sha:T", "by:I", "print=0:B", "k:T").Ix("ent,ent_id");
        T("an_out", "Analizatorga yuborilgan buyurtmalar", "at:S", "analyzer_id:I", "sample_id:I", "sent:S", "note:T").Ix("sent,at");
        T("settings", "Sozlamalar", "val:T").Pk("key");
        T("translations", "Tarjimalar", "src:T", "ru:T", "en:T").Ix("u:src");
        T("sqls", "Qo'shimcha ustun, shart va so'rovlar", "kind:T", "place:T", "grp:T", "name*", "note:T", "sql:X", "params:J", "roles:J", "w=120:I", "fmt:T", "sort=0:I", "active=1:B", "by:I", "at:S");
        T("forms", "Hisobot shakllari", "name*", "note:T", "period=1:I", "roles:J", "active=1:B", "by:I", "at:S");
        T("tickets", "Yordam murojaatlari", "at:S", "user_id:I", "title:T", "prio=0:I", "state=0:I", "last:S", "seen:S").Ix("user_id");
        T("ticket_msgs", "Murojaat xabarlari", "ticket_id:I", "at:S", "by:I", "side=0:I", "name:T", "text:X", "ext:T").Ix("ticket_id", "ext");
        T("saved", "Saqlangan ko'rinishlar", "user_id:I", "kind:T", "name:T", "data:J").Ix("kind");
        T("epays", "Onlayn to'lovlar", "at:S", "order_id:I", "prov:T", "amount:M", "phone:T", "ext:T", "pay_id:T", "state=0:I", "checked:S", "paid:S", "by:I", "note:T").Ix("state,at", "order_id");
        T("fiscals", "Fiskal cheklar", "at:S", "order_id:I", "kind=0:I", "sum:M", "ok=0:B", "num:T", "sign:T", "term:T", "url:T", "err:T", "raw:X", "by:I").Ix("order_id");
        T("calls", "Qo'ng'iroqlar", "at:S", "uid:T", "dir:T", "phone:T", "ext:T", "patient_id:I", "status=0:I", "ans:S", "fin:S", "dur=0:I", "rec:T", "note:T", "by:I").Ix("at", "uid", "phone");
        T("esigns", "Elektron imzolar", "at:S", "order_id:I", "by:I", "name:T", "serial:T", "till:S", "subject:T", "sha:T", "check:T").Ix("order_id");
        T("links", "Tashqi ulanishlar", "name*", "engine:T", "preset:T", "events:T", "org_id:I", "cfg:J", "map:X", "mark:T", "state:T", "err:T", "last:S", "n=0:I", "active=1:B");
        T("ext_refs", "Tashqi yozuv raqamlari", "link_id:I", "ent:T", "ent_id:I", "ext:T", "data:J", "at:S").Ix("link_id,ext", "ent,ent_id");
        T("link_log", "Ulanishlar jurnali", "at:S", "link_id:I", "dir:T", "ok=1:B", "ref:T", "text:X").Ix("link_id,at");
        T("api_keys", "Integratsiya kalitlari", "name*", "hash:T", "tail:T", "org_id:I", "hook:T", "hook_key:T", "scope:T", "last:S", "active=1:B");
        T("audit", "O'zgarishlar jurnali", "at:S", "by:I", "ent:T", "ent_id:I", "act:T", "data:Z", "h:Z").Ix("ent,ent_id", "at");
        By["settings"].Cols.Insert(0, new Col { Name = "key", Type = "T" });
    }

    public static readonly string[] ItemStatus = { "Buyurtma", "Namuna olindi", "Qabul qilindi", "Ishda", "Natija kiritildi", "Laborant tasdiqladi", "Tasdiqlandi", "Berildi", "Natija chiqmadi", "Bekor qilindi" };
    public static readonly string[] SampleStatus = { "Kutilmoqda", "Olindi", "Yo'lda", "Laboratoriyada", "Saqlashda", "Yo'q qilindi", "Rad etildi" };
    public static readonly string[] OrderStatus = { "Yangi", "Ishda", "Qisman tayyor", "Tayyor", "Berildi", "Bekor qilindi" };
    public static readonly string[] Phases = { "—", "Follikulyar", "Ovulyatsiya", "Lyutein", "Postmenopauza" };
    public static readonly string[] PayMethods = { "Naqd", "Karta", "O'tkazma", "Onlayn", "Keshbek", "Tashkilot hisobi" };
    public static readonly string[] MoveKinds = { "Kirim", "Sarf (tahlil)", "Ko'chirish", "Hisobdan chiqarish", "Inventarizatsiya", "Qaytarish" };
}
