using System.IO.Compression;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Avalonia.Threading;

namespace JohaLab.Client;

/// <summary>Shu kompyuterdagi sozlamalar: server manzili, ko'rinish, printerlar, jadval ustunlari.</summary>
public static class Cfg
{
    public static string Dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "JohaLAB"); static Rec r = new(); static string F => Path.Combine(Dir, "sozlama.json");
    public static void Load() { try { r = File.Exists(F) ? Rec.Parse(File.ReadAllText(F)) : new(); } catch { r = new(); } try { var d = Path.Combine(AppContext.BaseDirectory, "server.txt"); if (r.S("server") == "" && File.Exists(d)) r["server"] = File.ReadAllText(d).Trim(); } catch { } }
    public static void Save() { try { Directory.CreateDirectory(Dir); File.WriteAllText(F + ".tmp", r.Json()); File.Move(F + ".tmp", F, true); } catch { } }
    public static string S(string k, string d = "") => r.S(k, d); public static bool B(string k) => r.B(k); public static Rec R(string k) => r.R(k) ?? new Rec();
    public static void Put(string k, object? v) { r[k] = v; Save(); }
}

public sealed class NetError(string m, string code) : Exception(m) { public string Code => code; }

/// <summary>Server bilan shifrlangan ulanish. Server sertifikati birinchi ulanishda eslab qolinadi, keyin almashsa ogohlantiriladi.</summary>
public static class Net
{
    static HttpClient? http, wait; public static string Host = "", Token = "", SeenPrint = ""; public static Rec Me = new(), Boot = new(); static string login = "", pass = ""; static CancellationTokenSource loop = new(); public static bool Online = true; public static double Ping; static int warm;
    public static event Action<HashSet<string>>? Changed; public static event Action? State; public static event Action? Expired;
    /// <summary>«@funcs» — huquq emas: xodimga ochilgan so'rov bo'lsa ko'rinadi.</summary>
    public static bool Can(string p) => p == "" || p == "@funcs" && (perms.Contains("sys.sql") || B("sqls").Any(r => r.S("kind") == "func")) || p.Split('|').Any(k => perms.Contains(k)); static HashSet<string> perms = new();
    static HttpClient Make(int sec) { var h = new SocketsHttpHandler { PooledConnectionLifetime = TimeSpan.FromMinutes(10), ConnectTimeout = TimeSpan.FromSeconds(6), UseProxy = false }; h.SslOptions.RemoteCertificateValidationCallback = (_, c, _, _) => { SeenPrint = Convert.ToHexString(SHA256.HashData(c!.GetRawCertData())); var k = Cfg.R("prints").S(Host); return k == "" || k == SeenPrint; }; return new HttpClient(h) { Timeout = TimeSpan.FromSeconds(sec) }; }
    public static void Connect(string host) { Host = host.Contains(':') ? host : host + ":47100"; SeenPrint = ""; http = Make(120); wait = Make(40); }
    public static void Trust() { var p = Cfg.R("prints"); p[Host] = SeenPrint; Cfg.Put("prints", new Rec(p)); } public static string KnownPrint => Cfg.R("prints").S(Host);

