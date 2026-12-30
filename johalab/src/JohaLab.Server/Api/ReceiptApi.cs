namespace JohaLab.Server;

/// <summary>Chek va navbat taloni ma'lumoti.</summary>
public static class ReceiptApi
{
    public static Rec Cfg(Cx x) { var c = Docs.ReceiptCfg(); if (x.Set("rcp") is { Length: > 2 } s) foreach (var (k, v) in Rec.Parse(s)) c[k] = v; if (c.S("foot") == "" && x.Set("receipt_footer") is { Length: > 0 } f) c["foot"] = f; return c; }
    [Rpc("rcp.data", "ord.view")]
    public static object Data(Ctx c, Rec a)
    {
        var x = c.X; var o = x.Must("orders", a.L("id"), "Buyurtma"); var p = x.Must("patients", o.L("patient_id")); long day = Dt.Ymd(DateTime.Today); var card = o.L("card_id") > 0 ? x.Get("cards", o.L("card_id")) : null; var bot = x.Set("tg_bot").TrimStart('@'); var pays = x.Q("SELECT at,method,amount FROM payments WHERE order_id=? AND kind IN(0,1) ORDER BY id", o.L("id"));
        var items = x.Q("SELECT i.test_id,i.price,i.disc,i.cito,t.name,t.name_ru,t.kind,t.room_id,t.prep,r.name room,s.barcode,k.name cont FROM order_items i JOIN tests t ON t.id=i.test_id LEFT JOIN rooms r ON r.id=t.room_id LEFT JOIN samples s ON s.id=i.sample_id LEFT JOIN containers k ON k.id=s.container_id LEFT JOIN departments d ON d.id=i.dept_id WHERE i.order_id=? AND i.status NOT IN(8,9) ORDER BY t.kind>=3,s.id,d.sort,t.sort", o.L("id"));
        var q = x.Q("SELECT q.id,q.no,q.room_id,q.status,q.day,q.cito,r.name room,r.no rno,r.prefix,r.minutes FROM queue q JOIN rooms r ON r.id=q.room_id WHERE q.order_id=? AND q.status<3 ORDER BY q.id", o.L("id")); foreach (var t in q) { if (t.L("day") != day || t.I("status") > 0) { t["ahead"] = -1; continue; } long n = x.L("SELECT COUNT(*) FROM queue WHERE day=? AND room_id=? AND status IN(0,1,2) AND (cito>? OR cito=? AND no<?)", day, t.L("room_id"), t.B("cito"), t.B("cito"), t.L("no")); t["ahead"] = n; t["eta"] = n * Math.Max(5, t.L("minutes")); }
        long paid = pays.Sum(r => r.L("amount")), cb = pays.Where(r => r.I("method") == 4).Sum(r => r.L("amount")); return Rec.Of("cfg", Cfg(x), "data", Rec.Of("clinic", ResultApi.Clinic(x), "id", o.L("id"), "no", o.S("no"), "at", o.L("at"), "patient", OrderApi.Fio(p), "dob", p.L("dob"), "phone", c.Can("pat.contacts") ? p.S("phone") : "", "card", p.S("card"), "items", items, "queue", q, "total", o.L("total"), "disc", o.L("disc"), "disc_pct", o.D("disc_pct"), "paid", paid, "pay_org", o.B("pay_org"), "cb_used", cb, "cb_bal", card?.D("cashback") > 0 ? card.L("balance") : 0, "cb_got", card?.D("cashback") > 0 ? (long)((paid - cb) * card.D("cashback") / 100) : 0, "due", o.L("due_at"), "pays", pays.Select(r => (object?)Rec.Of("at", r.L("at"), "name", Schema.PayMethods[Math.Clamp(r.I("method"), 0, 5)], "amount", r.L("amount"))).ToList(), "cashier", c.U.Name, "barcode", new string(o.S("no").Where(z => char.IsLetterOrDigit(z) || z == '-').ToArray()), "bot", bot == "" ? "" : "https://t.me/" + bot, "prep", string.Join("\n", items.Select(i => i.S("prep")).Where(s => s != "").Distinct().Take(4))));
    }
}
