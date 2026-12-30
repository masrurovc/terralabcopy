using System.Reflection;
using System.Text;
namespace JohaLab.Server;

/// <summary>Katalogning xotiradagi nusxasi (bir necha MB). Katalog o'zgarganda qayta o'qiladi.</summary>
public sealed class Cat
{
    public Dictionary<long, Rec> Tests = new(), Params = new(), Conts = new(), Depts = new(), Branches = new(), Users = new(); public Dictionary<long, List<Rec>> ByTest = new(), Refs = new(); public HashSet<int> Off = new(); public List<Rec> Auto = new(), Reflex = new(); public HashSet<string> RestrictedCodes = new();
    static Cat? cur; static readonly object l = new(); public static void Drop() { lock (l) cur = null; }
    public static Cat Get(Cx x)
    {
        lock (l)
        {
            if (cur != null) return cur; var c = new Cat(); foreach (var r in x.Q("SELECT * FROM tests")) c.Tests[r.L("id")] = r;
            foreach (var p in x.Q("SELECT * FROM params WHERE active=1 ORDER BY test_id,sort,id")) { c.Params[p.L("id")] = p; if (!c.ByTest.TryGetValue(p.L("test_id"), out var a)) c.ByTest[p.L("test_id")] = a = new(); a.Add(p); }
            foreach (var r in x.Q("SELECT * FROM refs")) { if (!c.Refs.TryGetValue(r.L("param_id"), out var a)) c.Refs[r.L("param_id")] = a = new(); a.Add(r); }
            foreach (var r in x.Q("SELECT * FROM containers")) c.Conts[r.L("id")] = r; foreach (var r in x.Q("SELECT * FROM departments")) c.Depts[r.L("id")] = r; foreach (var r in x.Q("SELECT * FROM branches")) c.Branches[r.L("id")] = r; foreach (var r in x.Q("SELECT id,name,sign FROM users")) c.Users[r.L("id")] = r;
            foreach (var h in x.Q("SELECT day FROM holidays WHERE work=0")) c.Off.Add(h.I("day")); bool sun = x.Set("sunday_off", "0") == "1"; if (sun) for (var d = DateTime.Today.AddDays(-7); d < DateTime.Today.AddDays(90); d = d.AddDays(1)) if (d.DayOfWeek == DayOfWeek.Sunday) c.Off.Add(Dt.Ymd(d)); foreach (var h in x.Q("SELECT day FROM holidays WHERE work=1")) c.Off.Remove(h.I("day"));
            c.Auto = x.Q("SELECT * FROM autoverif WHERE active=1"); c.Reflex = x.Q("SELECT * FROM reflex WHERE active=1"); return cur = c;
        }
    }
    public List<Rec> P(long test) => ByTest.TryGetValue(test, out var a) ? a : new(); public List<Rec> R(long param) => Refs.TryGetValue(param, out var a) ? a : new();
    public string Test(long id) => Tests.TryGetValue(id, out var t) ? t.S("name") : "?"; public string User(long id) => id == 0 ? "" : Users.TryGetValue(id, out var t) ? t.S("name") : "?";
}

