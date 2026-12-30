using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;
using SkiaSharp;
namespace JohaLab;

/// <summary>Analizator yuborgan grafik: tayyor rasm yoki gistogramma nuqtalari va ajratish chiziqlari.</summary>
public sealed class LabGraph
{
    public string Name = ""; public byte[]? Image; public double[]? Points; public List<double> Lines = new();
    /// <summary>Blank va oynada chiqadigan kichik PNG. BMP kabi katta rasm ham shu yerda siqiladi.</summary>
    public byte[]? Png()
    {
        try
        {
            if (Image != null) { using var b = SKBitmap.Decode(Image); if (b == null || b.Width < 4) return null; float k = Math.Min(1, 640f / b.Width); using var r = k < 1 ? b.Resize(new SKImageInfo((int)(b.Width * k), (int)(b.Height * k)), SKFilterQuality.High) : b; using var i = SKImage.FromBitmap(r); return i.Encode(SKEncodedImageFormat.Png, 100).ToArray(); }
            if (Points is not { Length: > 7 } p) return null; const int W = 440, H = 240, L = 14, T = 34, B = 14; using var s = SKSurface.Create(new SKImageInfo(W, H)); var c = s.Canvas; c.Clear(SKColors.White); double max = Math.Max(1e-9, p.Max()); float X(double i) => (float)(L + (W - 2 * L) * i / (p.Length - 1)); float Y(double v) => (float)(H - B - (H - B - T) * Math.Max(0, v) / max);
            using var path = new SKPath(); path.MoveTo(X(0), H - B); for (int i = 0; i < p.Length; i++) path.LineTo(X(i), Y(p[i])); path.LineTo(X(p.Length - 1), H - B); path.Close(); using (var f = new SKPaint { Color = Docs.Blue.WithAlpha(46), IsAntialias = true }) c.DrawPath(path, f); using (var l = new SKPaint { Color = Docs.Blue, IsStroke = true, StrokeWidth = 2.4f, IsAntialias = true, StrokeJoin = SKStrokeJoin.Round }) { using var top = new SKPath(); for (int i = 0; i < p.Length; i++) if (i == 0) top.MoveTo(X(0), Y(p[0])); else top.LineTo(X(i), Y(p[i])); c.DrawPath(top, l); }
            using (var d = new SKPaint { Color = Docs.Red, IsStroke = true, StrokeWidth = 1.6f, PathEffect = SKPathEffect.CreateDash(new float[] { 7, 5 }, 0) }) foreach (var q in Lines.Where(q => q > 0 && q < p.Length)) c.DrawLine(X(q), T, X(q), H - B, d); Docs.L(c, L, H - B, W - L, H - B, Docs.Mute, 1.4); Docs.T(c, Name, L, 23, Docs.Semi, 18, Docs.Navy); using var im = s.Snapshot(); return im.Encode(SKEncodedImageFormat.Png, 100).ToArray();
        }
        catch { return null; }
    }