    static async Task<object?> Send(HttpClient c, string m, Rec a, CancellationToken ct = default)
    {
        var b = Encoding.UTF8.GetBytes(Rec.Of("m", m, "a", a).Json()); var q = new HttpRequestMessage(HttpMethod.Post, $"https://{Host}/rpc"); if (b.Length > 4000) { using var ms = new MemoryStream(); using (var z = new BrotliStream(ms, CompressionLevel.Fastest, true)) z.Write(b); b = ms.ToArray(); q.Headers.Add("X-Z", "1"); } q.Content = new ByteArrayContent(b); if (Token != "") q.Headers.Add("X-T", Token);
        var t = System.Diagnostics.Stopwatch.StartNew(); HttpResponseMessage r; try { r = await c.SendAsync(q, ct).ConfigureAwait(false); } catch (OperationCanceledException) when (!ct.IsCancellationRequested) { SetOnline(false); throw new NetError("Server javob bermadi. Tarmoqni tekshiring.", "net"); } catch (HttpRequestException e) { SetOnline(false); if (SeenPrint != "" && KnownPrint != "" && SeenPrint != KnownPrint) throw new NetError("Server sertifikati o'zgargan. Agar server qayta o'rnatilgan bo'lsa, ulanish oynasida ishonchni yangilang.", "cert"); throw new NetError("Serverga ulanib bo'lmadi: " + Host, "net"); }
        using (r) { Stream s = await r.Content.ReadAsStreamAsync(ct).ConfigureAwait(false); if (r.Headers.Contains("X-Z")) s = new BrotliStream(s, CompressionMode.Decompress); if (!r.IsSuccessStatusCode) throw new NetError("Bu manzilda JohaLAB serveri yo'q", "net"); var o = await JsonSerializer.DeserializeAsync<Rec>(s, J.Opt, ct).ConfigureAwait(false) ?? new Rec(); if (m != "sys.wait") { double e = t.Elapsed.TotalMilliseconds; Ping = warm < 3 ? e : Ping * .7 + e * .3; warm++; } SetOnline(true); if (o.B("ok")) return o["d"]; throw new NetError(o.S("err"), o.S("code")); }
    }
    static void SetOnline(bool v) { if (Online == v) return; Online = v; Dispatcher.UIThread.Post(() => State?.Invoke()); }
    public static async Task<object?> Call(string m, Rec? a = null)
    {
        try { return await Send(http!, m, a ?? new Rec()); }
        catch (NetError e) when (e.Code == "login" && m != "auth.login" && pass != "") { try { var r = await Send(http!, "auth.login", LoginArgs()) as Rec; Apply(r!); return await Send(http!, m, a ?? new Rec()); } catch (NetError x) when (x.Code is "bad" or "login" or "wait") { pass = ""; Dispatcher.UIThread.Post(() => Expired?.Invoke()); throw; } }
    }
    public static async Task<Rec> R(string m, params object?[] kv) => await Call(m, Rec.Of(kv)) as Rec ?? new Rec();
    public static async Task<List<Rec>> L(string m, params object?[] kv) => (await Call(m, Rec.Of(kv)) as List<object?>)?.OfType<Rec>().ToList() ?? new();
    public static async Task<object?> C(string m, params object?[] kv) => await Call(m, Rec.Of(kv));
    static Rec LoginArgs() => Rec.Of("login", login, "pass", pass, "host", Environment.MachineName, "ver", typeof(Net).Assembly.GetName().Version!.ToString(3)); static void Apply(Rec r) { Me = r; Token = r.S("token"); perms = r.Arr("perms").Select(Val.S).ToHashSet(); }
    public static async Task Login(string l, string p) { login = l; pass = p; Token = ""; Apply((Rec)(await Send(http!, "auth.login", LoginArgs()))!); var v = Me.S("server_ver"); var my = typeof(Net).Assembly.GetName().Version!.ToString(3); OldVer = v != "" && v != my ? v : ""; } public static string OldVer = "";
    public static void PassChanged(string p) => pass = p;
    public static async Task LoadBoot() { Boot = await R(Me.S("kind") != "" ? "cab.boot" : "sys.boot"); if (!Me.B("standby")) { var sb = new Rec(); var pr = new Rec(Cfg.R("prints")); foreach (var n in Boot.Rs("standby")) { sb[n.S("host")] = n.S("name"); pr[n.S("host")] = n.S("fp"); } if (sb.Json() != Cfg.R("standby").Json()) { Cfg.Put("standby", sb); Cfg.Put("prints", pr); } } Tr.Load(Boot.Rs("translations")); if (Tr.Lang is "ru" or "en" && Me.S("kind") == "") try { Til.Names = (await R("sys.names", "lang", Tr.Lang)).ToDictionary(p => p.Key, p => Val.S(p.Value)); } catch (NetError) { } }
    public static void StartEvents() { loop.Cancel(); loop = new(); var ct = loop.Token; _ = Task.Run(async () => { long rev = 0; while (!ct.IsCancellationRequested) { try { var r = await Send(wait!, "sys.wait", Rec.Of("rev", rev), ct) as Rec; bool first = rev == 0; rev = r!.L("rev"); var t = r.Arr("topics").Select(Val.S).ToHashSet(); if (t.Contains("dirs") || t.Contains("settings") || t.Contains("users") || t.Contains("sqls")) await LoadBoot(); if (!first && t.Count > 0) Dispatcher.UIThread.Post(() => Changed?.Invoke(t)); } catch (NetError e) when (e.Code == "login") { try { await Call("auth.me"); } catch { } await Task.Delay(3000); } catch { if (!ct.IsCancellationRequested) await Task.Delay(4000); } } }); }
    public static async Task Logout() { loop.Cancel(); try { await C("auth.logout"); } catch { } Token = ""; pass = ""; }
    /// <summary>Tarmoqdagi serverlarni topish (UDP).</summary>
    public static async Task<List<Rec>> Discover() { var L = new List<Rec>(); try { using var u = new UdpClient { EnableBroadcast = true }; await u.SendAsync(Encoding.ASCII.GetBytes("JOHALAB?"), new IPEndPoint(IPAddress.Broadcast, 47101)); try { await u.SendAsync(Encoding.ASCII.GetBytes("JOHALAB?"), new IPEndPoint(IPAddress.Loopback, 47101)); } catch { } var end = DateTime.UtcNow.AddMilliseconds(1300); while (DateTime.UtcNow < end) { using var c = new CancellationTokenSource(Math.Max(1, (int)(end - DateTime.UtcNow).TotalMilliseconds)); try { var r = await u.ReceiveAsync(c.Token); var o = Rec.Parse(Encoding.UTF8.GetString(r.Buffer)); o["ip"] = r.RemoteEndPoint.Address.ToString(); if (L.All(x => x.S("fp") != o.S("fp"))) L.Add(o); } catch (OperationCanceledException) { break; } } } catch { } return L; }
    public static List<Rec> B(string k) => Boot.Rs(k); public static string Set(string k, string d = "") => Boot.R("settings")?.S(k, d) ?? d;
}

/// <summary>Interfeys tarjimasi: asl matn o'zbekcha, tarjimalar serverda saqlanadi va «Tarjimon» oynasida tahrirlanadi.</summary>
public static class Tr
{
    public static HashSet<string> Seen => Til.Seen; public static string Lang { get => Til.Lang; set => Til.Lang = value; }
    public static void Load(List<Rec> r) { Til.Own = r.Where(x => x.S("src") != "").GroupBy(x => x.S("src")).ToDictionary(g => g.Key, g => (g.Last().S("ru"), g.Last().S("en"))); Til.Reset(); }
    public static string T(string s) => Til.T(s); /// <summary>Server xabari.</summary>
    public static string M(string s) => Til.M(s); public static string F(FormattableString f) => Til.F(f);
    public static Rec? Get(string s) { var b = Til.Built(s); return Til.Own.TryGetValue(s, out var o) ? Rec.Of("ru", o.ru != "" ? o.ru : b.ru, "en", o.en != "" ? o.en : b.en) : b.ru != "" || b.en != "" ? Rec.Of("ru", b.ru, "en", b.en) : null; }
}
