using System.Security.Cryptography;
namespace JohaLab.Server;

public static class SysApi
{
    // ---- kirish ----
    [Rpc("auth.me")] public static object Me(Ctx c, Rec a) => c.S.Me(c.U);
    [Rpc("auth.logout", "", true)] public static object Logout(Ctx c, Rec a) { c.S.Sessions.TryRemove(c.U.Token, out _); c.X.X("UPDATE timesheet SET out_at=? WHERE user_id=? AND day=?", c.Now, c.Uid, Dt.Ymd(DateTime.Today)); c.Audit("auth", c.Uid, "logout"); return true; }
    [Rpc("auth.password", "", true)]
    public static object Password(Ctx c, Rec a)
    {
        var u = c.X.Must("users", c.Uid); if (!Server.CheckPass(a.S("old"), u.S("salt"), u.S("hash"))) throw new JohaException("Joriy parol noto'g'ri"); CheckNew(c.X, a.S("pass")); if (Server.CheckPass(a.S("pass"), u.S("salt"), u.S("hash"))) throw new JohaException("Yangi parol eskisidan farq qilsin");
        var (s, h) = Server.HashPass(a.S("pass")); c.X.X("UPDATE users SET salt=?,hash=?,must=0,pass_at=? WHERE id=?", s, h, c.Now, c.Uid); c.U.Must = false; c.U.Soft = 0; c.Audit("users", c.Uid, "password"); return true;
    }
    public static void CheckNew(Cx x, string p) { int min = (int)Val.L(x.Set("password_min", "8")); if (p.Length < min) throw new JohaException($"Parol kamida {min} belgidan iborat bo'lsin"); if (p.All(char.IsDigit) || p.ToLowerInvariant() is "password" or "parol123" or "qwerty123" or "admin123") throw new JohaException("Parol juda oddiy. Harf va raqam aralashtiring."); }
    [Rpc("auth.sign", "", true)] public static object Sign(Ctx c, Rec a) { c.X.X("UPDATE users SET sign=? WHERE id=?", a["img"], c.Uid); Cat.Drop(); c.Audit("users", c.Uid, "sign"); return true; }
    [Rpc("auth.prefs", "", true)] public static object Prefs(Ctx c, Rec a) { c.X.X("UPDATE users SET prefs=? WHERE id=?", a.Json(), c.Uid); return true; }

    /// <summary>Oyna ochilganda bir marta olinadigan ma'lumotnomalar.</summary>
    [Rpc("sys.boot")]
    public static object Boot(Ctx c, Rec a)
    {
        var x = c.X; var pub = new[] { "clinic_name", "clinic_address", "clinic_phone", "clinic_email", "clinic_site", "clinic_license", "currency", "tg_bot", "reg_days", "label_auto", "receipt_auto", "blank_unpaid", "two_step", "session_lock", "receipt_footer", "rcp", "clinic_logo", "tv_text", "price_round" };
        return Rec.Of("standby", J.Any(x.Set("repl_nodes", "[]")), "sqls", SqlApi.For(c), "settings", new Rec(pub.ToDictionary(k => k, k => (object?)x.Set(k))), "branches", x.Q("SELECT id,name,kind,prefix,lab_id,price_list_id FROM branches WHERE active=1 ORDER BY id"), "departments", x.Q("SELECT id,code,name,color,two_step FROM departments WHERE active=1 ORDER BY sort"), "containers", x.Q("SELECT id,code,name,short,color,volume FROM containers ORDER BY sort"),
            "groups", x.Q("SELECT id,name,parent_id FROM test_groups WHERE active=1 ORDER BY sort"), "cats", x.Q("SELECT id,name,name_ru,kind,icon,sort FROM cats WHERE active=1 ORDER BY sort,id"), "rooms", x.Q("SELECT id,name,no,kind,prefix FROM rooms WHERE active=1 ORDER BY sort,id"), "price_lists", x.Q("SELECT id,name,coef FROM price_lists WHERE active=1"), "rejects", x.Q("SELECT id,name FROM reject_reasons WHERE active=1"), "cashes", x.Q("SELECT id,name,kind,branch_id FROM cashes WHERE active=1"), "articles", x.Q("SELECT id,name,kind FROM articles WHERE active=1"), "users", x.Q("SELECT u.id,u.name,r.name role FROM users u LEFT JOIN roles r ON r.id=u.role_id WHERE u.active=1 ORDER BY u.name"),
            "analyzers", x.Q("SELECT id,name,dept_id FROM analyzers WHERE active=1"), "templates", x.Q("SELECT id,kind,name,text,test_id FROM templates"), "discounts", x.Q("SELECT id,name,pct FROM discounts WHERE active=1"), "translations", x.Q("SELECT src,ru,en FROM translations"), "prefs", Rec.Parse(x.S("SELECT prefs FROM users WHERE id=?", c.Uid)), "labels", x.Q("SELECT id,name,layout FROM blanks WHERE kind=1 AND active=1 ORDER BY is_def DESC"), "version", typeof(Server).Assembly.GetName().Version!.ToString(3), "now", c.Now);
    }
    [Rpc("sys.wait")] public static object Wait(Ctx c, Rec a) => new Rec();

