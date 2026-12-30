using System.IO.Compression;
using System.IO.Ports;
using System.Net;
using System.Net.Http.Json;
using System.Net.Sockets;
using System.Text;
namespace JohaLab.Server;

/// <summary>Xom xabarlar kundalik faylda saqlanadi, eskilari siqiladi va muddati tugagach o'chadi.</summary>
public sealed class Raws(Server s)
{
    readonly object l = new(); string Dir => Directory.CreateDirectory(Path.Combine(s.Dir, "xom")).FullName;
    public void Write(string an, byte[] b) { try { lock (l) { using var f = new FileStream(Path.Combine(Dir, DateTime.Now.ToString("yyyy-MM-dd") + ".log"), FileMode.Append); f.Write(Encoding.UTF8.GetBytes($"\n=== {DateTime.Now:HH:mm:ss} {an}\n")); f.Write(b); } } catch (Exception e) { s.Log("Xom jurnal yozilmadi: " + e.Message); } }
    public void Clean(int days) { foreach (var f in Directory.GetFiles(Dir)) { var n = Path.GetFileName(f); if (!DateTime.TryParse(n[..Math.Min(10, n.Length)], out var d)) continue; if ((DateTime.Today - d).TotalDays > days) File.Delete(f); else if (n.EndsWith(".log") && d < DateTime.Today.AddDays(-1)) { using (var o = File.Create(f + ".br")) using (var z = new BrotliStream(o, CompressionLevel.Optimal)) using (var i = File.OpenRead(f)) i.CopyTo(z); File.Delete(f); } } }
}

public interface ISink { (List<string>? hl7, List<string>? astm) Message(long analyzer, string name, byte[] raw, string enc, string sidField); void State(long analyzer, string state, string err); }

