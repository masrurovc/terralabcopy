using SkiaSharp;
namespace JohaLab;

/// <summary>Chek, navbat taloni va bo'sh yo'llanma. Termoprinter faqat qora rang chiqaradi, shuning uchun ajratish yo'g'onlik, o'lcham va teskari yo'lak bilan.</summary>
public static partial class Docs
{
    /// <summary>Chek sozlamasi: har biri Sozlamalar, Chek bo'limida o'zgaradi.</summary>
    public static Rec ReceiptCfg() => Rec.Of("width", "80", "lang", "uz", "title_reg", "", "title_paid", "", "logo", true, "logo_h", "l", "bot_reg", false, "split", "0", "tube", true, "bar", true, "prices", true, "pays", true, "ready", true, "staff", true, "bot", true, "eta", true, "phone", false, "contact", "", "note", "", "foot", "", "copies", "1");
    static readonly Dictionary<string, (string uz, string ru, string en)> RT = new()
    {
        ["reg"] = ("Ro'yxatdan o'tish cheki", "Талон регистрации", "Registration slip"), ["paid"] = ("To'lov cheki", "Кассовый талон", "Payment receipt"), ["pay"] = ("Kassada to'lang", "Оплатите в кассе", "Pay at the cash desk"), ["show"] = ("Shu chekni kassirga ko'rsating. Natija to'lovdan keyin beriladi.", "Покажите этот талон кассиру. Результат выдаётся после оплаты.", "Show this slip to the cashier. Results are released after payment."), ["debt"] = ("Qarzga ruxsat berildi", "Разрешено в долг", "On credit"), ["free"] = ("Bepul", "Бесплатно", "Free of charge"), ["stamp"] = ("To'landi", "Оплачено", "Paid"), ["due"] = ("To'lanmagan", "Не оплачено", "Unpaid"), ["org"] = ("Tashkilot to'laydi", "Оплачивает организация", "Paid by organisation"), ["patient"] = ("Bemor", "Пациент", "Patient"), ["dob"] = ("Tug'ilgan sana", "Дата рождения", "Date of birth"), ["phone"] = ("Telefon", "Телефон", "Phone"), ["card"] = ("Karta", "Карта", "Card"),
        ["sample"] = ("Namuna", "ID пробы", "Sample"), ["sub"] = ("Jami", "Сумма", "Subtotal"), ["disc"] = ("Chegirma", "Скидка", "Discount"), ["cbu"] = ("Keshbekdan", "Из кэшбэка", "Cashback used"), ["cbe"] = ("Keshbek qo'shildi", "Начислен кэшбэк", "Cashback earned"), ["cbb"] = ("Kartada keshbek", "Остаток кэшбэка", "Cashback balance"), ["sum"] = ("Jami summa", "Итого", "Total"), ["total"] = ("To'lanadi", "К оплате", "Total"), ["got"] = ("To'landi", "Оплачено", "Paid"), ["left"] = ("Qoldi", "Остаток", "Remaining"), ["ready"] = ("Natija tayyor bo'ladi", "Результат будет готов", "Results ready"),
        ["staff"] = ("Xodim", "Сотрудник", "Staff"), ["scan0"] = ("Natijani olishda shu kodni ko'rsating.", "Покажите этот код при получении результата.", "Show this code when you collect your results."), ["scan"] = ("Natijani Telegramda oling. Kodni telefon kamerasi bilan oching va Start tugmasini bosing. Raqam yozish shart emas: natija tayyor bo'lganda o'zi keladi.", "Результат придёт в Telegram. Наведите камеру телефона на код и нажмите Start. Номер вводить не нужно: результат придёт сам.", "Get your results in Telegram. Point the phone camera at the code and press Start. No phone number needed."), ["ticket"] = ("Navbat taloni", "Талон очереди", "Queue ticket"), ["room"] = ("xona", "кабинет", "room"), ["ahead"] = ("Oldingizda {0} kishi, taxminan {1} daqiqa", "Перед вами {0} чел., примерно {1} мин.", "{0} ahead of you, about {1} min"), ["next"] = ("Navbat sizniki, kirishingiz mumkin", "Ваша очередь, можно входить", "You are next"), ["foot"] = ("Sog' bo'ling!", "Будьте здоровы!", "Stay healthy!"), ["lab"] = ("Laboratoriya", "Лаборатория", "Laboratory"), ["service"] = ("Xizmatlar", "Услуги", "Services"), ["som"] = ("so'm", "сум", "UZS"), ["cancel"] = ("qaytarildi", "возврат", "refund")
    };
    sealed record Ln(char K, string A = "", string B = "", double S = 8, bool Bold = false, bool Mid = false, double Ind = 0, char Al = 'l', int E = -1);

