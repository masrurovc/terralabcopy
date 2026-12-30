using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.Sqlite;

namespace JohaLab.Server;

/// <summary>SQLite qatlami. Yozish bitta navbatda (tranzaksiya bilan), o'qish parallel ulanishlarda. Xotira cheklangan.</summary>
public sealed class Db : IDisposable
{
    public readonly string Path; readonly SqliteConnection wc; readonly object wl = new(); readonly System.Collections.Concurrent.ConcurrentBag<Cx> pool = new(); readonly Cx writer; readonly SemaphoreSlim readers = new(12);
    public Db(string path)
    {
        Path = path; Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path)!); bool fresh = !File.Exists(path); wc = Open(false);
        if (fresh) { Raw(wc, "PRAGMA page_size=8192; PRAGMA auto_vacuum=INCREMENTAL;"); }
        Raw(wc, "PRAGMA journal_mode=WAL; PRAGMA synchronous=FULL; PRAGMA wal_autocheckpoint=2000; PRAGMA journal_size_limit=67108864;"); writer = new Cx(wc, true); BeforeUpgrade(); Migrate();
    }
    SqliteConnection Open(bool ro)
    {
        var c = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = Path, Mode = ro ? SqliteOpenMode.ReadWrite : SqliteOpenMode.ReadWriteCreate, Pooling = false, DefaultTimeout = 30 }.ToString()); c.Open();
        Raw(c, $"PRAGMA busy_timeout=10000; PRAGMA cache_size=-{(ro ? 6000 : 24000)}; PRAGMA temp_store=FILE; PRAGMA foreign_keys=OFF; PRAGMA case_sensitive_like=ON;" + (ro ? "PRAGMA query_only=1;" : "")); return c;
    }
    static void Raw(SqliteConnection c, string s) { using var q = c.CreateCommand(); q.CommandText = s; q.ExecuteNonQuery(); }

    /// <summary>Dastur yangilanib, baza tuzilmasi o'zgarishidan oldin to'liq nusxa olinadi.</summary>
    void BeforeUpgrade() { var need = Read(x => x.L("SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='orders'") > 0 && Schema.All.Any(t => { var h = x.Q($"PRAGMA table_info({t.Name})").Select(r => r.S("name")).ToHashSet(); return h.Count == 0 || t.Cols.Any(c => !h.Contains(c.Name)); })); if (!need) return; var f = Path + ".yangilashdan_oldin"; File.Delete(f); Backup(f); }

    void Migrate() => Write(x =>
    {
        foreach (var t in Schema.All)
        {
            var have = x.Q($"PRAGMA table_info({t.Name})").Select(r => r.S("name")).ToHashSet();
            if (have.Count == 0)
            {
                var cols = t.Cols.Select(c => $"\"{c.Name}\" {c.Sql}{Def(c)}"); bool wo = t.Pk != "";
                x.X($"CREATE TABLE {t.Name}({(wo ? "" : "id INTEGER PRIMARY KEY,")}{string.Join(",", cols)}{(wo ? $",PRIMARY KEY({t.Pk})) WITHOUT ROWID" : ")")}");
            }
            else foreach (var c in t.Cols.Where(c => !have.Contains(c.Name))) x.X($"ALTER TABLE {t.Name} ADD COLUMN \"{c.Name}\" {c.Sql}{Def(c)}");
            foreach (var i in t.Ix) { bool u = i.StartsWith("u:"); var ic = u ? i[2..] : i; x.X($"CREATE {(u ? "UNIQUE " : "")}INDEX IF NOT EXISTS ix_{t.Name}_{ic.Replace(',', '_')} ON {t.Name}({ic})"); }
        }
        x.X("CREATE INDEX IF NOT EXISTS ix_oi_work ON order_items(status,order_id) WHERE status<6"); x.X("CREATE INDEX IF NOT EXISTS ix_smp_open ON samples(status,at) WHERE status<4"); x.X("CREATE INDEX IF NOT EXISTS ix_oi_done ON order_items(COALESCE(clin_at,tech_at))");
        return 0;
    });
    static string Def(Col c) => c.Def == null ? "" : c.Sql == "TEXT" ? $" DEFAULT '{c.Def.Replace("'", "''")}'" : $" DEFAULT {c.Def}";

    public T Read<T>(Func<Cx, T> f)
    {
        readers.Wait(); if (!pool.TryTake(out var x)) x = new Cx(Open(true), false);
        try { x.X("BEGIN"); try { return f(x); } finally { x.X("COMMIT"); } } finally { pool.Add(x); readers.Release(); }
    }
    /// <summary>Zaxira serverda foydalanuvchi yozuvi yopiq, faqat asosiy serverdan kelgan o'zgarish yoziladi.</summary>
    public volatile bool ReadOnly;
    public T Write<T>(Func<Cx, T> f) => ReadOnly ? throw new JohaException("Bu zaxira server, unda faqat ko'rish mumkin", "readonly") : Force(f);
    public T Force<T>(Func<Cx, T> f)
    {
        lock (wl) { writer.X("BEGIN IMMEDIATE"); try { var r = f(writer); writer.X("COMMIT"); var a = writer.After.ToArray(); writer.After.Clear(); foreach (var k in a) k(); return r; } catch { writer.After.Clear(); try { writer.X("ROLLBACK"); } catch { } throw; } }
    }
    public void Maintain() { lock (wl) { Raw(wc, "PRAGMA incremental_vacuum(4000)"); Raw(wc, "PRAGMA optimize"); Raw(wc, "PRAGMA wal_checkpoint(TRUNCATE)"); } }
    public void Backup(string to) { using var s = Open(true); using var d = new SqliteConnection($"Data Source={to};Pooling=False"); d.Open(); Raw(d, "PRAGMA journal_mode=OFF; PRAGMA synchronous=OFF"); s.BackupDatabase(d); }
    public void Dispose() { while (pool.TryTake(out var x)) x.C.Dispose(); writer.C.Dispose(); }
}

