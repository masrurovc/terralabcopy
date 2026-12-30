using System.Text;
using System.Collections.Concurrent;
namespace JohaLab.Server;

/// <summary>Baza yangi versiyaga o'tganda bir marta bajariladigan ishlar. Foydalanuvchi o'zgartirgan narsaga tegilmaydi.</summary>
public static class Upgrade
{
    /// <summary>Har lavozim uchun tayyor hisob. Parol birinchi 7 kunda almashtiriladi, keyin majburiy.</summary>
    public static readonly (string role, string login, string name)[] Accounts =
    {
        ("head", "mudir", "Laboratoriya mudiri"), ("doctor", "shifokor", "Shifokor-laborant"), ("lab", "laborant", "Laborant"), ("micro", "bakteriolog", "Bakteriolog"), ("reg", "registrator", "Registrator"), ("cash", "kassir", "Kassir"), ("nurse", "hamshira", "Namuna oluvchi"), ("courier", "kuryer", "Kuryer"), ("stock", "omborchi", "Omborchi"), ("account", "buxgalter", "Buxgalter"), ("director", "rahbar", "Rahbar"), ("market", "marketolog", "Marketolog"),
        ("chief", "boshshifokor", "Bosh shifokor"), ("clindoc", "terapevt", "Qabul shifokori"), ("diag", "diagnost", "Diagnostika shifokori"), ("procnurse", "muolaja", "Muolaja hamshirasi"), ("ward", "post", "Post hamshirasi"), ("surgeon", "jarroh", "Jarroh"), ("ornurse", "operblok", "Operatsiya hamshirasi"), ("erdoc", "qabul", "Qabul bo'limi shifokori"), ("callop", "operator", "Operator"), ("quality", "sifat", "Sifat menejeri"), ("tech", "texnik", "Texnik administrator"), ("manager", "menejer", "Klinika menejeri")
    };
    public static string PassOf(string login) => char.ToUpperInvariant(login[0]) + login[1..] + "2026";

