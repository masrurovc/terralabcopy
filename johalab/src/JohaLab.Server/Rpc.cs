using System.Collections.Concurrent;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

namespace JohaLab.Server;

[AttributeUsage(AttributeTargets.Method)]
public sealed class RpcAttribute(string name, string perm = "", bool write = false) : Attribute { public string Name => name; public string Perm => perm; public bool Write => write; public bool Open { get; set; } public string Topics { get; set; } = ""; }

public sealed class Session { public string Token = "", Host = "", Ip = "", Ver = ""; public long User, Branch; public int Soft; public string RoleCode = ""; public string Name = "", RoleName = ""; public HashSet<string> Perms = new(); public HashSet<long> Depts = new(); /// <summary>Kabinet turi: "" — xodim, org — hamkor klinika, doc — shifokor, pat — bemor.</summary>
    public string Kind = ""; public long Ref; public List<long> Refs = new(); /// <summary>Kabinetda shu vaqtdan oldingi buyurtma ko'rinmaydi (chekdagi QR bilan ulangan, telefon raqami tasdiqlanmagan bemor).</summary>
    public long Since; public string Station = "", Wins = ""; public List<object?> Extra = new(); public long Cash; public bool AllBranches, Must; public DateTime Last = DateTime.UtcNow, Start = DateTime.UtcNow; }

/// <summary>So'rov muhiti. Huquq doim shu yerda, serverda tekshiriladi.</summary>
public sealed class Ctx
{
    public Server S; public Session U; public Cx X; public Rec A; public long Now = Dt.Now; public long Uid => U.User;
    public bool Can(string p) => U.Perms.Contains(p);
    public void Need(string p) { if (!p.Split('|').Any(Can)) throw new JohaException("Bu amal uchun huquqingiz yo'q: " + Perm.Title(p.Split('|')[0]), "deny"); }
    public void Dept(long d) { if (U.Depts.Count > 0 && d != 0 && !U.Depts.Contains(d)) throw new JohaException("Bu bo'lim natijalariga ruxsatingiz yo'q", "deny"); }
    public void Audit(string ent, long id, string act, object? data = null) => X.Audit(Uid, ent, id, act, data);
    public void Touch(params string[] topics) { var s = S; X.After.Add(() => s.Bus.Touch(topics)); }
}

/// <summary>O'zgarish signali: mijozlar kutib turadi va kerakli oynani yangilaydi.</summary>
public sealed class Bus
{
    long rev = 1; readonly ConcurrentDictionary<string, long> t = new(); TaskCompletionSource tcs = new(TaskCreationOptions.RunContinuationsAsynchronously);
    public void Touch(params string[] topics) { var r = Interlocked.Increment(ref rev); foreach (var k in topics) t[k] = r; Interlocked.Exchange(ref tcs, new(TaskCreationOptions.RunContinuationsAsynchronously)).TrySetResult(); }
    public async Task<(long, List<object?>)> Wait(long since, int ms, CancellationToken ct)
    {
        var w = tcs; if (since > Interlocked.Read(ref rev)) since = 0; List<object?> L() => t.Where(k => k.Value > since).Select(k => (object?)k.Key).ToList();
        var l = L(); if (l.Count == 0 && since > 0) { try { await w.Task.WaitAsync(TimeSpan.FromMilliseconds(ms), ct); } catch (TimeoutException) { } l = L(); } return (Interlocked.Read(ref rev), l);
    }
}

public sealed partial class Server
{
    public readonly Db Db; public readonly Bus Bus = new(); public readonly string Dir; public readonly ConcurrentDictionary<string, Session> Sessions = new(); readonly Dictionary<string, (RpcAttribute a, MethodInfo m)> map = new(); public readonly DateTime Started = DateTime.Now; public Action<string> Log;
    public AnalyzerHost Analyzers; public Notifier Notifier; public Connect Connect; public EPay EPay; public Phone Phone; public Replica Replica; public LicState Lic; public Backup Backups; public Raws Raws;
    readonly ConcurrentDictionary<string, (int n, DateTime until)> ipFails = new();

    public Server(string dir, Action<string>? log = null)
    {
        Dir = dir; Directory.CreateDirectory(dir); Log = log ?? (_ => { }); Db = new Db(Path.Combine(dir, "baza", "johalab.db"));
        foreach (var m in typeof(Server).Assembly.GetTypes().Where(t => t.IsAbstract && t.IsSealed).SelectMany(t => t.GetMethods(BindingFlags.Static | BindingFlags.Public))) if (m.GetCustomAttribute<RpcAttribute>() is { } a) { if (!map.TryAdd(a.Name, (a, m))) throw new Exception("Takror RPC: " + a.Name); }
        Seeder.Run(this); Upgrade.Run(this, Environment.GetEnvironmentVariable("JOHALAB_HISOBSIZ") == null); Raws = new Raws(this); Analyzers = new AnalyzerHost(this); Connect = new Connect(this); EPay = new EPay(this); Phone = new Phone(this); Replica = new Replica(this); Lic = new LicState(this); Lic.Load(); Notifier = new Notifier(this); Backups = new Backup(this);
    }
    public IEnumerable<string> Methods => map.Keys;