    // ---- bosh sahifa ----
    [Rpc("sys.dash")]
    public static object Dash(Ctx c, Rec a)
    {
        var x = c.X; long d0 = Dt.DayStart(DateTime.Today), d1 = d0 + 86400; var r = new Rec(); string br = c.U.AllBranches ? "" : " AND o.branch_id=" + c.U.Branch; var hist = new List<object?>();
        r["orders"] = x.L("SELECT COUNT(*) FROM orders o WHERE at>=? AND at<? AND status<>5" + br, d0, d1); r["yday"] = x.L("SELECT COUNT(*) FROM orders o WHERE at>=? AND at<? AND status<>5" + br, d0 - 86400, c.Now - 86400);
        foreach (var q in x.Q("SELECT i.status s,COUNT(*) n FROM orders o CROSS JOIN order_items i ON i.order_id=o.id WHERE o.at>=? AND o.at<? AND i.status<9 AND i.sample_id IS NOT NULL" + br + " GROUP BY i.status", d0, d1)) r["s" + q.I("s")] = q.L("n");
        r["late"] = x.L("SELECT COUNT(*) FROM order_items i INDEXED BY ix_oi_work CROSS JOIN orders o ON o.id=i.order_id WHERE i.status<6 AND o.status<>5 AND i.sample_id IS NOT NULL AND i.due_at<? AND i.due_at>?" + br, c.Now, c.Now - 14 * 86400); r["crit"] = c.Can("res.view") ? x.L("SELECT COUNT(*) FROM crit_log WHERE status=0") : 0; r["valid"] = x.L("SELECT COUNT(*) FROM order_items INDEXED BY ix_oi_work WHERE status<6 AND status>3"); r["reject"] = x.L("SELECT COUNT(*) FROM samples s INDEXED BY ix_samples_status CROSS JOIN orders o ON o.id=s.order_id WHERE s.status=6 AND s.reject_at>=?" + br, d0);
        if (c.Can("fin.pay") || c.Can("rep.fin")) { r["cash"] = x.L("SELECT COALESCE(SUM(p.amount),0) FROM payments p INDEXED BY ix_payments_at LEFT JOIN orders o ON o.id=p.order_id WHERE p.at>=? AND p.at<? AND p.kind IN(0,1) AND p.method<4" + br, d0, d1); r["debt"] = x.L("SELECT COALESCE(SUM(total-disc-paid),0) FROM orders o WHERE at>=? AND status<>5 AND pay_org=0 AND total-disc>paid" + br, d0 - 30 * 86400); }
        var hh = x.Q("SELECT (at-?)/3600 h,COUNT(*) n FROM orders o WHERE at>=? AND at<? AND status<>5" + br + " GROUP BY 1", d0, d0, d1).ToDictionary(q => q.I("h"), q => q.L("n")); r["hours"] = Enumerable.Range(0, 24).Select(h => (object?)hh.GetValueOrDefault(h)).ToList();
        var dd = x.Q("SELECT (at-?)/86400 d,COUNT(*) n FROM orders o WHERE at>=? AND at<? AND status<>5" + br + " GROUP BY 1", d0 - 13 * 86400, d0 - 13 * 86400, d1).ToDictionary(q => q.I("d"), q => q.L("n")); r["days"] = Enumerable.Range(0, 14).Select(h => (object?)dd.GetValueOrDefault(h)).ToList();
        r["depts"] = x.Q("SELECT d.id,d.name,d.color,SUM(i.status<4) wait,SUM(i.status IN(4,5)) val,SUM(i.status IN(6,7)) done,SUM(i.status<6 AND i.due_at<?) late FROM orders o CROSS JOIN order_items i ON i.order_id=o.id JOIN departments d ON d.id=i.dept_id WHERE o.at>=? AND i.status<8" + br + " GROUP BY d.id ORDER BY d.sort", c.Now, d0 - 2 * 86400);
        r["analyzers"] = c.S.Analyzers.Status(); r["qc"] = x.Q("SELECT t.code,t.name,m.name mat,m.level FROM qc_targets t JOIN qc_mats m ON m.id=t.mat_id WHERE m.active=1 AND (SELECT st FROM qc_runs WHERE target_id=t.id AND off=0 ORDER BY at DESC,id DESC LIMIT 1)=2 LIMIT 20");
        r["exp"] = x.Q("SELECT i.name,l.lot,l.exp,SUM(s.qty) qty,i.unit FROM lots l JOIN stock s ON s.lot_id=l.id JOIN inv_items i ON i.id=l.item_id WHERE l.exp>0 AND l.exp<? AND s.qty>0 GROUP BY l.id ORDER BY l.exp LIMIT 12", Dt.Ymd(DateTime.Today.AddDays(30))); r["tasks"] = x.Q("SELECT t.id,t.text,t.due,u.name from_name FROM tasks t LEFT JOIN users u ON u.id=t.from_id WHERE t.to_id=? AND t.status<2 ORDER BY t.due IS NULL,t.due LIMIT 12", c.Uid); r["notices"] = x.L("SELECT COUNT(*) FROM notices WHERE user_id=? AND read IS NULL", c.Uid); return r;
    }

