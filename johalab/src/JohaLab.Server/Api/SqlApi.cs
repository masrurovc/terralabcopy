using Microsoft.Data.Sqlite;
using SQLitePCL;
using System.Diagnostics;
using System.Text.RegularExpressions;
namespace JohaLab.Server;

/// <summary>Administrator yozgan SQL uchun yopiq muhit: faqat o'qiydi, maxfiy ustunlarni ko'rmaydi, vaqti va hajmi cheklangan.</summary>
public static class SqlBox
{
    static readonly HashSet<string> NoTable = new(StringComparer.OrdinalIgnoreCase) { "settings", "api_keys", "links", "link_log", "audit", "sqlite_master", "sqlite_schema", "sqlite_temp_master", "repl_log", "repl_state", "sqls", "saved", "outbox" };
    static readonly HashSet<string> NoCol = new(StringComparer.OrdinalIgnoreCase) { "users.hash", "users.salt", "users.fails", "users.locked", "users.must", "users.prefs", "users.extra", "users.deny", "users.pass_at", "users.sign", "analyzers.opts", "fiscals.raw", "epays.pay_id" };
    static readonly HashSet<string> NoFn = new(StringComparer.OrdinalIgnoreCase) { "load_extension", "readfile", "writefile", "edit", "fts3_tokenizer", "randomblob", "zeroblob" };
    [ThreadStatic] static string? denied;
    static int Auth(object? u, int act, utf8z p0, utf8z p1, utf8z db, utf8z trg)
    {
        const int SELECT = 21, READ = 20, FUNCTION = 31, RECURSIVE = 33; if (act is SELECT or RECURSIVE) return raw.SQLITE_OK; if (act == FUNCTION) { var f = p1.utf8_to_string() ?? ""; if (!NoFn.Contains(f)) return raw.SQLITE_OK; denied = f + "() funksiyasi yopiq"; return raw.SQLITE_DENY; }
        if (act == READ) { var t = p0.utf8_to_string() ?? ""; var c = p1.utf8_to_string() ?? ""; if (!NoTable.Contains(t) && !NoCol.Contains(t + "." + c)) return raw.SQLITE_OK; denied = NoTable.Contains(t) ? $"«{t}» jadvali yopiq" : $"«{t}.{c}» maydoni yopiq"; return raw.SQLITE_DENY; }
        denied = "Faqat SELECT ruxsat etilgan, ma'lumotni o'zgartirib bo'lmaydi"; return raw.SQLITE_DENY;
    }
    static readonly strdelegate_authorizer auth = Auth; delegate int strdelegate_authorizer(object? u, int act, utf8z p0, utf8z p1, utf8z db, utf8z trg);
    /// <summary>{nom} parametrlari qiymat sifatida bog'lanadi, matnga qo'shilmaydi. Shuning uchun kiritilgan qiymat SQL ga aylana olmaydi.</summary>
    public static (List<string> cols, List<Rec> rows, long ms, bool more) Run(Db db, string sql, Rec par, int limit = 5000, int timeout = 15000)
    {
        sql = sql.Trim().TrimEnd(';').Trim(); if (sql == "") throw new JohaException("SQL matni bo'sh"); if (sql.Length > 20000) throw new JohaException("SQL matni juda uzun"); if (Regex.Replace(sql, @"'(?:[^']|'')*'|--[^\n]*|/\*.*?\*/", "", RegexOptions.Singleline).Contains(';')) throw new JohaException("Bitta SELECT yozing, «;» bilan ikkinchi buyruq qo'shib bo'lmaydi"); using var c = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = db.Path, Mode = SqliteOpenMode.ReadWrite, Pooling = false, DefaultTimeout = 30 }.ToString()); c.Open(); using (var p = c.CreateCommand()) { p.CommandText = "PRAGMA busy_timeout=5000; PRAGMA cache_size=-8000; PRAGMA temp_store=MEMORY; PRAGMA query_only=1; PRAGMA trusted_schema=0;"; p.ExecuteNonQuery(); }
        var names = new List<string>(); var q = Regex.Replace(sql, @"'(?:[^']|'')*'|\{([a-z_][a-z0-9_]*)\}", m => { if (!m.Groups[1].Success) return m.Value; var k = m.Groups[1].Value; if (!par.ContainsKey(k)) throw new JohaException($"{{{k}}} parametri berilmagan"); if (!names.Contains(k)) names.Add(k); return "$" + k; }, RegexOptions.IgnoreCase);
        var sw = Stopwatch.StartNew(); denied = null; raw.sqlite3_set_authorizer(c.Handle, (u, a, p0, p1, d, t) => auth(u, a, p0, p1, d, t), null!); raw.sqlite3_progress_handler(c.Handle, 20000, _ => sw.ElapsedMilliseconds > timeout ? 1 : 0, null!);
        try
        {
            using var cmd = c.CreateCommand(); cmd.CommandText = q; foreach (var n in names) cmd.Parameters.AddWithValue("$" + n, par[n] switch { null => DBNull.Value, bool b => b ? 1L : 0L, decimal m => (double)m, string or long or int or double => par[n]!, _ => Val.S(par[n]) }); using var r = cmd.ExecuteReader(); if (r.FieldCount == 0) throw new JohaException("So'rov natija qaytarmaydi. SELECT bilan boshlang."); var cols = new List<string>(); for (int i = 0; i < r.FieldCount; i++) { var n = r.GetName(i); while (cols.Contains(n)) n += "_"; cols.Add(n); } if (cols.Count > 60) throw new JohaException("Ustunlar 60 tadan ko'p bo'lmasin"); var L = new List<Rec>(); long size = 0; bool more = false;
            while (r.Read()) { if (L.Count >= limit) { more = true; break; } var o = new Rec(); for (int i = 0; i < cols.Count; i++) { var v = r.GetValue(i); o[cols[i]] = v switch { DBNull => null, byte[] => "(fayl)", string { Length: > 4000 } s => s[..4000] + "…", _ => v }; if (v is string z) size += z.Length; } L.Add(o); if (size > 30_000_000) { more = true; break; } }
            return (cols, L, sw.ElapsedMilliseconds, more);
        }
        catch (SqliteException e) { throw new JohaException(denied ?? (sw.ElapsedMilliseconds > timeout ? $"So'rov {timeout / 1000} soniyada tugamadi. Davrni qisqartiring yoki shart qo'shing." : "SQL xatosi: " + Clean(e.Message))); }
        finally { raw.sqlite3_set_authorizer(c.Handle, (delegate_authorizer)null!, null!); raw.sqlite3_progress_handler(c.Handle, 0, null!, null!); }
    }
    static string Clean(string m) => Regex.Match(m, @"'(.*)'\.?$", RegexOptions.Singleline) is { Success: true } k ? k.Groups[1].Value : m;
}