    public object? Call(string method, Rec args, Session? u)
    {
        if (!map.TryGetValue(method, out var e)) throw new JohaException("Noma'lum amal: " + method, "nomethod");
        if (!e.a.Open) { if (u == null) throw new JohaException("Seans tugagan. Qayta kiring.", "login"); if (u.Must && method is not ("auth.password" or "auth.logout" or "sys.wait" or "auth.me")) throw new JohaException("Avval vaqtinchalik parolni almashtiring", "must"); }
        if (u is { Kind: not "" } && !e.a.Open && !method.StartsWith("cab.") && !CabApi.Extra.Contains(method)) throw new JohaException("Bu amal kabinetda yo'q", "deny");
        if (e.a.Perm != "" && !e.a.Perm.Split('|').Any(p => u!.Perms.Contains(p))) throw new JohaException("Bu amal uchun huquqingiz yo'q: " + Perm.Title(e.a.Perm.Split('|')[0]), "deny");
        Lic.Guard(method);
        object? Run(Cx x) { var c = new Ctx { S = this, U = u ?? new Session(), X = x, A = args }; if (e.a.Topics != "") c.Touch(e.a.Topics.Split(' ')); try { return e.m.Invoke(null, new object[] { c, args }); } catch (TargetInvocationException t) when (t.InnerException != null) { System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(t.InnerException).Throw(); throw; } }
        return e.a.Write ? Db.Write(Run) : Db.Read(Run);
    }
    /// <summary>Ichki ishlar (analizator, avtomatik tasdiq) uchun to'liq huquqli muhit.</summary>
    public Ctx Sys(Cx x) => new() { S = this, X = x, A = new Rec(), U = new Session { User = 0, Name = "JohaLAB", Perms = Perm.All, AllBranches = true } };

    public Session? Auth(string? token)
    {
        if (string.IsNullOrEmpty(token) || !Sessions.TryGetValue(token, out var s)) return null; int idle = (int)Val.L(Cached("session_minutes", "720")); if ((DateTime.UtcNow - s.Last).TotalMinutes > Math.Max(5, idle)) { Sessions.TryRemove(token, out _); return null; }
        s.Last = DateTime.UtcNow; return s;
    }
    readonly ConcurrentDictionary<string, (string v, DateTime at)> cache = new();
    public string Cached(string k, string def = "") { if (cache.TryGetValue(k, out var c) && (DateTime.UtcNow - c.at).TotalSeconds < 20) return c.v == "" ? def : c.v; var v = Db.Read(x => x.Set(k)); cache[k] = (v, DateTime.UtcNow); return v == "" ? def : v; }
    public void Uncache() => cache.Clear();