    // ---- sozlamalar ----
    static readonly string[] Secret = { "tg_token", "smtp_pass", "sms_pass", "sms_token", "backup_pass", "hook_key", "payme_key", "click_secret", "ami_pass", "call_key", "repl_key" };
    [Rpc("set.get", "sys.settings")] public static object SetGet(Ctx c, Rec a) { var r = new Rec(); foreach (var q in c.X.Q("SELECT key,val FROM settings WHERE key NOT LIKE 'seed_%'")) r[q.S("key")] = Secret.Contains(q.S("key")) && q.S("val") != "" ? "••••••" : q["val"]; return r; }
    [Rpc("set.put", "sys.settings", true, Topics = "settings")] public static object SetPut(Ctx c, Rec a) { var ch = new Rec(); foreach (var (k, v) in a) { if (k.StartsWith("seed_") || Val.S(v) == "••••••") continue; var o = c.X.Set(k); if (o == Val.S(v)) continue; c.X.SetPut(k, Val.S(v)); ch[k] = Secret.Contains(k) ? "o'zgardi" : new List<object?> { o.Length > 300 ? "…" : o, Val.S(v).Length > 300 ? "…" : v }; } if (ch.Count > 0) { c.Audit("settings", 0, "edit", ch); c.S.Uncache(); Cat.Drop(); c.X.After.Add(() => c.S.Notifier.Reload()); } return ch.Count; }

