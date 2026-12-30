using System.Collections.Concurrent;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
namespace JohaLab.Server;

/// <summary>Zaxira server. Asosiy serverda har o'zgargan qator raqami yozib boriladi, zaxira server ularni bir soniyada bir tortib oladi. Asosiysi ishdan chiqsa, zaxira faqat ko'rish rejimida ishlaydi yoki administrator uni asosiy qiladi.</summary>
public sealed class Replica(Server s)
{
    /// <summary>Zaxira serverning sozlamasi shu faylda. Fayl bo'lsa, server zaxira rejimida ochiladi.</summary>
    public static string File_(string root) => Path.Combine(root, "zaxira_server.json"); public static Rec? Conf(string root) => File.Exists(File_(root)) ? Rec.Parse(File.ReadAllText(File_(root))) : null;
    public readonly ConcurrentDictionary<string, Rec> Nodes = new(); CancellationTokenSource? cts; public long Seq, LastOk; public string Err = "";

    // ---- asosiy tomon ----
    static readonly string[] Skip = { "repl_log", "an_out" }; static string Key(Tbl t, string p) => t.Pk == "" ? p + ".id" : "json_array(" + string.Join(",", t.Pk.Split(',').Select(k => $"{p}.\"{k.Trim()}\"")) + ")";
    /// <summary>Kuzatuvni yoqadi yoki o'chiradi. O'chiq turganda bazaga hech qanday yuk tushmaydi.</summary>
    public static void Track(Cx x, bool on) { x.X("CREATE TABLE IF NOT EXISTS repl_log(seq INTEGER PRIMARY KEY AUTOINCREMENT,t TEXT,k)"); foreach (var t in Schema.All.Where(t => !Skip.Contains(t.Name))) foreach (var (o, op, p) in new[] { ("i", "INSERT", "NEW"), ("u", "UPDATE", "NEW"), ("d", "DELETE", "OLD") }) { x.X($"DROP TRIGGER IF EXISTS rp_{t.Name}_{o}"); if (on) x.X($"CREATE TRIGGER rp_{t.Name}_{o} AFTER {op} ON {t.Name} BEGIN INSERT INTO repl_log(t,k) VALUES('{t.Name}',{Key(t, p)}); END"); } if (!on) x.X("DELETE FROM repl_log"); }
    public Rec Pull(Rec a, string ip)
    {
        long from = a.L("seq"); var nm = a.S("name"); var nd = Rec.Of("name", nm, "host", ip + ":" + a.S("port", "47100"), "fp", a.S("fp"), "seq", from, "at", Dt.Now); bool fresh = !Nodes.TryGetValue(nm, out var old) || old.S("host") != nd.S("host") || old.S("fp") != nd.S("fp"); Nodes[nm] = nd; if (fresh) s.Db.Write(x => { x.SetPut("repl_nodes", J.Str(Nodes.Values.Select(n => (object?)Rec.Of("name", n["name"], "host", n["host"], "fp", n["fp"])).ToList())); s.Log($"Zaxira server ulandi: {nm}, {nd.S("host")}"); return 0; });
        return s.Db.Read(x => { long max = x.L("SELECT COALESCE(MAX(seq),0) FROM repl_log"), min = x.L("SELECT COALESCE(MIN(seq),0) FROM repl_log"); nd["lag"] = max - from; if (from > max || min > 0 && from < min - 1) return Rec.Of("reseed", true); var L = x.Q("SELECT seq,t,k FROM repl_log WHERE seq>? ORDER BY seq LIMIT 4000", from); long to = L.Count == 0 ? from : L[^1].L("seq"); var rows = new List<object?>(); foreach (var g in L.GroupBy(r => (r.S("t"), Val.S(r["k"])))) { var t = Schema.By.GetValueOrDefault(g.Key.Item1); if (t == null) continue; var ks = Keys(t, g.Key.Item2); var r = x.One($"SELECT * FROM {t.Name} WHERE {Wh(t)}", ks); if (r != null) foreach (var c in r.Keys.ToList()) if (r[c] is byte[] b) r[c] = Rec.Of("$b", Convert.ToBase64String(b)); rows.Add(Rec.Of("t", t.Name, "k", g.Key.Item2, "r", r)); } return Rec.Of("seq", to, "max", max, "rows", rows); });
    }
    static string Wh(Tbl t) => t.Pk == "" ? "id=?" : string.Join(" AND ", t.Pk.Split(',').Select(k => $"\"{k.Trim()}\"=?")); static object?[] Keys(Tbl t, string k) => t.Pk == "" ? new object?[] { Val.L(k) } : ((List<object?>)J.Any(k)!).ToArray();
    public void Trim() { if (Conf(s.Dir) != null) return; s.Db.Write(x => { if (x.L("SELECT COUNT(*) FROM sqlite_master WHERE name='repl_log'") == 0) return 0; long max = x.L("SELECT COALESCE(MAX(seq),0) FROM repl_log"), min = Nodes.IsEmpty ? max - 2_000_000 : Math.Max(max - 2_000_000, Nodes.Values.Min(n => n.L("seq")) - 10_000); return x.X("DELETE FROM repl_log WHERE seq<?", min); }); }