/// <summary>Analizator ulanishlari: server yoki mijoz sifatida tarmoqdan, COM-portdan, papkadan.</summary>
public sealed class Link : IDisposable
{
    readonly Rec cfg; readonly ISink sink; readonly Action<string> log; readonly CancellationTokenSource cts = new(); public string State = "wait", Err = ""; public long Last, Count, Bad; public long Id; public string Name; public int Clients;
    public Link(Rec c, ISink s, Action<string> l) { cfg = c; sink = s; log = l; Id = c.L("id"); Name = c.S("name"); }
    public void Start() { _ = Task.Run(async () => { while (!cts.IsCancellationRequested) { try { await (cfg.S("conn") switch { "server" => Listen(), "client" => Connect(), "serial" => Serial(), "folder" => Folder(), _ => Task.Delay(-1, cts.Token) }); } catch (OperationCanceledException) { break; } catch (Exception e) { Set("err", e is SocketException or IOException or UnauthorizedAccessException ? Hint(e) : e.Message); } try { await Task.Delay(5000, cts.Token); } catch { break; } } }); }
    string Hint(Exception e) => cfg.S("conn") switch { "server" => $"{cfg.I("port")}-port band yoki ruxsat yo'q", "client" => $"{cfg.S("host")}:{cfg.I("port")} ga ulanib bo'lmadi", "serial" => $"{cfg.S("com")} ochilmadi: port band yoki yo'q", _ => e.Message };
    void Set(string st, string err = "") { if (State == st && Err == err) return; State = st; Err = err; if (err != "") log($"{Name}: {err}"); sink.State(Id, st, err); }
    Wire Make(Action<byte[]> send) => new(send, (m, q) => { Last = Dt.Now; Count++; return sink.Message(Id, Name, m, cfg.S("enc"), cfg.S("sid_field")); }, s => log(Name + ": " + s));
    bool Allowed(EndPoint? e) { var o = cfg.S("only_ip"); return o == "" || e is IPEndPoint p && o.Split(',', ';').Any(x => x.Trim() == p.Address.MapToIPv4().ToString()); }
    async Task Listen()
    {
        var l = new TcpListener(IPAddress.Any, cfg.I("port")); l.Start(); Set("wait"); using var reg = cts.Token.Register(l.Stop);
        try { while (!cts.IsCancellationRequested) { var c = await l.AcceptTcpClientAsync(cts.Token); if (!Allowed(c.Client.RemoteEndPoint)) { log($"{Name}: ruxsatsiz manzil {c.Client.RemoteEndPoint}"); c.Close(); continue; } _ = Task.Run(async () => { Interlocked.Increment(ref Clients); Set("on"); try { await Pump(c); } catch { } finally { c.Close(); if (Interlocked.Decrement(ref Clients) == 0) Set("wait"); } }); } } finally { l.Stop(); }
    }
    async Task Connect() { using var c = new TcpClient(); using var t = CancellationTokenSource.CreateLinkedTokenSource(cts.Token); t.CancelAfter(8000); try { await c.ConnectAsync(cfg.S("host"), cfg.I("port"), t.Token); } catch (OperationCanceledException) when (!cts.IsCancellationRequested) { throw new IOException("timeout"); } Set("on"); await Pump(c); Set("wait", "Aloqa uzildi, qayta ulanilmoqda"); }
    async Task Pump(TcpClient c) { c.NoDelay = true; c.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.KeepAlive, true); var s = c.GetStream(); await Loop(async (b, ct) => await s.ReadAsync(b, ct), b => s.Write(b)); }
    async Task Loop(Func<Memory<byte>, CancellationToken, Task<int>> read, Action<byte[]> write)
    {
        var w = Make(b => { try { write(b); } catch { } }); var buf = new byte[16384]; Task<int>? rd = null; try { while (!cts.IsCancellationRequested) { rd ??= read(buf, cts.Token); if (await Task.WhenAny(rd, Task.Delay(500, cts.Token)) == rd) { int n = await rd; rd = null; if (n <= 0) break; w.Feed(buf.AsSpan(0, n)); } w.Tick(); Bad = w.Bad; } } finally { w.Close(); Bad = w.Bad; }
    }
    async Task Serial()
    {
        using var p = new SerialPort(cfg.S("com"), cfg.I("baud", 9600), cfg.S("parity", "N") switch { "E" => Parity.Even, "O" => Parity.Odd, _ => Parity.None }, cfg.I("bits", 8), cfg.I("stop", 1) == 2 ? StopBits.Two : StopBits.One) { DtrEnable = true, RtsEnable = true, WriteTimeout = 3000 }; p.Open(); Set("on"); var w = Make(b => { try { p.Write(b, 0, b.Length); } catch { } }); var buf = new byte[4096];
        try { while (!cts.IsCancellationRequested) { int n = p.BytesToRead; if (n > 0) { n = p.Read(buf, 0, Math.Min(n, buf.Length)); w.Feed(buf.AsSpan(0, n)); } else await Task.Delay(40, cts.Token); w.Tick(); Bad = w.Bad; } } finally { w.Close(); }
    }
    async Task Folder() { var d = cfg.S("folder"); if (!Directory.Exists(d)) throw new Exception("Papka topilmadi: " + d); Set("on"); var ok = Directory.CreateDirectory(Path.Combine(d, "olingan")).FullName; while (!cts.IsCancellationRequested) { foreach (var f in Directory.GetFiles(d).Where(f => (DateTime.UtcNow - File.GetLastWriteTimeUtc(f)).TotalSeconds > 2).Take(50)) { var b = File.ReadAllBytes(f); Last = Dt.Now; Count++; sink.Message(Id, Name, b, cfg.S("enc"), cfg.S("sid_field")); File.Move(f, Path.Combine(ok, DateTime.Now.ToString("yyyyMMddHHmmssfff_") + Path.GetFileName(f)), true); } await Task.Delay(3000, cts.Token); } }
    public void Dispose() => cts.Cancel();
}