    // ---- xodimlar ----
    [Rpc("user.list", "sys.users")] public static object Users(Ctx c, Rec a) { var L = c.X.Q("SELECT u.id,u.login,u.name,u.pos,u.role_id,r.name role,u.branch_id,b.name branch,u.all_branches,u.depts,u.extra,u.deny,u.phone,u.active,u.last,u.must,u.locked,u.sign IS NOT NULL has_sign FROM users u LEFT JOIN roles r ON r.id=u.role_id LEFT JOIN branches b ON b.id=u.branch_id ORDER BY u.active DESC,u.name"); var on = c.S.Sessions.Values.Select(s => s.User).ToHashSet(); foreach (var u in L) u["online"] = on.Contains(u.L("id")); return L; }
    [Rpc("user.save", "sys.users", true, Topics = "users")]
    public static object UserSave(Ctx c, Rec a)
    {
        var x = c.X; long id = a.L("id"); a["login"] = a.S("login").Trim().ToLowerInvariant(); if (a.S("login").Length < 3 || a.S("name") == "") throw new JohaException("Ism va kamida 3 belgili login kiriting"); if (x.L("SELECT COUNT(*) FROM users WHERE login=? AND id<>?", a.S("login"), id) > 0) throw new JohaException("Bu login band");
        var role = x.Must("roles", a.L("role_id"), "Lavozim"); bool iAdmin = x.S("SELECT r.code FROM users u JOIN roles r ON r.id=u.role_id WHERE u.id=?", c.Uid) == "admin"; if (role.S("code") == "admin" && !iAdmin) throw new JohaException("Administrator huquqini faqat administrator beradi", "deny");
        var old = id > 0 ? x.Must("users", id) : null; if (old != null && !iAdmin && x.S("SELECT code FROM roles WHERE id=?", old.L("role_id")) == "admin") throw new JohaException("Administrator profilini faqat administrator o'zgartiradi", "deny"); if (!iAdmin) foreach (var k in a.Arr("extra").Select(Val.S)) if (!c.Can(k)) throw new JohaException("O'zingizda yo'q huquqni bera olmaysiz: " + Perm.Title(k), "deny");
        var r = Rec.Of("login", a.S("login"), "name", a.S("name"), "pos", a.S("pos"), "role_id", a.L("role_id"), "branch_id", a.L("branch_id"), "all_branches", a.B("all_branches"), "depts", J.Str(a.Arr("depts")), "extra", J.Str(a.Arr("extra")), "deny", J.Str(a.Arr("deny")), "phone", a.S("phone"), "ext", a.S("ext"), "active", a.B("active"));
        if (a.S("pass") != "") { CheckNew(x, a.S("pass")); var (s, h) = Server.HashPass(a.S("pass")); r["salt"] = s; r["hash"] = h; r["must"] = id != c.Uid; r["pass_at"] = c.Now; r["locked"] = null; r["fails"] = 0; } else if (id == 0) throw new JohaException("Vaqtinchalik parol kiriting");
        if (id == c.Uid && !a.B("active")) throw new JohaException("O'z profilingizni o'chira olmaysiz"); if (old != null && !a.B("active") && x.L("SELECT COUNT(*) FROM users u JOIN roles r ON r.id=u.role_id WHERE r.code='admin' AND u.active=1 AND u.id<>?", id) == 0) throw new JohaException("Kamida bitta administrator faol qolishi kerak");
        r["id"] = id; id = x.Save("users", r); r.Remove("salt"); r.Remove("hash"); c.Audit("users", id, old == null ? "new" : "edit", old == null ? r : Diff(old, r)); Cat.Drop(); x.After.Add(() => Task.Run(() => c.S.Refresh(id))); return id;
    }
    public static Rec Diff(Rec o, Rec n) { var d = new Rec(); foreach (var (k, v) in n) if (k != "id" && k != "skey" && k != "pkey" && Val.S(o[k]) != Val.S(v)) d[k] = new List<object?> { o[k], v }; return d; }
    [Rpc("user.active", "sys.users", true, Topics = "users")] public static object UserActive(Ctx c, Rec a) { int n = 0; foreach (var id in a.Ids("ids")) { var u = c.X.Must("users", id); var rc = c.X.S("SELECT code FROM roles WHERE id=?", u.L("role_id")); if (id == c.Uid || rc == "admin") continue; if (u.B("active") == a.B("on")) continue; c.X.X("UPDATE users SET active=? WHERE id=?", a.B("on"), id); c.Audit("users", id, a.B("on") ? "on" : "off"); long q = id; c.X.After.Add(() => Task.Run(() => c.S.Refresh(q))); n++; } Cat.Drop(); return n; }
    [Rpc("role.list", "sys.users")] public static object Roles(Ctx c, Rec a) { var L = c.X.Q("SELECT r.*,(SELECT COUNT(*) FROM users u WHERE u.role_id=r.id AND u.active=1) users FROM roles r ORDER BY r.id"); foreach (var r in L) r["perms"] = r.S("code") == "admin" ? Perm.All.ToList() : J.Any(r.S("perms", "[]")); return L; }
    [Rpc("role.save", "sys.users", true, Topics = "users")] public static object RoleSave(Ctx c, Rec a) { var o = a.L("id") > 0 ? c.X.Must("roles", a.L("id")) : null; if (o?.S("code") == "admin") throw new JohaException("Administrator huquqlari o'zgartirilmaydi"); var p = a.Arr("perms").Select(Val.S).Where(Perm.All.Contains).ToList(); foreach (var k in p) if (!c.Can(k)) throw new JohaException("O'zingizda yo'q huquqni bera olmaysiz: " + Perm.Title(k), "deny"); var id = c.X.Save("roles", Rec.Of("id", a.L("id"), "name", a.S("name"), "perms", J.Str(p))); c.Audit("roles", id, "edit", Rec.Of("perms", p)); c.X.After.Add(() => Task.Run(() => c.S.Refresh(0))); return id; }
    [Rpc("sess.list", "sys.users")] public static object Sess(Ctx c, Rec a) => c.S.Sessions.Values.OrderBy(s => s.Name).Select(s => Rec.Of("id", Server.Sha(s.Token)[..12], "name", s.Name, "role", s.RoleName, "host", s.Host, "ip", s.Ip, "start", new DateTimeOffset(s.Start, TimeSpan.Zero).ToUnixTimeSeconds(), "last", new DateTimeOffset(s.Last, TimeSpan.Zero).ToUnixTimeSeconds(), "ver", s.Ver)).ToList();
    [Rpc("sess.kill", "sys.users", true)] public static object Kill(Ctx c, Rec a) { foreach (var s in c.S.Sessions.Values.Where(s => Server.Sha(s.Token)[..12] == a.S("id")).ToList()) { c.S.Sessions.TryRemove(s.Token, out _); c.Audit("auth", s.User, "kill"); } return true; }

