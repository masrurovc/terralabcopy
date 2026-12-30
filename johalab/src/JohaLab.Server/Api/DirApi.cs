namespace JohaLab.Server;

public static class DirApi
{
    static Tbl T(string n) => Schema.By.TryGetValue(n, out var t) && t.Dir ? t : throw new JohaException("Ma'lumotnoma topilmadi: " + n);
    static readonly Dictionary<string, string> RefCol = new() { ["doctors"] = "doctor_id", ["orgs"] = "org_id", ["containers"] = "container_id", ["branches"] = "branch_id", ["departments"] = "dept_id", ["test_groups"] = "group_id", ["reject_reasons"] = "reject_id", ["organisms"] = "organism_id", ["antibiotics"] = "abx_id", ["inv_items"] = "item_id", ["warehouses"] = "wh_id", ["articles"] = "article_id", ["cashes"] = "cash_id", ["racks"] = "rack_id", ["price_lists"] = "price_list_id", ["cards"] = "card_id", ["discounts"] = "discount_id", ["methods"] = "method_id", ["blanks"] = "blank_id" };
    static readonly HashSet<string> ItemOwn = new() { "lots", "inv_moves", "stock", "norms", "containers" };

    [Rpc("dir.list")]
    public static object List(Ctx c, Rec a)
    {
        var t = T(a.S("t")); var sel = new List<string> { "t.*" }; var j = ""; int n = 0; foreach (var k in t.Cols.Where(k => k.Ref != "" && k.Title != "")) { var al = "r" + n++; j += $" LEFT JOIN {k.Ref} {al} ON {al}.id=t.{k.Name}"; sel.Add($"{al}.name \"{k.Name}~\""); }
        var w = new List<string>(); var p = new List<object?>(); if (a.B("active") && t["active"] != null) w.Add("t.active=1"); if (a.S("q") != "") { var tx = t.Cols.Where(k => k.Type is "T" or "X" && k.Title != "").Select(k => $"t.\"{k.Name}\" LIKE ?").ToList(); w.Add("(" + string.Join(" OR ", tx) + ")"); foreach (var _ in tx) p.Add("%" + a.S("q") + "%"); } if (a.L("id") > 0) { w.Add("t.id=?"); p.Add(a.L("id")); }
        var ord = t.Order == "" ? "t.id" : string.Join(",", t.Order.Split(',').Select(o => "t." + o.Trim())); return c.X.Q($"SELECT {string.Join(",", sel)} FROM {t.Name} t{j}{(w.Count > 0 ? " WHERE " + string.Join(" AND ", w) : "")} ORDER BY {ord} LIMIT 20000", p.ToArray());
    }
    /// <summary>Tanlash maydonlari uchun qidiruv.</summary>
    [Rpc("dir.find")]
    public static object Find(Ctx c, Rec a)
    {
        var t = Schema.By[a.S("t")]; if (!t.Dir && t.Name is not ("tests" or "users" or "analyzers")) throw new JohaException("Ruxsat yo'q", "deny"); var q = a.S("q"); string nm = t["name"] != null ? "name" : t.Cols[0].Name; string act = t["active"] != null ? " AND active=1" : ""; string ex = t["code"] != null ? ",code" : t["phone"] != null ? ",phone" : ""; if (a.S("kind") != "" && t["kind"] != null) act += " AND kind=" + a.I("kind");
        if (t.Name == "tests") return c.X.Q("SELECT id,code,name,name_ru,price FROM tests WHERE active=1 AND skey LIKE ? ORDER BY sort LIMIT 60", "%" + Fmt.Key(q) + "%");
        if (t.Name == "doctors") { var k = Fmt.Key(q); return c.X.Q("SELECT id,name,spec,clinic,phone FROM doctors WHERE active=1 ORDER BY name").Where(r => k == "" || Fmt.Key(r.S("name") + " " + r.S("clinic")).Contains(k) || (Fmt.Phone(q).Length > 3 && r.S("phone").Contains(Fmt.Phone(q)))).Take(60).ToList(); }
        var fk = Fmt.Key(q); return c.X.Q($"SELECT id,{nm} name{ex} FROM {t.Name} WHERE 1=1{act} ORDER BY {nm} LIMIT 6000").Where(r => fk == "" || Fmt.Key(r.S("name") + " " + r.S("code")).Contains(fk)).Take(80).ToList();
    }
    [Rpc("dir.save", "", true, Topics = "dirs")]
    public static object Save(Ctx c, Rec a)
    {
        var t = T(a.S("t")); c.Need(t.Perm); var r = a.R("r") ?? new Rec(); var o = new Rec(); long id = r.L("id"); var old = id > 0 ? c.X.Must(t.Name, id) : null;
        foreach (var k in t.Cols)
        {
            if (!r.ContainsKey(k.Name)) { if (old == null && k.Name == "at") o["at"] = c.Now; continue; } var v = r[k.Name]; if (k.Req && Val.S(v).Trim() == "") throw new JohaException($"«{k.Title}» maydonini to'ldiring"); if (v is string s) v = s.Trim();
            if (k.Type is "N" or "M" or "I" && v is string z && z != "" && Val.D(z) == null) throw new JohaException($"«{k.Title}»: raqam kiriting"); if (k.Type == "D" && v is string ds) v = Dt.ParseYmd(ds); if (k.Type == "E" && k.Opt.Count > 0 && Val.S(v) != "" && k.Opt.All(q => q.v != Val.S(v))) throw new JohaException($"«{k.Title}»: noto'g'ri qiymat"); o[k.Name] = v is List<object?> ? J.Str(v) : v;
        }
        Check(c, t, o, id); if (old == null) { if (t["active"] != null && !o.ContainsKey("active")) o["active"] = 1; id = c.X.Ins(t.Name, o); c.Audit(t.Name, id, "new", o); } else { var d = SysApi.Diff(old, o); if (d.Count > 0) { c.X.Upd(t.Name, id, o); c.Audit(t.Name, id, "edit", d); } } Cat.Drop(); return id;
    }
    static void Check(Ctx c, Tbl t, Rec o, long id)
    {
        if (t.Name == "test_groups" && o.L("parent_id") is var g and > 0) { var seen = new HashSet<long> { id }; while (g > 0) { if (!seen.Add(g)) throw new JohaException("Guruh o'zining ichiga joylanmaydi"); g = c.X.L("SELECT parent_id FROM test_groups WHERE id=?", g); } }
        if (t.Name == "price_lists" && o.L("base_id") == id && id > 0) throw new JohaException("Narx turi o'ziga asoslanmaydi");
        if (t.Name == "racks" && (o.I("rows") is < 1 or > 30 || o.I("cols") is < 1 or > 30)) throw new JohaException("Qator va ustun 1 dan 30 gacha bo'lsin");
        if (t.Name is "numerators" && !o.S("format", "{n}").Contains("{n")) throw new JohaException("Formatda {n} bo'lishi shart"); if (t.Name == "tube_moves" && o.L("qty") == 0) throw new JohaException("Sonini kiriting");
        if (t.Name == "cards" && c.X.L("SELECT COUNT(*) FROM cards WHERE no=? AND id<>?", o.S("no"), id) > 0) throw new JohaException("Bu raqamli karta bor");
    }
    [Rpc("dir.del", "", true, Topics = "dirs")]
    public static object Del(Ctx c, Rec a)
    {
        var t = T(a.S("t")); c.Need(t.Perm); long id = a.L("id"); var old = c.X.Must(t.Name, id); if (t.Name == "numerators") throw new JohaException("Raqamlagichni o'chirib bo'lmaydi, formatini o'zgartiring"); long used = 0;
        foreach (var q in Schema.All) foreach (var k in q.Cols) if (k.Ref == t.Name || (RefCol.TryGetValue(t.Name, out var rc) && k.Name == rc && k.Ref == "" && (rc != "item_id" || ItemOwn.Contains(q.Name)) && !(rc == "item_id" && q.Name == "containers"))) used += c.X.L($"SELECT COUNT(*) FROM {q.Name} WHERE \"{k.Name}\"=?", id);
        if (used > 0) { if (t["active"] == null) throw new JohaException($"Bu yozuv {used} joyda ishlatilgan, o'chirib bo'lmaydi"); c.X.X($"UPDATE {t.Name} SET active=0 WHERE id=?", id); c.Audit(t.Name, id, "off"); Cat.Drop(); return "off"; }
        c.X.X($"DELETE FROM {t.Name} WHERE id=?", id); c.Audit(t.Name, id, "del", old); Cat.Drop(); return "del";
    }