    static readonly Regex Part = new(@"^\s*(.*?)\s*(Histogram|Hist|Scattergram|Diffgram)?\s*[\.\-_ ]*\s*(Binary|BMP|PNG|JPG|JPEG|Left Line|Right Line|Middle Line|Line \d+|Meta Length|Total|Left|Right|Middle)?\s*$", RegexOptions.IgnoreCase);
    /// <summary>Natijalar orasidan grafik qismlarini ajratadi: rasm, nuqtalar, chiziqlar. Qolgani oddiy natija bo'lib qoladi.</summary>
    public static (List<LabGraph> graphs, List<string> marks) Take(LabSample s)
    {
        var G = new Dictionary<string, LabGraph>(StringComparer.OrdinalIgnoreCase); var marks = new List<string>(); var keep = new List<LabResult>(); var meta = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase); LabGraph Get(string n) { if (!G.TryGetValue(n, out var g)) G[n] = g = new LabGraph { Name = n }; return g; }
        foreach (var r in s.Results)
        {
            var nm = r.Name != "" ? r.Name : r.Code; if (r.Type is "ED" or "RP") { var (b, fmt) = Blob(r.Value); if (b == null) continue; var m = Part.Match(nm); var key = m.Success && m.Groups[1].Value != "" ? m.Groups[1].Value : nm; var g = Get(key); if (fmt == "img") g.Image = b; else { g.Raw = b; g.Points = Pts(b, fmt); } continue; }
            if (nm.Contains("istogram", StringComparison.OrdinalIgnoreCase) || nm.Contains("cattergram", StringComparison.OrdinalIgnoreCase)) { var m = Part.Match(nm); if (m.Success) { var k = m.Groups[3].Value.ToLowerInvariant(); var v = Lab.ParseValue(r.Value).num ?? 0; if (k.Contains("line") || k is "left" or "right" or "middle") Get(m.Groups[1].Value).Lines.Add(v); else if (k == "meta length") meta[m.Groups[1].Value] = (int)v; } continue; }
            if (r.Type == "IS" && r.Value.Trim().ToUpperInvariant() is "T" or "F" or "TRUE" or "FALSE") { if (r.Value.Trim().ToUpperInvariant().StartsWith("T")) marks.Add(nm); continue; }
            keep.Add(r);
        }
        foreach (var (k, n) in meta) if (n is 2 or 4 && G.TryGetValue(k, out var g) && g.Points is { } p && g.Raw != null) g.Points = Pts(g.Raw, "u" + n); s.Results = keep; return (G.Values.Where(g => g.Image != null || g.Points != null).ToList(), marks);
    }
    byte[]? Raw; static double[] Pts(byte[] b, string f) => f switch { "f4" => Enumerable.Range(0, b.Length / 4).Select(i => (double)BitConverter.ToSingle(b, i * 4)).ToArray(), "u2" => Enumerable.Range(0, b.Length / 2).Select(i => (double)BitConverter.ToUInt16(b, i * 2)).ToArray(), "u4" => Enumerable.Range(0, b.Length / 4).Select(i => (double)BitConverter.ToUInt32(b, i * 4)).ToArray(), _ => b.Select(x => (double)x).ToArray() };
    /// <summary>HL7 «^Image^BMP^Base64^…», «^Application^Octet-stream^Base64^…» yoki siqilgan float qator.</summary>
    static (byte[]? b, string fmt) Blob(string v)
    {
        var f = v.Split('^'); var data = f.LastOrDefault(x => x.Length > 24) ?? ""; if (data == "") return (null, ""); byte[] b; try { b = Convert.FromBase64String(data.Trim()); } catch { return (null, ""); }
        if (v.Contains("deflate", StringComparison.OrdinalIgnoreCase)) try { using var z = b.Length > 2 && b[0] == 0x78 ? (Stream)new ZLibStream(new MemoryStream(b), CompressionMode.Decompress) : new DeflateStream(new MemoryStream(b), CompressionMode.Decompress); using var m = new MemoryStream(); z.CopyTo(m); b = m.ToArray(); } catch { return (null, ""); }
        bool img = b.Length > 8 && (b[0] == 'B' && b[1] == 'M' || b[0] == 0x89 && b[1] == 'P' || b[0] == 0xFF && b[1] == 0xD8 || b[0] == 'G' && b[1] == 'I'); return (b, img ? "img" : v.Contains("FLOAT", StringComparison.OrdinalIgnoreCase) ? "f4" : "u1");
    }
    public static LabGraph? Astm(string name, string field) { var (b, f) = Blob(field); if (b == null) return null; return f == "img" ? new LabGraph { Name = name, Image = b } : new LabGraph { Name = name, Points = Pts(b, f) }; }
}