public static class Seeder
{
    public static void Run(Server s) => s.Db.Write(x =>
    {
        if (x.L("SELECT COUNT(*) FROM roles") > 0) { foreach (var (c, n, p, w) in Perm.Roles) if (x.L("SELECT COUNT(*) FROM roles WHERE code=?", c) == 0) x.Ins("roles", Rec.Of("code", c, "name", n, "perms", p.ToList(), "wins", w, "sys", 1)); return 0; }
        foreach (var (c, n, p, w) in Perm.Roles) x.Ins("roles", Rec.Of("code", c, "name", n, "perms", J.Str(p.ToList()), "wins", w, "sys", 1));
        var (salt, hash) = Server.HashPass("admin"); x.Ins("users", Rec.Of("login", "admin", "name", "Administrator", "role_id", 1, "all_branches", 1, "salt", salt, "hash", hash, "must", 1, "active", 1, "branch_id", 1, "pass_at", Dt.Now));
        x.Ins("branches", Rec.Of("name", "Markaziy laboratoriya", "kind", 0, "active", 1, "prefix", "", "price_list_id", 1)); x.Ins("price_lists", Rec.Of("name", "Asosiy narx", "coef", 100, "active", 1, "currency", "UZS"));
        using var st = new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream("seed.json")!, Encoding.UTF8); var d = Rec.Parse(st.ReadToEnd()); int i = 0; var dep = new Dictionary<string, long>(); var con = new Dictionary<string, long>(); var grp = new Dictionary<string, long>();
        foreach (var r in d.Rs("departments")) dep[r.S("code")] = x.Ins("departments", Rec.Of("code", r.S("code"), "name", r.S("uz"), "name_ru", r.S("ru"), "color", r.S("color"), "two_step", 1, "autoverif", 0, "sort", ++i, "active", 1));
        i = 0; foreach (var r in d.Rs("containers")) con[r.S("code")] = x.Ins("containers", Rec.Of("code", r.S("code"), "name", r.S("uz"), "name_ru", r.S("ru"), "short", r.S("short"), "color", r.S("color"), "volume", r["vol"], "dead", 0.3, "copies", 1, "max_tests", 0, "sort", ++i, "active", 1));
        i = 0; foreach (var g in d.Arr("groups").Select(Val.S)) grp[g] = x.Ins("test_groups", Rec.Of("name", g, "sort", ++i, "active", 1));
        var bl = x.Ins("blanks", Rec.Of("name", "Asosiy blank (A4)", "kind", 0, "layout", Docs.DefaultLayout(), "is_def", 1, "active", 1, "ver", 1)); x.Ins("blanks", Rec.Of("name", "Probirka yorlig'i 50×30", "kind", 1, "layout", Docs.DefaultLabel(), "is_def", 1, "active", 1, "ver", 1)); i = 0;
        foreach (var t in d.Rs("tests"))
        {
            var id = x.Ins("tests", Rec.Of("code", t.S("code"), "name", t.S("uz"), "name_ru", t.S("ru"), "name_en", t.S("en"), "group_id", grp.GetValueOrDefault(t.S("group")), "dept_id", dep.GetValueOrDefault(t.S("dept")), "container_id", con.GetValueOrDefault(t.S("cont")), "kind", t.I("kind"), "price", t.L("price"), "cito_pct", 50, "tat", t.I("tat", 24), "store_days", t.S("cont") is "urine" or "stool" ? 1 : 7, "restricted", t.I("restricted"), "sort", ++i, "active", t.I("active"), "min_vol", t.S("cont") is "serum" ? 0.1 : 0.0, "skey", Fmt.Key(t.S("code") + " " + t.S("uz") + " " + t.S("ru") + " " + t.S("en")))); int n = 0;
            foreach (var p in t.Rs("params"))
            {
                var pid = x.Ins("params", Rec.Of("test_id", id, "code", p.S("code"), "name", p.S("uz"), "name_ru", p.S("ru"), "name_en", p.S("en"), "unit", p.S("unit"), "type", p.S("t", "n"), "choices", p["choices"] == null ? null : J.Str(p["choices"]), "def", p.S("def"), "formula", p.S("formula"), "dec", p.I("dec", -1), "cl", p["cl"], "ch", p["ch"], "delta_days", 90, "loinc", p.S("loinc"), "print", 1, "sort", ++n, "active", 1));
                foreach (var r in p.Rs("refs")) { r["param_id"] = pid; x.Ins("refs", r); }
            }
        }
        foreach (var o in d.Rs("organisms")) x.Ins("organisms", Rec.Of("code", o.S("code"), "name", o.S("name"), "grp", o.S("grp"), "active", 1, "gram", o.S("grp") is "Staphylococcus" or "Streptococcus" or "Enterococcus" or "Corynebacterium" ? 1 : o.S("grp") is "Candida" || o.S("grp").StartsWith("Mog") ? 3 : 2)); i = 0;
        foreach (var o in d.Rs("antibiotics")) x.Ins("antibiotics", Rec.Of("code", o.S("code"), "name", o.S("uz"), "name_ru", o.S("ru"), "cls", o.S("cls"), "sort", ++i, "active", 1));
        foreach (var (n, g, it) in new[] { ("Enterobakteriyalar", "Enterobacterales", "AMP, AMC, TZP, CXM, CRO, CTX, CAZ, FEP, IPM, MEM, ETP, GEN, AMK, CIP, LVX, SXT, NIT, FOS"), ("Stafilokokklar", "Staphylococcus", "PEN, FOX, OXA, GEN, CIP, LVX, ERY, CLI, SXT, TCY, DOX, VAN, TEC, LNZ, RIF, NIT"), ("Streptokokklar", "Streptococcus", "PEN, AMP, CRO, CTX, ERY, CLI, LVX, VAN, TCY, SXT, CHL"), ("Enterokokklar", "Enterococcus", "AMP, GEN, CIP, LVX, VAN, TEC, LNZ, TGC, NIT"), ("Psevdomonas", "Pseudomonas", "TZP, CAZ, FEP, IPM, MEM, AMK, TOB, CIP, LVX, COL"), ("Zamburug'lar", "Candida", "FLU, ITR, VOR, AMB, NYS, CLO") }) x.Ins("abx_panels", Rec.Of("name", n, "grp", g, "items", it));
        foreach (var o in d.Arr("icd").OfType<List<object?>>()) x.Ins("icd", Rec.Of("code", Val.S(o[0]), "name", Val.S(o[1])));
        foreach (var (n, p) in new[] { ("Gemoliz", 1), ("Lipemiya (xilyoz)", 1), ("Ivigan (quyqa)", 1), ("Namuna yetarli emas", 1), ("Noto'g'ri probirka", 1), ("Yorliqsiz yoki yorliq xato", 1), ("Kech yetkazildi", 1), ("Harorat rejimi buzilgan", 1), ("Idish shikastlangan", 1), ("Boshqa", 0) }) x.Ins("reject_reasons", Rec.Of("name", n, "pre", p, "notify", 1, "active", 1));
        foreach (var (c, n, f, p) in new[] { ("order", "Buyurtma raqami", "{b}{yy}{MM}{dd}-{n:3}", 1), ("sample", "Namuna shtrix-kodi", "{yy}{MM}{dd}{n:4}", 1), ("card", "Bemor karta raqami", "{n:6}", 0), ("run", "Seriya raqami", "S{yy}{MM}{dd}-{n:2}", 1), ("ship", "Jo'natma raqami", "J{yy}{MM}{dd}{n:3}", 1), ("act", "Dalolatnoma raqami", "{yy}-{n:4}", 3), ("inv", "Ombor hujjati raqami", "{yy}-{n:4}", 3), ("shift", "Smena raqami", "{n}", 0) }) x.Ins("numerators", Rec.Of("code", c, "name", n, "format", f, "period", p, "next", 1));
        x.Ins("cashes", Rec.Of("name", "Asosiy kassa", "branch_id", 1, "kind", 0, "active", 1)); x.Ins("cashes", Rec.Of("name", "Seyf", "branch_id", 1, "kind", 1, "active", 1)); x.Ins("cashes", Rec.Of("name", "Bank hisobi", "kind", 2, "active", 1)); x.Ins("warehouses", Rec.Of("name", "Asosiy ombor", "branch_id", 1, "is_def", 1, "active", 1));
        foreach (var (k, n) in new[] { (1, "Ish haqi"), (1, "Reagentlar"), (1, "Sarf materiallari"), (1, "Kommunal xizmatlar"), (1, "Ijara"), (1, "Transport"), (1, "Shifokor bonuslari"), (1, "Boshqa xarajat"), (0, "Boshqa kirim") }) x.Ins("articles", Rec.Of("kind", k, "name", n, "active", 1));
        foreach (var (k, n, t) in new[] { (0, "Gemoliz", "Namunada gemoliz kuzatildi, natija ta'sirlangan bo'lishi mumkin."), (0, "Lipemiya", "Zardob xiloz (lipemik)."), (0, "Qayta o'lchandi", "Natija takroriy o'lchash bilan tasdiqlandi."), (0, "Nazorat tavsiyasi", "Dinamikada qayta tekshirish tavsiya etiladi."), (2, "Bemor voz kechdi", "Bemor voz kechdi"), (2, "Xato kiritilgan", "Xato kiritilgan") }) x.Ins("templates", Rec.Of("kind", k, "name", n, "text", t));
        x.SetPut("clinic_name", "Laboratoriya nomi"); x.SetPut("seed_models", J.Str(d["models"])); x.SetPut("seed_alias", J.Str(d["alias"])); x.SetPut("created", Dt.Now.ToString()); x.Audit(0, "system", 0, "create"); return 0;
    });
}