    // ---- tahlillar katalogi ----
    [Rpc("test.list")] public static object Tests(Ctx c, Rec a) => c.X.Q("SELECT t.id,t.code,t.name,t.name_ru,t.name_en,t.group_id,g.name grp,t.dept_id,d.name dept,d.color,t.container_id,k.name cont,k.color ccolor,t.price,t.tat,t.kind,t.restricted,t.active,t.min_vol,t.sort,t.skey,t.outsource_id,(SELECT COUNT(*) FROM params p WHERE p.test_id=t.id AND p.active=1 AND p.type<>'h') np,(SELECT p.unit FROM params p WHERE p.test_id=t.id AND p.active=1 AND p.type<>'h' ORDER BY p.sort LIMIT 1) unit1,(SELECT rm.name FROM rooms rm WHERE rm.id=t.room_id) room,COALESCE(u.n,0) uses FROM tests t LEFT JOIN (SELECT test_id,COUNT(*) n FROM order_items WHERE id>(SELECT MAX(id) FROM order_items)-4000 GROUP BY test_id) u ON u.test_id=t.id LEFT JOIN test_groups g ON g.id=t.group_id LEFT JOIN departments d ON d.id=t.dept_id LEFT JOIN containers k ON k.id=t.container_id" + (a.B("all") ? "" : " WHERE t.active=1") + " ORDER BY t.sort,t.id");
    [Rpc("test.get")] public static object Test(Ctx c, Rec a) { var t = c.X.Must("tests", a.L("id"), "Tahlil"); var ps = c.X.Q("SELECT * FROM params WHERE test_id=? AND active=1 ORDER BY sort,id", a.L("id")); foreach (var p in ps) { p["refs"] = c.X.Q("SELECT * FROM refs WHERE param_id=? ORDER BY id", p.L("id")); p["medians"] = string.Join("\n", c.X.Q("SELECT week,val FROM medians WHERE param_id=? ORDER BY week", p.L("id")).Select(m => $"{m.L("week")} = {Fmt.Num(m.D("val"))}")); p["choices"] = p.S("choices") == "" ? null : J.Any(p.S("choices")); } t["params"] = ps; t["norms"] = c.X.Q("SELECT n.id,n.item_id,i.name item,i.unit,n.qty,n.per_run FROM norms n JOIN inv_items i ON i.id=n.item_id WHERE n.test_id=?", a.L("id")); return t; }
    [Rpc("test.save", "dir.catalog", true, Topics = "dirs tests")]
    public static object TestSave(Ctx c, Rec a)
    {
        var x = c.X; long id = a.L("id"); if (a.S("name").Trim() == "" || a.S("code").Trim() == "") throw new JohaException("Tahlil kodi va nomini kiriting"); if (x.L("SELECT COUNT(*) FROM tests WHERE code=? AND id<>?", a.S("code").Trim(), id) > 0) throw new JohaException("Bu kodli tahlil bor: " + a.S("code")); if (a.L("dept_id") == 0) throw new JohaException("Bo'limni tanlang"); if (a.I("kind") != 1 && a.Rs("params").Count == 0) throw new JohaException("Kamida bitta ko'rsatkich qo'shing");
        var old = id > 0 ? x.Must("tests", id) : null; var r = new Rec(a); foreach (var k in new[] { "params", "norms" }) r.Remove(k); r["code"] = a.S("code").Trim(); r["skey"] = Fmt.Key(a.S("code") + " " + a.S("name") + " " + a.S("name_ru") + " " + a.S("name_en")); id = x.Save("tests", r); var keep = new List<long>(); int n = 0; var codes = a.Rs("params").Select(p => p.S("code")).Where(s => s != "").ToList(); if (codes.Distinct().Count() != codes.Count) throw new JohaException("Ko'rsatkich kodlari takrorlanmasin");
        foreach (var p in a.Rs("params"))
        {
            if (p.S("formula") != "") { try { Formula.Run(p.S("formula"), _ => 1); } catch (JohaException e) { throw new JohaException($"«{p.S("name")}»: {e.Message}"); } } var q = new Rec(p); q.Remove("refs"); q.Remove("medians"); q["test_id"] = id; q["sort"] = ++n; q["active"] = 1; q["choices"] = p["choices"] is string s ? (s.Trim() == "" ? null : J.Str(s.Split('\n', ';').Select(v => v.Trim()).Where(v => v != "").ToList())) : p["choices"] == null ? null : J.Str(p["choices"]);
            var pid = x.Save("params", q); keep.Add(pid); if (p.ContainsKey("medians")) { x.X("DELETE FROM medians WHERE param_id=?", pid); foreach (var l in p.S("medians").Split('\n')) { var z = l.Split('='); if (z.Length != 2) { if (l.Trim() != "") throw new JohaException($"«{p.S("name")}»: medianani «hafta = qiymat» ko'rinishida yozing"); continue; } if (Val.D(z[0]) is not { } wk || Val.D(z[1]) is not { } mv || wk < 1 || wk > 45 || mv <= 0) throw new JohaException($"«{p.S("name")}»: mediana noto'g'ri: {l.Trim()}"); x.Ins("medians", Rec.Of("param_id", pid, "week", (long)wk, "val", mv)); } } x.X("DELETE FROM refs WHERE param_id=?", pid); foreach (var f in p.Rs("refs")) { f.Remove("id"); f["param_id"] = pid; if (f.Dn("lo") is { } lo && f.Dn("hi") is { } hi && lo > hi) throw new JohaException($"«{p.S("name")}»: me'yor quyi chegarasi yuqorisidan katta"); x.Ins("refs", f); }
        }
        x.X($"UPDATE params SET active=0 WHERE test_id=? AND id NOT IN {Cx.In(keep)}", id); x.X("DELETE FROM norms WHERE test_id=?", id); foreach (var q in a.Rs("norms")) if (q.L("item_id") > 0 && q.D("qty") > 0) x.Ins("norms", Rec.Of("test_id", id, "item_id", q.L("item_id"), "qty", q["qty"], "per_run", q.B("per_run")));
        c.Audit("tests", id, old == null ? "new" : "edit", Rec.Of("test", old == null ? r.S("name") : SysApi.Diff(old, r), "params", a.Rs("params").Select(p => (object?)(p.S("code") + ": " + string.Join("; ", p.Rs("refs").Select(f => Lab.RefText(f))))).ToList())); Cat.Drop(); return id;
    }
    [Rpc("test.group", "dir.catalog", true, Topics = "dirs tests")] public static object ToGroup(Ctx c, Rec a) { c.X.Must("test_groups", a.L("group"), "Guruh"); var ids = a.Ids("ids"); if (a.L("dept") > 0) c.X.X("UPDATE tests SET group_id=?,dept_id=? WHERE id IN " + Cx.In(ids), a.L("group"), a.L("dept")); else c.X.X("UPDATE tests SET group_id=? WHERE id IN " + Cx.In(ids), a.L("group")); foreach (var i in ids) c.Audit("tests", i, "group", a.L("group")); Cat.Drop(); return ids.Count; }
    [Rpc("test.del", "dir.catalog", true, Topics = "dirs tests")] public static object TestDel(Ctx c, Rec a) { long id = a.L("id"); if (c.X.L("SELECT COUNT(*) FROM order_items WHERE test_id=?", id) > 0) { c.X.X("UPDATE tests SET active=0 WHERE id=?", id); c.Audit("tests", id, "off"); Cat.Drop(); return "off"; } c.X.X("DELETE FROM refs WHERE param_id IN(SELECT id FROM params WHERE test_id=?)", id); c.X.X("DELETE FROM params WHERE test_id=?", id); c.X.X("DELETE FROM tests WHERE id=?", id); c.Audit("tests", id, "del"); Cat.Drop(); return "del"; }
    [Rpc("param.codes")] public static object Codes(Ctx c, Rec a) => c.X.Q("SELECT p.code,MIN(p.name) name,MIN(p.unit) unit,COUNT(*) n FROM params p JOIN tests t ON t.id=p.test_id WHERE p.active=1 AND t.active=1 AND p.code<>'' AND p.type<>'h' GROUP BY p.code ORDER BY p.code");

