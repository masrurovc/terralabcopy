using System.IO.Compression;
using System.Security.Cryptography;
namespace JohaLab.Server;

/// <summary>Zaxira: kunlik to'liq nusxa siqiladi (xohishga ko'ra shifrlanadi), 5 kunlik, 4 haftalik va 6 oylik nusxa qoladi, jami diskning 15% dan oshmaydi. Biriktirilgan fayllar ham nusxalanadi.</summary>
public sealed class Backup(Server s)
{
    readonly object l = new(); public string Folder => s.Cached("backup_dir") is { Length: > 0 } d ? d : Path.Combine(s.Dir, "zaxira");
    public List<object?> List() => Directory.Exists(Folder) ? new DirectoryInfo(Folder).GetFiles("johalab_*").OrderByDescending(f => f.Name).Select(f => (object?)Rec.Of("name", f.Name, "size", f.Length, "at", new DateTimeOffset(f.LastWriteTimeUtc).ToUnixTimeSeconds())).ToList() : new();
    public Rec Run(string why)
    {
        lock (l)
        {
            var t0 = DateTime.UtcNow; Directory.CreateDirectory(Folder); var tmp = Path.Combine(s.Dir, "zaxira_vaqtincha.db"); foreach (var q in new[] { tmp, tmp + "-shm", tmp + "-wal" }) File.Delete(q); s.Db.Backup(tmp);
            using (var c = new Microsoft.Data.Sqlite.SqliteConnection($"Data Source={tmp};Pooling=False;Mode=ReadOnly")) { c.Open(); using var q = c.CreateCommand(); q.CommandText = "PRAGMA quick_check(1)"; if (q.ExecuteScalar() as string != "ok") throw new JohaException("Nusxa tekshiruvdan o'tmadi"); }
            var pass = s.Cached("backup_pass"); var name = $"johalab_{DateTime.Now:yyyy-MM-dd_HHmm}.db.br" + (pass != "" ? ".enc" : ""); var to = Path.Combine(Folder, name); using (var o = File.Create(to + ".tmp")) { Stream w = o; Aes? aes = null; if (pass != "") { aes = Aes.Create(); var salt = RandomNumberGenerator.GetBytes(16); var kk = Rfc2898DeriveBytes.Pbkdf2(pass, salt, 200_000, HashAlgorithmName.SHA256, 64); aes.Key = kk[..32]; o.Write("JLB2"u8); o.Write(salt); o.Write(aes.IV); o.Write(kk.AsSpan(32, 16)); w = new CryptoStream(o, aes.CreateEncryptor(), CryptoStreamMode.Write); } using (var z = new BrotliStream(w, (CompressionLevel)CompressionLevel.Fastest)) using (var i = File.OpenRead(tmp)) i.CopyTo(z, 1 << 20); aes?.Dispose(); } File.Move(to + ".tmp", to, true); foreach (var q in new[] { tmp, tmp + "-shm", tmp + "-wal" }) File.Delete(q);
            var src = Path.Combine(s.Dir, "fayllar"); int files = 0; if (Directory.Exists(src)) foreach (var f in Directory.EnumerateFiles(src, "*.br", SearchOption.AllDirectories)) { var d = Path.Combine(Folder, "fayllar", Path.GetRelativePath(src, f)); if (File.Exists(d)) continue; Directory.CreateDirectory(Path.GetDirectoryName(d)!); File.Copy(f, d); files++; } foreach (var f in new[] { "server.pfx" }) if (File.Exists(Path.Combine(s.Dir, f))) File.Copy(Path.Combine(s.Dir, f), Path.Combine(Folder, f), true);
            Rotate(); var size = new FileInfo(to).Length; s.Db.Write(x => { x.SetPut("last_backup", Dt.Now.ToString()); x.Audit(0, "backup", 0, "run", Rec.Of("name", name, "size", size, "why", why)); return 0; }); s.Uncache(); s.Log($"Zaxira tayyor: {name}, {Fmt.Bytes(size)}, {(DateTime.UtcNow - t0).TotalSeconds:0.0} s"); return Rec.Of("name", name, "size", size, "files", files, "folder", Folder);
        }
    }
    void Rotate()
    {
        int d = (int)Val.L(s.Cached("backup_daily", "5")), w = (int)Val.L(s.Cached("backup_weekly", "4")), m = (int)Val.L(s.Cached("backup_monthly", "6")); var L = new DirectoryInfo(Folder).GetFiles("johalab_*").Select(f => (f, at: DateTime.TryParse(f.Name.Length > 18 ? f.Name[8..18] : "", out var x) ? x : f.LastWriteTime)).OrderByDescending(f => f.f.Name).ToList(); var keep = new HashSet<string>(); void K(IEnumerable<IGrouping<string, (FileInfo f, DateTime at)>> g, int n) { foreach (var q in g.Take(n)) keep.Add(q.First().f.Name); }
        K(L.GroupBy(f => f.at.ToString("yyyyMMdd")), d); K(L.GroupBy(f => System.Globalization.ISOWeek.GetYear(f.at) + "-" + System.Globalization.ISOWeek.GetWeekOfYear(f.at)), w); K(L.GroupBy(f => f.at.ToString("yyyyMM")), m); foreach (var (f, _) in L) if (!keep.Contains(f.Name)) f.Delete(); double lim = (Val.D(s.Cached("backup_gb", "0")) ?? 0) * 1e9; if (lim <= 0) lim = Math.Max(4e9, 0.15 * new DriveInfo(Path.GetPathRoot(Path.GetFullPath(Folder))!).TotalSize); { var r = new DirectoryInfo(Folder).GetFiles("johalab_*").OrderBy(f => f.Name).ToList(); double sum = r.Sum(f => (double)f.Length); foreach (var f in r.Take(Math.Max(0, r.Count - 2))) { if (sum <= lim) break; sum -= f.Length; f.Delete(); } }
    }
    /// <summary>Zaxiradan tiklash: --restore=fayl [--pass=...]. Joriy baza yoniga saqlab qo'yiladi.</summary>
    /// <summary>Zaxiradan tiklaydi. Parol faylning o'zidagi belgi bilan tekshiriladi (JLB2), ochilgan fayl JohaLAB bazasi ekani tasdiqlanmaguncha joriy bazaga tegilmaydi.</summary>
    public static void Restore(string file, string pass, string dbPath) { var tmp = dbPath + ".tiklash"; using (var i = File.OpenRead(file)) { Stream r = i; if (file.EndsWith(".enc")) { var h = new byte[36]; i.ReadExactly(h); var aes = Aes.Create(); aes.IV = h[20..36]; var kk = Rfc2898DeriveBytes.Pbkdf2(pass, h[4..20], 200_000, HashAlgorithmName.SHA256, 64); if (h.AsSpan(0, 4).SequenceEqual("JLB2"u8)) { var ck = new byte[16]; i.ReadExactly(ck); if (!CryptographicOperations.FixedTimeEquals(ck, kk.AsSpan(32, 16))) throw new JohaException("Zaxira paroli noto'g'ri"); } aes.Key = kk[..32]; r = new CryptoStream(i, aes.CreateDecryptor(), CryptoStreamMode.Read); } try { using var z = new BrotliStream(r, CompressionMode.Decompress); using var o = File.Create(tmp); z.CopyTo(o); } catch (Exception e) when (e is InvalidDataException or CryptographicException or InvalidOperationException) { File.Delete(tmp); throw new JohaException(file.EndsWith(".enc") ? "Zaxira ochilmadi: parol noto'g'ri yoki fayl buzuq" : "Zaxira fayli buzuq"); } } using (var c = new Microsoft.Data.Sqlite.SqliteConnection($"Data Source={tmp};Pooling=False")) { c.Open(); using var q = c.CreateCommand(); q.CommandText = "PRAGMA integrity_check(1)"; bool good = q.ExecuteScalar() as string == "ok"; if (good) { q.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name IN('orders','users','settings','patients')"; good = Convert.ToInt64(q.ExecuteScalar()) == 4; } c.Close(); if (!good) { File.Delete(tmp); throw new JohaException("Zaxira fayli buzuq yoki JohaLAB bazasi emas"); } } var st = DateTime.Now.ToString("yyyyMMdd_HHmmss"); foreach (var e in new[] { "", "-wal", "-shm" }) if (File.Exists(dbPath + e)) File.Move(dbPath + e, dbPath + ".eski_" + st + e); File.Move(tmp, dbPath); }
}

public sealed partial class Server
{
    readonly CancellationTokenSource stop = new(); public string Fingerprint = "";
    public void Start()
    {
        Analyzers.Reload(); Analyzers.StartPush(); Notifier.Start(); Connect.Start(); EPay.Start(); Phone.Start(); _ = Task.Run(async () =>
        {
            string day = "", hour = ""; while (!stop.IsCancellationRequested)
            {
                try
                {
                    var n = DateTime.Now; if (hour != n.ToString("HH")) { hour = n.ToString("HH"); Hourly(); }
                    var at = Cached("backup_at", "03:00"); long last = Val.L(Cached("last_backup", "0")); if (string.CompareOrdinal(n.ToString("HH:mm"), at) >= 0 && Dt.Day(last) != Dt.Day(Dt.Now) && Db.Read(x => x.L("SELECT COUNT(*) FROM audit")) > 3) { Uncache(); Backups.Run("jadval"); } if (day != n.ToString("dd") && n.Hour >= 2) { day = n.ToString("dd"); Daily(); }
                }
                catch (Exception e) { Log("Rejali ish: " + e.Message); if (e is not OperationCanceledException) try { await Task.Delay(300000, stop.Token); } catch { break; } }
                try { await Task.Delay(30000, stop.Token); } catch { break; }
            }
        });
    }
    /// <summary>Soatlik: kechikkan tahlillar, disk joyi, muddati tugayotgan reagentlar haqida ogohlantirish.</summary>
    void Hourly()
    {
        var d = new DriveInfo(Path.GetPathRoot(Path.GetFullPath(Dir))!); double lim = Val.D(Cached("disk_min_gb", "5")) ?? 5; Db.Write(x =>
        {
            var c = Sys(x); if (d.AvailableFreeSpace < lim * 1e9 && x.L("SELECT COUNT(*) FROM notices WHERE kind='disk' AND at>?", c.Now - 20 * 3600) == 0) SysApi.NoticePerm(c, "sys.backup", "disk", $"Server diskida joy kam qoldi: {Fmt.Bytes(d.AvailableFreeSpace)}", "db"); long late = x.L("SELECT COUNT(*) FROM order_items i JOIN orders o ON o.id=i.order_id WHERE i.status BETWEEN 2 AND 5 AND i.due_at<? AND i.due_at>? AND o.status<>5", c.Now, c.Now - 3600); if (late > 0 && DateTime.Now.Hour is >= 7 and <= 20) SysApi.NoticePerm(c, "res.clinical", "late", $"Oxirgi bir soatda {late} ta tahlil muddati o'tdi", "late"); Reminder.Run(this, x, DateTime.Now); return 0;
        });
    }
    void Daily()
    {
        int raw = (int)Val.L(Cached("raw_days", "180")), msg = (int)Val.L(Cached("msg_days", "400")), aud = (int)Val.L(Cached("audit_years", "0")); Raws.Clean(raw); Db.Write(x =>
        {
            var c = Sys(x); x.X("DELETE FROM analyzer_msgs WHERE at<?", c.Now - msg * 86400L); x.X("UPDATE analyzer_msgs SET raw=NULL WHERE at<? AND raw IS NOT NULL", c.Now - 60 * 86400L); x.X("DELETE FROM outbox WHERE at<? AND status>0", c.Now - 90 * 86400L); x.X("DELETE FROM link_log WHERE at<?", c.Now - 60 * 86400L); x.X("DELETE FROM an_out WHERE at<?", c.Now - 60 * 86400L); x.X("DELETE FROM notices WHERE at<?", c.Now - 60 * 86400L); x.X("DELETE FROM crit_log WHERE status=0 AND item_id NOT IN(SELECT id FROM order_items)");
            foreach (var l in x.Q("SELECT i.name,l.lot,l.exp FROM lots l JOIN stock s ON s.lot_id=l.id JOIN inv_items i ON i.id=l.item_id WHERE s.qty>0 AND l.exp=?", Dt.Ymd(DateTime.Today.AddDays(30)))) SysApi.NoticePerm(c, "inv.manage", "stock", $"30 kundan keyin muddati tugaydi: {l.S("name")}, partiya {l.S("lot")}", "stock"); foreach (var q in x.Q("SELECT name,till FROM qc_events WHERE till=? AND done IS NULL", Dt.Ymd(DateTime.Today.AddDays(7)))) SysApi.NoticePerm(c, "qc.manage", "qc", "7 kundan keyin: " + q.S("name"), "qc"); return 0;
        }); Replica.Trim(); Db.Maintain(); Log("Kunlik tartiblash bajarildi");
    }
    public void Stop() { stop.Cancel(); Connect.Stop(); EPay.Stop(); Phone.Stop(); Analyzers.Stop(); Notifier.Stop(); Replica.Stop(); try { Db.Maintain(); } catch { } }
}
