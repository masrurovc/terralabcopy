using System.Text.RegularExpressions;
namespace JohaLab;

/// <summary>Natija maydoniga tushib qolgan shtrix-kod qoldig'ini taniydi. Pistolet klaviatura kabi yozadi: kod yarmida uzilsa, qoldig'i natijaga qo'shilib qolishi mumkin.</summary>
public static partial class Qoldiq
{
    [GeneratedRegex(@"\d{6}-\d{3}")] private static partial Regex Raqam();
    /// <summary>Qiymatda buyurtma raqami, chek QR kodi yoki probirka kodining boshi (kamida 6 raqam) bormi. <paramref name="bosh"/>: shu raqamlar bilan boshlanadigan probirka bormi.</summary>
    public static bool Bor(string? v, Func<string, bool> bosh)
    {
        if (string.IsNullOrEmpty(v) || v.Length < 6) return false; if (v.Contains("JLN;") || v.Contains("start=r_") || Raqam().IsMatch(v)) return true;
        if (v.Any(char.IsLetter)) { var m = Regex.Match(v, @"\d{8,}"); return m.Success && bosh(m.Value); }
        var d = new string(v.Where(char.IsAsciiDigit).ToArray()); if (d.Length < 7) return false;
        // oxiri kod boshiga o'xshasa: «7» + «2612310»; butun qiymat kod boshi bo'lsa ham
        for (int n = Math.Min(d.Length, 14); n >= 6; n--) if (bosh(d[^n..])) return true;
        // to'liq kod o'rtada qolgan bo'lsa
        for (int i = 0; i + 10 <= d.Length; i++) if (bosh(d.Substring(i, 10))) return true; return false;
    }
    public const string Xabar = "Qiymatga shtrix-kod raqami qo'shilib qolgan, natija yozilmadi. Qiymatni qaytadan yozing";
}