    // ---- narx ----
    public static long Price(Cx x, long list, Rec test) { double k = 1; int guard = 0; long round = 0; while (list > 0 && guard++ < 6) { if (x.V("SELECT price FROM prices WHERE list_id=? AND test_id=?", list, test.L("id")) is { } p) return R(Val.L(p) * k, round); var l = x.Get("price_lists", list); if (l == null || (l.L("from") > 0 && l.L("from") > Dt.Ymd(DateTime.Today))) break; k *= l.D("coef", 100) / 100; if (round == 0) round = l.L("round"); list = l.L("base_id"); } return R(test.L("price") * k, round); static long R(double v, long r) => r > 1 ? (long)Math.Round(v / r) * r : (long)Math.Round(v); }
    [Rpc("price.list")] public static object Prices(Ctx c, Rec a) { var cat = Cat.Get(c.X); var own = c.X.Q("SELECT test_id,price FROM prices WHERE list_id=?", a.L("list")).ToDictionary(r => r.L("test_id"), r => r["price"]); return c.X.Q("SELECT t.id,t.code,t.name,g.name grp,t.price base,t.cost FROM tests t LEFT JOIN test_groups g ON g.id=t.group_id WHERE t.active=1 ORDER BY t.sort").Select(r => { r["own"] = own.GetValueOrDefault(r.L("id")); r["price"] = Price(c.X, a.L("list"), cat.Tests[r.L("id")]); return r; }).ToList(); }
    [Rpc("price.put", "dir.prices", true, Topics = "dirs tests")] public static object PricePut(Ctx c, Rec a) { long list = a.L("list"); foreach (var r in a.Rs("rows")) { long id = r.L("id"); if (list <= 1) { c.X.X("UPDATE tests SET price=? WHERE id=?", r.L("price"), id); } else if (Val.S(r["price"]) == "") c.X.X("DELETE FROM prices WHERE list_id=? AND test_id=?", list, id); else c.X.X("INSERT INTO prices(list_id,test_id,price) VALUES(?,?,?) ON CONFLICT(list_id,test_id) DO UPDATE SET price=excluded.price", list, id, r.L("price")); c.Audit("prices", id, "price", Rec.Of("list", list, "price", r["price"])); } Cat.Drop(); return true; }
    [Rpc("price.shift", "dir.prices", true, Topics = "dirs tests")] public static object PriceShift(Ctx c, Rec a) { double k = 1 + a.D("pct") / 100; long rd = Math.Max(1, a.L("round", 1000)); var w = a.L("group_id") > 0 ? " AND group_id=" + a.L("group_id") : ""; int n = c.X.X($"UPDATE tests SET price=CAST(ROUND(price*?/{rd}.0) AS INTEGER)*{rd} WHERE active=1 AND price>0{w}", k); c.Audit("prices", 0, "shift", a); Cat.Drop(); return n; }