public sealed class AnalyzerHost(Server s) : ISink
{
    readonly Dictionary<long, Link> links = new(); readonly object l = new(); readonly Dictionary<long, (string st, string err, long at)> remote = new(); readonly object ing = new();
    public void Reload() { lock (l) { foreach (var k in links.Values) k.Dispose(); links.Clear(); foreach (var a in s.Db.Read(x => x.Q("SELECT * FROM analyzers WHERE active=1"))) { if (a.S("agent") != "") continue; var k = new Link(a, this, s.Log); links[a.L("id")] = k; k.Start(); } } }
    public void Stop() { lock (l) { foreach (var k in links.Values) k.Dispose(); links.Clear(); } }
    public List<object?> Status() { var L = s.Db.Read(x => x.Q("SELECT a.id,a.name,a.agent,a.conn,d.color,(SELECT MAX(at) FROM analyzer_msgs m WHERE m.analyzer_id=a.id) last,(SELECT COUNT(*) FROM analyzer_msgs m WHERE m.analyzer_id=a.id AND m.status=0 AND m.at>?) wait FROM analyzers a LEFT JOIN departments d ON d.id=a.dept_id WHERE a.active=1 ORDER BY a.name", Dt.Now - 3 * 86400)); lock (l) foreach (var a in L) { if (links.TryGetValue(a.L("id"), out var k)) { a["state"] = k.State; a["err"] = k.Err; a["bad"] = k.Bad; a["count"] = k.Count; } else if (remote.TryGetValue(a.L("id"), out var r)) { bool live = Dt.Now - r.at < 90; a["state"] = live ? r.st : "err"; a["err"] = live ? r.err : "Agent bilan aloqa yo'q"; } else { a["state"] = "err"; a["err"] = a.S("agent") != "" ? "Agent hali ulanmagan" : "Ishga tushmagan"; } } return L.Cast<object?>().ToList(); }
    public void State(long id, string st, string err) => s.Bus.Touch("analyzers"); public void Remote(long id, string st, string err) { lock (l) remote[id] = (st, err, Dt.Now); }

    public (List<string>? hl7, List<string>? astm) Message(long id, string name, byte[] raw, string enc, string sidField)
    {
        s.Raws.Write(name, raw); try { var m = LabProto.Parse(LabProto.Decode(raw, enc), sidField); if (m.Query && m.Samples.All(q => q.Results.Count == 0)) { var w = Orders(id, m.QuerySid); s.Log($"{name}: so'rov {m.QuerySid}, {(w == null ? "topilmadi" : w.Arr("codes").Count + " tahlil")}"); return m.Proto == "ASTM" ? (null, LabProto.AstmOrders(m, w)) : (LabProto.Hl7Orders(m, w), null); } if (m.MsgType.StartsWith("ACK") || m.MsgType.StartsWith("ORR")) return (null, null); lock (ing) Ingest(id, m, raw); return (m.Proto == "HL7" ? new() { LabProto.Ack(m) } : null, null); }
        catch (Exception e) { s.Log($"{name}: xabar o'qilmadi: {e.Message}"); try { s.Db.Write(x => x.Ins("analyzer_msgs", Rec.Of("at", Dt.Now, "analyzer_id", id, "status", 5, "note", e.Message, "raw", Cx.Pack(LabProto.Decode(raw, enc))))); } catch { } return (null, null); }
    }
    static List<Rec> Find(Cx x, string sid) { sid = sid.Trim(); if (sid == "") return new(); var L = x.Q("SELECT * FROM samples WHERE barcode=?", sid); if (L.Count == 0 && sid.TrimStart('0') != sid) L = x.Q("SELECT * FROM samples WHERE barcode=?", sid.TrimStart('0')); if (L.Count == 0) L = x.Q("SELECT s.* FROM samples s JOIN orders o ON o.id=s.order_id WHERE o.no=? AND s.status NOT IN(5,6)", sid); return L; }
    /// <summary>Ikki tomonlama rejim: namuna bo'yicha hali bajarilmagan tahlillar kodi.</summary>
    public Rec? Orders(long an, string sid) => s.Db.Write(x => { var ss = Find(x, sid); if (ss.Count == 0) return null; var o = x.Must("orders", ss[0].L("order_id")); var p = x.Must("patients", o.L("patient_id")); var cat = Cat.Get(x); var map = x.Q("SELECT ext,code,send FROM analyzer_map WHERE analyzer_id=?", an).GroupBy(m => m.S("code")).ToDictionary(g => g.Key, g => g.First().S("send", g.First().S("ext"))); if (map.Count == 0) return null; var codes = new List<object?>(); foreach (var i in x.Q("SELECT * FROM order_items WHERE sample_id IN " + Cx.In(ss.Select(q => q.L("id"))) + " AND status<4")) { bool any = false; foreach (var q in cat.P(i.L("test_id"))) if (map.TryGetValue(q.S("code"), out var e) && e != "" && q.S("formula") == "") { if (!codes.Contains(e)) codes.Add(e); any = true; } if (any && i.I("status") < 3) x.X("UPDATE order_items SET status=3 WHERE id=?", i.L("id")); } if (codes.Count == 0) return null; return Rec.Of("codes", codes, "patient", OrderApi.Fio(p), "sex", p.I("sex"), "dob", p.L("dob"), "card", p.S("card"), "cito", o.B("cito"), "sid", sid); });

