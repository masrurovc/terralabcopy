using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace JohaLab.Client;

/// <summary>Klavishlar xaritasi: umumiy va har oynaning o'ziniki. F1 shu ro'yxatni ochadi.</summary>
public static class KeyMap
{
    static readonly (string k, string t)[] All = { ("F1", "shu ro'yxat"), ("F2", "yangi buyurtma"), ("F3", "umumiy qidiruv va skaner maydoni"), ("F5", "yangilash"), ("F10", "saqlash"), ("Ctrl+Enter", "muloqot oynasida saqlash"), ("Esc", "muloqotni yopish yoki qidiruvni tozalash"), ("Ctrl+Tab", "keyingi oyna"), ("Ctrl+W", "oynani yopish"), ("Alt+←, Alt+→", "oynani chap yoki o'ng yarmiga qo'yish"), ("Alt+↑, Alt+↓", "oynani to'liq ochish, kichraytirish va yig'ish"), ("Probel, Insert", "belgilash yoki belgini olish, keyin pastga"), ("Ctrl+A", "hammasini belgilash yoki tozalash"), ("Enter", "ochish, yozish yoki keyingi maydon"), ("Ctrl+C", "qatorni nusxalash"), ("Home, End", "ro'yxat boshi va oxiri") };
    static readonly Dictionary<string, (string t, (string, string)[] k)> By = new()
    {
        ["neworder"] = ("Yangi buyurtma", new[] { ("F4", "bemor qidiruvi"), ("F6", "tahlil qidiruvi"), ("F8", "CITO"), ("F9", "oxirgi buyurtma cheki"), ("F10", "saqlash"), ("Enter", "keyingi maydon, topilgan tahlilni qo'shish"), ("Probel", "tahlilni belgilash yoki olish"), ("Ctrl+A", "ochiq guruhdagi hamma tahlil"), ("+ va −, chap va o'ng", "daraxt shoxini ochish va yopish") }),
        ["results"] = ("Natija kiritish", new[] { ("Enter", "natija yozish, keyingi ko'rsatkich"), ("Probel", "jurnalda qatorni belgilash; ko'rsatkichda blankda chiqish belgisi"), ("Tab", "keyingi katak"), ("F4", "jonli blank"), ("F6", "qidiruv"), ("F7", "leykoformula"), ("F8", "butun buyurtma"), ("F9", "tasdiqlash; tasdiqlangan bo'lsa blank"), ("F10", "saqlash"), ("F2, Ctrl+Tab", "izohda keyingi ___ joyi"), ("Pistolet", "probirkani qabul qiladi va natijasini ochadi") }),
        ["issue"] = ("Natija berish", new[] { ("Probel", "buyurtma yoki tahlilni belgilash"), ("F6", "to'lov olish"), ("F9", "chop etish"), ("Ctrl+S", "PDF saqlash"), ("Ctrl+P", "chop etish"), ("Ctrl+F", "blankda matn qidirish"), ("Ctrl++, Ctrl+−", "kattalashtirish va kichraytirish") }), ["cash"] = ("Kassa", new[] { ("F10", "to'lovni qabul qilish"), ("F6", "naqd: bemor bergan pulni yozish"), ("F2", "karta bilan to'lov"), ("F9", "chek"), ("Enter", "bemor tahlillari") }),
        ["orders"] = ("Bemorlar ro'yxati", new[] { ("Enter, F4", "bemor tahlillarini kichik oynada ochish"), ("F6", "to'lov olish"), ("F8", "probirka yorliqlari"), ("F9", "chek"), ("Probel", "bemorni belgilash"), ("Esc", "kichik oynani yopish") }), ["patients"] = ("Bemor kartalari", new[] { ("Enter, F4", "bemorning barcha tahlillari"), ("Probel", "belgilash (birlashtirish uchun ikkita)") }), ["doctor"] = ("Shifokor qabuli", new[] { ("F4", "keyingi bemorni chaqirish"), ("F2, Ctrl+Tab", "matnda keyingi ___ joyi"), ("F9", "chop etish"), ("F10", "saqlash va yakunlash") }), ["diag"] = ("Diagnostika xonalari", new[] { ("F4", "keyingi bemorni chaqirish"), ("F2, Ctrl+Tab", "matnda keyingi ___ joyi"), ("F9", "chop etish"), ("F10", "saqlash va yakunlash") })
    };
    public static async Task Open(string view)
    {
        static Control Tbl(string h, IEnumerable<(string, string)> K) { var p = U.V(0, U.T(h, "h2").M(0, 0, 0, 8)); foreach (var (k, t) in K) { var ks = U.H(5); var parts = k.Split(", "); foreach (var (x, i) in parts.Select((x, i) => (x, i))) { if (i > 0) ks.Children.Add(U.T("yoki", "dim")); foreach (var (z, j) in x.Split('+').Where(z => z.Trim() != "" || x.Trim() == "+").Select((z, j) => (z, j))) { if (j > 0) ks.Children.Add(U.Tx("+", "dim")); ks.Children.Add(new Border { MinWidth = 26, Height = 22, Padding = new(7, 0), CornerRadius = new(4), Child = new TextBlock { Text = Tr.T(z == "" ? "+" : z), FontSize = 12, FontWeight = FontWeight.SemiBold, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center } }.Bg("Tray").Ln("Line", new Thickness(1, 1, 1, 2))); } } p.Children.Add(new Border { Padding = new(0, 5), Child = U.Cols("186,*", ks.At(HorizontalAlignment.Left), U.T(t, "wrap")) }.Ln("Line2", new Thickness(0, 0, 0, 1))); } return p.At(HorizontalAlignment.Stretch, VerticalAlignment.Top); }
        var own = By.GetValueOrDefault(view); if (own.k != null && !Net.Can("fin.pay")) own.k = own.k.Where(k => !k.Item2.Contains("to'lov")).ToArray(); var body = own.k != null ? U.Cols("*,28,*", Tbl(own.t, own.k), null, Tbl("Hamma oynada", All)) : Tbl("Hamma oynada", All); await new Dlg("Klavishlar", body, own.k != null ? 940 : 520, icon: "keyboard").Open();
    }
}