/// <summary>Qo'shimcha ustun, shart va so'rovlar: administrator SQL da yozadi, lavozimlarga ochadi, xodim tayyorini ishlatadi.</summary>
public static class SqlApi
{
    /// <summary>Ustun va shart qaysi jadvalda ko'rinishi, qaysi qisqa nomlar tayyor turishi.</summary>
    public static readonly Dictionary<string, (string title, string key, string from)> Places = new()
    {
        ["ord"] = ("Buyurtmalar", "o.id", "orders o JOIN patients p ON p.id=o.patient_id"), ["res"] = ("Natija kiritish", "i.id", "order_items i JOIN orders o ON o.id=i.order_id JOIN patients p ON p.id=o.patient_id JOIN tests t ON t.id=i.test_id LEFT JOIN samples s ON s.id=i.sample_id"),
        ["smp"] = ("Namunalar", "s.id", "samples s JOIN orders o ON o.id=s.order_id JOIN patients p ON p.id=o.patient_id"), ["pat"] = ("Bemorlar", "p.id", "patients p")
    };
    static Rec Base(Ctx c) => Rec.Of("now", c.Now, "today", Dt.DayStart(DateTime.Today), "today_ymd", Dt.Ymd(DateTime.Today), "user", c.Uid, "branch", c.U.AllBranches ? 0 : c.U.Branch);
    static bool Mine(Ctx c, Rec d) => c.Can("sys.sql") || d.Arr("roles").Select(v => Val.L(v)).Contains(c.X.L("SELECT role_id FROM users WHERE id=?", c.Uid));
    /// <summary>Shu xodimga ochilgan ustun, shart va so'rovlar. SQL matni mijozga yuborilmaydi.</summary>
    public static List<Rec> For(Ctx c) => c.X.Q("SELECT id,kind,name,place,params,roles,w,fmt,note,grp FROM sqls WHERE active=1 ORDER BY grp,sort,name").Where(d => Mine(c, Norm(d))).Select(d => { d.Remove("roles"); return d; }).ToList();
    /// <summary>Tayyor ro'yxatga shart qo'llaydi va qo'shimcha ustunlarni to'ldiradi.</summary>
    public static List<Rec> Apply(Ctx c, Rec a, string place, List<Rec> L)
    {
        if (L.Count == 0 || a.L("cond") == 0 && !a.B("xcols")) return L; var pl = Places[place]; string In(IEnumerable<Rec> q) => Cx.In(q.Select(r => r.L("id"))); if (a.L("cond") > 0) { var d = Def(c, a.L("cond"), "cond", place); var ok = SqlBox.Run(c.S.Db, $"SELECT {pl.key} k FROM {pl.from} WHERE {pl.key} IN {In(L)} AND (\n{d.S("sql")}\n)", Base(c), 50000).rows.Select(r => r.L("k")).ToHashSet(); L = L.Where(r => ok.Contains(r.L("id"))).ToList(); }
        if (a.B("xcols") && L.Count > 0) foreach (var d in c.X.Q("SELECT id,name,sql,roles FROM sqls WHERE kind='col' AND active=1 AND place=?", place)) { Norm(d); if (!Mine(c, d)) continue; var k = "x" + d.L("id"); try { var v = new Dictionary<long, object?>(); foreach (var r in SqlBox.Run(c.S.Db, $"SELECT {pl.key} k,(\n{d.S("sql")}\n) v FROM {pl.from} WHERE {pl.key} IN {In(L)}", Base(c), 50000, 6000).rows) v[r.L("k")] = r["v"]; foreach (var r in L) r[k] = r.B("restricted") && !c.Can("res.restricted") ? null : v.GetValueOrDefault(r.L("id")); } catch (JohaException e) { c.S.Log($"Qo'shimcha ustun «{d.S("name")}»: {e.Message}"); foreach (var r in L) r[k] = "xato"; } }
        return L;
    }
    static Rec Def(Ctx c, long id, string kind, string place) { var d = c.X.One("SELECT * FROM sqls WHERE id=? AND kind=? AND active=1", id, kind) ?? throw new JohaException("Bu shart yoki so'rov o'chirilgan"); if (!Mine(c, Norm(d))) throw new JohaException("Bu amal uchun huquqingiz yo'q", "deny"); if (place != "" && d.S("place") != place) throw new JohaException("Bu shart boshqa oyna uchun"); return d; }
    static Rec Norm(Rec d) { foreach (var k in new[] { "roles", "params" }) if (d[k] is null or string) d[k] = J.Any(d.S(k) is { Length: > 0 } s ? s : "[]"); return d; }

