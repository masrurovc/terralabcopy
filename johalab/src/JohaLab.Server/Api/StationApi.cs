using System.Collections.Concurrent;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
namespace JohaLab.Server;

/// <summary>Kompyuterlar va printerlar. Har ishchi o'rin kirganda o'zini tanitadi va o'rnatilgan printerlarini aytadi.
/// Qaysi qog'oz qaysi printerdan chiqishi qoidalar bilan belgilanadi: hammaga, lavozimga, kompyuterga, xodimga yoki xodimning shu kompyuteriga. Aniqrog'i ustun turadi.</summary>
public static class StationApi
{
    /// <summary>Qog'oz turlari va ularni chiqara oladigan huquq: xodimga faqat o'zi chiqaradigan qog'ozlar ko'rinadi.</summary>
    public static readonly (string k, string t, string note, string perm)[] Kinds =
    {
        ("reg", "Ro'yxat cheki", "Ro'yxatga olinganda: tahlillar va to'lanadigan summa", "ord.new"), ("queue", "Navbat taloni", "Shifokor, UZI va boshqa xonalar navbati", "ord.new|cl.queue"), ("label", "Probirka yorlig'i", "Shtrix-kodli yopishqoq qog'oz", "ord.new|smp.collect|smp.aliquot|cl.er"),
        ("paid", "To'lov cheki", "Kassir pul olganda: «To'landi» va QR kod", "fin.pay"), ("blank", "Natija blanki", "Tasdiqlangan natija, xulosa va epikriz", "res.print|res.view|cl.doctor|cl.diag|cl.inpat|cl.oper"), ("report", "Hisobot va ro'yxatlar", "Jadvallar, dalolatnoma, X va Z hisobot", "")
    };
    static readonly ConcurrentDictionary<string, ConcurrentQueue<Rec>> jobs = new();
    static bool On(Ctx c, string uid) => c.S.Sessions.Values.Any(q => q.Station == uid && (DateTime.UtcNow - q.Last).TotalSeconds < 90);
    static Rec View(Cx x, Rec s) => Rec.Of("id", s["id"], "uid", s["uid"], "name", s.S("name") != "" ? s.S("name") : s.S("host"), "place", s["place"], "cash_id", s["cash_id"], "cash", x.S("SELECT name FROM cashes WHERE id=?", s.L("cash_id")), "printers", Rec.Parse(s.S("printers", "{}")));
    static List<Rec> Rules(Cx x, string w, params object?[] p) => x.Q("SELECT r.id,r.scope,r.ref,r.ref2,r.kind,r.station_id,r.printer,r.mode,r.copies,COALESCE(NULLIF(s.name,''),s.host) station,s.uid,s.printers sp FROM print_rules r LEFT JOIN stations s ON s.id=r.station_id WHERE " + w, p).Select(r => { r["props"] = Rec.Parse(r.S("sp", "{}")).R(r.S("printer")); r.Remove("sp"); return r; }).ToList();
    /// <summary>Shu xodim va shu kompyuterga tegishli qoidalar, aniqrog'i birinchi.</summary>
    static List<Rec> Mine(Ctx c, long st) { long role = c.X.L("SELECT role_id FROM users WHERE id=?", c.Uid); var o = new[] { "mine", "user", "station", "role", "all" }; return Rules(c.X, "(scope='all' OR scope='role' AND ref=? OR scope='station' AND ref=? OR scope='user' AND ref=? OR scope='mine' AND ref=? AND ref2=?)", role, st, c.Uid, c.Uid, st).OrderBy(r => Array.IndexOf(o, r.S("scope"))).ToList(); }