    // ---- jurnal ----
    [Rpc("audit.list", "sys.audit")]
    public static object AuditList(Ctx c, Rec a)
    {
        var w = " WHERE a.at>=? AND a.at<?"; var p = new List<object?> { a.L("from"), a.L("to", c.Now + 60) }; if (a.S("ent") != "") { w += " AND a.ent=?"; p.Add(a.S("ent")); } if (a.L("ent_id") > 0) { w += " AND a.ent_id=?"; p.Add(a.L("ent_id")); } if (a.L("by") > 0) { w += " AND a.by=?"; p.Add(a.L("by")); }
        var L = c.X.Q("SELECT a.id,a.at,a.by,u.name who,a.ent,a.ent_id,a.act,a.data FROM audit a LEFT JOIN users u ON u.id=a.by" + w + " ORDER BY a.id DESC LIMIT 2000", p.ToArray()); foreach (var r in L) { r["data"] = Cx.Unpack(r["data"]); if (r.L("by") == 0) r["who"] = "JohaLAB"; } return L;
    }
    [Rpc("audit.of")] public static object AuditOf(Ctx c, Rec a) { c.Need("ord.view|res.view"); var L = c.X.Q("SELECT a.id,a.at,u.name who,a.ent,a.ent_id,a.act,a.data,a.by FROM audit a LEFT JOIN users u ON u.id=a.by WHERE (a.ent='orders' AND a.ent_id=?) OR (a.ent='order_items' AND a.ent_id IN(SELECT id FROM order_items WHERE order_id=?)) OR (a.ent='samples' AND a.ent_id IN(SELECT id FROM samples WHERE order_id=?)) ORDER BY a.id DESC LIMIT 1000", a.L("id"), a.L("id"), a.L("id")); foreach (var r in L) { r["data"] = Cx.Unpack(r["data"]); if (r.L("by") == 0) r["who"] = "JohaLAB"; } return L; }
    [Rpc("audit.verify", "sys.audit")]
    public static object Verify(Ctx c, Rec a) { byte[] prev = new byte[8]; long n = 0, bad = 0, id = 0; while (true) { var L = c.X.Q("SELECT id,at,by,ent,ent_id,act,data,h FROM audit WHERE id>? ORDER BY id LIMIT 5000", id); if (L.Count == 0) break; foreach (var r in L) { var h = Cx.Hash(prev, r.L("at"), r.L("by"), r.S("ent"), r.L("ent_id"), r.S("act"), r["data"] as byte[]); var s = r["h"] as byte[]; if (s == null || !h.AsSpan().SequenceEqual(s)) { bad++; if (bad == 1) id = -r.L("id"); } prev = s ?? h; n++; } if (id < 0) return Rec.Of("n", n, "bad", bad, "first", -id); id = L[^1].L("id"); } return Rec.Of("n", n, "bad", bad); }