    public static void Run(Server s, bool accounts) { Two(s, accounts); Three(s); }
    /// <summary>1.2.0: rollar qat'iy ajratildi. O'zgartirilmagan lavozim yangi standartga o'tadi, qo'lda sozlangani saqlanadi. Registrator to'lov ololmaydi: bu qoida hammaga.</summary>
    static void Three(Server s)
    {
        if (s.Db.Read(x => Val.L(x.Set("schema_ver", "1"))) >= 3) return; s.Db.Write(x =>
        {
            foreach (var (code, _, perms, wins) in Perm.Roles)
            {
                var r = x.One("SELECT * FROM roles WHERE code=?", code); if (r == null || code == "admin") continue; var have = (J.Any(r.S("perms", "[]")) as List<object?>)!.Select(Val.S).ToHashSet(); if (Perm.Old.TryGetValue(code, out var o) && have.SetEquals(o)) have = perms.ToHashSet();
                if (code == "reg") foreach (var k in new[] { "fin.pay", "fin.shift", "fin.refund", "ord.discount" }) have.Remove(k); x.X("UPDATE roles SET perms=?,wins=? WHERE id=?", J.Str(have.ToList()), wins, r.L("id"));
            }
            if (x.Set("bot_key") == "") x.SetPut("bot_key", Server.NewToken()); x.SetPut("schema_ver", "3"); x.Audit(0, "system", 0, "upgrade", "3"); return 0;
        });
    }
    static void Two(Server s, bool accounts)
    {
        int v = (int)s.Db.Read(x => Val.L(x.Set("schema_ver", "1"))); if (v >= 2) return; var hs = new ConcurrentDictionary<string, (string, string)>(); if (accounts) Parallel.ForEach(Accounts, a => hs[a.login] = Server.HashPass(PassOf(a.login)));
        s.Db.Write(x =>
        {
            // yangi huquqlar tizim lavozimlariga qo'shiladi, qo'lda olib qo'yilganlari qaytarilmaydi
            foreach (var (code, perms) in Perm.Old) { var r = x.One("SELECT * FROM roles WHERE code=?", code); if (r == null || r.S("wins") != "") continue; var have = (J.Any(r.S("perms", "[]")) as List<object?>)!.Select(Val.S).ToHashSet(); foreach (var p in perms) if (p.StartsWith("cl.") || p is "res.archive" or "rep.control" or "rep.market" or "rep.share" || code == "reg" && p == "res.view") have.Add(p); x.X("UPDATE roles SET perms=? WHERE id=?", J.Str(have.ToList()), r.L("id")); }
            if (accounts) foreach (var (role, login, name) in Accounts) { if (x.L("SELECT COUNT(*) FROM users WHERE login=?", login) > 0) continue; long rid = x.L("SELECT id FROM roles WHERE code=?", role); if (rid == 0 || x.L("SELECT COUNT(*) FROM users WHERE role_id=? AND active=1", rid) > 0) continue; var (salt, hash) = hs[login]; x.Ins("users", Rec.Of("login", login, "name", name, "pos", name, "role_id", rid, "branch_id", 1, "salt", salt, "hash", hash, "must", 2, "active", 1, "pass_at", Dt.Now)); }
            // yangi natija blanki; eski asosiy blank tahrirlanmagan bo'lsa, o'rniga shu qo'yiladi
            if (x.L("SELECT COUNT(*) FROM blanks WHERE name='Klassik blank (A4)'") == 0) { bool was = x.L("SELECT COUNT(*) FROM blanks WHERE kind=0 AND is_def=1 AND layout=?", Docs.DefaultLayout()) > 0; var id = x.Ins("blanks", Rec.Of("name", "Klassik blank (A4)", "kind", 0, "layout", Docs.ClassicLayout(), "is_def", 0, "active", 1, "ver", 1)); if (was) { x.X("UPDATE blanks SET is_def=0 WHERE kind=0"); x.X("UPDATE blanks SET is_def=1 WHERE id=?", id); x.X("UPDATE blanks SET name='Sodda blank (A4)' WHERE name='Asosiy blank (A4)'"); } }
            // umumiy qon tahlili: bo'lim sarlavhalari
            foreach (var t in x.Ids("SELECT id FROM tests WHERE code='CBC'")) { if (x.L("SELECT COUNT(*) FROM params WHERE test_id=? AND type='h'", t) > 0) continue; x.X("UPDATE params SET sort=sort*10 WHERE test_id=?", t); foreach (var (before, uz, ru, en) in new[] { ("WBC", "Leykotsitar guruh", "Лейкоцитарная группа", "White blood cells"), ("RBC", "Eritrotsitar guruh", "Эритроцитарная группа", "Red blood cells"), ("PLT", "Trombotsitar guruh", "Тромбоцитарная группа", "Platelets"), ("СОЭ", "Boshqa ko'rsatkichlar", "Прочие показатели", "Other") }) { long so = x.L("SELECT sort FROM params WHERE test_id=? AND code=?", t, before); if (so > 0) x.Ins("params", Rec.Of("test_id", t, "code", "", "name", uz, "name_ru", ru, "name_en", en, "type", "h", "sort", so - 5, "print", 1, "active", 1)); } }
            x.X("UPDATE params SET name='Qon ivish vaqti (Altgauzen): boshlanishi' WHERE name LIKE 'Время свёртываемости (по Альтгаузену): начало%'"); x.X("UPDATE params SET name='Qon ivish vaqti (Altgauzen): tugashi' WHERE name LIKE 'Время свёртываемости (по Альтгаузену): конец%'");
            Clinic(x); x.SetPut("schema_ver", "2"); x.Audit(0, "system", 0, "upgrade", "2"); return 0;
        }); Cat.Drop();
    }
    /// <summary>Klinika bo'limlari: xizmat turlari, xonalar, xizmatlar, ko'rik va xulosa shablonlari. Faol xizmati yo'q tur va xona ham nofaol turadi.</summary>
    static void Clinic(Cx x)
    {
        if (x.L("SELECT COUNT(*) FROM cats") > 0) return; using var st = new StreamReader(System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream("klinika.json")!, Encoding.UTF8); var d = Rec.Parse(st.ReadToEnd()); int so = 900; var S = d.Rs("services"); var on = S.Where(t => t.B("active")).ToList(); var cat = new Dictionary<string, long>(); var room = new Dictionary<string, long>(); var grp = new Dictionary<string, long>();
        long Dep(string code, string n, string ru, string col) { long q = x.L("SELECT id FROM departments WHERE code=?", code); return q > 0 ? q : x.Ins("departments", Rec.Of("code", code, "name", n, "name_ru", ru, "color", col, "two_step", 0, "sort", so++, "active", 1)); }
        foreach (var k in d.Rs("cats")) cat[k.S("k")] = x.Ins("cats", Rec.Of("name", k.S("n"), "name_ru", k.S("ru"), "icon", k.S("icon"), "kind", k.I("kind"), "sort", so++, "active", k.I("kind") is 0 or 5 || on.Any(t => t.S("cat") == k.S("k")))); x.X("UPDATE tests SET cat_id=? WHERE cat_id IS NULL AND kind<3", cat["lab"]);
        foreach (var r in d.Rs("rooms")) room[r.S("k")] = x.Ins("rooms", Rec.Of("name", r.S("n"), "kind", r.I("kind"), "no", "", "prefix", r.S("pre"), "spec", r.S("spec"), "minutes", r.I("min"), "sort", so++, "active", on.Any(t => t.S("room") == r.S("k")))); room["proc"] = x.Ins("rooms", Rec.Of("name", "Muolaja xonasi", "kind", 5, "prefix", "M", "minutes", 10, "sort", so++, "active", 1)); room["oper"] = x.Ins("rooms", Rec.Of("name", "Operatsiya xonasi", "kind", 7, "minutes", 60, "sort", so++, "active", 1));
        // Klinikadan ko'chgan takror nomlar aniqlashtiriladi; foydalanuvchi o'zgartirgan nomga tegilmaydi
        foreach (var r in d.Arr("rename").OfType<List<object?>>()) { string code = Val.S(r[0]), was = Val.S(r[1]), now = Val.S(r[2]); var t = x.One("SELECT * FROM tests WHERE code=? AND name=?", code, was); if (t == null) continue; x.X("UPDATE tests SET name=?,skey=? WHERE id=?", now, Fmt.Key(code + " " + now + " " + t.S("name_ru") + " " + t.S("name_en")), t.L("id")); x.X("UPDATE params SET name=? WHERE test_id=? AND name=?", now, t.L("id"), was); }
        var dep = new Dictionary<int, long> { [3] = Dep("doc", "Shifokor qabuli", "Приём врача", "#0E8A8A"), [4] = Dep("dia", "Diagnostika", "Диагностика", "#7A5AF0"), [5] = Dep("prc", "Muolaja", "Процедуры", "#C2568B"), [7] = Dep("opr", "Operatsiya", "Операции", "#A3541F") };
        long Grp(string n) { if (grp.TryGetValue(n, out var g)) return g; g = x.L("SELECT id FROM test_groups WHERE name=?", n); return grp[n] = g > 0 ? g : x.Ins("test_groups", Rec.Of("name", n, "sort", so++, "active", 1)); }
        void Svc(Rec t) => x.Ins("tests", Rec.Of("code", t.S("code"), "name", t.S("uz"), "name_ru", t.S("ru"), "name_en", t.S("en"), "kind", t.I("kind"), "cat_id", cat[t.S("cat")], "dept_id", dep[t.I("kind")], "group_id", Grp(t.S("group")), "room_id", room[t.S("room")], "price", t.L("price"), "minutes", t.I("min", 15), "tat", 2, "cito_pct", 0, "sort", so++, "active", t.B("active"), "skey", Fmt.Key(t.S("code") + " " + t.S("uz") + " " + t.S("ru") + " " + t.S("en")))); foreach (var t in S) Svc(t);
        foreach (var (c, n, ru, p, m) in new[] { ("INJ-MO", "Mushak orasiga inyeksiya", "Инъекция внутримышечная", 15000, 5), ("INJ-VI", "Vena ichiga inyeksiya", "Инъекция внутривенная", 20000, 10), ("TOMCHI", "Tomchilab quyish", "Капельная инфузия", 40000, 60) }) Svc(Rec.Of("code", c, "uz", n, "ru", ru, "price", p, "min", m, "kind", 5, "cat", "muolaja", "group", "Muolajalar", "room", "proc", "active", true));
        for (int i = 1; i <= 2; i++) x.Ins("places", Rec.Of("name", "Kushetka " + i, "kind", 0, "sort", i, "active", 1)); for (int i = 1; i <= 3; i++) x.Ins("places", Rec.Of("name", "Tomchi " + i, "kind", 1, "sort", 10 + i, "active", 1)); foreach (var (dn, n, b) in new[] { ("Terapiya", "1-palata", 4), ("Terapiya", "2-palata", 4), ("Jarrohlik", "3-palata", 2) }) x.Ins("wards", Rec.Of("dept", dn, "name", n, "beds", b, "price", 100000, "active", 1));
        foreach (var (k, id) in room) if (k is not ("proc" or "oper")) for (int w = 1; w <= 6; w++) x.Ins("schedules", Rec.Of("room_id", id, "wday", w, "t0", "09:00", "t1", w == 6 ? "13:00" : "17:00", "b0", w == 6 ? "" : "13:00", "b1", w == 6 ? "" : "14:00"));
        void Tpl(int k, string n, long r, string b, string c) => x.Ins("proto_tpl", Rec.Of("kind", k, "name", n, "room_id", r, "body", b, "concl", c, "active", 1)); foreach (var t in d.Rs("templates")) Tpl(t.I("kind"), t.S("n"), room.GetValueOrDefault(t.S("room")), t.S("body"), t.S("concl")); foreach (var t in d.Rs("phrases")) Tpl(9, t.S("n"), room.GetValueOrDefault(t.S("room")), "", t.S("text"));
        Tpl(3, "Birlamchi ko'rik (o'zbekcha)", 0, "Shikoyatlari: ___\nKasallik tarixi: ___\nHayot tarixi: ___\nAllergiya: ___\n\nUmumiy ahvoli: ___\nTeri va shilliq pardalar: ___\nNafas a'zolari: ___\nYurak: ___, AQB ___ mm sim. ust., puls ___\nQorin: ___\nIch kelishi va siyish: ___", "Tashxis: ___\nTavsiyalar: ___\nQayta ko'rik: ___"); Tpl(3, "Qayta ko'rik (o'zbekcha)", 0, "Shikoyatlari: ___\nDinamikasi: ___\nObyektiv holati: ___\nAQB ___ mm sim. ust., puls ___, harorat ___", "Xulosa: ___\nDavolashga o'zgartirish: ___");
        Tpl(7, "Operatsiya bayoni (umumiy)", 0, "Og'riqsizlantirish: ___\nKesma: ___\nOperatsiya borishi: ___\nTopilma: ___\nDrenaj: ___\nQon yo'qotish: ___ ml", "Operatsiyadan keyingi tashxis: ___"); Tpl(8, "Chiqish epikrizi", 0, "Kelgandagi ahvoli: ___\nO'tkazilgan tekshiruvlar: ___\nO'tkazilgan davo: ___\nChiqishdagi ahvoli: ___", "Tavsiyalar: ___\nNazorat ko'rigi: ___");
    }
}
