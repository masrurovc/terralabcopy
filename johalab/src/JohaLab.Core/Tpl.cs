using System.Text;
using System.Text.RegularExpressions;
namespace JohaLab;

/// <summary>Matn shabloni: {maydon}, {#ro'yxat}…{/ro'yxat}, {?maydon}…{/?maydon}. Tashqi dasturga yuboriladigan JSON, XML, SQL yoki CSV shu bilan tuziladi.</summary>
public static class Tpl
{
    public static string Fill(string t, Rec d, string esc = "")
    {
        t = Regex.Replace(t, @"\{#(\w+)\}([\s\S]*?)\{/\1\}", m => { var L = d.Rs(m.Groups[1].Value); var b = new StringBuilder(); for (int i = 0; i < L.Count; i++) { var r = new Rec(d); foreach (var (k, v) in L[i]) r[k] = v; r["n"] = i + 1; r["sep"] = i < L.Count - 1 ? "," : ""; b.Append(Fill(m.Groups[2].Value, r, esc)); } return b.ToString(); });
        t = Regex.Replace(t, @"\{\?(\w+)\}([\s\S]*?)\{/\?\1\}", m => Val.S(d.GetValueOrDefault(m.Groups[1].Value)) is not ("" or "0") ? Fill(m.Groups[2].Value, d, esc) : "");
        return Regex.Replace(t, @"\{(\w+)\}", m => d.ContainsKey(m.Groups[1].Value) ? E(d[m.Groups[1].Value], esc) : m.Value);
    }
    static string E(object? v, string esc) { var s = v is double x ? x.ToString("0.############", System.Globalization.CultureInfo.InvariantCulture) : Val.S(v); return esc switch { "json" => System.Text.Json.JsonEncodedText.Encode(s, System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping).ToString(), "xml" => System.Security.SecurityElement.Escape(s) ?? "", "csv" => s.Contains(';') || s.Contains('"') || s.Contains('\n') ? "\"" + s.Replace("\"", "\"\"") + "\"" : s, "url" => Uri.EscapeDataString(s), _ => s }; }
}