    [Rpc("pc.hello", "", true, Topics = "stations")]
    public static object Hello(Ctx c, Rec a)
    {
        var x = c.X; var uid = a.S("uid"); if (uid.Length is < 8 or > 80 || c.U.Kind != "") return new Rec(); var s = x.One("SELECT * FROM stations WHERE uid=?", uid); var o = Rec.Of("host", a.S("host"), "ip", c.U.Ip, "user", c.U.Name, "ver", a.S("ver"), "last", c.Now, "found", J.Str(a["found"] ?? new List<object?>()));
        if (s == null) { o["uid"] = uid; o["active"] = 1; o["place"] = c.U.RoleCode switch { "reg" or "callop" => "reg", "cash" => "cash", "lab" or "micro" or "doctor" or "head" => "lab", "nurse" or "procnurse" => "smp", "clindoc" or "diag" or "surgeon" or "erdoc" => "doc", _ => "" }; o["printers"] = "{}"; long id = x.Ins("stations", o); s = x.Get("stations", id)!; foreach (var (k, v) in a.R("old") ?? new Rec()) if (Kinds.Any(q => q.k == k) && Val.S(v) != "") x.Ins("print_rules", Rec.Of("scope", "station", "ref", id, "kind", k, "station_id", id, "printer", v, "copies", 1, "by", c.Uid, "at", c.Now)); }
        else x.Upd("stations", s.L("id"), o); c.U.Station = uid; c.U.Cash = s.L("cash_id"); return Conf(c, s);
    }
    static Rec Conf(Ctx c, Rec s) { var v = View(c.X, s); v["rules"] = Mine(c, s.L("id")); v["lock"] = c.X.Set("pr_lock") == "1"; return v; }
    /// <summary>Sozlama o'zgarganda kompyuter o'z qoidalarini qayta oladi.</summary>
    [Rpc("pc.conf")] public static object ConfOf(Ctx c, Rec a) => c.X.One("SELECT * FROM stations WHERE uid=?", c.U.Station) is { } s ? Conf(c, s) : new Rec();
    [Rpc("pc.list")] public static object List(Ctx c, Rec a) => c.X.Q("SELECT * FROM stations WHERE active=1 OR ? ORDER BY active DESC,name,host", c.Can("sys.settings") || c.Can("sys.users")).Select(s => { var v = View(c.X, s); foreach (var k in new[] { "host", "ip", "user", "ver", "last", "note", "active" }) v[k] = s[k]; v["found"] = J.Any(s.S("found", "[]")); v["online"] = On(c, s.S("uid")); v["staff"] = c.X.Ids("SELECT user_id FROM cash_staff WHERE cash_id=?", s.L("cash_id")); return v; }).ToList();
    [Rpc("pc.save", "sys.settings|sys.users", true, Topics = "stations")]
    public static object Save(Ctx c, Rec a)
    {
        var x = c.X; var s = x.Must("stations", a.L("id"), "Kompyuter"); long cash = a.S("place") == "cash" ? a.L("cash_id") : 0; if (a.S("place") == "cash" && cash == 0) throw new JohaException("Kassani tanlang"); x.Upd("stations", s.L("id"), Rec.Of("name", a.S("name").Trim(), "place", a.S("place"), "cash_id", cash, "note", a.S("note"), "active", !a.ContainsKey("active") || a.B("active")));
        if (cash > 0 && a.ContainsKey("staff")) { x.X("DELETE FROM cash_staff WHERE cash_id=?", cash); foreach (var u in a.Ids("staff").Distinct()) x.Ins("cash_staff", Rec.Of("cash_id", cash, "user_id", u)); }
        foreach (var q in c.S.Sessions.Values.Where(q => q.Station == s.S("uid"))) q.Cash = cash; c.Audit("stations", s.L("id"), "edit", Rec.Of("name", a.S("name"), "place", a.S("place"))); return true;
    }
    [Rpc("pc.del", "sys.settings|sys.users", true, Topics = "stations")] public static object Del(Ctx c, Rec a) { c.X.X("DELETE FROM print_rules WHERE station_id=? OR scope='station' AND ref=? OR scope='mine' AND ref2=?", a.L("id"), a.L("id"), a.L("id")); c.X.X("DELETE FROM stations WHERE id=?", a.L("id")); c.Audit("stations", a.L("id"), "del"); return true; }
    /// <summary>Printerning o'z xususiyati: qog'oz eni, yorliq tili, zichligi. Administrator istalganini, xodim o'z kompyuterinikini o'zgartiradi.</summary>
    [Rpc("pc.printer", "", true, Topics = "stations")]
    public static object Prop(Ctx c, Rec a) { var s = a.L("id") > 0 ? c.X.Must("stations", a.L("id"), "Kompyuter") : c.X.One("SELECT * FROM stations WHERE uid=?", c.U.Station) ?? throw new JohaException("Kompyuter ro'yxatda yo'q, dasturga qayta kiring"); if (s.S("uid") != c.U.Station) c.Need("sys.settings|sys.users"); var p = Rec.Parse(s.S("printers", "{}")); p[a.S("printer")] = a.R("props") ?? new Rec(); c.X.X("UPDATE stations SET printers=? WHERE id=?", p.Json(), s.L("id")); c.Audit("stations", s.L("id"), "printer", Rec.Of("printer", a.S("printer"), "props", a["props"])); return true; }