    [Rpc("sqls.list", "sys.sql")] public static object List(Ctx c, Rec a) => Rec.Of("rows", c.X.Q("SELECT q.*,u.name who FROM sqls q LEFT JOIN users u ON u.id=q.by ORDER BY q.kind,q.place,q.grp,q.sort,q.name").Select(r => (object?)Norm(r)).ToList(), "roles", c.X.Q("SELECT id,name FROM roles ORDER BY name"), "places", Places.Select(p => (object?)Rec.Of("k", p.Key, "t", p.Value.title, "from", p.Value.from)).ToList(), "tables", Schema.All.Where(t => t.Name is not ("settings" or "api_keys" or "links" or "link_log" or "audit" or "sqls" or "saved" or "outbox")).Select(t => (object?)Rec.Of("t", t.Name, "title", t.Title, "cols", (t.Pk == "" ? new[] { "id" } : Array.Empty<string>()).Concat(t.Cols.Select(q => q.Name)).ToList())).ToList(), "examples", Examples.Select(e => (object?)new Rec(e)).ToList());
    static void Check(Ctx c, Rec a)
    {
        if (a.S("kind") is not ("col" or "cond" or "func")) throw new JohaException("Turini tanlang"); if (a.S("kind") != "func" && !Places.ContainsKey(a.S("place"))) throw new JohaException("Qaysi oyna uchunligini tanlang"); foreach (var p in a.Rs("params")) if (!Regex.IsMatch(p.S("k"), "^[a-z_][a-z0-9_]*$")) throw new JohaException($"Parametr nomi «{p.S("k")}»: faqat kichik lotin harfi, raqam va _"); Test(c, a, 1);
    }
    static (List<string> cols, List<Rec> rows, long ms, bool more) Test(Ctx c, Rec a, int n) { var par = Base(c); foreach (var p in a.Rs("params")) par[p.S("k")] = Conv(p, (a.R("vals") ?? new())[p.S("k")] ?? p["def"]); if (a.S("kind") == "func") return SqlBox.Run(c.S.Db, a.S("sql"), par, n); var pl = Places[a.S("place")]; return SqlBox.Run(c.S.Db, a.S("kind") == "col" ? $"SELECT {pl.key} yozuv,(\n{a.S("sql")}\n) qiymat FROM {pl.from} ORDER BY 1 DESC LIMIT {n}" : $"SELECT {pl.key} yozuv FROM {pl.from} WHERE (\n{a.S("sql")}\n) ORDER BY 1 DESC LIMIT {n}", par, n); }
    /// <summary>Parametr turi: matn, son, sana (kun boshi), sana_oxiri (kun oxiri), tanlov.</summary>
    static object? Conv(Rec p, object? v) { var s = Val.S(v).Trim(); switch (p.S("type")) { case "n": return Val.D(s) is { } d ? d == Math.Floor(d) ? (long)d : d : throw new JohaException($"{p.S("t")}: son kiriting"); case "d" or "d1": { if (s == "") throw new JohaException($"{p.S("t")}: sanani kiriting"); long y = s.Length == 8 && s.All(char.IsDigit) ? Val.L(s) : Dt.ParseYmd(s); if (y == 0 && Regex.Match(s, @"^-?\d{1,4}$") is { Success: true }) y = Dt.Ymd(DateTime.Today.AddDays(int.Parse(s))); if (y == 0) throw new JohaException($"{p.S("t")}: sana noto'g'ri"); var day = new DateTime((int)(y / 10000), (int)(y / 100 % 100), (int)(y % 100)); return Dt.DayStart(p.S("type") == "d1" ? day.AddDays(1) : day); } case "r" or "b": return Val.L(s); default: return s; } }
    [Rpc("sqls.test", "sys.sql")] public static object TestRun(Ctx c, Rec a) { var (cols, rows, ms, more) = Test(c, a, 100); return Rec.Of("cols", cols, "rows", rows, "ms", ms, "more", more); }
    [Rpc("sqls.save", "sys.sql", true, Topics = "sqls")] public static object Save(Ctx c, Rec a) { if (a.S("name").Trim() == "") throw new JohaException("Nomini kiriting"); Check(c, a); var old = a.L("id") > 0 ? c.X.Get("sqls", a.L("id")) : null; a.Remove("vals"); a.Remove("who"); a["by"] = c.Uid; a["at"] = c.Now; var id = c.X.Save("sqls", a); c.Audit("sqls", id, old == null ? "new" : "edit", Rec.Of("name", a.S("name"), "sql", a.S("sql"), "old", old?.S("sql"))); return id; }
    [Rpc("sqls.del", "sys.sql", true, Topics = "sqls")] public static object Del(Ctx c, Rec a) { var d = c.X.Must("sqls", a.L("id"), "So'rov"); c.X.X("DELETE FROM sqls WHERE id=?", d.L("id")); c.Audit("sqls", d.L("id"), "del", Rec.Of("name", d.S("name"), "sql", d.S("sql"))); return true; }
    /// <summary>Xodim tayyor so'rovni parametr bilan ishga tushiradi.</summary>
    [Rpc("sqls.run")]
    public static object Run(Ctx c, Rec a) { var d = Norm(Def(c, a.L("id"), "func", "")); var par = Base(c); var v = a.R("vals") ?? new(); foreach (var p in d.Rs("params")) par[p.S("k")] = Conv(p, v[p.S("k")] ?? p["def"]); var (cols, rows, ms, more) = SqlBox.Run(c.S.Db, d.S("sql"), par, 20000, 40000); var fm = d.S("fmt").Split(',').Select(s => s.Split('=')).Where(s => s.Length == 2).ToDictionary(s => s[0].Trim(), s => s[1].Trim()); return Rec.Of("title", d.S("name"), "cols", cols.Select(k => (object?)Rec.Of("k", k, "t", k.Length > 0 ? char.ToUpper(k[0]) + k[1..].Replace('_', ' ') : k, "f", fm.GetValueOrDefault(k, ""), "w", 140)).ToList(), "rows", rows, "ms", ms, "more", more); }