    // ---- blank va yorliq dizayni ----
    [Rpc("blank.list")] public static object Blanks(Ctx c, Rec a) => c.X.Q("SELECT * FROM blanks WHERE active=1 ORDER BY kind,is_def DESC,name");
    [Rpc("blank.save", "dir.blanks", true, Topics = "dirs")] public static object BlankSave(Ctx c, Rec a) { long id = a.L("id"); var old = id > 0 ? c.X.Must("blanks", id) : null; int ver = (old?.I("ver") ?? 0) + 1; if (old != null) c.X.Ins("blank_vers", Rec.Of("blank_id", id, "ver", old.I("ver"), "layout", old.S("layout"), "by", c.Uid, "at", c.Now)); id = c.X.Save("blanks", Rec.Of("id", id, "name", a.S("name", "Blank"), "kind", a.I("kind"), "layout", a["layout"] is Rec l ? l.Json() : a.S("layout"), "ver", ver, "active", 1, "is_def", a.B("is_def"))); if (a.B("is_def")) c.X.X("UPDATE blanks SET is_def=0 WHERE kind=? AND id<>?", a.I("kind"), id); c.Audit("blanks", id, "save", ver); return id; }
    [Rpc("blank.vers")] public static object BlankVers(Ctx c, Rec a) => c.X.Q("SELECT v.id,v.ver,v.at,v.layout,u.name who FROM blank_vers v LEFT JOIN users u ON u.id=v.by WHERE v.blank_id=? ORDER BY v.ver DESC", a.L("id"));
    [Rpc("blank.del", "dir.blanks", true, Topics = "dirs")] public static object BlankDel(Ctx c, Rec a) { if (c.X.Must("blanks", a.L("id")).B("is_def")) throw new JohaException("Asosiy shablonni o'chirib bo'lmaydi"); c.X.X("UPDATE blanks SET active=0 WHERE id=?", a.L("id")); c.X.X("UPDATE tests SET blank_id=NULL WHERE blank_id=?", a.L("id")); c.Audit("blanks", a.L("id"), "off"); return true; }