    // ---- baza va zaxira ----
    [Rpc("db.info", "sys.backup|sys.settings")]
    public static object DbInfo(Ctx c, Rec a)
    {
        var x = c.X; var f = new FileInfo(c.S.Db.Path); long used = x.L("PRAGMA page_count") * x.L("PRAGMA page_size"), free = x.L("PRAGMA freelist_count") * x.L("PRAGMA page_size"); var d = new DriveInfo(Path.GetPathRoot(Path.GetFullPath(c.S.Dir))!); long first = x.L("SELECT MIN(at) FROM orders"); double days = first > 0 ? Math.Max(1, (c.Now - first) / 86400.0) : 0; long ord = x.L("SELECT COUNT(*) FROM orders"), n30 = x.L("SELECT COUNT(*) FROM orders WHERE at>?", c.Now - 30 * 86400); double per = ord > 200 ? (double)used / ord : 2600, daily = n30 / Math.Max(1, Math.Min(30, days));
        return Rec.Of("path", f.FullName, "size", used, "free_pages", free, "files", DirSize(Path.Combine(c.S.Dir, "fayllar")), "raw", DirSize(Path.Combine(c.S.Dir, "xom")), "backups", DirSize(c.S.Backups.Folder), "disk_free", d.AvailableFreeSpace, "disk_total", d.TotalSize, "orders", ord, "results", x.L("SELECT COUNT(*) FROM results"), "patients", x.L("SELECT COUNT(*) FROM patients"), "audit", x.L("SELECT COUNT(*) FROM audit"), "per_order", per, "per_day", daily, "year", daily * per * 365, "ram", Environment.WorkingSet, "sessions", c.S.Sessions.Count, "started", new DateTimeOffset(c.S.Started).ToUnixTimeSeconds(), "last_backup", x.Set("last_backup"), "list", c.S.Backups.List());
    }
    static long DirSize(string d) => Directory.Exists(d) ? new DirectoryInfo(d).EnumerateFiles("*", SearchOption.AllDirectories).Sum(f => f.Length) : 0;
    [Rpc("db.backup", "sys.backup")] public static object BackupNow(Ctx c, Rec a) => c.S.Backups.Run("qo'lda");
    [Rpc("db.check", "sys.backup")] public static object Check(Ctx c, Rec a) => c.X.S("PRAGMA quick_check(5)");