    static Rec Ex(string kind, string place, string grp, string name, string note, string sql, string fmt = "", params (string k, string t, string type, string def)[] ps) => Rec.Of("kind", kind, "place", place, "grp", grp, "name", name, "note", note, "sql", sql, "fmt", fmt, "w", 120, "params", ps.Select(p => (object?)Rec.Of("k", p.k, "t", p.t, "type", p.type, "def", p.def)).ToList());
    /// <summary>Tayyor namunalar: administrator tanlab, o'ziga moslaydi. Hammasi sinovda tekshiriladi.</summary>
    public static readonly Rec[] Examples =
    {
        Ex("col", "ord", "", "Nechanchi tashrif", "Bemorning shu buyurtmagacha bo'lgan buyurtmalari soni", "SELECT COUNT(*) FROM orders o2 WHERE o2.patient_id=o.patient_id AND o2.at<=o.at AND o2.status<>5", "int"),
        Ex("col", "ord", "", "Oldingi tashrif", "Bemor oldin qachon kelgan", "SELECT MAX(o2.at) FROM orders o2 WHERE o2.patient_id=o.patient_id AND o2.at<o.at AND o2.status<>5", "day"),
        Ex("col", "ord", "", "Namunalar", "Nechta idishdan nechtasi olingan", "SELECT SUM(s.status BETWEEN 1 AND 4)||' / '||COUNT(*) FROM samples s WHERE s.order_id=o.id"),
        Ex("col", "res", "", "Oldingi natija", "Shu tahlilning oldingi natijasi (bitta ko'rsatkichli)", "SELECT COALESCE(r.num,r.txt) FROM orders o2 JOIN order_items i2 ON i2.order_id=o2.id AND i2.test_id=i.test_id AND i2.status IN(6,7) JOIN results r ON r.item_id=i2.id WHERE o2.patient_id=o.patient_id AND o2.at<o.at ORDER BY o2.at DESC LIMIT 1"),
        Ex("col", "res", "", "Namuna yoshi, soat", "Olinganiga necha soat bo'ldi", "ROUND(({now}-s.col_at)/3600.0,1)", "num"),
        Ex("col", "smp", "", "Xavf belgisi", "Bemorda ilgari ijobiy infeksiya natijasi bo'lganmi", "SELECT CASE WHEN COUNT(*)>0 THEN 'ehtiyot' ELSE '' END FROM orders o2 JOIN order_items i2 ON i2.order_id=o2.id JOIN tests t2 ON t2.id=i2.test_id JOIN results r ON r.item_id=i2.id WHERE o2.patient_id=o.patient_id AND LOWER(COALESCE(r.txt,'')) IN('musbat','ijobiy','aniqlandi') AND (t2.code LIKE '%HIV%' OR t2.code LIKE '%HCV%' OR t2.code LIKE '%HBS%')"),
        Ex("col", "pat", "", "Jami to'lagan", "Bemorning hamma to'lovi", "SELECT SUM(o.paid) FROM orders o WHERE o.patient_id=p.id AND o.status<>5", "money"),
        Ex("cond", "ord", "", "Takror kelgan bemorlar", "Oxirgi 30 kunda yana kelganlar", "EXISTS(SELECT 1 FROM orders o2 WHERE o2.patient_id=o.patient_id AND o2.id<>o.id AND o2.status<>5 AND o2.at BETWEEN o.at-2592000 AND o.at)"),
        Ex("cond", "ord", "", "Telefoni yozilmagan", "Natija yuborib bo'lmaydigan buyurtmalar", "COALESCE(p.phone,'')=''"),
        Ex("cond", "res", "", "Bolalar (14 yoshgacha)", "", "o.age_days<14*365.25"),
        Ex("cond", "smp", "", "2 soatdan beri yo'lda", "Olingan, laboratoriyaga yetib kelmagan", "s.status IN(1,2) AND s.col_at<{now}-7200"),
        Ex("cond", "pat", "", "Bugun tug'ilgan kuni", "", "p.dob%10000={today_ymd}%10000"),
        Ex("func", "", "Bemorlar", "Tug'ilgan kunlar", "Davrdagi tug'ilgan kunlar, tabriklash uchun", "SELECT p.last||' '||p.first bemor, p.phone telefon, p.dob%100||'.'||SUBSTR('0'||(p.dob/100%100),-2) kun, CAST(STRFTIME('%Y','now') AS INTEGER)-p.dob/10000 yosh, MAX(o.at) oxirgi_tashrif FROM patients p LEFT JOIN orders o ON o.patient_id=p.id WHERE p.merged_to IS NULL AND p.dob/100%100={oy} AND p.dob%100 BETWEEN {kun1} AND {kun2} GROUP BY p.id ORDER BY p.dob%100, bemor", "oxirgi_tashrif=day", ("oy", "Oy (1–12)", "n", "1"), ("kun1", "Kundan", "n", "1"), ("kun2", "Kungacha", "n", "31")),
        Ex("func", "", "Bemorlar", "Uzoq vaqt kelmaganlar", "Oldin ko'p kelib, keyin to'xtaganlar", "SELECT p.last||' '||p.first bemor, p.phone telefon, COUNT(*) tashriflar, MAX(o.at) oxirgi_tashrif, SUM(o.paid) tolagan FROM patients p JOIN orders o ON o.patient_id=p.id AND o.status<>5 WHERE p.merged_to IS NULL GROUP BY p.id HAVING COUNT(*)>={soni} AND MAX(o.at)<{now}-{kun}*86400 ORDER BY tolagan DESC", "tashriflar=int,oxirgi_tashrif=day,tolagan=money", ("soni", "Kamida necha marta kelgan", "n", "3"), ("kun", "Necha kundan beri yo'q", "n", "180")),
        Ex("func", "", "Natijalar", "Ko'rsatkich chegaradan tashqari bemorlar", "Masalan glyukoza 7 dan yuqori bo'lganlar", "SELECT o.no buyurtma, o.at sana, p.last||' '||p.first bemor, p.phone telefon, r.num natija, q.unit birlik FROM orders o JOIN order_items i ON i.order_id=o.id AND i.status IN(6,7) JOIN results r ON r.item_id=i.id JOIN params q ON q.id=r.param_id JOIN patients p ON p.id=o.patient_id WHERE o.at>={dan} AND o.at<{gacha} AND q.code={kod} AND r.num BETWEEN {past} AND {yuqori} ORDER BY r.num DESC", "sana=dt,natija=num", ("dan", "Sanadan", "d", "-30"), ("gacha", "Sanagacha", "d1", "0"), ("kod", "Ko'rsatkich kodi", "t", "GLU"), ("past", "Eng kam qiymat", "n", "7"), ("yuqori", "Eng ko'p qiymat", "n", "1000")),
        Ex("func", "", "Natijalar", "7 kunda takror topshirilgan tahlillar", "Ortiqcha takrorni ko'rish uchun", "SELECT t.name tahlil, p.last||' '||p.first bemor, o1.at birinchi, o2.at ikkinchi, u.name yozgan FROM order_items i2 JOIN orders o2 ON o2.id=i2.order_id AND o2.at>={dan} AND o2.at<{gacha} AND o2.status<>5 JOIN orders o1 ON o1.patient_id=o2.patient_id AND o1.at<o2.at AND o1.at>o2.at-604800 AND o1.status<>5 JOIN order_items i1 ON i1.order_id=o1.id AND i1.test_id=i2.test_id JOIN tests t ON t.id=i2.test_id JOIN patients p ON p.id=o2.patient_id LEFT JOIN users u ON u.id=o2.by ORDER BY o2.at DESC", "birinchi=dt,ikkinchi=dt", ("dan", "Sanadan", "d", "-30"), ("gacha", "Sanagacha", "d1", "0")),
        Ex("func", "", "Ombor", "Muddati tugayotgan partiyalar", "", "SELECT n.name material, l.lot partiya, l.exp muddat, SUM(q.qty) qoldiq, n.unit birlik FROM stock q JOIN lots l ON l.id=q.lot_id JOIN inv_items n ON n.id=q.item_id WHERE q.qty>0 AND l.exp>0 AND l.exp<=CAST(STRFTIME('%Y%m%d','now','+'||{kun}||' day') AS INTEGER) GROUP BY l.id ORDER BY l.exp", "muddat=ymd,qoldiq=num", ("kun", "Necha kun ichida", "n", "60")),
        Ex("func", "", "Ish hajmi", "Soatlar bo'yicha yuklama", "Qaysi soatda nechta odam keladi", "SELECT STRFTIME('%H',o.at,'unixepoch','localtime')||':00' soat, COUNT(*) buyurtma, SUM((SELECT COUNT(*) FROM order_items i WHERE i.order_id=o.id)) tahlil, ROUND(COUNT(*)*86400.0/({gacha}-{dan}),1) kuniga_ortacha FROM orders o WHERE o.at>={dan} AND o.at<{gacha} AND o.status<>5 AND ({branch}=0 OR o.branch_id={branch}) GROUP BY 1 ORDER BY 1", "buyurtma=int,tahlil=int,kuniga_ortacha=num", ("dan", "Sanadan", "d", "-30"), ("gacha", "Sanagacha", "d1", "0")),
        Ex("func", "", "Hamkorlar", "Shifokorlar va ularning oxirgi yuborishi", "Kim yuborishni to'xtatgan", "SELECT d.name shifokor, d.spec mutaxassislik, d.phone telefon, COUNT(o.id) buyurtmalar, MAX(o.at) oxirgi, CAST(({now}-MAX(o.at))/86400 AS INTEGER) kun_boldi FROM doctors d LEFT JOIN orders o ON o.doctor_id=d.id AND o.status<>5 WHERE d.active=1 GROUP BY d.id HAVING COUNT(o.id)>0 ORDER BY oxirgi", "buyurtmalar=int,oxirgi=day,kun_boldi=int")
    };
}
