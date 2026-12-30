using System.ComponentModel;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace JohaLab;

/// <summary>Moslashuvchan yozuv: baza qatori, RPC so'rovi va oynadagi forma uchun bitta tur.</summary>
[JsonConverter(typeof(RecConverter))]
public sealed class Rec : Dictionary<string, object?>, INotifyPropertyChanged
{
    public Rec() : base(StringComparer.Ordinal) { }
    public Rec(IDictionary<string, object?> src) : base(src, StringComparer.Ordinal) { }
    public event PropertyChangedEventHandler? PropertyChanged;

    public new object? this[string key]
    {
        get => TryGetValue(key, out var v) ? v : null;
        set
        {
            if (TryGetValue(key, out var old) && Equals(old, value)) return;
            base[key] = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(key));
        }
    }
    public void Raise(string key) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(key));
    public Rec With(string k, object? v) { this[k] = v; return this; }

    public long L(string k, long def = 0) => Val.L(this[k], def);
    public int I(string k, int def = 0) => (int)Val.L(this[k], def);
    public long? Ln(string k) { var v = this[k]; return v is null or "" ? null : Val.L(v); }
    public double D(string k, double def = 0) => Val.D(this[k]) ?? def;
    public double? Dn(string k) => Val.D(this[k]);
    public string S(string k, string def = "") => Val.S(this[k]) is { Length: > 0 } s ? s : def;
    public bool B(string k) => Val.B(this[k]);
    public Rec? R(string k) => this[k] as Rec;
    public List<Rec> Rs(string k) => this[k] switch
    {
        List<Rec> a => a,
        IEnumerable<object?> o => o.OfType<Rec>().ToList(),
        _ => new List<Rec>()
    };
    public List<object?> Arr(string k) => this[k] switch
    {
        List<object?> a => a,
        string => new List<object?>(),
        System.Collections.IEnumerable e => e.Cast<object?>().ToList(),
        _ => new List<object?>()
    };
    public List<long> Ids(string k) => Arr(k).Select(x => Val.L(x)).ToList();
    public Rec Copy() => new(this);
    public string Json() => JsonSerializer.Serialize(this, J.Opt);
    public static Rec Parse(string? s) => string.IsNullOrWhiteSpace(s) ? new Rec() : (JsonSerializer.Deserialize<object>(s, J.Opt) as Rec ?? new Rec());
    public static List<Rec> ParseList(string? s) => string.IsNullOrWhiteSpace(s) ? new() : (JsonSerializer.Deserialize<object>(s, J.Opt) as List<object?>)?.OfType<Rec>().ToList() ?? new();
    public static Rec Of(params object?[] kv) { var r = new Rec(); for (int i = 0; i + 1 < kv.Length; i += 2) r[(string)kv[i]!] = kv[i + 1]; return r; }
}

public static class J
{
    public static readonly JsonSerializerOptions Opt = new() { Converters = { new ObjConverter() }, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
    public static string Str(object? o) => JsonSerializer.Serialize(o, Opt);
    public static object? Any(string s) => JsonSerializer.Deserialize<object>(s, Opt);
}

public static class Val
{
    static readonly CultureInfo C = CultureInfo.InvariantCulture;
    public static long L(object? v, long def = 0) => v switch
    {
        null => def, long l => l, int i => i, bool b => b ? 1 : 0, double d => (long)Math.Round(d), decimal m => (long)Math.Round(m),
        string s => D(s) is { } x ? (long)Math.Round(x) : def,
        _ => def
    };
    public static double? D(object? v) => v switch
    {
        null => null, double d => double.IsNaN(d) ? null : d, long l => l, int i => i, decimal m => (double)m, bool b => b ? 1 : 0,
        string s => double.TryParse(s.Trim().Replace(" ", "").Replace("\u00a0", "").Replace(',', '.'), NumberStyles.Float, C, out var x) ? x : null,
        _ => null
    };
    public static bool B(object? v) => v switch { null => false, bool b => b, string s => s is "1" or "true", _ => L(v) != 0 };
    public static string S(object? v) => v switch
    {
        null => "", string s => s, bool b => b ? "1" : "0", double d => d.ToString("0.############", C), long l => l.ToString(C), int i => i.ToString(C),
        IFormattable f => f.ToString(null, C), _ => v.ToString() ?? ""
    };
}

public sealed class RecConverter : JsonConverter<Rec>
{
    public override Rec? Read(ref Utf8JsonReader r, Type t, JsonSerializerOptions o) => ObjConverter.ReadAny(ref r) as Rec;
    public override void Write(Utf8JsonWriter w, Rec v, JsonSerializerOptions o) => ObjConverter.WriteAny(w, v);
}

public sealed class ObjConverter : JsonConverter<object>
{
    public override bool CanConvert(Type t) => t == typeof(object);
    public override object? Read(ref Utf8JsonReader r, Type t, JsonSerializerOptions o) => ReadAny(ref r);
    public override void Write(Utf8JsonWriter w, object v, JsonSerializerOptions o) => WriteAny(w, v);