    /// <summary>CSV dan talqin chegaralarini yuklash (EUCAST yoki CLSI jadvali laboratoriya tomonidan tayyorlanadi).</summary>
    [Rpc("bp.import", "dir.micro", true, Topics = "dirs")]
    public static object BpImport(Ctx c, Rec a) { int n = 0; if (a.B("replace") && a.S("std") != "") c.X.X("DELETE FROM breakpoints WHERE std=?", a.S("std")); foreach (var line in a.S("csv").Split('\n').Skip(1)) { var f = line.Trim('\r').Split(';', '\t'); if (f.Length < 6 || f[1].Trim() == "") continue; string G(int i) => i < f.Length ? f[i].Trim() : ""; c.X.Ins("breakpoints", Rec.Of("std", G(0) == "" ? a.S("std") : G(0), "grp", G(1), "abx", G(2).ToUpperInvariant(), "mic_s", Val.D(G(3)), "mic_r", Val.D(G(4)), "zone_s", Val.D(G(5)), "zone_r", Val.D(G(6)), "disk", G(7), "site", G(8), "note", G(9), "active", 1)); n++; } if (n == 0) throw new JohaException("Fayldan qator o'qilmadi. Ustunlar: standart;organizm yoki guruh;antibiotik kodi;MIC S;MIC R;zona S;zona R;disk;material;izoh"); c.Audit("breakpoints", 0, "import", n); return n; }
}