    static int Hash(string t) { unchecked { int h = (int)2166136261; foreach (var c in t) h = (h ^ c) * 16777619; return h; } }
    public void Ingest(long an, LabMessage m, byte[] raw)
    {
        foreach (var sm in m.Samples) s.Db.Write(x =>
        {
            var c = s.Sys(x); c.Touch("analyzers"); var res = sm.Results.Where(r => r.Type is not ("ED" or "RP") && r.Value != "").ToList(); var data = res.Select(r => (object?)Rec.Of("c", r.Code, "v", r.Value, "u", r.Unit, "f", r.Flag)).ToList(); int h = Hash(an + sm.Sid + sm.At + string.Join("|", res.Select(r => r.Code + r.Value))); var row = Rec.Of("at", c.Now, "analyzer_id", an, "sid", sm.Sid, "n", res.Count, "hash", h, "data", J.Str(data), "raw", m.Samples.Count == 1 ? Cx.Pack(LabProto.Decode(raw, "utf-8")) : null);
            if (x.L("SELECT COUNT(*) FROM analyzer_msgs WHERE hash=? AND at>?", h, c.Now - (sm.At != null ? 7 * 86400 : 120)) > 0) { row["status"] = 3; row["note"] = "Takror xabar"; x.Ins("analyzer_msgs", row); return 0; }
            var qm = x.Q("SELECT * FROM qc_mats WHERE active=1 AND sid<>'' AND sid=? AND (analyzer_id=? OR analyzer_id IS NULL OR analyzer_id=0)", sm.Sid, an); if (qm.Count > 0) { int n = 0; foreach (var r in res) { var (code, val) = Map(x, an, r); foreach (var t in x.Q("SELECT * FROM qc_targets WHERE mat_id=? AND code=?", qm[0].L("id"), code)) if (Lab.ParseValue(val).num is { } d) { var u = r.Unit != "" && t.S("unit") != "" ? Lab.Convert(d, r.Unit, t.S("unit")) ?? d : d; QcApi.Enter(c, t, u, an); n++; } } row["status"] = 4; row["note"] = $"Nazorat: {qm[0].S("name")}, {n} ko'rsatkich"; x.Ins("analyzer_msgs", row); return 0; }
            if (sm.Qc) { row["status"] = 4; row["note"] = "Nazorat natijasi, material bazada topilmadi"; x.Ins("analyzer_msgs", row); return 0; }
            var ss = Find(x, sm.Sid); if (ss.Count == 0) { row["note"] = sm.Sid == "" ? "Namuna raqami yo'q" : "Bunday namuna topilmadi"; x.Ins("analyzer_msgs", row); return 0; }
            try { Apply(c, row, an, res, ss); } catch (JohaException e) { row["status"] = 0; row["note"] = e.Message; } x.Ins("analyzer_msgs", row); return 0;
        });
    }
    Dictionary<string, string>? alias; public static string Norm(string c) => new string(c.ToUpperInvariant().Where(ch => !char.IsWhiteSpace(ch) && ch != '_' && ch != '.').ToArray());
    (string code, string val) Map(Cx x, long an, LabResult r) { var m = x.One("SELECT * FROM analyzer_map WHERE analyzer_id=? AND ext=? COLLATE NOCASE", an, r.Code); if (m != null) { var v = r.Value; if ((m.D("factor", 1) != 1 || m.D("offset") != 0) && Lab.ParseValue(v).num is { } d) v = Val.S(Math.Round(d * (m.D("factor", 1) == 0 ? 1 : m.D("factor", 1)) + m.D("offset"), 8)); return (m.S("code"), v); } alias ??= Rec.Parse(x.Set("seed_alias", "{}")).ToDictionary(k => Norm(k.Key), k => Val.S(k.Value)); return (alias.TryGetValue(Norm(r.Code), out var al) ? al : r.Code, r.Value); }
    static readonly Dictionary<string, string[]> Twin = new() { ["LYM%"] = new[] { "Lymph%" }, ["LYM#"] = new[] { "Lymph#" }, ["GRA%"] = new[] { "Gran%" }, ["GRA#"] = new[] { "Gran#" }, ["GRAN%"] = new[] { "Gran%" }, ["GRAN#"] = new[] { "Gran#" }, ["MID%"] = new[] { "Mid%" }, ["MID#"] = new[] { "Mid#" }, ["NEU%"] = new[] { "Gran%" }, ["NEU#"] = new[] { "Gran#" } };
    public void Apply(Ctx c, Rec row, long an, List<LabResult> res, List<Rec> ss)
    {
        var x = c.X; var cat = Cat.Get(x); var items = x.Q("SELECT * FROM order_items WHERE sample_id IN " + Cx.In(ss.Select(q => q.L("id"))) + " AND status NOT IN(8,9) ORDER BY id"); if (items.Count == 0) throw new JohaException("Namunada bajariladigan tahlil yo'q"); if (ss.All(q => q.I("status") == 6)) throw new JohaException("Namuna rad etilgan"); var put = new Dictionary<long, Dictionary<long, InVal>>(); var miss = new List<string>(); var ubad = new List<string>(); int late = 0, n = 0;
        foreach (var r in res)
        {
            var (code, val) = Map(x, an, r); bool hit = false; foreach (var i in items) { var ps = cat.P(i.L("test_id")); var q = ps.Find(p => p.S("code") == code) ?? ps.Find(p => p.S("code") != "" && Norm(p.S("code")) == Norm(code)) ?? (Twin.TryGetValue(Norm(code), out var tw) ? ps.Find(p => tw.Contains(p.S("code"))) : null) ?? (ps.Count == 1 && res.Count == 1 ? ps[0] : null); if (q == null || q.S("formula") != "") continue; if (put.TryGetValue(i.L("id"), out var had) && had.ContainsKey(q.L("id"))) { hit = true; continue; } hit = true; var v = val;
                if (Lab.ParseValue(v) is { num: { } d, txt: null } && r.Unit != "" && q.S("unit") != "") { var u = Lab.Convert(d, r.Unit, q.S("unit")); if (u == null) { ubad.Add($"{r.Code} {r.Value} {r.Unit} (kutilgan {q.S("unit")})"); continue; } v = Val.S(u.Value); }
                if (i.I("status") >= 6) { var cur = x.One("SELECT * FROM results WHERE item_id=? AND param_id=?", i.L("id"), q.L("id")); x.Ins("measures", Rec.Of("item_id", i.L("id"), "param_id", q.L("id"), "val", v.Replace('.', ','), "at", c.Now, "by", 0, "src", an, "note", "Tasdiqlangandan keyin keldi")); late++; continue; }
                if (!put.TryGetValue(i.L("id"), out var pv)) put[i.L("id")] = pv = new(); pv[q.L("id")] = new InVal(v, an, null, r.Flag); }
            if (!hit) miss.Add(r.Code);
        }
        foreach (var (id, v) in put) { ResultApi.Put(c, id, v); n += v.Count; } if (n == 0 && late == 0) throw new JohaException(ubad.Count > 0 ? "Birlik mos emas: " + string.Join("; ", ubad.Take(5)) : "Buyurtmada bu ko'rsatkichlar yo'q: " + string.Join(", ", miss.Take(12)));
        row["status"] = miss.Count > 0 || ubad.Count > 0 ? 2 : 1; row["item_ids"] = string.Join(",", put.Keys); row["note"] = $"{n} ko'rsatkich yozildi" + (late > 0 ? $", {late} tasi tasdiqlangan natijaga tegmadi" : "") + (ubad.Count > 0 ? "; birlik mos emas: " + string.Join("; ", ubad.Take(5)) : "") + (miss.Count > 0 ? "; joyi yo'q: " + string.Join(", ", miss.Take(12)) : "");
    }
}