    /// <summary>Chek bo'laklari. Administrator tartibini, kattaligini o'zgartiradi, keraksizini o'chiradi, orasiga o'zinikini qo'shadi.</summary>
    public static readonly (string t, string n)[] RcpParts = { ("logo", "Logotip"), ("name", "Laboratoriya nomi"), ("addr", "Manzil va telefon"), ("title", "Chek nomi"), ("state", "Summa yoki «To'landi» belgisi"), ("no", "Buyurtma raqami va vaqti"), ("patient", "Bemor"), ("bar", "Shtrix-kod"), ("items", "Tahlillar ro'yxati"), ("sums", "Jami summa"), ("pays", "To'lovlar ro'yxati"), ("ready", "Tayyor bo'lish vaqti"), ("rooms", "Xonalar navbati"), ("prep", "Tayyorgarlik eslatmasi"), ("staff", "Xodim ismi"), ("qr", "Natija QR kodi"), ("contact", "Aloqa ma'lumotlari"), ("note", "Eslatma"), ("foot", "Pastdagi tilak") };
    /// <summary>Qo'shsa bo'ladigan elementlar.</summary>
    public static readonly (string t, string n)[] RcpAdd = { ("text", "Matn"), ("image", "Rasm"), ("myqr", "QR kod (o'z havolangiz)"), ("mybar", "Shtrix-kod"), ("line", "Chiziq"), ("space", "Bo'sh joy") };
    /// <summary>Navbat taloni bo'laklari.</summary>
    public static readonly (string t, string n)[] TicParts = { ("name", "Laboratoriya nomi"), ("troom", "Xona"), ("tnum", "Navbat raqami"), ("tpat", "Bemor"), ("teta", "Kutish vaqti"), ("titems", "Xizmatlar"), ("tno", "Buyurtma raqami va vaqti"), ("foot", "Pastdagi tilak") };
    /// <summary>O'chirib bo'lmaydigan bo'laklar: joyi va kattaligi o'zgaradi, lekin har doim chiqadi.</summary>
    public static bool Must(string kind, string t) => kind switch { "paid" => t is "no" or "patient" or "state" or "qr", "reg" => t is "no" or "patient" or "state", _ => t is "troom" or "tnum" };
    /// <summary>Bo'laklar tartibi: reg (ro'yxat cheki), paid (to'lov cheki), tic (navbat taloni). Saqlangani, yo'q bo'lsa eski belgilar bo'yicha. Majburiylari hech qachon tushib qolmaydi.</summary>
    public static List<Rec> RcpLayout(Rec cfg, string kind)
    {
        var P = kind == "tic" ? TicParts : RcpParts; List<Rec> L; if (cfg["els_" + kind] is List<object?> o && o.Count > 0) { L = o.OfType<Rec>().Select(e => new Rec(e)).ToList(); foreach (var ((t, _), i) in P.Select((p, i) => (p, i))) if (L.All(e => e.S("t") != t)) L.Insert(Math.Min(i, L.Count), Rec.Of("t", t, "on", false, "k", 100)); }
        else { double lk = cfg.S("logo_h", "l") switch { "s" => 45, "m" => 70, _ => 100 }; L = P.Select(p => Rec.Of("t", p.t, "on", p.t switch { "logo" or "bar" or "pays" or "ready" or "staff" => cfg.B(p.t), "teta" => cfg.B("eta"), "qr" => kind == "paid" || cfg.B("bot_reg"), _ => true }, "k", p.t == "logo" ? lk : 100)).ToList(); } foreach (var e in L) if (Must(kind, e.S("t"))) e["on"] = true; return L;
    }

