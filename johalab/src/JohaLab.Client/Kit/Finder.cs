using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;

namespace JohaLab.Client;

/// <summary>Serverni topish: shu kompyuter, avvalgi manzillar, simli va Wi-Fi tarmoq, VPN orqali ochilgan tarmoqlar. Keng tarqatilgan so'rov o'tmaydigan tarmoqda har manzil alohida so'raladi.</summary>
public static class Finder
{
    /// <summary>Manzilni tekshiradi: JohaLAB serveri bo'lsa nomi, izi va versiyasi qaytadi.</summary>
    public static async Task<Rec?> Probe(string host, int ms = 1800)
    {
        var h = host.Contains(':') ? host : host + ":47100"; string fp = ""; using var sh = new SocketsHttpHandler { UseProxy = false, ConnectTimeout = TimeSpan.FromMilliseconds(ms) }; sh.SslOptions.RemoteCertificateValidationCallback = (_, c, _, _) => { fp = c == null ? "" : Convert.ToHexString(SHA256.HashData(c.GetRawCertData())); return true; }; using var c = new HttpClient(sh) { Timeout = TimeSpan.FromMilliseconds(ms + 700) };
        try { using var r = await c.GetAsync($"https://{h}/joha").ConfigureAwait(false); var o = r.IsSuccessStatusCode ? Rec.Parse(await r.Content.ReadAsStringAsync().ConfigureAwait(false)) : new Rec(); if (o.S("app") != "JohaLAB") { if ((int)r.StatusCode != 404 || fp == "") return null; o = Rec.Of("app", "JohaLAB", "name", host, "lab", "JohaLAB", "port", 47100); } o["host"] = host; o["ip"] = host.Split(':')[0]; o["fp"] = fp; return o; } catch { return null; }
    }
    /// <param name="stage">Hozir nima qidirilayotgani.</param><param name="fp">Berilsa, faqat shu izli server qidiriladi (server manzili almashganda).</param>
    public static async Task<List<Rec>> Run(Action<string>? stage = null, string fp = "", CancellationToken ct = default)
    {
        var F = new List<Rec>(); var seen = new HashSet<string>(); bool Add(Rec? o) { if (o == null || fp != "" && !Same(o.S("fp"), fp)) return false; lock (F) { if (F.Any(x => Same(x.S("fp"), o.S("fp")))) return false; if (o.S("host") == "") o["host"] = o.S("ip") + (o.L("port") is not (0 or 47100) ? ":" + o.S("port") : ""); F.Add(o); } return true; }
        // 1. shu kompyuter va avval ulangan manzillar
        stage?.Invoke("Shu kompyuter va avvalgi manzillar tekshirilmoqda"); var known = new[] { "127.0.0.1", Cfg.S("server") }.Concat(Cfg.R("servers").Keys).Concat(Cfg.R("standby").Keys.Select(k => k.Replace(":47100", ""))).Append("johalab").Append("johalab-server").Where(h => h != "").Distinct().ToList(); foreach (var o in await Task.WhenAll(known.Select(k => Probe(k, 900)))) Add(o); if (F.Count > 0) return Order(F);
        // 2. hamma kartadan keng tarqatilgan so'rov: simli, Wi-Fi, VPN
        stage?.Invoke("Simli va Wi-Fi tarmoqda qidirilmoqda"); foreach (var o in await Udp(Nics.Cards().SelectMany(c => new[] { (c.ip, to: Nics.Ip(Nics.U(c.ip) | ~Nics.U(c.mask))), (c.ip, to: IPAddress.Broadcast) }).ToList(), 1100, ct)) Add(o); if (F.Count > 0 || ct.IsCancellationRequested) return Order(F);
        // 3. har manzilga alohida: VPN va keng tarqatish yopilgan tarmoqlar
        stage?.Invoke("VPN va boshqa tarmoqlarda har kompyuter so'ralmoqda"); var all = await Task.Run(() => Nics.Sweep(), ct); foreach (var o in await Udp(all.Select(u => ("", Nics.Ip(u))).ToList(), 1600, ct)) Add(o); if (F.Count > 0 || ct.IsCancellationRequested) return Order(F);
        // 4. UDP yopiq bo'lsa: 47100-portga TCP bilan
        stage?.Invoke("Yopiq tarmoqlar tekshirilmoqda"); var open = new System.Collections.Concurrent.ConcurrentBag<string>(); try { await Parallel.ForEachAsync(all, new ParallelOptions { MaxDegreeOfParallelism = 200, CancellationToken = ct }, async (u, c) => { if (!open.IsEmpty && open.Count > 3) return; using var s = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp); using var t = CancellationTokenSource.CreateLinkedTokenSource(c); t.CancelAfter(650); try { await s.ConnectAsync(new IPEndPoint(Nics.Ip(u), 47100), t.Token); open.Add(Nics.Ip(u).ToString()); } catch (Exception e) when (e is SocketException or OperationCanceledException) { } }); } catch (OperationCanceledException) { } foreach (var o in await Task.WhenAll(open.Select(h => Probe(h, 2500)))) Add(o); return Order(F);
    }
    static List<Rec> Order(List<Rec> F) => F.OrderBy(o => o.B("standby")).ToList(); static bool Same(string a, string b) => a != "" && b != "" && (a.StartsWith(b) || b.StartsWith(a));
    static async Task<List<Rec>> Udp(List<(string from, IPAddress to)> T, int wait, CancellationToken ct)
    {
        var L = new List<Rec>(); var q = Encoding.ASCII.GetBytes("JOHALAB?"); var socks = new Dictionary<string, UdpClient>(); async Task Listen(UdpClient u, CancellationToken c) { while (!c.IsCancellationRequested) try { var r = await u.ReceiveAsync(c); var o = Rec.Parse(Encoding.UTF8.GetString(r.Buffer)); if (o.S("app") != "JohaLAB") continue; o["ip"] = r.RemoteEndPoint.Address.ToString(); lock (L) L.Add(o); } catch (OperationCanceledException) { return; } catch (ObjectDisposedException) { return; } catch (Exception e) when (e is SocketException or System.Text.Json.JsonException) { } }
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct); var jobs = new List<Task>(); try
        {
            foreach (var f in T.Select(t => t.from).Distinct()) try { var u = f == "" ? new UdpClient(0, AddressFamily.InterNetwork) : new UdpClient(new IPEndPoint(IPAddress.Parse(f), 0)); u.EnableBroadcast = true; if (OperatingSystem.IsWindows()) u.Client.IOControl(unchecked((int)0x9800000C), new byte[] { 0 }, null); socks[f] = u; jobs.Add(Listen(u, cts.Token)); } catch (SocketException) { }
            int n = 0; for (int round = 0; round < 2 && L.Count == 0; round++) { foreach (var (f, to) in T) { if (!socks.TryGetValue(f, out var u)) continue; try { await u.SendAsync(q, new IPEndPoint(to, 47101), ct); } catch (SocketException) { } if (++n % 60 == 0) await Task.Delay(12, ct); } for (int k = 0; k < wait / 2 && L.Count == 0; k += 50) await Task.Delay(50, ct); } if (L.Count > 0) await Task.Delay(250, ct);
        }
        catch (OperationCanceledException) { } finally { cts.Cancel(); foreach (var u in socks.Values) u.Dispose(); try { await Task.WhenAll(jobs); } catch { } } lock (L) return L.ToList();
    }
}