public static class AnalyzerApi
{
    [Rpc("an.list", "an.view")] public static object List(Ctx c, Rec a) { var st = c.S.Analyzers.Status().OfType<Rec>().ToDictionary(r => r.L("id")); var L = c.X.Q("SELECT a.*,d.name dept,b.name branch FROM analyzers a LEFT JOIN departments d ON d.id=a.dept_id LEFT JOIN branches b ON b.id=a.branch_id ORDER BY a.active DESC,a.name"); foreach (var r in L) if (st.TryGetValue(r.L("id"), out var s)) foreach (var k in new[] { "state", "err", "last", "bad", "count", "wait" }) r[k] = s[k]; return L; }
    [Rpc("an.get", "an.manage")] public static object Get(Ctx c, Rec a) { var r = c.X.Must("analyzers", a.L("id"), "Analizator"); r["map"] = c.X.Q("SELECT * FROM analyzer_map WHERE analyzer_id=? ORDER BY id", a.L("id")); return r; }
    [Rpc("an.models", "an.manage")] public static object Models(Ctx c, Rec a) => J.Any(c.X.Set("seed_models", "[]"))!;
    [Rpc("an.save", "an.manage", true, Topics = "analyzers")]
    public static object Save(Ctx c, Rec a) { if (a.S("name").Trim() == "") throw new JohaException("Analizator nomini kiriting"); var k = a.S("conn", "server"); if (k is "server" or "client" && a.I("port") is < 1 or > 65535) throw new JohaException("Port raqamini kiriting"); if (k == "server" && a.S("agent") == "" && c.X.L("SELECT COUNT(*) FROM analyzers WHERE conn='server' AND port=? AND id<>? AND active=1 AND COALESCE(agent,'')=''", a.I("port"), a.L("id")) > 0) throw new JohaException("Bu port boshqa analizatorda ishlatilgan"); if (k == "client" && a.S("host") == "") throw new JohaException("Analizator IP manzilini kiriting"); if (k == "serial" && a.S("com") == "") throw new JohaException("COM-portni tanlang"); if (k == "folder" && a.S("folder") == "") throw new JohaException("Papka yo'lini kiriting"); var r = new Rec(a); r.Remove("map"); var id = c.X.Save("analyzers", r); if (a.ContainsKey("map")) { c.X.X("DELETE FROM analyzer_map WHERE analyzer_id=?", id); foreach (var m in a.Rs("map")) if (m.S("ext").Trim() != "" && m.S("code").Trim() != "") c.X.Ins("analyzer_map", Rec.Of("analyzer_id", id, "ext", m.S("ext").Trim(), "code", m.S("code").Trim(), "factor", m.Dn("factor") ?? 1, "offset", m.Dn("offset") ?? 0, "send", m.S("send").Trim())); } c.Audit("analyzers", id, "save", r); c.X.After.Add(() => Task.Run(c.S.Analyzers.Reload)); return id; }
    [Rpc("an.del", "an.manage", true, Topics = "analyzers")] public static object Del(Ctx c, Rec a) { c.X.X("UPDATE analyzers SET active=0 WHERE id=?", a.L("id")); c.Audit("analyzers", a.L("id"), "off"); c.X.After.Add(() => Task.Run(c.S.Analyzers.Reload)); return true; }
    [Rpc("an.msgs", "an.view")] public static object Msgs(Ctx c, Rec a) { var w = "m.at>=? AND m.at<?"; var p = new List<object?> { a.L("from"), a.L("to", c.Now + 60) }; if (a.L("analyzer") > 0) { w += " AND m.analyzer_id=?"; p.Add(a.L("analyzer")); } if (a.S("st") != "") w += " AND m.status IN(" + string.Join(",", a.S("st").Split(',').Select(int.Parse)) + ")"; if (a.S("q") != "") { w += " AND m.sid LIKE ?"; p.Add("%" + a.S("q") + "%"); } return c.X.Q("SELECT m.id,m.at,m.analyzer_id,m.sid,m.status,m.n,m.note,m.item_ids,a.name analyzer FROM analyzer_msgs m LEFT JOIN analyzers a ON a.id=m.analyzer_id WHERE " + w + " ORDER BY m.id DESC LIMIT 2000", p.ToArray()); }
    [Rpc("an.msg", "an.view")] public static object Msg(Ctx c, Rec a) { var m = c.X.Must("analyzer_msgs", a.L("id"), "Xabar"); m["raw"] = Cx.Unpack(m["raw"]); m["data"] = m.S("data") == "" ? new List<object?>() : J.Any(m.S("data")); m.Remove("hash"); return m; }
    [Rpc("an.apply", "an.apply", true, Topics = "analyzers results")] public static object Apply(Ctx c, Rec a) { var m = c.X.Must("analyzer_msgs", a.L("id"), "Xabar"); var ss = a.S("barcode") != "" ? c.X.Q("SELECT s.* FROM samples s JOIN orders o ON o.id=s.order_id WHERE s.barcode=? OR o.no=?", a.S("barcode").Trim(), a.S("barcode").Trim()) : c.X.Q("SELECT * FROM samples WHERE barcode=?", m.S("sid")); if (ss.Count == 0) throw new JohaException("Namuna yoki buyurtma topilmadi: " + a.S("barcode", m.S("sid"))); var res = ((List<object?>)J.Any(m.S("data", "[]"))!).OfType<Rec>().Select(r => new LabResult { Code = r.S("c"), Value = r.S("v"), Unit = r.S("u"), Flag = r.S("f") }).ToList(); c.S.Analyzers.Apply(c, m, m.L("analyzer_id"), res, ss); c.X.X("UPDATE analyzer_msgs SET status=?,note=?,item_ids=?,sid=? WHERE id=?", m.I("status"), m.S("note"), m.S("item_ids"), ss[0].S("barcode"), m.L("id")); c.Audit("analyzer_msgs", m.L("id"), "apply", ss[0].S("barcode")); return m.S("note"); }
    [Rpc("an.ignore", "an.apply", true, Topics = "analyzers")] public static object Ignore(Ctx c, Rec a) => c.X.X("UPDATE analyzer_msgs SET status=3,note='E''tiborsiz qoldirildi' WHERE status IN(0,5) AND id IN " + Cx.In(a.Ids("ids")));
    /// <summary>Sinov: matn haqiqiy xabardek qayta ishlanadi.</summary>
    [Rpc("an.test", "an.manage")] public static object Test(Ctx c, Rec a) { var id = a.L("id"); var t = a.S("raw").Replace("\r\n", "\r").Replace('\n', '\r'); if (a.B("dry")) { var m = LabProto.Parse(t); return Rec.Of("proto", m.Proto, "query", m.Query, "samples", m.Samples.Select(q => (object?)Rec.Of("sid", q.Sid, "at", q.At?.ToString("dd.MM.yyyy HH:mm"), "qc", q.Qc, "results", q.Results.Select(r => (object?)Rec.Of("c", r.Code, "v", r.Value, "u", r.Unit, "f", r.Flag)).ToList())).ToList()); } _ = Task.Run(() => c.S.Analyzers.Message(id, "Sinov", Encoding.UTF8.GetBytes(t), "utf-8", "")); return true; }
    [Rpc("an.agentkey", "an.manage", true)] public static object AgentKey(Ctx c, Rec a) { var k = c.X.Set("agent_key"); if (k == "" || a.B("fresh")) { k = Server.NewToken(); c.X.SetPut("agent_key", k); c.Audit("settings", 0, "agent_key"); } return k; }
    static void AgentOk(Ctx c, Rec a) { var k = c.X.Set("agent_key"); if (k == "" || a.S("key") != k) throw new JohaException("Agent kaliti noto'g'ri", "deny"); }
    [Rpc("agent.poll", Open = true)] public static object Poll(Ctx c, Rec a) { AgentOk(c, a); foreach (var s in a.Rs("states")) c.S.Analyzers.Remote(s.L("id"), s.S("st"), s.S("err")); return c.X.Q("SELECT * FROM analyzers WHERE active=1 AND agent=? COLLATE NOCASE", a.S("name")); }
    [Rpc("agent.push", Open = true)] public static object Push(Ctx c, Rec a) { AgentOk(c, a); var id = a.L("id"); var nm = c.X.S("SELECT name FROM analyzers WHERE id=?", id); var cfg = c.X.Must("analyzers", id); var raw = Convert.FromBase64String(a.S("raw")); var (h, t) = Task.Run(() => c.S.Analyzers.Message(id, nm, raw, cfg.S("enc"), cfg.S("sid_field"))).Result; return Rec.Of("hl7", h, "astm", t); }
}