    public static object? ReadAny(ref Utf8JsonReader r)
    {
        switch (r.TokenType)
        {
            case JsonTokenType.Null: return null;
            case JsonTokenType.True: return true;
            case JsonTokenType.False: return false;
            case JsonTokenType.String: return r.GetString();
            case JsonTokenType.Number: return r.TryGetInt64(out var l) ? l : r.GetDouble();
            case JsonTokenType.StartArray:
                var a = new List<object?>();
                while (r.Read() && r.TokenType != JsonTokenType.EndArray) a.Add(ReadAny(ref r));
                return a;
            case JsonTokenType.StartObject:
                var d = new Rec();
                while (r.Read() && r.TokenType != JsonTokenType.EndObject) { var k = r.GetString()!; r.Read(); d[k] = ReadAny(ref r); }
                return d;
        }
        throw new JsonException();
    }
    public static void WriteAny(Utf8JsonWriter w, object? v)
    {
        switch (v)
        {
            case null: w.WriteNullValue(); break;
            case string s: w.WriteStringValue(s); break;
            case bool b: w.WriteBooleanValue(b); break;
            case long l: w.WriteNumberValue(l); break;
            case int i: w.WriteNumberValue(i); break;
            case double d: if (double.IsFinite(d)) w.WriteNumberValue(d); else w.WriteNullValue(); break;
            case decimal m: w.WriteNumberValue(m); break;
            case byte[] y: w.WriteStringValue(Convert.ToBase64String(y)); break;
            case Rec r: w.WriteStartObject(); foreach (var kv in r) { w.WritePropertyName(kv.Key); WriteAny(w, kv.Value); } w.WriteEndObject(); break;
            case System.Collections.IEnumerable e: w.WriteStartArray(); foreach (var x in e) WriteAny(w, x); w.WriteEndArray(); break;
            default: w.WriteStringValue(Val.S(v)); break;
        }
    }
}

/// <summary>Vaqt: bazada UTC soniya, sana esa yyyymmdd butun son.</summary>
public static class Dt
{
    public static long Now => DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    public static DateTime Loc(long sec) => DateTimeOffset.FromUnixTimeSeconds(sec).LocalDateTime;
    public static long Unix(DateTime local) => new DateTimeOffset(DateTime.SpecifyKind(local, DateTimeKind.Local)).ToUnixTimeSeconds();
    public static string Full(long sec) => sec <= 0 ? "" : Loc(sec).ToString("dd.MM.yyyy HH:mm");
    public static string Short(long sec) => sec <= 0 ? "" : Loc(sec) is var d && d.Date == DateTime.Today ? d.ToString("HH:mm") : d.ToString("dd.MM HH:mm");
    public static string Time(long sec) => sec <= 0 ? "" : Loc(sec).ToString("HH:mm");
    public static string Day(long sec) => sec <= 0 ? "" : Loc(sec).ToString("dd.MM.yyyy");
    public static int Ymd(DateTime d) => d.Year * 10000 + d.Month * 100 + d.Day;
    public static DateTime? FromYmd(long v) { int y = (int)(v / 10000), m = (int)(v / 100 % 100), d = (int)(v % 100); if (y < 1800 || y > 2200) return null; return new DateTime(y, m is < 1 or > 12 ? 1 : m, d < 1 || d > DateTime.DaysInMonth(y, m is < 1 or > 12 ? 1 : m) ? 1 : d); }
    public static string YmdStr(long v) { if (v < 18000000) return ""; int m = (int)(v / 100 % 100), d = (int)(v % 100); return m == 0 ? (v / 10000).ToString() : $"{d:00}.{m:00}.{v / 10000}"; }
    /// <summary>"05.05.1980", "05051980", "1980" yoki "1980-05-05" → 19800505</summary>
    public static long ParseYmd(string? s)
    {
        s = (s ?? "").Trim(); if (s == "") return 0;
        var n = new string(s.Where(char.IsDigit).ToArray());
        if (n.Length == 4 && int.Parse(n) is > 1850 and < 2200) return int.Parse(n) * 10000L;
        var p = s.Split('.', '-', '/', ' ', ',').Where(x => x != "").ToArray();
        int d, m, y;
        if (p.Length == 3 && p.All(x => x.All(char.IsDigit))) { if (p[0].Length == 4) (y, m, d) = (int.Parse(p[0]), int.Parse(p[1]), int.Parse(p[2])); else (d, m, y) = (int.Parse(p[0]), int.Parse(p[1]), int.Parse(p[2])); }
        else if (n.Length == 8) (d, m, y) = (int.Parse(n[..2]), int.Parse(n[2..4]), int.Parse(n[4..]));
        else if (n.Length == 6) (d, m, y) = (int.Parse(n[..2]), int.Parse(n[2..4]), int.Parse(n[4..]));
        else return 0;
        if (y < 100) y += y > DateTime.Today.Year % 100 ? 1900 : 2000;
        if (m is < 1 or > 12 || y is < 1850 or > 2200 || d < 1 || d > DateTime.DaysInMonth(y, m)) return 0;
        return y * 10000L + m * 100 + d;
    }
    public static int AgeDays(long dob, DateTime at) => FromYmd(dob) is { } b ? Math.Max(0, (int)(at.Date - b.Date).TotalDays) : -1;
    public static string Age(long dob, DateTime? at = null)
    {
        if (FromYmd(dob) is not { } b) return ""; var t = (at ?? DateTime.Today).Date; if (t < b) return "";
        int y = t.Year - b.Year; if (b.AddYears(y) > t) y--; if (y >= 3) return Til.F($"{y} yosh");
        int m = (t.Year - b.Year) * 12 + t.Month - b.Month; if (b.AddMonths(m) > t) m--; if (m >= 1) return m >= 24 ? Til.F($"{y} yosh") : Til.F($"{m} oylik");
        return Til.F($"{(int)(t - b).TotalDays} kunlik");
    }
    public static long DayStart(DateTime d) => Unix(d.Date);
}

public static class Fmt
{
    static readonly NumberFormatInfo M = new() { NumberGroupSeparator = "\u00a0", NumberDecimalSeparator = ",", NumberGroupSizes = new[] { 3 } };
    public static string Money(object? v) => Val.D(v) is { } d ? Math.Round(d).ToString("#,0", M) : "";
    public static string Num(double v, int dec = -1) => (dec < 0 ? v.ToString("0.######", CultureInfo.InvariantCulture) : Math.Round(v, Math.Min(dec, 10), MidpointRounding.AwayFromZero).ToString("F" + dec, CultureInfo.InvariantCulture)).Replace('.', ',');
    public static string Bytes(double b) => b > 1e9 ? Num(b / 1e9, 2) + " GB" : b > 1e6 ? Num(b / 1e6, 1) + " MB" : Num(b / 1e3, 0) + " KB";
    /// <summary>Qidiruv uchun: katta harf, kirill va lotin bir xil ko'rinishda, apostroflarsiz.</summary>
    public static string Key(string? s)
    {
        if (string.IsNullOrEmpty(s)) return "";
        var b = new StringBuilder(s.Length);
        foreach (var ch in s.ToLowerInvariant())
        {
            var t = ch switch
            {
                'а' => "a", 'б' => "b", 'в' => "v", 'г' => "g", 'ғ' => "g", 'д' => "d", 'е' => "e", 'ё' => "yo", 'ж' => "j", 'з' => "z", 'и' => "i", 'й' => "y", 'к' => "k", 'қ' => "q", 'л' => "l", 'м' => "m", 'н' => "n", 'о' => "o", 'п' => "p", 'р' => "r", 'с' => "s", 'т' => "t", 'у' => "u", 'ў' => "o", 'ф' => "f", 'х' => "x", 'ҳ' => "h", 'ц' => "ts", 'ч' => "ch", 'ш' => "sh", 'щ' => "sh", 'ъ' or 'ь' => "", 'ы' => "i", 'э' => "e", 'ю' => "yu", 'я' => "ya",
                '\'' or '`' or 'ʻ' or 'ʼ' or '‘' or '’' => "", _ => null
            };
            if (t != null) b.Append(t); else if (char.IsLetterOrDigit(ch)) b.Append(ch); else if (b.Length > 0 && b[^1] != ' ') b.Append(' ');
        }
        return b.ToString().Trim();
    }
    public static string Phone(string? s) { var d = new string((s ?? "").Where(char.IsDigit).ToArray()); return d.Length >= 9 ? d[^9..] : d; }
    public static string PhoneNice(string? s) { var p = Phone(s); return p.Length == 9 ? $"+998 {p[..2]} {p[2..5]}-{p[5..7]}-{p[7..]}" : s ?? ""; }
}

public sealed class JohaException(string message, string code = "err") : Exception(message) { public string Code { get; } = code; }
