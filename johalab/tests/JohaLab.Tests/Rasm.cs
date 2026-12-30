using SkiaSharp;
namespace JohaLab.Tests;
/// <summary>Chek, talon va yorliqni rasmga chiqaradi: `dotnet run -- rasm PAPKA`. Ko'z bilan tekshirish uchun.</summary>
public static class Rasm
{
    public static Rec Data(bool paid) => Rec.Of("clinic", Rec.Of("name", "Namuna laboratoriyasi", "address", "Toshkent sh., Namuna ko'chasi, 1", "phone", "+998 71 200 00 00"), "at", Dt.Now, "due", Dt.Now + 14400, "no", "261230-029", "patient", "Karimova Nilufar Anvar qizi", "dob", 19920514, "card", "10245", "total", 265000, "disc", 13250, "disc_pct", 5, "paid", paid ? 251750 : 0, "settled", paid, "barcode", "261230-029", "bot", "https://t.me/namuna_laboratoriya_bot?start=r_12345_0123456789ABCD", "cashier", paid ? "Kassir" : "Registrator", "pays", paid ? new List<object?> { Rec.Of("at", Dt.Now, "name", "Naqd", "amount", 251750) } : new(), "items", new List<object?> { Rec.Of("name", "Umumiy qon tahlili", "price", 35000, "barcode", "2612300046", "cont", "EDTA (qon)"), Rec.Of("name", "Glyukoza", "price", 30000, "cito", true, "barcode", "2612300047", "cont", "Zardob, ivituvchi"), Rec.Of("name", "Tireotrop gormon (TTG)", "price", 85000, "barcode", "2612300047", "cont", "Zardob, ivituvchi"), Rec.Of("name", "Qalqonsimon bez UZD", "price", 115000, "kind", 4, "room_id", 4, "room", "UZD xonasi") }, "queue", new List<object?> { Rec.Of("id", 1, "no", 12, "prefix", "U", "room", "UZD xonasi", "rno", "4", "room_id", 4, "ahead", 3, "eta", 45) });
    public static Rec Smp(string code) => Rec.Of("patient", "Karimova Nilufar Anvar qizi", "dob", "14.05.1992", "sex", "A", "age", "34 yosh", "cito", "CITO", "barcode", code, "tube", "EDTA", "tests", "CBC, СОЭ", "no", "261230-029", "date", "30.12.2026 11:40", "copies", 1);
    public static void Run(string dir)
    {
        Directory.CreateDirectory(dir); void Save(SKBitmap b, string n) { using var f = File.Create(Path.Combine(dir, n + ".png")); b.Encode(f, SKEncodedImageFormat.Png, 100); }
        foreach (var p in new[] { false, true }) foreach (var w in new[] { "80", "58" }) { var cfg = Docs.ReceiptCfg(); cfg["width"] = w; foreach (var (k, _, d) in Docs.Slips(Data(p), cfg)) using (var b = d.Bitmap(0, 203)) Save(b, $"{(p ? "tolangan" : "royxat")}_{w}_{k}"); }
        foreach (var dpi in new[] { 203, 300 }) { using var l = Docs.Label(Rec.Parse(Docs.DefaultLabel()), new[] { Smp("2612300046") }, dpi); using var b = l.Bitmap(0, dpi); Save(b, "yorliq_" + dpi); File.WriteAllBytes(Path.Combine(dir, $"yorliq_{dpi}.ezpl"), Docs.Raw(l, "ezpl", dpi)); }
    }
}