    /// <summary>Bitta buyurtma uchun chiqadigan qog'ozlar: umumiy chek va har xonaga alohida navbat taloni.</summary>
    public static List<(string key, string name, Doc doc)> Slips(Rec d, Rec cfg)
    {
        var L = new List<(string, string, Doc)>(); string X(string k) => RT[k] is var t && cfg.S("lang") == "ru" ? t.ru : cfg.S("lang") == "en" ? t.en : t.uz; double w = cfg.S("width") == "58" ? 50 : 74; var q = d.Rs("queue"); string sp = cfg.S("split", "0"); bool svc = d.Rs("items").Any(i => i.I("kind") >= 3), lab = d.Rs("items").Any(i => i.I("kind") < 3);
        if (sp == "1" && svc && lab) { L.Add(("lab", X("lab"), Paper(Main(d, cfg, X, i => i.I("kind") < 3, false), w, d))); L.Add(("svc", X("service"), Paper(Main(d, cfg, X, i => i.I("kind") >= 3, false), w, d))); } else L.Add((Paid(d) ? "paid" : "reg", X(Paid(d) ? "paid" : "reg"), Paper(Main(d, cfg, X, _ => true, q.Count > 0 && sp == "2"), w, d)));
        if (sp != "2") foreach (var t in q) L.Add(("q" + t.S("id"), X("ticket") + ": " + t.S("room"), Paper(Ticket(d, t, cfg, X), w, d))); return L;
    }
    static bool Paid(Rec d) => d.L("total") > 0 && d.L("paid") >= d.L("total") - d.L("disc"); /// <summary>Kassaga borish shart emas: to'langan, tashkilot to'laydi, bepul yoki qarzga ruxsat berilgan.</summary>
    static bool Settled(Rec d) => d.ContainsKey("settled") ? d.B("settled") : Paid(d) || d.B("pay_org"); static string M(object? v) => Fmt.Money(v);
    static string RF(string f, Rec d) { var c = d.R("clinic") ?? new Rec(); long left = d.L("total") - d.L("disc") - d.L("paid"); return System.Text.RegularExpressions.Regex.Replace(f, @"\{(\w+)\}", m => m.Groups[1].Value switch { "clinic" => c.S("name"), "address" => c.S("address"), "clinic_phone" => c.S("phone"), "dob" => Dt.YmdStr(d.L("dob")), "phone" => Fmt.PhoneNice(d.S("phone")), "date" => Dt.Full(d.L("at")), "ready" => Dt.Full(d.L("due")), "sum" => M(d.L("total") - d.L("disc")), "paid" => M(d["paid"]), "left" => M(Math.Max(0, left)), var k => d.S(k) }); }
    static List<Ln> Main(Rec d, Rec cfg, Func<string, string> X, Func<Rec, bool> f, bool rooms)
    {
        bool paid = Paid(d), org = d.B("pay_org"), ok = Settled(d); var its = d.Rs("items").Where(f).ToList(); bool part = its.Count < d.Rs("items").Count, pr = cfg.B("prices"); var c = d.R("clinic") ?? new Rec(); long left = d.L("total") - d.L("disc") - d.L("paid"); List<Ln> Part(Rec e)
        {
            var L = new List<Ln>(); void It(Rec i, double ind) { string n = (cfg.S("lang") == "ru" ? i.S("name_ru", i.S("name")) : i.S("name")) + (i.B("cito") ? "  CITO" : ""); L.Add(new(pr ? 'p' : 't', n, pr ? M(i["price"]) : "", 8, false, false, ind)); } char al = e.S("a", "c")[0]; switch (e.S("t"))
            {
                case "logo": L.Add(new('o', S: 88)); break; case "name": L.Add(new('t', c.S("name"), S: 14, Bold: true, Mid: true)); break; case "addr": foreach (var q in new[] { c.S("address"), c.S("phone") }) if (q != "") L.Add(new('t', q, S: 7.6, Mid: true)); L.Add(new('g', S: 3)); break;
                case "title": { var tt = paid ? cfg.S("title_paid") : cfg.S("title_reg"); L.Add(new('t', tt != "" ? tt : X(paid ? "paid" : "reg"), S: 8.4, Mid: true)); break; }
                case "state": L.Add(new('i', org ? X("org") : paid ? X("stamp") : d.L("debt_ok") > 0 ? X("debt") : left <= 0 ? X("free") : $"{X("pay")}: {M(left)} {X("som")}", ok ? "1" : "", ok ? 12 : 13)); if (!ok) L.Add(new('t', X("show"), S: 7.8, Mid: true)); break;
                case "no": if (cfg.S("width") == "58") { L.Add(new('t', "№ " + d.S("no"), S: 12, Bold: true)); L.Add(new('t', Dt.Full(d.L("at")), S: 8)); } else L.Add(new('p', "№ " + d.S("no"), Dt.Full(d.L("at")), 11, true)); break;
                case "patient": L.Add(new('t', d.S("patient"), S: 10, Bold: true)); L.Add(new('p', X("dob"), Dt.YmdStr(d.L("dob")))); if (cfg.B("phone") && d.S("phone") != "") L.Add(new('p', X("phone"), Fmt.PhoneNice(d.S("phone")))); if (d.S("card") != "") L.Add(new('p', X("card"), d.S("card"))); break;
                case "bar": L.Add(new('b', d.S("barcode", d.S("no")))); break;
                case "items": L.Add(new('h')); if (cfg.B("tube")) { foreach (var g in its.GroupBy(i => i.S("barcode"))) { if (g.Key != "") L.Add(new('u', $"{X("sample")} {g.Key}", g.First().S("cont"), 8, true)); foreach (var q in g.GroupBy(i => g.Key == "" && i.I("kind") >= 3 ? i.S("room") : "")) { if (q.Key != "") L.Add(new('t', q.Key, S: 8, Bold: true)); foreach (var i in q) It(i, g.Key != "" || q.Key != "" ? 8 : 0); } } } else foreach (var i in its) It(i, 0); break;
                case "sums":
                    {
                        L.Add(new('h')); long sum = its.Sum(i => i.L("price")); if (part) { L.Add(new('p', X("sub"), M(sum) + " " + X("som"), 10, true)); break; } if (d.L("disc") > 0) { L.Add(new('p', X("sub"), M(d["total"]))); L.Add(new('p', X("disc") + (d.D("disc_pct") > 0 ? $" {Fmt.Num(d.D("disc_pct"), -1)}%" : ""), "−" + M(d["disc"]))); } if (d.L("cb_used") > 0) L.Add(new('p', X("cbu"), "−" + M(d["cb_used"]))); L.Add(new('p', X(paid ? "sum" : "total"), M(d.L("total") - d.L("disc")) + " " + X("som"), 12, true));
                        if (org) break; if (d.L("paid") > 0) L.Add(new('p', X("got"), M(d["paid"]))); if (left > 0 && d.L("paid") > 0) L.Add(new('p', X("left"), M(left) + " " + X("som"), 9.5, true)); if (d.L("cb_got") > 0) L.Add(new('p', X("cbe"), "+" + M(d["cb_got"]))); if (d.L("cb_bal") > 0) L.Add(new('p', X("cbb"), M(d["cb_bal"]))); break;
                    }
                case "pays": if (!org && !part && d.Rs("pays").Count > 0) { L.Add(new('h')); foreach (var p in d.Rs("pays")) L.Add(new('p', $"{Dt.Short(p.L("at"))}  {p.S("name")}{(p.L("amount") < 0 ? ", " + X("cancel") : "")}", M(p["amount"]), 7.6)); } break;
                case "ready": if (d.L("due") > 0 && its.Any(i => i.I("kind") < 3)) { L.Add(new('h')); L.Add(new('p', X("ready"), Dt.Full(d.L("due")), 8.6, true)); } break;
                case "rooms": if (rooms) { L.Add(new('h')); foreach (var t in d.Rs("queue")) L.Add(new('p', t.S("room") + (t.S("rno") != "" ? $", {t.S("rno")}-{X("room")}" : ""), t.S("prefix") + t.S("no"), 12, true)); } break;
                case "prep": if (d.S("prep") != "") L.Add(new('t', d.S("prep"), S: 7.4)); break; case "staff": if (d.S("cashier") != "") L.Add(new('p', X("staff"), d.S("cashier"), 7.6)); break;
                case "qr": if (d.S("bot") != "") { L.Add(new('h')); L.Add(new('q', d.S("bot"), X(d.B("botless") ? "scan0" : "scan"))); } break;
                case "contact": if (cfg.S("contact") != "") { L.Add(new('h')); foreach (var q in cfg.S("contact").Split('\n')) if (q.Trim() != "") L.Add(new('t', q.Trim(), S: 7.6, Mid: true)); } break; case "note": if (cfg.S("note") != "") L.Add(new('t', cfg.S("note"), S: 7.4, Mid: true)); break; case "foot": L.Add(new('g', S: 3)); L.Add(new('t', cfg.S("foot") != "" ? cfg.S("foot") : X("foot"), S: 9, Bold: true, Mid: true)); break;
                default: return Own(e, d, al);
            }
            return L;
        }
        return Els(RcpLayout(cfg, ok ? "paid" : "reg"), Part);
    }
    /// <summary>Administrator qo'shgan elementlar: matn, reklama rasmi, QR kod, shtrix-kod, chiziq, bo'sh joy.</summary>
    static List<Ln> Own(Rec e, Rec d, char al)
    {
        var L = new List<Ln>(); switch (e.S("t"))
        {
                case "text": foreach (var q in RF(e.S("text"), d).Split('\n')) L.Add(new('t', q == "" ? " " : q, S: Math.Clamp(e.D("s", 8), 4, 60), Bold: e.B("b"), Mid: al == 'c', Al: al)); break; case "image": if (e.S("img") != "") L.Add(new('m', e.S("img"), S: Math.Clamp(e.D("h", 40), 6, 500), Al: al)); break;
                case "myqr": if (RF(e.S("text"), d).Trim() is { Length: > 0 } qv) L.Add(new('Q', qv, RF(e.S("cap"), d), Math.Clamp(e.D("h", 70), 24, 200), Al: al)); break; case "mybar": if (RF(e.S("text", "{no}"), d).Trim() is { Length: > 0 } bv) L.Add(new('b', bv)); break; case "line": L.Add(new(e.B("solid") ? 'H' : 'h', S: Math.Clamp(e.D("s", 1), .3, 12))); break; case "space": L.Add(new('g', S: Math.Clamp(e.D("h", 8), 0, 300))); break;
        }
        return L;
    }
    /// <summary>Har bo'lakning qatorlariga o'z kattaligi, tekislanishi va qalinligini beradi.</summary>
    static List<Ln> Els(List<Rec> E, Func<Rec, List<Ln>> part)
    {
        var R = new List<Ln>(); for (int i = 0; i < E.Count; i++) { var e = E[i]; if (!e.B("on") && e.ContainsKey("on")) continue; double k = Math.Clamp(e.D("k", 100), 40, 300) / 100; foreach (var l0 in part(e)) { var l = l0 with { E = i }; if (l.K == 'h' && (R.Count == 0 || R[^1].K == 'h')) continue; if (l.K is not ('h' or 'H' or 'g')) l = l with { S = l.S * k }; if (l.K == 't' && e.S("a") is { Length: 1 } al) l = l with { Mid = al == "c", Al = al[0] }; if (l.K is 't' or 'p' && e.S("b") is "1" or "0") l = l with { Bold = e.S("b") == "1" }; R.Add(l); } } return R;
    }
    static List<Ln> Ticket(Rec d, Rec t, Rec cfg, Func<string, string> X)
    {
        List<Ln> Part(Rec e)
        {
            var L = new List<Ln>(); switch (e.S("t"))
            {
                case "name": L.Add(new('t', d.R("clinic")?.S("name") ?? "", S: 9.5, Bold: true, Mid: true)); L.Add(new('h')); break; case "troom": L.Add(new('t', t.S("room") + (t.S("rno") != "" ? $", {t.S("rno")}-{X("room")}" : ""), S: 11, Bold: true, Mid: true)); break; case "tnum": L.Add(new('n', t.S("prefix") + t.S("no"))); break; case "tpat": L.Add(new('t', d.S("patient"), S: 9.4, Mid: true)); break;
                case "teta": if (t.I("ahead", -1) >= 0) L.Add(new('i', t.I("ahead") == 0 ? X("next") : string.Format(X("ahead"), t.S("ahead"), t.S("eta")), "", 8.6)); break;
                case "titems": L.Add(new('g', S: 2)); foreach (var i in d.Rs("items").Where(i => i.L("room_id") == t.L("room_id"))) L.Add(new(cfg.B("prices") ? 'p' : 't', cfg.S("lang") == "ru" ? i.S("name_ru", i.S("name")) : i.S("name"), M(i["price"]))); break;
                case "tno": L.Add(new('p', "№ " + d.S("no") + "   " + Dt.Short(d.L("at")), Paid(d) || d.B("pay_org") ? X("stamp") : X("due"), 8, true)); break; case "foot": L.Add(new('h')); L.Add(new('t', cfg.S("foot") != "" ? cfg.S("foot") : X("foot"), S: 8.4, Mid: true)); break; default: return Own(e, d, e.S("a", "c")[0]);
            }
            return L;
        }
        return Els(RcpLayout(cfg, "tic"), Part);
    }
    /// <summary>Qatorlar ro'yxatini chek qog'oziga joylaydi; balandligi mazmuniga qarab chiqadi.</summary>
    static Doc Paper(List<Ln> L, double wMm, Rec d)
    {
        double w = wMm * Doc.Mm, m = wMm < 60 ? 4 : 8, iw = w - 2 * m, h = 0; var K = SKColors.Black; double k = wMm < 60 ? .92 : 1; Doc Go(double H) { var doc = new Doc(wMm, H); doc.Begin(); var c = doc.C; double y = 10; Marks?.Clear();
            foreach (var l in L) { double y9 = y, z = l.S * k; var tf = l.Bold ? Bold : Reg; switch (l.K)
                {
                    case 'o': { double lh = l.S; var lg = d.R("clinic")?.S("logo") ?? ""; if (lg != "") Img(c, lg, m, y - 4, iw, lh, false, true); else { c.SaveLayer(new SKPaint { ColorFilter = SKColorFilter.CreateBlendMode(K, SKBlendMode.SrcIn) }); DrawMark(c, w / 2 - lh / .7 / 2, y - 4, lh); c.Restore(); } y += lh + 8; break; }
                    case 't': y = Tb(c, l.A, m + l.Ind, y + z * .2, iw - l.Ind, tf, z, K, 1.22, l.Mid ? SKTextAlign.Center : l.Al == 'r' ? SKTextAlign.Right : SKTextAlign.Left) + z * .1; break;
                    case 'm': { var q = SKBitmap.Decode(Convert.FromBase64String(l.A)); if (q == null) break; double ih = l.S, wd = Math.Min(iw, q.Width * ih / q.Height); ih = wd * q.Height / q.Width; q.Dispose(); Img(c, l.A, l.Al == 'l' ? m : l.Al == 'r' ? w - m - wd : w / 2 - wd / 2, y - 4, wd, ih); y += ih + 5; break; }
                    case 'Q': { double q = Math.Min(l.S, iw); Qr(c, l.A, l.Al == 'l' ? m : l.Al == 'r' ? w - m - q : w / 2 - q / 2, y - 4, q); y += q + 5; if (l.B != "") y = Tb(c, l.B, m, y, iw, Med, 7.6, K, 1.25, l.Al == 'l' ? SKTextAlign.Left : l.Al == 'r' ? SKTextAlign.Right : SKTextAlign.Center) + 3; break; }
                    case 'H': R(c, m, y - 3, iw, l.S, K); y += 5 + l.S; break;
                    case 'p': { if (z > 9.5) y += (z - 8) * .8; double bw = Tw(l.B, l.Bold ? Bold : Med, z) + 8; var n = Wrap(l.A, tf, z, Math.Max(30, iw - bw - l.Ind)); T(c, l.B, w - m, y + z * .2, l.Bold ? Bold : Med, z, K, SKTextAlign.Right); foreach (var s in n) { T(c, s, m + l.Ind, y + z * .2, tf, z, K); y += z * 1.28; } y += z * .12; break; }
                    case 'u': { R(c, m, y - 6, 4, 2.6, K); using (var p = new SKPaint { Color = K, IsStroke = true, StrokeWidth = .8f, IsAntialias = true }) c.DrawRoundRect((float)m + .4f, (float)y - 3.2f, 3.2f, 7.4f, 1.6f, 1.6f, p); T(c, l.A, m + 9, y + 2, Bold, z, K); double aw = Tw(l.A, Bold, z) + 15; var lb = l.B; while (lb.Length > 3 && Tw(lb, Reg, z - .8) > iw - aw) lb = lb.TrimEnd('…')[..^1] + "…"; T(c, lb, m + aw, y + 2, Reg, z - .8, K); y += z * 1.5; break; }
                    case 'i': { double hh = z + 8; bool fill = l.B == "1"; if (fill) R(c, m, y - z * .5, iw, hh, K, 3); else using (var p = new SKPaint { Color = K, IsStroke = true, StrokeWidth = 1, IsAntialias = true }) c.DrawRoundRect((float)m, (float)(y - z * .5), (float)iw, (float)hh, 3, 3, p); double sz = z; while (sz > 5 && Tw(l.A, Bold, sz) > iw - 10) sz -= .3; T(c, l.A, w / 2, y - z * .5 + hh / 2 + sz * .36, Bold, sz, fill ? SKColors.White : K, SKTextAlign.Center); y += hh + z * .75; break; }
                    case 'n': { double sz = 58 * k * l.S / 8; while (sz > 12 && Tw(l.A, Disp, sz) > iw) sz -= 2; y += sz * .78; T(c, l.A, w / 2, y, Disp, sz, K, SKTextAlign.Center); y += sz * .3; break; }
                    case 'b': { double bh = 28 * l.S / 8; Bar(c, l.A, m + 6, y - 3, iw - 12, bh, true); y += bh + 6; }  T(c, l.A, w / 2, y, Med, 7.6, K, SKTextAlign.Center); y += 12; break;
                    case 'q' when wMm < 60: { double q = Math.Min(iw, 96 * l.S / 8); Qr(c, l.A, w / 2 - q / 2, y - 6, q); y += q + 6; y = Tb(c, l.B, m, y, iw, Med, 7.6, K, 1.28, SKTextAlign.Center) + 4; break; }
                    case 'q' when l.S > 11: { double q = Math.Min(iw, 88 * l.S / 8); Qr(c, l.A, w / 2 - q / 2, y - 6, q); y += q + 6; y = Tb(c, l.B, m, y, iw, Med, 7.8, K, 1.28, SKTextAlign.Center) + 4; break; }
                    case 'q': { double q = 88 * l.S / 8; Qr(c, l.A, m - 2, y - 6, q); Tb(c, l.B, m + q + 6, y + 6, iw - q - 6, Med, 7.8 * k, K, 1.28); y += q + 4; break; }
                    case 'h': Dash(c, m, y - 3, w - m, y - 3, K); y += 7; break; case 'g': y += l.S; break;
                } if (Marks != null && l.E >= 0) { var q = Sr(m - 2, y9 - 7, iw + 4, Math.Max(5, y - y9)); int at = Marks.FindIndex(k9 => k9.i == l.E); if (at < 0) Marks.Add((0, l.E, q)); else Marks[at] = (0, l.E, SKRect.Union(Marks[at].r, q)); } } h = y + 4; doc.End(); return doc; } Go(3000 / Doc.Mm).Dispose(); return Go(h / Doc.Mm);
    }
    /// <summary>Bitta qog'oz: reg, paid yoki tic. Muharrir va sinov uchun.</summary>
    public static Doc Slip(Rec d, Rec cfg, string kind) { string X(string k) => RT[k] is var t && cfg.S("lang") == "ru" ? t.ru : cfg.S("lang") == "en" ? t.en : t.uz; double w = cfg.S("width") == "58" ? 50 : 74; return Paper(kind == "tic" ? Ticket(d, d.Rs("queue").FirstOrDefault() ?? new Rec(), cfg, X) : Main(d, cfg, X, _ => true, d.Rs("queue").Count > 0 && cfg.S("split") == "2"), w, d); }
    public static Doc Receipt(Rec d, Rec? cfg = null) => Slips(d, cfg ?? ReceiptCfg())[0].doc;