    // ---- zaxira tomon ----
    static HttpClient Http(string root, Rec cf) { var f = Path.Combine(root, "asosiy.iz"); var h = new HttpClient(new HttpClientHandler { ServerCertificateCustomValidationCallback = (_, c, _, _) => { var fp = Convert.ToHexString(SHA256.HashData(c!.RawData)); if (!File.Exists(f)) { File.WriteAllText(f, fp); return true; } return File.ReadAllText(f).Trim() == fp; } }) { Timeout = TimeSpan.FromMinutes(60) }; h.DefaultRequestHeaders.Add("X-Repl-Key", cf.S("key")); return h; } static string Url(Rec cf) => "https://" + (cf.S("main").Contains(':') ? cf.S("main") : cf.S("main") + ":47100");
    /// <summary>Birinchi ishga tushishda asosiy serverdan to'liq nusxa olinadi. Asosiy server javob bermaguncha kutadi.</summary>
    public static void Seed(string root, Rec cf, Action<string> log)
    {
        var db = Path.Combine(root, "baza", "johalab.db"); var ok = db + ".nusxa"; if (File.Exists(db) && File.Exists(ok)) return; Directory.CreateDirectory(Path.GetDirectoryName(db)!); using var h = Http(root, cf); while (true) try { log("Asosiy serverdan to'liq nusxa olinmoqda: " + cf.S("main")); using var r = h.GetAsync(Url(cf) + "/repl/snapshot", HttpCompletionOption.ResponseHeadersRead).GetAwaiter().GetResult(); if (!r.IsSuccessStatusCode) throw new Exception((int)r.StatusCode == 404 ? "kalit noto'g'ri yoki asosiy serverda zaxira yoqilmagan" : "HTTP " + (int)r.StatusCode); var t = db + ".yuklanmoqda"; using (var o = File.Create(t)) using (var z = new BrotliStream(r.Content.ReadAsStream(), CompressionMode.Decompress)) z.CopyTo(o); foreach (var e in new[] { db, db + "-wal", db + "-shm" }) if (File.Exists(e)) File.Move(e, e + ".eski", true); File.Move(t, db, true); File.WriteAllText(ok, Dt.Full(Dt.Now)); log("Nusxa olindi: " + Fmt.Bytes(new FileInfo(db).Length)); return; } catch (Exception e) { log("Nusxa olinmadi: " + e.GetBaseException().Message + ". 15 soniyadan keyin yana uriniladi"); Thread.Sleep(15000); }
    }
    public void StartStandby(int port)
    {
        var cf = Conf(s.Dir)!; s.Db.ReadOnly = true; s.Db.Force(x => { Track(x, false); x.X("CREATE TABLE IF NOT EXISTS repl_state(id INTEGER PRIMARY KEY,seq INTEGER)"); if (x.L("SELECT COUNT(*) FROM repl_state") == 0) x.X("INSERT INTO repl_state(id,seq) VALUES(1,?)", x.L("SELECT COALESCE((SELECT seq FROM sqlite_sequence WHERE name='repl_log'),0)")); Seq = x.L("SELECT seq FROM repl_state WHERE id=1"); return 0; }); cts = new(); var ct = cts.Token; string[] topics = { "orders", "samples", "results", "finance", "dash", "queue", "appts", "clinic", "tests", "dirs", "runs", "stock", "analyzers" }; _ = Task.Run(async () =>
        {
            using var h = Http(s.Dir, cf); var url = Url(cf); while (!ct.IsCancellationRequested)
            {
                try
                {
                    var q = new HttpRequestMessage(HttpMethod.Post, url + "/repl/pull") { Content = new StringContent(Rec.Of("seq", Seq, "name", cf.S("name", Environment.MachineName), "port", port, "fp", s.Fingerprint).Json(), Encoding.UTF8, "application/json") }; using var r = await h.SendAsync(q, ct); if (!r.IsSuccessStatusCode) throw new Exception("asosiy server rad etdi: HTTP " + (int)r.StatusCode); using var z = new BrotliStream(await r.Content.ReadAsStreamAsync(ct), CompressionMode.Decompress); using var rd = new StreamReader(z, Encoding.UTF8); var o = Rec.Parse(await rd.ReadToEndAsync(ct)); if (o.B("reseed")) { s.Log("Farq juda katta, to'liq nusxa qayta olinadi"); File.Delete(Path.Combine(s.Dir, "baza", "johalab.db.nusxa")); Environment.Exit(5); }
                    var rows = o.Rs("rows"); if (rows.Count > 0) { Apply(rows, o.L("seq")); s.Uncache(); Cat.Drop(); s.Bus.Touch(topics); if (rows.Any(w => w.S("t") is "users" or "roles")) s.Refresh(0); } LastOk = Dt.Now; if (Err != "") { Err = ""; s.Log("Asosiy server bilan aloqa tiklandi"); } await Files(h, url, ct); if (o.L("max") <= Seq) await Task.Delay(1000, ct);
                }
                catch (OperationCanceledException) { break; } catch (Exception e) { var m = e.GetBaseException().Message; if (Err == "") s.Log("Asosiy server bilan aloqa yo'q: " + m); Err = m; try { await Task.Delay(4000, ct); } catch { break; } }
            }
        });
    }
    void Apply(List<Rec> rows, long seq) => s.Db.Force(x =>
    {
        foreach (var w in rows) { var t = Schema.By[w.S("t")]; if (w.R("r") is not { } r) { x.X($"DELETE FROM {t.Name} WHERE {Wh(t)}", Keys(t, w.S("k"))); continue; } var cols = r.Keys.Where(k => k == "id" && t.Pk == "" || t[k] != null).ToArray(); x.X($"INSERT OR REPLACE INTO {t.Name}({string.Join(",", cols.Select(k => $"\"{k}\""))}) VALUES({string.Join(",", cols.Select(_ => "?"))})", cols.Select(k => r[k] is Rec b && b.ContainsKey("$b") ? Convert.FromBase64String(b.S("$b")) : r[k]).ToArray()); }
        x.X("UPDATE repl_state SET seq=? WHERE id=1", seq); Seq = seq; return 0;
    });
    long fileAt; async Task Files(HttpClient h, string url, CancellationToken ct) { if (Dt.Now < fileAt) return; fileAt = Dt.Now + 10; int n = 0; foreach (var sha in s.Db.Read(x => x.Q("SELECT DISTINCT sha FROM files ORDER BY id DESC")).Select(r => r.S("sha"))) { var p = SysApi.FilePath(s, sha); if (sha == "" || File.Exists(p)) continue; using var r = await h.GetAsync(url + "/repl/file/" + sha, ct); if (!r.IsSuccessStatusCode) continue; Directory.CreateDirectory(Path.GetDirectoryName(p)!); await File.WriteAllBytesAsync(p + ".tmp", await r.Content.ReadAsByteArrayAsync(ct), ct); File.Move(p + ".tmp", p, true); if (++n >= 100) { fileAt = 0; break; } } }
    /// <summary>Zaxirani asosiy serverga aylantiradi: yozish ochiladi, analizator va xabarlar ishga tushadi.</summary>
    public void Promote(string who) { if (!s.Db.ReadOnly) throw new JohaException("Bu server allaqachon asosiy"); cts?.Cancel(); File.Move(File_(s.Dir), File_(s.Dir) + "." + DateTime.Now.ToString("yyyyMMddHHmm") + ".eski", true); s.Db.ReadOnly = false; s.Db.Write(x => { x.SetPut("repl_nodes", "[]"); if (x.Set("repl_on") == "1") Track(x, true); x.Audit(0, "settings", 0, "promote", Rec.Of("name", who)); return 0; }); s.Uncache(); s.Start(); s.Log("Zaxira server asosiy bo'ldi: " + who); s.Bus.Touch("settings"); }
    public void Stop() => cts?.Cancel();

    public static void Map(WebApplication app, Server s)
    {
        bool Ok(HttpContext h) { var k = s.Cached("repl_key"); return !s.Db.ReadOnly && s.Cached("repl_on") == "1" && k != "" && CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(h.Request.Headers["X-Repl-Key"].ToString()), Encoding.UTF8.GetBytes(k)); }
        app.MapPost("/repl/pull", async (HttpContext h) => { if (!Ok(h)) { h.Response.StatusCode = 404; return; } using var r = new StreamReader(h.Request.Body, Encoding.UTF8); var a = Rec.Parse(await r.ReadToEndAsync()); var o = await Task.Run(() => s.Replica.Pull(a, h.Connection.RemoteIpAddress?.MapToIPv4().ToString() ?? "")); using var ms = new MemoryStream(); using (var z = new BrotliStream(ms, CompressionLevel.Fastest, true)) z.Write(Encoding.UTF8.GetBytes(o.Json())); h.Response.ContentLength = ms.Length; await h.Response.Body.WriteAsync(ms.ToArray()); });
        app.MapGet("/repl/snapshot", async (HttpContext h) => { if (!Ok(h)) { h.Response.StatusCode = 404; return; } var t = Path.Combine(s.Dir, "baza", "replika_" + Guid.NewGuid().ToString("N") + ".db"); try { await Task.Run(() => s.Db.Backup(t)); using var f = File.OpenRead(t); h.Response.ContentType = "application/octet-stream"; await using var z = new BrotliStream(h.Response.Body, CompressionLevel.Fastest, true); await f.CopyToAsync(z); } finally { foreach (var q in new[] { t, t + "-wal", t + "-shm", t + "-journal" }) try { File.Delete(q); } catch { } } });
        app.MapGet("/repl/file/{sha}", async (HttpContext h, string sha) => { if (!Ok(h) || sha.Length != 64 || !sha.All(char.IsAsciiHexDigit)) { h.Response.StatusCode = 404; return; } var p = SysApi.FilePath(s, sha); if (!File.Exists(p)) { h.Response.StatusCode = 404; return; } await h.Response.SendFileAsync(p); });
    }
}

