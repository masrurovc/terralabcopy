using System.IO.Compression;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using JohaLab;
using JohaLab.Server;
using Microsoft.AspNetCore.Server.Kestrel.Core;

Console.OutputEncoding = Encoding.UTF8;
var cl = args.Where(a => a.StartsWith("--")).Select(a => a[2..].Split('=', 2)).ToDictionary(p => p[0], p => p.Length > 1 ? p[1] : "1");
var root = cl.GetValueOrDefault("data") ?? Environment.GetEnvironmentVariable("JOHALAB_DATA") ?? (OperatingSystem.IsWindows() ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "JohaLAB") : Path.Combine(AppContext.BaseDirectory, "data"));
Directory.CreateDirectory(root); var logDir = Directory.CreateDirectory(Path.Combine(root, "jurnal")).FullName; var logLock = new object();
void Log(string s) { var l = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  " + s; lock (logLock) { try { File.AppendAllText(Path.Combine(logDir, "server_" + DateTime.Now.ToString("yyyy-MM") + ".log"), l + "\n"); } catch { } if (Environment.UserInteractive || cl.ContainsKey("console")) Console.WriteLine(l); } }
AppDomain.CurrentDomain.UnhandledException += (_, e) => Log("KUTILMAGAN XATO: " + e.ExceptionObject);
int port = int.Parse(cl.GetValueOrDefault("port") ?? cl.GetValueOrDefault("port-save") ?? (File.Exists(Path.Combine(root, "port.txt")) ? File.ReadAllText(Path.Combine(root, "port.txt")).Trim() : "47100"));

if (cl.TryGetValue("restore", out var rf)) { try { Backup.Restore(rf, cl.GetValueOrDefault("pass") ?? "", Path.Combine(root, "baza", "johalab.db")); Console.WriteLine("Baza tiklandi"); } catch (Exception e) { Console.WriteLine("Tiklanmadi: " + e.Message); Environment.Exit(1); } return; }
// Agent kaliti xizmat buyruq satrida emas, himoyalangan papkadagi faylda turadi
var af = Path.Combine(root, "agent.json"); if (cl.TryGetValue("agent-setup", out var ast)) { File.WriteAllText(af, Rec.Of("server", ast, "name", cl.GetValueOrDefault("name") is { Length: > 0 } an ? an : Environment.MachineName, "key", cl.GetValueOrDefault("key") ?? "").Json()); Console.WriteLine("Agent sozlandi"); return; }
if (cl.TryGetValue("agent", out var agentTo)) { var ac = File.Exists(af) ? Rec.Parse(File.ReadAllText(af)) : new Rec(); if (agentTo is "1" or "") agentTo = ac.S("server"); if (agentTo == "") { Log("Agent sozlanmagan: JohaLAB.Server.exe --agent-setup=SERVER --name=NOM --key=KALIT"); Environment.Exit(3); } await Agent.Run(agentTo, root, cl.GetValueOrDefault("name") ?? ac.S("name", Environment.MachineName), cl.GetValueOrDefault("key") ?? ac.S("key"), Log, cl.ContainsKey("console")); return; }
if (cl.TryGetValue("replica-setup", out var rst)) { File.WriteAllText(Replica.File_(root), Rec.Of("main", rst, "key", cl.GetValueOrDefault("key") ?? "", "name", cl.GetValueOrDefault("name") is { Length: > 0 } rn ? rn : Environment.MachineName).Json()); Console.WriteLine("Zaxira server sozlandi. Xizmatni qayta ishga tushiring."); return; }
if (cl.ContainsKey("port-save")) { File.WriteAllText(Path.Combine(root, "port.txt"), port.ToString()); return; }

var rcf = Replica.Conf(root); if (rcf != null) Replica.Seed(root, rcf, Log);
var srv = new Server(root, Log);
if (cl.TryGetValue("reset-admin", out var np)) { srv.Db.Write(x => { var (s, h) = Server.HashPass(np); x.X("UPDATE users SET salt=?,hash=?,must=1,active=1,locked=NULL,fails=0 WHERE login='admin'", s, h); x.Audit(0, "users", 0, "reset-admin"); return 0; }); Console.WriteLine("admin paroli almashtirildi"); return; }
var cert = Tls.Load(root); srv.Fingerprint = Convert.ToHexString(SHA256.HashData(cert.RawData));

var b = WebApplication.CreateSlimBuilder(new WebApplicationOptions { Args = Array.Empty<string>(), ContentRootPath = AppContext.BaseDirectory });
b.Host.UseWindowsService(o => o.ServiceName = "JohaLAB Server"); b.Logging.ClearProviders();
b.WebHost.UseKestrelHttpsConfiguration(); b.WebHost.ConfigureKestrel(k => { k.AddServerHeader = false; k.Limits.MaxRequestBodySize = 60_000_000; k.Limits.MaxConcurrentConnections = 1000; k.ListenAnyIP(port, l => { l.Protocols = HttpProtocols.Http1AndHttp2; l.UseHttps(cert); }); });
var app = b.Build(); var gate = new SemaphoreSlim(48);

// Yagona kirish nuqtasi. Hech qanday web sahifa berilmaydi: brauzer so'rovi bo'sh 404 oladi.
app.MapPost("/rpc", async (HttpContext h) =>
{
    h.Response.ContentType = "application/octet-stream"; Rec q; string ip = h.Connection.RemoteIpAddress?.MapToIPv4().ToString() ?? "";
    try { Stream body = h.Request.Body; if (h.Request.Headers["X-Z"] == "1") body = new BrotliStream(body, CompressionMode.Decompress); q = (await JsonSerializer.DeserializeAsync<Rec>(body, J.Opt, h.RequestAborted))!; } catch { h.Response.StatusCode = 400; return; }
    bool inside = Net_.Allowed(srv.Cached("net_allow"), h.Connection.RemoteIpAddress); if (!inside && srv.Cached("cab_out") != "1") { h.Response.StatusCode = 403; return; }
    var m = q.S("m"); var a = q.R("a") ?? new Rec(); object? res; Rec outp;
    try
    {
        var u = srv.Auth(h.Request.Headers["X-T"]);
        if (!inside && m != "auth.login" && u?.Kind is null or "" && !(m is "cab.code" or "cab.enter" or "cab.resume") && !inside) { h.Response.StatusCode = 403; return; } // ro'yxatdan tashqari manzilga faqat kabinet ochiq
        if (m == "auth.login") { var lr = srv.Login(a, ip); if (!inside && lr.S("kind") == "") { srv.Sessions.TryRemove(lr.S("token"), out _); throw new JohaException("Xodimlar faqat ruxsat etilgan manzildan kiradi", "deny"); } res = lr; }
        else if (m == "sys.wait") { if (u == null) throw new JohaException("Seans tugagan. Qayta kiring.", "login"); var (rev, t) = await srv.Bus.Wait(a.L("rev"), 25000, h.RequestAborted); res = Rec.Of("rev", rev, "topics", t); }
        else { await gate.WaitAsync(h.RequestAborted); try { res = await Task.Run(() => srv.Call(m, a, u)); } finally { gate.Release(); } }
        outp = Rec.Of("ok", true, "d", res);
    }
    catch (JohaException e) { outp = Rec.Of("ok", false, "err", e.Message, "code", e.Code); }
    catch (OperationCanceledException) { return; }
    catch (Exception e) { Log($"XATO {m} ({ip}): {e}"); outp = Rec.Of("ok", false, "err", "Serverda kutilmagan xato. Tafsiloti server jurnalida.", "code", "fail"); }
    var bytes = JsonSerializer.SerializeToUtf8Bytes(outp, J.Opt); if (bytes.Length > 1400) { using var ms = new MemoryStream(); using (var z = new BrotliStream(ms, CompressionLevel.Fastest, true)) z.Write(bytes); bytes = ms.ToArray(); h.Response.Headers["X-Z"] = "1"; }
    h.Response.ContentLength = bytes.Length; await h.Response.Body.WriteAsync(bytes, h.RequestAborted);
});
Integration.Map(app, srv); Replica.Map(app, srv);
if (rcf != null) srv.Replica.StartStandby(port); else srv.Start();
var udp = Task.Run(async () => { try { using var u = new UdpClient(new IPEndPoint(IPAddress.Any, port + 1)); while (true) { var r = await u.ReceiveAsync(); if (Encoding.ASCII.GetString(r.Buffer) == "JOHALAB?") await u.SendAsync(Encoding.UTF8.GetBytes(Rec.Of("name", Environment.MachineName, "port", port, "fp", srv.Fingerprint, "lab", srv.Cached("clinic_name", "JohaLAB")).Json()), r.RemoteEndPoint); } } catch (Exception e) { Log("Tarmoqda topish xizmati ishlamadi: " + e.Message); } });
Log($"JohaLAB server {typeof(Server).Assembly.GetName().Version?.ToString(3)} ishga tushdi: port {port}, ma'lumot {root}, ulanish izi {srv.Fingerprint[..16]}");
app.Lifetime.ApplicationStopping.Register(() => { Log("Server to'xtayapti"); srv.Stop(); });
try { app.Run(); } catch (IOException e) { Log("Port " + port + " band: " + e.Message); Environment.Exit(2); }

public static class Net_
{
    /// <summary>Ruxsat etilgan manzillar: «203.0.113.5, 10.0.0.0/8». Bo'sh bo'lsa hammaga ochiq. Shu kompyuterning o'zi doim ruxsatli.</summary>
    public static bool Allowed(string list, IPAddress? ip) { if (list.Trim() == "" || ip == null || IPAddress.IsLoopback(ip)) return true; if (ip.IsIPv4MappedToIPv6) ip = ip.MapToIPv4(); foreach (var q in list.Split(',', ';', ' ', '\n')) { var t = q.Trim(); if (t == "") continue; if (t.Contains('/') ? IPNetwork.TryParse(t, out var n) && n.Contains(ip) : IPAddress.TryParse(t, out var a) && a.Equals(ip)) return true; } return false; }
}

public static class Tls
{
    /// <summary>Server birinchi ishga tushganda o'z sertifikatini yaratadi. Ishchi o'rin uni izi bo'yicha eslab qoladi.</summary>
    public static X509Certificate2 Load(string root)
    {
        var f = Path.Combine(root, "server.pfx"); if (!File.Exists(f))
        {
            using var k = RSA.Create(3072); var r = new CertificateRequest("CN=JohaLAB Server", k, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1); var san = new SubjectAlternativeNameBuilder(); san.AddDnsName(Environment.MachineName); san.AddDnsName("localhost"); r.CertificateExtensions.Add(san.Build());
            using var c = r.CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-2), DateTimeOffset.UtcNow.AddYears(20)); File.WriteAllBytes(f, c.Export(X509ContentType.Pfx));
        }
        return X509CertificateLoader.LoadPkcs12FromFile(f, null, X509KeyStorageFlags.Exportable);
    }
}
