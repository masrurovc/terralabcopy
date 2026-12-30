using System.IO.Compression;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
namespace JohaLab.Mobile;

public sealed class ApiError(string msg, string code = "") : Exception(msg) { public string Code => code; }

/// <summary>Telefonga xos ishlar: fayl ochish, shtrix-kod surati, xavfsiz saqlash.</summary>
public interface IPlat { string Dir { get; } Task OpenPdf(byte[] b, string name); Task<string?> Scan(); string Protect(string s); string Unprotect(string s); void Vibrate(); }

/// <summary>JohaLAB serveriga ulanish. Birinchi ulanishda server izi eslab qolinadi, keyin boshqa server rad etiladi.</summary>
public static class Api
{
    public static IPlat Plat = null!; static HttpClient? h; public static string Host = "", Token = "", Seen = ""; public static Rec Me = new(), Boot = new(); public static Rec Cfg = new(); static string F => Path.Combine(Plat.Dir, "sozlama.json");
    public static void LoadCfg() { try { if (File.Exists(F)) Cfg = Rec.Parse(File.ReadAllText(F)); } catch { Cfg = new(); } } public static void Put(string k, object? v) { Cfg[k] = v; try { File.WriteAllText(F, Cfg.Json()); } catch { } }
    public static bool Can(string p) => Me.Arr("perms").Select(Val.S).Any(x => p.Split('|').Contains(x)); public static string Kind => Me.S("kind");
    public static void Connect(string host) { host = host.Trim().Replace("https://", "").TrimEnd('/'); if (!host.Contains(':')) host += ":47100"; Host = host; h?.Dispose(); h = new HttpClient(new HttpClientHandler { ServerCertificateCustomValidationCallback = (_, c, _, _) => { Seen = Convert.ToHexString(SHA256.HashData(c!.RawData)); var was = Cfg.R("iz")?.S(Host) ?? ""; return was == "" || was == Seen; } }) { Timeout = TimeSpan.FromSeconds(30) }; }
    /// <summary>Server izini eslab qolish: birinchi muvaffaqiyatli kirishdan keyin.</summary>
    public static void Trust() { var z = new Rec(Cfg.R("iz") ?? new()); z[Host] = Seen; Put("iz", z); }
    public static async Task<object?> C(string m, params object?[] kv) => await Call(m, Rec.Of(kv));
    public static async Task<object?> Call(string m, Rec a, bool retry = true)
    {
        if (h == null) throw new ApiError("Server manzili kiritilmagan", "net"); HttpResponseMessage r; try { var q = new HttpRequestMessage(HttpMethod.Post, $"https://{Host}/rpc") { Content = new StringContent(Rec.Of("m", m, "a", a).Json(), Encoding.UTF8, "application/json") }; if (Token != "") q.Headers.Add("X-T", Token); r = await h.SendAsync(q); }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException) { var was = Cfg.R("iz")?.S(Host) ?? ""; throw was != "" && Seen != "" && was != Seen ? new ApiError("Server almashgan yoki ulanish xavfsiz emas. Laboratoriyaga murojaat qiling.", "cert") : new ApiError("Server bilan aloqa yo'q. Internet va server manzilini tekshiring.", "net"); }
        using (r) { if ((int)r.StatusCode == 403) throw new ApiError("Bu tarmoqdan ulanishga ruxsat yo'q", "net"); if (!r.IsSuccessStatusCode) throw new ApiError("Server javob bermadi: " + (int)r.StatusCode, "net"); Stream s = await r.Content.ReadAsStreamAsync(); if (r.Headers.Contains("X-Z")) s = new BrotliStream(s, CompressionMode.Decompress); using var rd = new StreamReader(s, Encoding.UTF8); var o = Rec.Parse(await rd.ReadToEndAsync()); if (o.B("ok")) return o["d"]; if (o.S("code") == "login" && retry && await Resume()) return await Call(m, a, false); throw new ApiError(o.S("err"), o.S("code")); }
    }
    public static async Task<Rec> R(string m, params object?[] kv) => await C(m, kv) as Rec ?? new(); public static async Task<List<Rec>> L(string m, params object?[] kv) => (await C(m, kv) as List<object?>)?.OfType<Rec>().ToList() ?? new();
    static async Task In(Rec me) { Me = me; Token = me.S("token"); Trust(); Boot = await R(Kind != "" ? "cab.boot" : "sys.boot"); await Names(); }
    /// <summary>Tahlil va bo'lim nomlari tanlangan tilda (katalogda ruscha yoki inglizcha nomi bo'lsa).</summary>
    public static async Task Names() { Til.Names = new(); if (Til.Lang is "ru" or "en" && Token != "") try { Til.Names = (await R(Kind != "" ? "cab.names" : "sys.names", "lang", Til.Lang)).ToDictionary(p => p.Key, p => Val.S(p.Value)); } catch (ApiError) { } }
    static string Dev => "Telefon, " + Environment.MachineName; const string Ver = "mobil";
    public static async Task Login(string l, string p) { Token = ""; await In(await R("auth.login", "login", l, "pass", p, "host", Dev, "ver", Ver)); Put("kirish", Rec.Of("t", "x", "l", l, "p", Plat.Protect(p))); }
    public static async Task Enter(string kind, string phone, string code) { Token = ""; var me = await R("cab.enter", "kind", kind, "phone", phone, "code", code, "host", Dev, "ver", Ver); await In(me); Put("kirish", Rec.Of("t", kind, "l", phone, "p", Plat.Protect(me.S("dev")))); }
    /// <summary>Seans tugagan bo'lsa saqlangan kalit bilan jim qayta kiradi.</summary>
    public static async Task<bool> Resume() { var k = Cfg.R("kirish"); if (k == null || k.S("p") == "") return false; try { var s = Plat.Unprotect(k.S("p")); Token = ""; var me = k.S("t") == "x" ? await Call("auth.login", Rec.Of("login", k.S("l"), "pass", s, "host", Dev, "ver", Ver), false) as Rec : await Call("cab.resume", Rec.Of("dev", s, "host", Dev, "ver", Ver), false) as Rec; if (me == null) return false; await In(me); return !Me.B("must"); } catch (ApiError e) when (e.Code != "net") { Put("kirish", new Rec()); return false; } }
    public static async Task Out() { try { var k = Cfg.R("kirish"); if (k?.S("t") is "pat" or "doc") await C("cab.forget", "dev", Plat.Unprotect(k!.S("p"))); await C("auth.logout"); } catch (ApiError) { } Put("kirish", new Rec()); Token = ""; Me = new(); }
}

/// <summary>Shtrix-kod o'qish: rasm RGB baytlaridan.</summary>
public static class Scan { public static string? Decode(byte[] rgb, int w, int h) { var rd = new ZXing.BarcodeReaderGeneric { AutoRotate = true, Options = new ZXing.Common.DecodingOptions { TryHarder = true, TryInverted = true, PossibleFormats = new[] { ZXing.BarcodeFormat.CODE_128, ZXing.BarcodeFormat.CODE_39, ZXing.BarcodeFormat.EAN_13, ZXing.BarcodeFormat.ITF, ZXing.BarcodeFormat.QR_CODE, ZXing.BarcodeFormat.DATA_MATRIX } } }; return rd.Decode(new ZXing.RGBLuminanceSource(rgb, w, h, ZXing.RGBLuminanceSource.BitmapFormat.RGB24))?.Text; } }
