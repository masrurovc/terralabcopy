using System.Data.Common;
using System.IO.Ports;
using System.Text.RegularExpressions;
namespace JohaLab.Server;

/// <summary>Begona baza bilan aloqa: ODBC (MS SQL, Oracle, Firebird va boshqalar), PostgreSQL, MySQL. {nom} o'rniga parametr qo'yiladi, matn qo'shib yozilmaydi.</summary>
public static class ExtDb
{
    public static DbConnection Open(string kind, string cs) { if (cs.Trim() == "") throw new JohaException("Baza ulanish satri kiritilmagan"); DbConnection c = kind switch { "pg" => new Npgsql.NpgsqlConnection(cs), "mysql" => new MySqlConnector.MySqlConnection(cs), _ => new System.Data.Odbc.OdbcConnection(cs) }; try { c.Open(); return c; } catch (Exception e) { c.Dispose(); throw new JohaException("Bazaga ulanib bo'lmadi: " + e.GetBaseException().Message.Split('\n')[0]); } }
    static DbCommand Cmd(DbConnection c, string sql, Rec p) { var q = c.CreateCommand(); q.CommandTimeout = 30; bool odbc = c is System.Data.Odbc.OdbcConnection; int n = 0; q.CommandText = Regex.Replace(sql, @"\{(\w+)\}", m => { var v = p.GetValueOrDefault(m.Groups[1].Value); var a = q.CreateParameter(); a.ParameterName = odbc ? "p" + n : "@p" + n; a.Value = v is null ? DBNull.Value : v is bool b ? (b ? 1 : 0) : v is string or long or int or double ? v : Val.S(v); q.Parameters.Add(a); return odbc ? "?" : "@p" + n++; }); return q; }
    public static List<Rec> Query(DbConnection c, string sql, Rec p, int max = 5000) { using var q = Cmd(c, sql, p); using var r = q.ExecuteReader(); var L = new List<Rec>(); while (r.Read() && L.Count < max) { var o = new Rec(); for (int i = 0; i < r.FieldCount; i++) o[r.GetName(i).ToLowerInvariant()] = r.IsDBNull(i) ? null : r.GetValue(i) switch { DateTime d => d.ToString("yyyy-MM-dd HH:mm:ss"), decimal m => (double)m, int n => (long)n, short n => (long)n, byte n => (long)n, float f => (double)f, byte[] b => Convert.ToBase64String(b), string s => s, long l => l, double d => d, bool b => b, var x => x.ToString() }; L.Add(o); } return L; }
    public static int Exec(DbConnection c, string sql, Rec p) { using var q = Cmd(c, sql, p); return q.ExecuteNonQuery(); }
}

/// <summary>Serverdagi COM-portlar. USB qurilma raqami bilan saqlansa, boshqa uyaga ulanganda ham topiladi.</summary>
public static class Ports
{
    public static List<Rec> All()
    {
        var L = new List<Rec>(); var live = new HashSet<string>(); try { live = SerialPort.GetPortNames().ToHashSet(StringComparer.OrdinalIgnoreCase); } catch { } if (OperatingSystem.IsWindows()) Usb(L, live); else if (Directory.Exists("/dev/serial/by-id")) foreach (var f in Directory.GetFiles("/dev/serial/by-id")) L.Add(Rec.Of("port", f, "name", Path.GetFileName(f), "id", "USB:" + Path.GetFileName(f), "live", true)); foreach (var p in live) if (L.All(x => !x.S("port").Equals(p, StringComparison.OrdinalIgnoreCase))) L.Add(Rec.Of("port", p, "name", p, "id", p, "live", true)); return L.OrderByDescending(x => x.B("live")).ThenBy(x => x.S("port").Length).ThenBy(x => x.S("port")).ToList();
    }
    [System.Runtime.Versioning.SupportedOSPlatform("windows")]
    static void Usb(List<Rec> L, HashSet<string> live) { foreach (var bus in new[] { "USB", "FTDIBUS" }) try { using var k = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Enum\" + bus); if (k == null) continue; foreach (var v in k.GetSubKeyNames()) { using var d = k.OpenSubKey(v); if (d == null) continue; foreach (var i in d.GetSubKeyNames()) { using var q = d.OpenSubKey(i); using var p = q?.OpenSubKey("Device Parameters"); if (p?.GetValue("PortName") is not string port || port == "") continue; var nm = (q!.GetValue("FriendlyName") as string ?? port).Split(';')[^1]; var id = Regex.Match(v, @"VID_[0-9A-F]{4}.PID_[0-9A-F]{4}", RegexOptions.IgnoreCase).Value.Replace('+', '&').ToUpperInvariant(); L.Add(Rec.Of("port", port, "name", nm, "id", id == "" ? port : "USB:" + id, "live", live.Contains(port))); } } } catch (Exception e) when (e is System.Security.SecurityException or UnauthorizedAccessException) { } }
    public static string Find(string com) { if (!com.StartsWith("USB:")) return com; var p = All().FirstOrDefault(x => x.S("id").Equals(com, StringComparison.OrdinalIgnoreCase) && x.B("live")); return p?.S("port") ?? throw new IOException("USB qurilma ulanmagan: " + com[4..]); }
}