    // ---- vazifa, xabar, tabel ----
    [Rpc("task.list")] public static object Tasks(Ctx c, Rec a) => c.X.Q("SELECT t.*,f.name from_name,o.name to_name,k.name check_name FROM tasks t LEFT JOIN users f ON f.id=t.from_id LEFT JOIN users o ON o.id=t.to_id LEFT JOIN users k ON k.id=t.check_id WHERE (t.to_id=? OR t.from_id=? OR t.check_id=?) AND (t.status<3 OR t.done>?) ORDER BY t.status,t.due IS NULL,t.due", c.Uid, c.Uid, c.Uid, c.Now - 30 * 86400);
    [Rpc("task.save", "", true, Topics = "tasks")] public static object TaskSave(Ctx c, Rec a) { long id = a.L("id"); if (a.S("text") == "") throw new JohaException("Vazifa matnini yozing"); if (id == 0) { if (a.L("to_id") != c.Uid) c.Need("sys.tasks"); a["at"] = c.Now; a["from_id"] = c.Uid; } else if (c.X.Must("tasks", id).L("from_id") != c.Uid) throw new JohaException("Vazifani faqat bergan kishi o'zgartiradi"); id = c.X.Save("tasks", a); if (a.L("to_id") != c.Uid) Notice(c, a.L("to_id"), "task", "Yangi vazifa: " + a.S("text"), ""); c.Audit("tasks", id, "save", a); return id; }
    [Rpc("task.state", "", true, Topics = "tasks")] public static object TaskState(Ctx c, Rec a) { var t = c.X.Must("tasks", a.L("id")); int s = a.I("status"); if (c.Uid != t.L("to_id") && c.Uid != t.L("from_id") && c.Uid != t.L("check_id")) throw new JohaException("Bu sizning vazifangiz emas", "deny"); if (s == 3 && t.L("check_id") > 0 && c.Uid != t.L("check_id") && c.Uid != t.L("from_id")) s = 2; c.X.X("UPDATE tasks SET status=?,done=? WHERE id=?", s, s >= 2 ? c.Now : null, a.L("id")); c.Audit("tasks", a.L("id"), "state", s); if (s == 2 && t.L("check_id") > 0) Notice(c, t.L("check_id"), "task", "Tekshirish kerak: " + t.S("text"), ""); return s; }
    public static void Notice(Ctx c, long uid, string kind, string text, string link) { if (uid <= 0) return; c.X.Ins("notices", Rec.Of("at", c.Now, "user_id", uid, "kind", kind, "text", text, "link", link)); c.Touch("notices"); }
    public static void NoticePerm(Ctx c, string perm, string kind, string text, string link) { foreach (var u in c.X.Q("SELECT u.id,u.extra,u.deny,r.perms,r.code FROM users u JOIN roles r ON r.id=u.role_id WHERE u.active=1")) if (u.S("code") == "admin" ? kind != "crit" : (u.S("perms").Contains('"' + perm + '"') || u.S("extra").Contains('"' + perm + '"')) && !u.S("deny").Contains('"' + perm + '"')) Notice(c, u.L("id"), kind, text, link); }
    [Rpc("notice.list")] public static object Notices(Ctx c, Rec a) => c.X.Q("SELECT * FROM notices WHERE user_id=? ORDER BY id DESC LIMIT 200", c.Uid);
    [Rpc("notice.read", "", true, Topics = "notices")] public static object NoticeRead(Ctx c, Rec a) => c.X.X("UPDATE notices SET read=? WHERE user_id=? AND read IS NULL", c.Now, c.Uid);
    [Rpc("tabel.list", "sys.timesheet")] public static object Tabel(Ctx c, Rec a) => c.X.Q("SELECT t.*,u.name,u.pos,(t.out_at-t.in_at)/3600.0 hours FROM timesheet t JOIN users u ON u.id=t.user_id WHERE t.day>=? AND t.day<=? ORDER BY t.day DESC,u.name", a.L("d0"), a.L("d1"));
    [Rpc("tabel.save", "sys.users", true)] public static object TabelSave(Ctx c, Rec a) { c.Audit("timesheet", a.L("id"), "edit", a); return c.X.Save("timesheet", a); }

