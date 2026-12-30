using System.Security.Cryptography;
using System.Text;
namespace JohaLab;

/// <summary>Litsenziya fayli: imzolangan JSON. Ochiq kalit dasturda, yopiq kalit faqat muallifda. Fayl bo'lmasa yoki yig'ishda LITSENZIYA_SHART yoqilmagan bo'lsa, dastur cheklovsiz ishlaydi.</summary>
public static class Lic
{
#if LITSENZIYA_SHART
    public const bool Must = true;
#else
    public const bool Must = false;
#endif
    /// <summary>Sotiladigan bo'limlar va ularga kiradigan amallar (RPC boshlanishi).</summary>
    public static readonly (string k, string t, string[] rpc)[] Modules =
    {
        ("clinic", "Klinika: qabul, diagnostika, muolaja, operatsiya, statsionar", new[] { "cl.", "appt.", "course.", "proc.", "op.", "er.", "in.", "vit.", "st.", "use." }), ("finance", "Moliya: hamkorlar hisobi, bonus, ulush, rentabellik", new[] { "org.", "act.", "bonus.", "share.", "xp." }), ("stock", "Ombor", new[] { "inv.", "tube." }), ("qc", "Sifat nazorati (QC)", new[] { "qc." }), ("micro", "Mikrobiologiya", new[] { "mic.", "bp." }), ("bi", "Ko'p o'lchamli tahlil, SQL so'rov va shakllar", new[] { "cube.", "sqls.", "form." }), ("links", "Tashqi ulanishlar va API", new[] { "link.", "api.", "fhir." }), ("cab", "Hamkor, shifokor va bemor kabineti, mobil ilova", new[] { "cab." }), ("epay", "Onlayn to'lov, fiskal kassa, telefoniya", new[] { "epay.", "fisc.", "call." }), ("repl", "Zaxira server", new[] { "repl." })
    };
    static string Pub() { using var s = typeof(Lic).Assembly.GetManifestResourceStream("litsenziya.pub") ?? throw new Exception("ochiq kalit yo'q"); using var r = new StreamReader(s); return r.ReadToEnd(); }
    /// <summary>Imzoni tekshiradi. Noto'g'ri yoki o'zgartirilgan fayl rad etiladi.</summary>
    public static Rec Read(string text, string? pub = null)
    {
        try { var L = text.Replace("\r", "").Split('\n').Select(l => l.Trim()).Where(l => l != "" && !l.StartsWith("---")).ToList(); var p = string.Concat(L).Split('.'); if (p.Length != 2) throw new FormatException(); var b = Convert.FromBase64String(p[0]); using var k = ECDsa.Create(); k.ImportFromPem(pub ?? Pub()); if (!k.VerifyData(b, Convert.FromBase64String(p[1]), HashAlgorithmName.SHA256)) throw new JohaException("Litsenziya imzosi noto'g'ri: fayl o'zgartirilgan yoki bu dastur uchun emas"); return Rec.Parse(Encoding.UTF8.GetString(b)); }
        catch (Exception e) when (e is FormatException or CryptographicException or System.Text.Json.JsonException) { throw new JohaException("Bu JohaLAB litsenziya fayli emas"); }
    }
    public static string Write(Rec d, string pem) { using var k = ECDsa.Create(); k.ImportFromPem(pem); var b = Encoding.UTF8.GetBytes(d.Json()); var s = Convert.ToBase64String(b) + "." + Convert.ToBase64String(k.SignData(b, HashAlgorithmName.SHA256)); var o = new StringBuilder("----- JohaLAB litsenziyasi: " + d.S("org") + " -----\n"); for (int i = 0; i < s.Length; i += 64) o.Append(s, i, Math.Min(64, s.Length - i)).Append('\n'); return o.Append("-----\n").ToString(); }
    public static (string pem, string pub) NewKey() { using var k = ECDsa.Create(ECCurve.NamedCurves.nistP256); return (k.ExportPkcs8PrivateKeyPem(), k.ExportSubjectPublicKeyInfoPem()); }
}