/// <summary>Bitta ulanishdagi amallar.</summary>
public sealed class Cx(SqliteConnection c, bool write)
{
    public SqliteConnection C => c; public bool CanWrite => write; readonly Dictionary<string, SqliteCommand> cmds = new(); public readonly List<Action> After = new();
    SqliteCommand Cmd(string sql, object?[] a)
    {
        if (!cmds.TryGetValue(sql, out var q))
        {
            if (cmds.Count > 400) { foreach (var o in cmds.Values) o.Dispose(); cmds.Clear(); }
            q = c.CreateCommand(); var b = new StringBuilder(sql.Length + 16); int n = 0; bool str = false; foreach (var ch in sql) { if (ch == '\'') str = !str; if (ch == '?' && !str) { var p = "$p" + n++; b.Append(p); q.Parameters.Add(new SqliteParameter { ParameterName = p }); } else b.Append(ch); }
            q.CommandText = b.ToString(); cmds[sql] = q;
        }
        if (q.Parameters.Count != a.Length) throw new InvalidOperationException($"SQL parametrlar soni mos emas ({q.Parameters.Count}/{a.Length}): {sql}");
        for (int i = 0; i < a.Length; i++) { var v = a[i]; q.Parameters[i].Value = v switch { null => DBNull.Value, bool b => b ? 1L : 0L, Rec r => r.Json(), string or long or int or double or byte[] => v, decimal m => (double)m, System.Collections.IEnumerable e => J.Str(e), _ => Val.S(v) }; q.Parameters[i].ResetSqliteType(); }
        return q;
    }
    public List<Rec> Q(string sql, params object?[] a)
    {
        using var r = Cmd(sql, a).ExecuteReader(); var L = new List<Rec>(); int n = r.FieldCount; var nm = new string[n]; for (int i = 0; i < n; i++) nm[i] = r.GetName(i);
        while (r.Read()) { var d = new Rec(); for (int i = 0; i < n; i++) { var v = r.GetValue(i); d[nm[i]] = v is DBNull ? null : v; } L.Add(d); }
        return L;
    }
    public Rec? One(string sql, params object?[] a) { using var r = Cmd(sql, a).ExecuteReader(); if (!r.Read()) return null; var d = new Rec(); for (int i = 0; i < r.FieldCount; i++) { var v = r.GetValue(i); d[r.GetName(i)] = v is DBNull ? null : v; } return d; }
    public object? V(string sql, params object?[] a) { var v = Cmd(sql, a).ExecuteScalar(); return v is DBNull ? null : v; }
    public long L(string sql, params object?[] a) => Val.L(V(sql, a)); public string S(string sql, params object?[] a) => Val.S(V(sql, a));
    public List<long> Ids(string sql, params object?[] a) { using var r = Cmd(sql, a).ExecuteReader(); var o = new List<long>(); while (r.Read()) o.Add(r.GetInt64(0)); return o; }
    public int X(string sql, params object?[] a) => Cmd(sql, a).ExecuteNonQuery();
    public Rec? Get(string t, long id) => id == 0 ? null : One($"SELECT * FROM {t} WHERE id=?", id);
    public Rec Must(string t, long id, string what = "") => Get(t, id) ?? throw new JohaException((what == "" ? Schema.By[t].Title : what) + ": yozuv topilmadi");
    static object? Fix(Col? c, object? v) => v switch { "" when c != null && c.Sql != "TEXT" => null, string s when c != null && c.Sql == "INTEGER" => Val.D(s) is { } d ? (long)Math.Round(d) : null, string s when c != null && c.Sql == "REAL" => Val.D(s), double d when c != null && c.Sql == "REAL" && d == Math.Floor(d) && Math.Abs(d) < 1e15 => (long)d, _ => v };
    public long Ins(string t, Rec r)
    {
        var tb = Schema.By[t]; var k = r.Keys.Where(k => k != "id" && tb[k] != null && r[k] != null).ToArray(); if (r.L("id") > 0) k = k.Append("id").ToArray();
        X($"INSERT INTO {t}({string.Join(",", k.Select(x => $"\"{x}\""))}) VALUES({string.Join(",", k.Select(_ => "?"))})", k.Select(x => Fix(tb[x], r[x])).ToArray()); if (tb.Pk != "") return 0; var id = L("SELECT last_insert_rowid()"); r["id"] = id; return id;
    }
    public void Upd(string t, long id, Rec r) { var tb = Schema.By[t]; var k = r.Keys.Where(k => k != "id" && tb[k] != null).ToArray(); if (k.Length == 0) return; X($"UPDATE {t} SET {string.Join(",", k.Select(x => $"\"{x}\"=?"))} WHERE id=?", k.Select(x => Fix(tb[x], r[x])).Append(id).ToArray()); }
    public long Save(string t, Rec r) { if (r.L("id") > 0) { Upd(t, r.L("id"), r); return r.L("id"); } return Ins(t, r); }
    public static string In(IEnumerable<long> ids) { var s = string.Join(",", ids.Distinct()); return s == "" ? "(-1)" : "(" + s + ")"; }
    public string Set(string k, string def = "") => S("SELECT val FROM settings WHERE key=?", k) is { Length: > 0 } v ? v : def;
    public void SetPut(string k, string v) => X("INSERT INTO settings(key,val) VALUES(?,?) ON CONFLICT(key) DO UPDATE SET val=excluded.val", k, v);

    // ---- o'zgarishlar jurnali: har qator oldingisining xeshi bilan bog'langan, izsiz o'zgartirib bo'lmaydi ----
    byte[]? last;
    public void Audit(long by, string ent, long id, string act, object? data = null)
    {
        last ??= V("SELECT h FROM audit ORDER BY id DESC LIMIT 1") as byte[] ?? new byte[8]; if (V("SELECT h FROM audit ORDER BY id DESC LIMIT 1") is byte[] cur) last = cur; else last = new byte[8];
        long at = Dt.Now; var d = data == null ? null : Pack(data as string ?? J.Str(data)); X("INSERT INTO audit(at,by,ent,ent_id,act,data,h) VALUES(?,?,?,?,?,?,?)", at, by, ent, id, act, d, Hash(last, at, by, ent, id, act, d));
    }
    public static byte[] Hash(byte[] prev, long at, long by, string ent, long id, string act, byte[]? d) { using var h = IncrementalHash.CreateHash(HashAlgorithmName.SHA256); h.AppendData(prev); h.AppendData(Encoding.UTF8.GetBytes($"{at}|{by}|{ent}|{id}|{act}|")); if (d != null) h.AppendData(d); return h.GetHashAndReset()[..8]; }
    public static byte[] Pack(string s) { var b = Encoding.UTF8.GetBytes(s); if (b.Length < 120) return b; using var m = new MemoryStream(); m.WriteByte(1); using (var z = new BrotliStream(m, CompressionLevel.Optimal, true)) z.Write(b); return m.Length < b.Length ? m.ToArray() : b; }
    public static string Unpack(object? o) { if (o is not byte[] b || b.Length == 0) return ""; if (b[0] != 1) return Encoding.UTF8.GetString(b); using var z = new BrotliStream(new MemoryStream(b, 1, b.Length - 1), CompressionMode.Decompress); using var r = new StreamReader(z, Encoding.UTF8); return r.ReadToEnd(); }
}