    /// <summary>Bo'sh yo'llanma: shifokor qo'lda belgilaydigan tahlillar ro'yxati, bo'lim va guruh bo'yicha.</summary>
    public static Doc Referral(Rec clinic, List<(string dept, string color, List<(string group, List<string> tests)> groups)> G, string lang = "uz")
    {
        var doc = new Doc(210, 297); double m = 10 * Doc.Mm, w = doc.W - 2 * m, y = 0; string X(string u, string r) => lang == "ru" ? r : u; int cols = 3; double gap = 10, cw = (w - gap * (cols - 1)) / cols, top = 0; int col = 0;
        void Pg(bool first) { doc.Begin(); y = m; if (first) { DrawMark(doc.C, m, y - 2, 34); T(doc.C, clinic.S("name"), m + 56, y + 11, Semi, 12.5, Navy); T(doc.C, string.Join("   ", new[] { clinic.S("address"), clinic.S("phone") }.Where(s => s != "")), m + 56, y + 23, Reg, 8, Mute); T(doc.C, X("Tahlilga yo'llanma", "Направление на анализы"), m + w, y + 11, Semi, 12.5, Navy, SKTextAlign.Right); y += 40; R(doc.C, m, y, w, 1.6, Blue); y += 18; void F(string k, double x, double fw) { T(doc.C, k, x, y, Reg, 8, Mute); double kw = Tw(k, Reg, 8) + 5; L(doc.C, x + kw, y + 2, x + fw, y + 2, Navy, .6); } F(X("Bemor F.I.Sh.", "Ф.И.О. пациента"), m, w * .58); F(X("Tug'ilgan sana", "Дата рождения"), m + w * .61, w * .39); y += 19; F(X("Telefon", "Телефон"), m, w * .3); F(X("Jinsi", "Пол"), m + w * .33, w * .15); F(X("Tashxis", "Диагноз"), m + w * .51, w * .49); y += 19; F(X("Shifokor", "Врач"), m, w * .48); F(X("Sana", "Дата"), m + w * .51, w * .2); F(X("Imzo", "Подпись"), m + w * .74, w * .26); y += 14; } top = y; col = 0; }
        void Need(double h) { if (y + h <= doc.H - m - 8) return; if (++col < cols) { y = top; return; } T(doc.C, clinic.S("name"), m, doc.H - m + 6, Reg, 7, Mute); Pg(false); } double Xc() => m + col * (cw + gap); Pg(true);
        foreach (var (dept, color, groups) in G) { Need(34); R(doc.C, Xc(), y, cw, 14, Col(color, Blue), 2); T(doc.C, dept, Xc() + 6, y + 10, Semi, 8.4, SKColors.White); y += 19; foreach (var (g, tests) in groups) { if (g != "" && g != dept) { Need(24); T(doc.C, g, Xc(), y + 6, Semi, 7.8, Navy); y += 11; } foreach (var t in tests) { var W = Wrap(t, Reg, 7.8, cw - 14); Need(W.Count * 9 + 3); using (var p = new SKPaint { Color = Navy, IsStroke = true, StrokeWidth = .7f, IsAntialias = true }) doc.C.DrawRoundRect((float)Xc() + .5f, (float)y - .5f, 7, 7, 1.2f, 1.2f, p); foreach (var l in W) { T(doc.C, l, Xc() + 12, y + 6, Reg, 7.8, Navy); y += 9; } y += 1.8; } y += 3; } y += 4; }
        T(doc.C, clinic.S("name"), m, doc.H - m + 6, Reg, 7, Mute); doc.End(); return doc;
    }
}