    // ---- fayllar ----
    [Rpc("file.put", "", true)]
    public static object FilePut(Ctx c, Rec a)
    {
        c.Need("ord.edit|ord.new|res.enter|dir.catalog|qc.manage|res.edit"); var b = Convert.FromBase64String(a.S("data")); if (b.Length > 25_000_000) throw new JohaException("Fayl 25 MB dan katta"); var id = Store(c, a.S("ent"), a.L("ent_id"), a.S("name"), b, a.B("print")); c.Audit(a.S("ent"), a.L("ent_id"), "file+", a.S("name")); return id;
    }
    /// <summary>Faylni saqlaydi. Bir xil mazmun diskda bir marta turadi.</summary>
    public static long Store(Ctx c, string ent, long entId, string name, byte[] b, bool print, string k = "")
    {
        var sha = Convert.ToHexString(SHA256.HashData(b)); var p = FilePath(c.S, sha); if (!File.Exists(p)) { Directory.CreateDirectory(Path.GetDirectoryName(p)!); using var f = File.Create(p + ".tmp"); using (var z = new System.IO.Compression.BrotliStream(f, System.IO.Compression.CompressionLevel.Optimal, true)) z.Write(b); f.Close(); File.Move(p + ".tmp", p, true); }
        return c.X.Ins("files", Rec.Of("at", c.Now, "ent", ent, "ent_id", entId, "name", name, "size", b.Length, "sha", sha, "by", c.Uid, "print", print, "k", k));
    }
    public static string FilePath(Server s, string sha) => Path.Combine(s.Dir, "fayllar", sha[..2], sha + ".br");
    public static byte[]? FileRead(Server s, string sha) { var p = FilePath(s, sha); if (!File.Exists(p)) return null; using var z = new System.IO.Compression.BrotliStream(File.OpenRead(p), System.IO.Compression.CompressionMode.Decompress); using var m = new MemoryStream(); z.CopyTo(m); return m.ToArray(); }
    [Rpc("file.list")] public static object FileList(Ctx c, Rec a) => c.X.Q("SELECT f.id,f.at,f.name,f.size,f.print,u.name who FROM files f LEFT JOIN users u ON u.id=f.by WHERE f.ent=? AND f.ent_id=? ORDER BY f.id", a.S("ent"), a.L("ent_id"));
    [Rpc("file.get")] public static object FileGet(Ctx c, Rec a) { var f = c.X.Must("files", a.L("id"), "Fayl"); if (f.S("ent") is "order_items" or "orders") { c.Need("ord.view|res.view"); if (f.S("ent") == "order_items" && !c.Can("res.restricted") && c.X.L("SELECT t.restricted FROM order_items i JOIN tests t ON t.id=i.test_id WHERE i.id=?", f.L("ent_id")) == 1) throw new JohaException("Maxfiy tahlil fayli", "deny"); } return Rec.Of("name", f.S("name"), "data", Convert.ToBase64String(FileRead(c.S, f.S("sha")) ?? throw new JohaException("Fayl diskda topilmadi"))); }
    [Rpc("file.del", "", true)] public static object FileDel(Ctx c, Rec a) { var f = c.X.Must("files", a.L("id"), "Fayl"); if (f.L("by") != c.Uid) c.Need("res.reopen|sys.settings"); c.X.X("DELETE FROM files WHERE id=?", a.L("id")); if (c.X.L("SELECT COUNT(*) FROM files WHERE sha=?", f.S("sha")) == 0) { var p = FilePath(c.S, f.S("sha")); c.X.After.Add(() => { try { File.Delete(p); } catch { } }); } c.Audit(f.S("ent"), f.L("ent_id"), "file-", f.S("name")); return true; }

    [Rpc("saved.list")] public static object Saved(Ctx c, Rec a) => c.X.Q("SELECT * FROM saved WHERE kind=? AND (user_id=? OR user_id=0) ORDER BY name", a.S("kind"), c.Uid);
    [Rpc("saved.put", "", true)] public static object SavedPut(Ctx c, Rec a) { if (a.B("shared")) c.Need("rep.builder"); a["user_id"] = a.B("shared") ? 0 : c.Uid; return c.X.Save("saved", a); }
    [Rpc("saved.del", "", true)] public static object SavedDel(Ctx c, Rec a) => c.X.X("DELETE FROM saved WHERE id=? AND (user_id=? OR user_id=0)", a.L("id"), c.Uid);
    [Rpc("tr.put", "sys.settings", true, Topics = "settings")] public static object TrPut(Ctx c, Rec a) { foreach (var r in a.Rs("rows")) c.X.X("INSERT INTO translations(src,ru,en) VALUES(?,?,?) ON CONFLICT(src) DO UPDATE SET ru=excluded.ru,en=excluded.en", r.S("src"), r.S("ru"), r.S("en")); return true; }
    [Rpc("api.list", "sys.api")] public static object ApiList(Ctx c, Rec a) => c.X.Q("SELECT k.id,k.name,k.tail,k.org_id,o.name org,k.hook,k.scope,k.last,k.active FROM api_keys k LEFT JOIN orgs o ON o.id=k.org_id ORDER BY k.id");
    [Rpc("api.save", "sys.api", true)] public static object ApiSave(Ctx c, Rec a) { string key = ""; if (a.L("id") == 0) { key = "jl_" + Server.NewToken(); a["hash"] = Server.Sha(key); a["tail"] = key[^6..]; a["hook_key"] = Server.NewToken(); } else { a.Remove("hash"); a.Remove("tail"); } var id = c.X.Save("api_keys", a); c.Audit("api_keys", id, "save", Rec.Of("name", a.S("name"), "hook", a.S("hook"), "scope", a.S("scope"))); return Rec.Of("id", id, "key", key, "hook_key", c.X.S("SELECT hook_key FROM api_keys WHERE id=?", id)); }
}
