using System.Text;
namespace JohaLab.Server;

/// <summary>Telegramdagi kabinet: bemor o'z natijalari tarixini, shifokor o'zi yuborgan bemorlar natijasini ko'radi. Huquq va cheklov CabApi bilan bir xil.</summary>
public static class TgCab
{
    static Rec Kb(params string[][] rows) => Rec.Of("keyboard", rows.Select(r => (object?)r.Select(t => (object?)Rec.Of("text", t)).ToList()).ToList(), "resize_keyboard", true, "is_persistent", true); static Rec Btn(string t, string d) => Rec.Of("text", t, "callback_data", d);
    public static Session? Who(Server s, long chat, string kind) => s.Db.Read(x => { if (kind == "doc") { var d = x.One("SELECT id,name FROM doctors WHERE tg_chat=? AND active=1", chat); return d == null ? null : new Session { Kind = "doc", Ref = d.L("id"), Name = d.S("name"), Branch = 1 }; } var P = x.Q("SELECT id,tg_from FROM patients WHERE tg_chat=? AND merged_to IS NULL", chat); if (P.Count == 0 && x.L("SELECT COUNT(*) FROM orders WHERE tg_chat=?", chat) == 0) return null; return new Session { Kind = "pat", Refs = P.Select(r => r.L("id")).ToList(), Ref = chat, Since = P.Count == 0 ? 0 : P.Max(r => r.L("tg_from")), Name = "Telegram", Branch = 1 }; });
    /// <summary>Chekdagi QR uchun havola belgisi. Buyurtma raqamini bilgan odam yasay olmaydi: server kaliti bilan imzolangan.</summary>
    public static string Token(Cx x, long order) { var k = x.Set("bot_key"); if (k == "") return ""; return $"{order}_{Convert.ToHexString(System.Security.Cryptography.HMACSHA256.HashData(Encoding.UTF8.GetBytes(k), Encoding.UTF8.GetBytes("chek:" + order)))[..14]}"; }
    /// <summary>Chekdagi QR ochildi: bemor telefon raqamisiz biriktiriladi. Belgi 30 kun va bitta Telegram hisobi uchun amal qiladi, eski natijalar tarixini ochmaydi.</summary>
    public static (string text, long order) Bind(Cx x, long chat, string token, string lab)
    {
        long id = Val.L(token.Split('_')[0]); var o = id > 0 ? x.Get("orders", id) : null; if (o == null || Token(x, id) != token) return ("Bu QR kod yaroqsiz. Chekdagi kodni qayta skanerlang.", 0); if (o.I("status") == 5) return ("Bu buyurtma bekor qilingan. Savol bo'lsa laboratoriyaga murojaat qiling.", 0); if (o.L("tg_chat") > 0 && o.L("tg_chat") != chat) return ("Bu chek boshqa Telegram hisobiga ulangan. O'zingizniki bo'lsa, laboratoriya xodimiga ayting, uzib qayta ulaydi.", 0); if (o.L("tg_chat") == 0 && Dt.Now - o.L("at") > 30 * 86400L) return ("Bu chekning muddati o'tgan. Telefon raqamingizni yuborib ulansangiz ham bo'ladi.", 0);
        var p = x.Must("patients", o.L("patient_id")); x.X("UPDATE orders SET tg_chat=? WHERE id=?", chat, id); if (p.L("tg_chat") == 0) x.X("UPDATE patients SET tg_chat=?,tg_from=?,consent=1 WHERE id=?", chat, o.L("at"), p.L("id")); x.Audit(0, "patients", p.L("id"), "telegram", Rec.Of("order", o.S("no"))); bool ready = o.I("status") is 3 or 4, ok = FinApi.Settled(o);
        if (ready && ok && x.L("SELECT COUNT(*) FROM order_items i JOIN tests t ON t.id=i.test_id WHERE i.order_id=? AND i.status IN(6,7) AND t.kind<3 AND t.restricted=0", id) > 0) x.Ins("outbox", Rec.Of("at", Dt.Now, "channel", "tg", "addr", chat.ToString(), "text", $"{lab}\nNatijangiz tayyor. Buyurtma {o.S("no")}.", "order_id", id, "status", 0, "kind", "res", "next", Dt.Now));
        return ($"Assalomu alaykum, {p.S("first")}!\n{lab}\n\nBuyurtma № {o.S("no")} ulandi. " + (ready && ok ? "Natija tayyor, hozir yuboriladi." : ready ? "Natija tayyor. To'lovdan keyin shu yerga keladi." : "Natija tayyor bo'lishi bilan shu yerga o'zi keladi." + (o.L("due_at") > Dt.Now ? $" Taxminan {Dt.Loc(o.L("due_at")):dd.MM.yyyy HH:mm} gacha." : "")), id);
    }
    /// <summary>Shu chatga mos tugmalar. Ulanmagan bo'lsa null.</summary>
    public static Rec? Menu(Server s, long chat) { var d = Who(s, chat, "doc"); var p = Who(s, chat, "pat"); var L = new List<string[]>(); if (d != null) L.Add(s.Cached("cab_bonus") == "1" ? new[] { "Bemorlarim", "Bonusim" } : new[] { "Bemorlarim" }); if (p != null) L.Add(new[] { "Natijalarim", "Narxlar" }); if (p != null && s.Cached("cab_book") == "1") L.Add(new[] { "Vaqtga yozilish", "Yozuvlarim" }); return L.Count == 0 ? null : Kb(L.ToArray()); }
    static List<Rec> L(object? o) => ((System.Collections.IEnumerable)o!).Cast<object?>().OfType<Rec>().ToList();
    static string St(Rec o) => o.I("status") switch { 3 or 4 => "tayyor", 2 => "qisman tayyor", _ => "ishda" };
    static (string t, Rec? kb) List(Server s, Session u, string q, string head) { var o = L(s.Call("cab.orders", Rec.Of("q", q, "from", q != "" ? 0 : Dt.Now - 366 * 86400L), u)).Take(12).ToList(); return o.Count == 0 ? (q != "" ? "Bunday bemor topilmadi." : "Oxirgi bir yilda buyurtma yo'q.", null) : (head, Rec.Of("inline_keyboard", o.Select(r => (object?)new List<object?> { Btn($"{Dt.Loc(r.L("at")):dd.MM.yy}  {(u.Kind == "doc" ? r.S("fio") : "№ " + r.S("no"))}  {St(r)}", $"or:{u.Kind[0]}:{r.S("id")}") }).ToList())); }
    /// <summary>Matnli buyruq. Javob bo'sh bo'lsa, bu yerga tegishli emas.</summary>
    public static (string t, Rec? kb)? Text(Server s, long chat, string t)
    {
        var k = Fmt.Key(t.TrimStart('/')); try
        {
            if (k is "natijalarim" or "tarix") return Who(s, chat, "pat") is { } u ? List(s, u, "", "Buyurtmani tanlang:") : null; if (k == "bemorlarim") return Who(s, chat, "doc") is { } u ? List(s, u, "", "Oxirgi yuborgan bemorlaringiz. Qidirish uchun familiyani «bemor Karimov» deb yozing.") : null; if (k.StartsWith("bemor ") && Who(s, chat, "doc") is { } d) return List(s, d, k[6..], "Topilganlar:");
            if (k == "bonusim" && Who(s, chat, "doc") is { } b) { var m = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1); var r = (s.Call("cab.money", Rec.Of("from", Dt.Unix(m), "to", Dt.Now), b) as Rec)?.R("bonus"); return (r == null ? "Shu oyda hisob yo'q." : $"Shu oy: {Fmt.Money(r["sum"])} so'm, berilgani {Fmt.Money(r["paid"])} so'm.", null); }
            if (k == "narxlar") return ("Analiz nomini yozing, masalan: glyukoza", null);
            if (k == "vaqtga yozilish" && Who(s, chat, "pat") is { } p) { var R = L(s.Call("cab.rooms", new Rec(), p)); return R.Count == 0 ? ("Hozircha yozilish uchun ochiq xona yo'q.", null) : ("Kimga yozilasiz?", Rec.Of("inline_keyboard", R.Select(r => (object?)new List<object?> { Btn($"{r.S("spec", r.S("name"))}{(r.S("doctor") != "" ? ", " + r.S("doctor") : "")}", "rm:" + r.S("id")) }).ToList())); }
            if (k == "yozuvlarim" && Who(s, chat, "pat") is { } y) { var A = L(s.Call("cab.appts", new Rec(), y)); return A.Count == 0 ? ("Yozuvingiz yo'q.", null) : ("Yozuvlaringiz. Bekor qilish uchun bosing:", Rec.Of("inline_keyboard", A.Select(r => (object?)new List<object?> { Btn($"{Dt.Loc(r.L("at")):dd.MM HH:mm}, {r.S("room")}  ✕", "un:" + r.S("id")) }).ToList())); }
        }
        catch (JohaException e) { return (e.Message, null); } return null;
    }
    /// <summary>Tugma. Fayl qaytsa, natija PDF si yuboriladi.</summary>
    public static (string t, Rec? kb, byte[]? pdf, string name)? Press(Server s, long chat, string data)
    {
        var d = data.Split(':'); if (d[0] is not ("or" or "bl" or "rm" or "dy" or "bk" or "un")) return null; try
        {
            if (d[0] is "or" or "bl") { var u = Who(s, chat, d[1] == "d" ? "doc" : "pat"); if (u == null) return ("Raqamingiz ulanmagan.", null, null, ""); if (d[0] == "bl") { var b = (Rec)s.Call("cab.blank", Rec.Of("id", Val.L(d[2])), u)!; return ("Natija", null, Convert.FromBase64String(b.S("data")), b.S("name")); } var o = (Rec)s.Call("cab.order", Rec.Of("id", Val.L(d[2])), u)!; var sb = new StringBuilder($"{o.S("fio")}\n№ {o.S("no")}, {Dt.Loc(o.L("at")):dd.MM.yyyy}\n"); foreach (var i in o.Rs("items")) { sb.Append("\n").Append(i.S("name")).Append(": "); if (i.S("hid") != "") sb.Append(i.S("hid")); else if (i.Rs("res") is { Count: > 0 } rs) { if (rs.Count == 1) sb.Append(One(rs[0])); else foreach (var r in rs.Take(40)) sb.Append("\n  ").Append(r.S("name")).Append(": ").Append(One(r)); } else sb.Append(i.I("st") == 8 ? "natija chiqmadi" + (i.S("reason") != "" ? $" ({i.S("reason")})" : "") : i.I("st") is 6 or 7 ? "tayyor" : i.L("due_at") > 0 ? $"tayyorlanmoqda, {Dt.Loc(i.L("due_at")):dd.MM HH:mm} gacha" : "tayyorlanmoqda"); } if (o.L("debt") > 0) sb.Append($"\n\nTo'lanmagan: {Fmt.Money(o["debt"])} so'm"); if (o.Rs("items").Any(i => i.Rs("res").Any(r => r.B("abn")))) sb.Append("\n\n* me'yordan tashqari. Tashxisni faqat shifokor qo'yadi."); var tx = sb.ToString(); if (tx.Length > 3900) tx = tx[..3900] + "…"; return (tx, o.I("open") > 0 ? Rec.Of("inline_keyboard", new List<object?> { new List<object?> { Btn("Blankni PDF da olish", $"bl:{d[1]}:{d[2]}") } }) : null, null, ""); }
            var p = Who(s, chat, "pat"); if (p == null) return ("Raqamingiz ulanmagan.", null, null, "");
            if (d[0] == "rm") { var L0 = new List<object?>(); for (var dt = DateTime.Today; L0.Count < 10 && (dt - DateTime.Today).TotalDays <= 30; dt = dt.AddDays(1)) { int n = ((List<long>)s.Call("cab.slots", Rec.Of("room", Val.L(d[1]), "day", Dt.Ymd(dt)), p)!).Count; if (n > 0) L0.Add(Btn($"{dt:dd.MM} ({n})", $"dy:{d[1]}:{Dt.Ymd(dt)}")); } return L0.Count == 0 ? ("Yaqin 30 kunda bo'sh vaqt yo'q.", null, null, "") : ("Kunni tanlang:", Rec.Of("inline_keyboard", L0.Chunk(3).Select(q => (object?)q.ToList()).ToList()), null, ""); }
            if (d[0] == "dy") { var T = (List<long>)s.Call("cab.slots", Rec.Of("room", Val.L(d[1]), "day", Val.L(d[2])), p)!; return T.Count == 0 ? ("Bu kunda bo'sh vaqt qolmadi.", null, null, "") : ("Vaqtni tanlang:", Rec.Of("inline_keyboard", T.Take(40).Select(v => Btn($"{Dt.Loc(v):HH:mm}", $"bk:{d[1]}:{v}")).Chunk(4).Select(q => (object?)q.Cast<object?>().ToList()).ToList()), null, ""); }
            if (d[0] == "bk") { s.Call("cab.book", Rec.Of("room", Val.L(d[1]), "at", Val.L(d[2])), p); return ($"Yozildingiz: {Dt.Loc(Val.L(d[2])):dd.MM.yyyy HH:mm}. Kela olmasangiz «Yozuvlarim» dan bekor qiling.", null, null, ""); }
            s.Call("cab.unbook", Rec.Of("id", Val.L(d[1])), p); return ("Yozuv bekor qilindi.", null, null, "");
        }
        catch (JohaException e) { return (e.Message, null, null, ""); }
    }
    static string One(Rec r) => $"{r.S("val")} {r.S("unit")}".Trim() + (r.S("ref") != "" ? $" (me'yor {r.S("ref")})" : "") + (r.B("abn") ? " *" : "");
}