    // ---- qoidalar ----
    [Rpc("pr.kinds")] public static object KindsOf(Ctx c, Rec a) => Kinds.Where(k => a.B("all") && (c.Can("sys.settings") || c.Can("sys.users")) || k.perm == "" || k.perm.Split('|').Any(c.Can)).Select(k => (object?)Rec.Of("k", k.k, "t", k.t, "note", k.note)).ToList();
    [Rpc("pr.rules", "sys.settings|sys.users")] public static object All(Ctx c, Rec a) => Rec.Of("rules", Rules(c.X, "1=1 ORDER BY r.scope,r.ref,r.kind"), "roles", c.X.Q("SELECT id,name,code FROM roles WHERE code<>'partner' ORDER BY id"), "users", c.X.Q("SELECT u.id,u.name,u.role_id,r.name role,r.code FROM users u LEFT JOIN roles r ON r.id=u.role_id WHERE u.active=1 AND COALESCE(u.org_id,0)=0 AND COALESCE(u.doctor_id,0)=0 ORDER BY u.name"), "lock", c.X.Set("pr_lock") == "1");
    [Rpc("pr.save", "", true, Topics = "stations")]
    public static object RuleSave(Ctx c, Rec a)
    {
        var x = c.X; var sc = a.S("scope"); long r = a.L("ref"), r2 = 0; if (sc == "mine") { if (x.Set("pr_lock") == "1") c.Need("sys.settings|sys.users"); r = c.Uid; r2 = x.L("SELECT id FROM stations WHERE uid=?", c.U.Station); if (r2 == 0) throw new JohaException("Kompyuter ro'yxatda yo'q, dasturga qayta kiring"); } else { c.Need("sys.settings|sys.users"); if (sc is not ("all" or "role" or "station" or "user")) throw new JohaException("Kimga tegishli ekanini tanlang"); if (sc == "all") r = 0; else if (r == 0) throw new JohaException("Kimga tegishli ekanini tanlang"); }
        var L = a.Rs("rows"); foreach (var q in L) { var k = q.S("kind"); if (!Kinds.Any(z => z.k == k)) continue; x.X("DELETE FROM print_rules WHERE scope=? AND COALESCE(ref,0)=? AND COALESCE(ref2,0)=? AND kind=?", sc, r, r2, k); if (q.S("printer") == "" && q.S("mode") == "") continue; if (q.L("station_id") > 0) x.Must("stations", q.L("station_id"), "Kompyuter"); x.Ins("print_rules", Rec.Of("scope", sc, "ref", r, "ref2", r2, "kind", k, "station_id", q.L("station_id"), "printer", q.S("printer"), "mode", q.S("mode"), "copies", Math.Clamp(q.I("copies", 1), 1, 9), "by", c.Uid, "at", c.Now)); }
        c.Audit("stations", r, "rules", Rec.Of("scope", sc, "rows", L.Count)); return true;
    }