/// <summary>Agent: COM-portli analizator boshqa kompyuterda bo'lsa, shu xizmat xabarlarni serverga uzatadi. Aloqa uzilsa, navbatda diskda saqlaydi.</summary>
public sealed class Agent : ISink
{
    readonly HttpClient http; readonly string url, name, key, queue; readonly Action<string> log; readonly Dictionary<long, Link> links = new(); readonly Dictionary<long, (string, string)> st = new();
    Agent(string to, string root, string n, string k, Action<string> l) { url = $"https://{to}/rpc"; name = n; key = k; log = l; queue = Directory.CreateDirectory(Path.Combine(root, "agent")).FullName; http = new HttpClient(new HttpClientHandler { ServerCertificateCustomValidationCallback = Pin(root) }) { Timeout = TimeSpan.FromSeconds(12) }; }
    static Func<HttpRequestMessage, System.Security.Cryptography.X509Certificates.X509Certificate2?, System.Security.Cryptography.X509Certificates.X509Chain?, System.Net.Security.SslPolicyErrors, bool> Pin(string root) { var f = Path.Combine(root, "server.iz"); return (_, c, _, _) => { var h = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(c!.RawData)); if (!File.Exists(f)) { File.WriteAllText(f, h); return true; } return File.ReadAllText(f).Trim() == h; }; }
    async Task<object?> Rpc(string m, Rec a) { a["key"] = key; a["name"] = name; using var r = await http.PostAsync(url, new StringContent(Rec.Of("m", m, "a", a).Json(), Encoding.UTF8)); Stream s = await r.Content.ReadAsStreamAsync(); if (r.Headers.Contains("X-Z")) s = new BrotliStream(s, CompressionMode.Decompress); using var rd = new StreamReader(s); var o = Rec.Parse(await rd.ReadToEndAsync()); return o.B("ok") ? o["d"] : throw new JohaException(o.S("err"), o.S("code")); }
    public (List<string>? hl7, List<string>? astm) Message(long id, string nm, byte[] raw, string enc, string sf)
    {
        var a = Rec.Of("id", id, "raw", Convert.ToBase64String(raw)); try { var r = Rpc("agent.push", a).Result as Rec; List<string>? L(string k) => r?[k] is List<object?> v ? v.Select(Val.S).ToList() : null; return (L("hl7"), L("astm")); }
        catch (Exception e) { File.WriteAllText(Path.Combine(queue, DateTime.UtcNow.Ticks + ".json"), a.Json()); log($"{nm}: server bilan aloqa yo'q, xabar navbatga qo'yildi ({e.GetBaseException().Message})"); var m = LabProto.Parse(LabProto.Decode(raw, enc), sf); return (m.Proto == "HL7" && !m.Query ? new() { LabProto.Ack(m) } : null, null); }
    }
    public void State(long id, string s, string e) { lock (st) st[id] = (s, e); }
    public static async Task Run(string to, string root, string name, string key, Action<string> log, bool console)
    {
        if (!to.Contains(':')) to += ":47100"; var g = new Agent(to, root, name, key, log); log($"JohaLAB agent «{name}» ishga tushdi, server {to}"); string last = "", cf = Path.Combine(root, "agent", "sozlama");
        var b = Host.CreateApplicationBuilder(); b.Services.AddWindowsService(o => o.ServiceName = "JohaLAB Agent"); b.Logging.ClearProviders(); var host = b.Build(); await host.StartAsync(); var stop = host.Services.GetRequiredService<IHostApplicationLifetime>().ApplicationStopping;
        while (!stop.IsCancellationRequested)
        {
            try { List<object?> S() { lock (g.st) return g.st.Select(k => (object?)Rec.Of("id", k.Key, "st", k.Value.Item1, "err", k.Value.Item2)).ToList(); } var L = await Poll(); async Task<List<Rec>> Poll() { try { var r = ((await g.Rpc("agent.poll", Rec.Of("states", S()))) as List<object?>)!.OfType<Rec>().ToList(); var t = J.Str(r); if (!File.Exists(cf) || File.ReadAllText(cf) != t) File.WriteAllText(cf, t); return r; } catch when (last == "" && File.Exists(cf)) { log("Server javob bermadi, oxirgi saqlangan analizator sozlamasi bilan ishlanadi"); return (J.Any(File.ReadAllText(cf)) as List<object?>)!.OfType<Rec>().ToList(); } } var sig = J.Str(L); if (sig != last) { last = sig; foreach (var k in g.links.Values) k.Dispose(); g.links.Clear(); foreach (var a in L) { var k = new Link(a, g, log); g.links[a.L("id")] = k; k.Start(); } log($"{L.Count} analizator sozlamasi olindi"); } foreach (var f in Directory.GetFiles(g.queue, "*.json").OrderBy(f => f).Take(200)) { await g.Rpc("agent.push", Rec.Parse(File.ReadAllText(f))); File.Delete(f); } } catch (Exception e) { if (!stop.IsCancellationRequested) log("Server: " + e.GetBaseException().Message); }
            try { await Task.Delay(20000, stop); } catch { }
        }
        foreach (var k in g.links.Values) k.Dispose();
    }
}