public static class ReplicaApi
{
    [Rpc("repl.state", "sys.backup|sys.settings")] public static object State(Ctx c, Rec a) { var r = c.S.Replica; var cf = Replica.Conf(c.S.Dir); return Rec.Of("standby", c.S.Db.ReadOnly, "main", cf?.S("main"), "ok", r.LastOk, "err", r.Err, "seq", r.Seq, "on", c.X.Set("repl_on") == "1", "key", c.Can("sys.backup") && !c.S.Db.ReadOnly ? c.X.Set("repl_key") : "", "nodes", r.Nodes.Values.OrderBy(n => n.S("name")).Cast<object?>().ToList(), "host", Environment.MachineName); }
    [Rpc("repl.on", "sys.backup", true, Topics = "settings")] public static object On(Ctx c, Rec a) { bool on = a.B("on"); if (on && c.X.Set("repl_key") == "") c.X.SetPut("repl_key", Server.NewToken()); c.X.SetPut("repl_on", on ? "1" : "0"); Replica.Track(c.X, on); if (!on) { c.X.SetPut("repl_nodes", "[]"); c.S.Replica.Nodes.Clear(); } c.Audit("settings", 0, "replica", Rec.Of("status", on)); c.S.Uncache(); return c.X.Set("repl_key"); }
    [Rpc("repl.promote", "sys.backup")] public static object Promote(Ctx c, Rec a) { var who = c.U.Name; Task.Run(() => c.S.Replica.Promote(who)).GetAwaiter().GetResult(); return true; }