    // ---- parol: PBKDF2-SHA512 ----
    const int Iter = 210_000;
    public static (string salt, string hash) HashPass(string p) { var s = RandomNumberGenerator.GetBytes(16); return (Convert.ToBase64String(s), Iter + "$" + Convert.ToBase64String(Rfc2898DeriveBytes.Pbkdf2(p, s, Iter, HashAlgorithmName.SHA512, 32))); }
    public static bool CheckPass(string p, string salt, string hash) { var i = hash.IndexOf('$'); if (i < 0 || salt == "") return false; return CryptographicOperations.FixedTimeEquals(Rfc2898DeriveBytes.Pbkdf2(p, Convert.FromBase64String(salt), int.Parse(hash[..i]), HashAlgorithmName.SHA512, 32), Convert.FromBase64String(hash[(i + 1)..])); }
    public static string NewToken() => Convert.ToHexString(RandomNumberGenerator.GetBytes(24));
    public static string Sha(string s) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s)));

    public void LoadPerms(Cx x, Session s, Rec u)
    {
        var role = x.Get("roles", u.L("role_id")); s.User = u.L("id"); s.Name = u.S("name"); s.RoleName = role?.S("name") ?? ""; s.RoleCode = role?.S("code") ?? ""; s.Wins = role?.S("wins") ?? ""; s.Extra = (J.Any(u.S("extra", "[]")) as List<object?>)!; var p = role?.S("code") == "admin" ? new HashSet<string>(Perm.All) : (J.Any(role?.S("perms", "[]") ?? "[]") as List<object?>)!.Select(Val.S).ToHashSet();
        if (role?.S("code") != "admin") { foreach (var k in (J.Any(u.S("extra", "[]")) as List<object?>)!) p.Add(Val.S(k)); foreach (var k in (J.Any(u.S("deny", "[]")) as List<object?>)!) p.Remove(Val.S(k)); }
        p.IntersectWith(Perm.All); s.Perms = p; s.Depts = (J.Any(u.S("depts", "[]")) as List<object?>)!.Select(v => Val.L(v)).ToHashSet(); s.Branch = u.L("branch_id"); s.AllBranches = u.B("all_branches") || p.Contains("ord.allbranch"); s.Must = u.I("must") == 1; s.Kind = u.L("org_id") > 0 ? "org" : u.L("doctor_id") > 0 ? "doc" : ""; s.Ref = s.Kind == "org" ? u.L("org_id") : u.L("doctor_id"); if (s.Kind != "") { s.Perms = new(); s.AllBranches = false; }
    }
    public void Refresh(long uid) { foreach (var s in Sessions.Values.Where(s => s.User > 0 && (uid == 0 || s.User == uid)).ToList()) Db.Read(x => { var u = x.Get("users", s.User); if (u == null || !u.B("active")) Sessions.TryRemove(s.Token, out _); else LoadPerms(x, s, u); return 0; }); }

    public Rec Login(Rec a, string ip)
    {
        if (ipFails.TryGetValue(ip, out var f) && f.until > DateTime.UtcNow) throw new JohaException($"Ko'p marta xato kiritildi. {Math.Ceiling((f.until - DateTime.UtcNow).TotalSeconds)} soniyadan keyin urinib ko'ring.", "wait");
        var login = a.S("login").Trim().ToLowerInvariant(); var u = Db.Read(x => x.One("SELECT * FROM users WHERE login=? AND active=1", login));
        if (u != null && u.L("locked") > Dt.Now) throw new JohaException("Profil vaqtincha qulflangan. " + Dt.Time(u.L("locked")) + " dan keyin urining yoki administratorga ayting.", "wait");
        bool ok = u != null ? CheckPass(a.S("pass"), u.S("salt"), u.S("hash")) : CheckPass("x", Convert.ToBase64String(new byte[16]), Iter + "$" + Convert.ToBase64String(new byte[32]));
        if (!ok)
        {
            var n = (f.n) + 1; ipFails[ip] = (n, n >= 8 ? DateTime.UtcNow.AddSeconds(Math.Min(900, 15 * Math.Pow(2, n - 8))) : DateTime.MinValue);
            if (u != null && !Db.ReadOnly) Db.Write(x => { long k = u.L("fails") + 1; x.X("UPDATE users SET fails=?, locked=? WHERE id=?", k, k >= 6 ? Dt.Now + 300 * (k - 5) : null, u.L("id")); x.Audit(u.L("id"), "auth", u.L("id"), "login.fail", Rec.Of("ip", ip, "host", a.S("host"))); return 0; });
            throw new JohaException("Login yoki parol noto'g'ri", "bad");
        }
        ipFails.TryRemove(ip, out _); var s = new Session { Token = NewToken(), Host = a.S("host"), Ip = ip, Ver = a.S("ver") }; if (Val.B(Cached("one_device", "0"))) foreach (var o in Sessions.Values.Where(o => o.User == u!.L("id") && o.Host != s.Host).ToList()) Sessions.TryRemove(o.Token, out _);
        if (Db.ReadOnly) { Db.Read(x => { LoadPerms(x, s, u!); return 0; }); s.Must = false; Sessions[s.Token] = s; return Me(s); }
        Lic.Seat(s.Host, Db.Read(x => x.S("SELECT code FROM roles WHERE id=?", u!.L("role_id")))); Db.Write(x =>
        {
            LoadPerms(x, s, u!); s.Soft = 0; if (u!.I("must") == 2) { int left = 7 - (int)((Dt.Now - u.L("pass_at")) / 86400); if (left <= 0) { x.X("UPDATE users SET must=1 WHERE id=?", s.User); s.Must = true; } else { s.Must = false; s.Soft = left; } } int days = (int)Val.L(x.Set("password_days", "0")); if (days > 0 && Dt.Now - u!.L("pass_at") > days * 86400L) { x.X("UPDATE users SET must=1 WHERE id=?", s.User); s.Must = true; }
            x.X("UPDATE users SET last=?, fails=0, locked=NULL WHERE id=?", Dt.Now, s.User); var day = Dt.Ymd(DateTime.Today); x.X("INSERT INTO timesheet(user_id,day,in_at,out_at) VALUES(?,?,?,?) ON CONFLICT(user_id,day) DO UPDATE SET out_at=excluded.out_at", s.User, day, Dt.Now, Dt.Now); x.Audit(s.User, "auth", s.User, "login", Rec.Of("ip", ip, "host", s.Host)); return 0;
        });
        Sessions[s.Token] = s; return Me(s);
    }
    public Rec Me(Session s) => Rec.Of("token", s.Token, "id", s.User, "name", s.Name, "role", s.RoleName, "role_code", s.RoleCode, "perms", s.Perms.ToList(), "wins", s.Wins, "extra", s.Extra, "branch", s.Branch, "allBranches", s.AllBranches, "depts", s.Depts.ToList(), "must", s.Must, "soft", s.Soft, "kind", s.Kind, "ext", s.User == 0 ? "" : Db.Read(x => x.S("SELECT ext FROM users WHERE id=?", s.User)), "standby", Db.ReadOnly, "server", Environment.MachineName, "server_ver", typeof(Server).Assembly.GetName().Version!.ToString(3));
}