/// <summary>Standartga tushmaydigan analizator uchun foydalanuvchi tuzgan qoida: regex, CSV, JSON yoki XML.</summary>
public static class CustomProto
{
    static string One(string t, string rx) { if (rx == "") return ""; var m = Regex.Match(t, rx, RegexOptions.IgnoreCase | RegexOptions.Multiline, TimeSpan.FromSeconds(1)); return m.Success ? (m.Groups.Count > 1 ? m.Groups[1].Value : m.Value).Trim() : ""; }
    static object? At(object? o, string path) { foreach (var k in path.TrimStart('$', '.').Split('.', StringSplitOptions.RemoveEmptyEntries)) o = o is Rec r ? r.GetValueOrDefault(k) : o is List<object?> l && int.TryParse(k, out var i) ? l.ElementAtOrDefault(i) : null; return o; }
    public static LabMessage Parse(string t, Rec f)
    {
        var m = new LabMessage { Proto = "MAXSUS" }; LabSample S(string sid) { var s = m.Samples.Find(q => q.Sid == sid); if (s == null) m.Samples.Add(s = new LabSample { Sid = sid }); return s; } void Add(LabSample s, string c, string v, string u = "", string fl = "") { if (c.Trim() != "" && v.Trim() != "") s.Results.Add(new LabResult { Code = c.Trim(), Name = c.Trim(), Value = v.Trim(), Unit = u.Trim(), Flag = fl.Trim(), Type = "NM" }); }
        switch (f.S("type", "regex"))
        {
            case "csv":
            {
                var sep = f.S("sep", ";") is var z && z is "tab" or "\\t" ? "\t" : z; var rows = t.Split('\n', '\r').Where(l => l.Trim() != "").Select(l => l.Split(sep).Select(q => q.Trim().Trim('"')).ToArray()).ToList(); int hd = f.I("head", 1); var h = hd > 0 && rows.Count > 0 ? rows[hd - 1] : Array.Empty<string>(); int C(string k) { var v = f.S(k); if (v == "") return -1; return int.TryParse(v, out var n) ? n - 1 : Array.FindIndex(h, q => q.Equals(v, StringComparison.OrdinalIgnoreCase)); } string G(string[] r, int i) => i >= 0 && i < r.Length ? r[i] : ""; int cs = C("c_sid"), cc = C("c_code"), cv = C("c_val"), cu = C("c_unit"), cf = C("c_flag");
                foreach (var r in rows.Skip(hd)) { var s = S(G(r, cs)); if (f.B("wide")) { for (int i = 0; i < r.Length && i < h.Length; i++) if (i != cs) Add(s, h[i], r[i]); } else Add(s, G(r, cc), G(r, cv), G(r, cu), G(r, cf)); } break;
            }
            case "json":
            {
                var o = J.Any(t); var L = f.S("samples") != "" ? At(o, f.S("samples")) as List<object?> ?? new() : new List<object?> { o }; foreach (var q in L) { var s = S(Val.S(At(q, f.S("sid", "sid")))); foreach (var r in (At(q, f.S("items", "results")) as List<object?> ?? new())) Add(s, Val.S(At(r, f.S("c_code", "code"))), Val.S(At(r, f.S("c_val", "value"))), Val.S(At(r, f.S("c_unit", "unit"))), Val.S(At(r, f.S("c_flag", "flag")))); } break;
            }
            case "xml":
            {
                var x = System.Xml.Linq.XDocument.Parse(t); string V(System.Xml.Linq.XElement e, string k) => k == "" ? "" : k.StartsWith('@') ? e.Attribute(k[1..])?.Value ?? "" : e.Descendants().FirstOrDefault(d => d.Name.LocalName == k)?.Value ?? e.Attribute(k)?.Value ?? ""; IEnumerable<System.Xml.Linq.XElement> N(System.Xml.Linq.XContainer e, string k) => e.Descendants().Where(d => d.Name.LocalName == k); var ss = f.S("samples") != "" ? N(x, f.S("samples")).ToList() : new() { x.Root! }; foreach (var q in ss) { var s = S(V(q, f.S("sid", "sid"))); foreach (var r in N(q, f.S("items", "result"))) Add(s, V(r, f.S("c_code", "code")), V(r, f.S("c_val", "value")), V(r, f.S("c_unit", "unit")), V(r, f.S("c_flag", "flag"))); } break;
            }
            default:
            {
                var blocks = f.S("split") != "" ? Regex.Split(t, f.S("split"), RegexOptions.Multiline) : new[] { t }; foreach (var b in blocks) { if (b.Trim() == "") continue; var s = S(One(b, f.S("sid"))); foreach (Match r in Regex.Matches(b, f.S("row"), RegexOptions.IgnoreCase | RegexOptions.Multiline, TimeSpan.FromSeconds(2))) Add(s, r.Groups["code"].Value, r.Groups["val"].Value, r.Groups["unit"].Value, r.Groups["flag"].Value); } break;
            }
        }
        m.Samples.RemoveAll(s => s.Results.Count == 0); return m;
    }
}