    // ---- boshqa kompyuterdagi printer ----
    static void Push(Ctx c, Rec s, Rec job) { if (!On(c, s.S("uid"))) throw new JohaException($"«{(s.S("name") != "" ? s.S("name") : s.S("host"))}» kompyuterida JohaLAB ochiq emas, qog'oz u yerdan chiqmaydi. O'sha kompyuterda dasturga kirilsin yoki boshqa printer tanlansin.", "offline"); job["by"] = c.U.Name; jobs.GetOrAdd(s.S("uid"), _ => new()).Enqueue(job); }
    /// <summary>Sinov qog'ozi: topshiriq navbatga tushadi, o'sha kompyuter o'zi olib chop etadi.</summary>
    [Rpc("pc.test", "sys.settings|sys.users", true, Topics = "stjobs")] public static object Test(Ctx c, Rec a) { Push(c, c.X.Must("stations", a.L("id"), "Kompyuter"), Rec.Of("test", true, "printer", a.S("printer"), "kind", a.S("kind"))); return true; }
    [Rpc("pc.print", "", true, Topics = "stjobs")] public static object Remote(Ctx c, Rec a) { if (a.S("data").Length > 40_000_000) throw new JohaException("Fayl juda katta"); Push(c, c.X.Must("stations", a.L("station"), "Kompyuter"), Rec.Of("printer", a.S("printer"), "kind", a.S("kind"), "title", a.S("title"), "data", a.S("data"), "copies", a.I("copies", 1))); return true; }
    [Rpc("pc.jobs")] public static object Jobs(Ctx c, Rec a) { var L = new List<object?>(); if (c.U.Station != "" && jobs.TryGetValue(c.U.Station, out var q)) while (q.TryDequeue(out var j)) L.Add(j); return L; }
    /// <summary>Serverning manzillari: ishchi kompyuterni qo'lda ulash uchun.</summary>
    [Rpc("net.info")] public static object Info(Ctx c, Rec a) => NetInfo.Card(c.S);
}

public static class NetInfo
{
    public static int Port = 47100;
    public static List<(string ip, string mask, string kind, string name)> Cards() => Nics.Cards();
    public static Rec Hello(Server s) => Rec.Of("app", "JohaLAB", "name", Environment.MachineName, "port", Port, "fp", s.Fingerprint, "lab", s.Cached("clinic_name", "JohaLAB"), "ver", typeof(Server).Assembly.GetName().Version!.ToString(3), "standby", s.Db.ReadOnly);
    public static Rec Card(Server s) { var r = Hello(s); r["addr"] = Cards().Where(q => !q.ip.StartsWith("169.254.")).Select(q => (object?)Rec.Of("ip", q.ip, "kind", q.kind, "name", q.name)).ToList(); return r; }
    /// <summary>Ishchi o'rinlarning «server qayerda?» so'roviga javob. Keng tarqatilgan so'rov ham, to'g'ridan-to'g'ri kelgani ham (VPN) shu yerga tushadi.</summary>
    public static async Task Answer(Server s, int port, Action<string> log) { while (true) try { using var u = new UdpClient(new IPEndPoint(IPAddress.Any, port + 1)); if (OperatingSystem.IsWindows()) u.Client.IOControl(unchecked((int)0x9800000C), new byte[] { 0 }, null); while (true) { var r = await u.ReceiveAsync(); if (Encoding.ASCII.GetString(r.Buffer) == "JOHALAB?") try { await u.SendAsync(Encoding.UTF8.GetBytes(Hello(s).Json()), r.RemoteEndPoint); } catch (SocketException) { } } } catch (Exception e) { log("Tarmoqda topish xizmati: " + e.Message); await Task.Delay(15000); } }
}