    // ---- serversiz qabul ----
    /// <summary>Aloqa uzilganda yozilgan buyurtma. Har biri o'z raqami bilan keladi, ikki marta yuborilsa ham bitta bo'ladi.</summary>
    [Rpc("off.push", "ord.new", true, Topics = "orders samples dash finance")]
    public static object Push(Ctx c, Rec a)
    {
        var x = c.X; var uid = a.S("uid"); if (uid.Length < 8) throw new JohaException("Noto'g'ri yozuv"); if (x.One("SELECT id,no FROM orders WHERE ext_src='off' AND ext_no=?", uid) is { } was) return Rec.Of("id", was["id"], "no", was["no"], "dup", true, "warn", ""); var p = a.R("patient")!; var warn = new List<string>(); long pid = p.L("id"); if (pid == 0) { var same = ((List<Rec>)OrderApi.PatDup(c, p)).FirstOrDefault(q => q.L("dob") == Dt.ParseYmd(p.S("dob")) && Fmt.Key(q.S("last") + q.S("first")) == Fmt.Key(p.S("last") + p.S("first"))); pid = same?.L("id") ?? (long)OrderApi.PatSave(c, p); }
        var ts = new List<object?>(); foreach (var t in a.Ids("tests")) if (x.L("SELECT active FROM tests WHERE id=?", t) == 1) ts.Add(t); else warn.Add("nofaol tahlil o'tkazib yuborildi: " + x.S("SELECT name FROM tests WHERE id=?", t)); if (ts.Count == 0) throw new JohaException("Buyurtmada faol tahlil qolmagan"); var o = (Rec)OrderApi.Save(c, Rec.Of("patient_id", pid, "tests", ts, "cito", a.B("cito"), "note", a.S("note"), "ext_no", uid, "ext_src", "off")); long id = o.L("id"); long at = a.L("at"); if (at > 0 && at < c.Now) x.X("UPDATE orders SET at=? WHERE id=?", at, id);
        var bar = a.R("bars") ?? new Rec(); foreach (var sm in x.Q("SELECT id,container_id FROM samples WHERE order_id=? ORDER BY id", id)) { var k = sm.S("container_id"); if (bar.S(k) is { Length: > 5 } bc) { if (x.L("SELECT COUNT(*) FROM samples WHERE barcode=?", bc) == 0) x.X("UPDATE samples SET barcode=? WHERE id=?", bc, sm.L("id")); else warn.Add("shtrix-kod takror: " + bc); bar.Remove(k); } else warn.Add("yangi yorliq kerak: " + x.S("SELECT barcode FROM samples WHERE id=?", sm.L("id"))); } if (a.B("collected")) SampleApi.CollectAll(c, id);
        var pay = a.Rs("pay").Where(l => l.L("amount") > 0).ToList(); if (pay.Count > 0) { long debt = x.L("SELECT total-disc-paid FROM orders WHERE id=?", id), sum = pay.Sum(l => l.L("amount")); if (sum > debt) warn.Add($"olingan pul narxdan ko'p: {Fmt.Money(sum)} / {Fmt.Money(debt)}"); try { foreach (var l in pay) { long v = Math.Min(l.L("amount"), debt); if (v <= 0) break; FinApi.Pay(c, Rec.Of("order_id", id, "lines", new List<object?> { Rec.Of("method", l.I("method"), "amount", v) })); debt -= v; } } catch (JohaException e) { warn.Add($"to'lov yozilmadi ({Fmt.Money(sum)} so'm): {e.Message}"); } } if (warn.Count > 0) { x.X("UPDATE orders SET note=TRIM(COALESCE(note,'')||' '||?) WHERE id=?", "[Serversiz qabul: " + string.Join("; ", warn) + "]", id); SysApi.NoticePerm(c, "ord.new", "off", $"Serversiz yozilgan {o.S("no")}: {string.Join("; ", warn)}", "orders"); } c.Audit("orders", id, "offline", Rec.Of("no", a.S("no"), "note", string.Join("; ", warn))); return Rec.Of("id", id, "no", o.S("no"), "warn", string.Join("; ", warn));
    }
}
