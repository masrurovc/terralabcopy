using System.Net;
using System.Net.Mail;
using System.Text;
namespace JohaLab.Server;

/// <summary>Telegram, SMS va e-mail. Maxfiy tahlillar (OIV va boshqalar) hech qaysi kanalga chiqmaydi.</summary>
public sealed class Notifier(Server s)
{
    readonly HttpClient http = new() { Timeout = TimeSpan.FromSeconds(40) }; readonly CancellationTokenSource cts = new(); volatile Rec cfg = new(); public string TgState = "";
    public void Reload() => cfg = s.Db.Read(x => new Rec(x.Q("SELECT key,val FROM settings WHERE key LIKE 'tg_%' OR key LIKE 'sms_%' OR key LIKE 'smtp_%' OR key LIKE 'send_%' OR key LIKE 'clinic_%'").ToDictionary(r => r.S("key"), r => r["val"])));
    public void Start() { Reload(); _ = Task.Run(Send); _ = Task.Run(Poll); } public void Stop() => cts.Cancel();
    static void Out(Cx x, string ch, string addr, string text, long order, string kind) { if (addr != "") x.Ins("outbox", Rec.Of("at", Dt.Now, "channel", ch, "addr", addr, "text", text, "order_id", order, "status", 0, "kind", kind, "next", Dt.Now)); }

    // ---- hodisalar ----
    public void OrderReady(Ctx c, long id, bool part)
    {
        Connect.Fire(c.X, part ? "result.partial" : "result.ready", id);
        if (cfg.S("send_auto", "1") != "1" || part && cfg.S("send_part", "0") != "1") return; Enqueue(c, id, part ? "part" : "res", false);
    }
    /// <summary>Natija tayyor edi, endi pul to'landi yoki qarzga ruxsat berildi: natija o'zi ketadi.</summary>
    public void Settled(Ctx c, long id) { if (cfg.S("send_auto", "1") == "1" && c.X.L("SELECT sent FROM orders WHERE id=?", id) == 0) Enqueue(c, id, "res", false); }
    /// <summary>Natijani navbatga qo'yadi. Faqat maxfiy bo'lmagan, tasdiqlangan tahlillar yuboriladi.</summary>
    public int Enqueue(Ctx c, long id, string kind, bool manual)
    {
        var x = c.X; var o = x.Must("orders", id); var p = x.Must("patients", o.L("patient_id")); if (!p.B("consent") && !manual && o.L("tg_chat") == 0) return 0; if (!FinApi.Settled(o) && x.Set("blank_unpaid", "0") != "1") { if (manual) throw new JohaException($"To'lanmagan: {Fmt.Money(o.L("total") - o.L("disc") - o.L("paid"))} so'm. Natija to'lovdan keyin yuboriladi.", "unpaid"); return 0; }
        int open = (int)x.L("SELECT COUNT(*) FROM order_items i JOIN tests t ON t.id=i.test_id WHERE i.order_id=? AND i.status IN(6,7) AND t.kind<3 AND t.restricted=0", id), hid = (int)x.L("SELECT COUNT(*) FROM order_items i JOIN tests t ON t.id=i.test_id WHERE i.order_id=? AND i.status IN(6,7) AND t.kind<3 AND t.restricted=1", id); int n = 0; if (open == 0 && hid == 0) return 0; var lab = x.Set("clinic_name"); var ph = Fmt.Phone(p.S("phone"));
        void Do(string ch, string addr, string text, string k) { if (addr == "" || !manual && x.L("SELECT COUNT(*) FROM outbox WHERE order_id=? AND channel=? AND addr=? AND kind=? AND at>?", id, ch, addr, k, c.Now - 60) > 0) return; Out(x, ch, addr, text, id, k); n++; } var fin = kind == "part" ? "Natijalaringizning bir qismi tayyor." : "Natijangiz tayyor."; var ht = hid > 0 ? "\nBa'zi natijalar faqat shaxsan beriladi." : "";
        var chats = new[] { o.L("tg_chat"), p.L("tg_chat") }.Where(v => v > 0).Distinct().ToList(); foreach (var ct in chats) Do("tg", ct.ToString(), open > 0 ? $"{lab}\n{fin} Buyurtma {o.S("no")}.{ht}" : $"{lab}\nNatijangiz tayyor. Uni laboratoriyadan shaxsan oling. Buyurtma {o.S("no")}.", open > 0 ? kind : "text"); if (chats.Count == 0 && cfg.S("send_sms", "0") == "1" && ph.Length == 9 && kind == "res") Do("sms", ph, $"{lab}: natijangiz tayyor. Buyurtma {o.S("no")}. {cfg.S("clinic_phone")}", "text"); if (p.S("email") != "" && open > 0 && kind == "res") Do("mail", p.S("email"), $"{lab}: buyurtma {o.S("no")} natijasi", kind);
        if (cfg.S("send_doctor", "0") == "1" && o.L("doctor_id") > 0 && open > 0) { var d = x.Get("doctors", o.L("doctor_id")); if (d != null && d.L("tg_chat") > 0) Do("tg", d.S("tg_chat"), $"{OrderApi.Fio(p)}: natija tayyor. Buyurtma {o.S("no")}.", kind); else if (d != null && d.S("email") != "" && kind == "res") Do("mail", d.S("email"), $"{OrderApi.Fio(p)}: natija {o.S("no")}", kind); } if (o.L("org_id") > 0 && open > 0 && kind == "res") { var g = x.Get("orgs", o.L("org_id")); if (g != null && g.B("send_results")) { if (g.L("tg_chat") > 0) Do("tg", g.S("tg_chat"), $"{OrderApi.Fio(p)}: buyurtma {o.S("no")}", kind); else Do("mail", g.S("email"), $"{OrderApi.Fio(p)}: natija {o.S("no")}", kind); } }
        Integration.Fire(s, x, "result.ready", Rec.Of("order", o.S("no"), "ext_no", o.S("ext_no"), "partial", kind == "part")); if (n > 0) x.X("UPDATE orders SET sent=1 WHERE id=?", id); return n;
    }
    public void Critical(Ctx c, Rec o, Rec q, string val) { if (cfg.S("send_crit", "0") != "1") return; var d = c.X.Get("doctors", o.L("doctor_id")); if (d == null || c.X.L("SELECT MAX(restricted) FROM tests WHERE id=?", q.L("test_id")) == 1) return; var p = c.X.Must("patients", o.L("patient_id")); var t = $"KRITIK NATIJA (hali tasdiqlanmagan)\n{OrderApi.Fio(p)}, {Dt.YmdStr(p.L("dob"))}\n{q.S("name")}: {val} {q.S("unit")}\nBuyurtma {o.S("no")}. {cfg.S("clinic_phone")}"; if (d.L("tg_chat") > 0) Out(c.X, "tg", d.S("tg_chat"), t, o.L("id"), "text"); }
    public void Reject(Ctx c, Rec smp, string why) { var o = c.X.Must("orders", smp.L("order_id")); var p = c.X.Must("patients", o.L("patient_id")); var t = $"{c.X.Set("clinic_name")}: buyurtma {o.S("no")} uchun namuna yaroqsiz ({why}). Iltimos, qayta topshirish uchun keling. {cfg.S("clinic_phone")}"; if (p.L("tg_chat") > 0) Out(c.X, "tg", p.S("tg_chat"), t, o.L("id"), "text"); else if (cfg.S("send_sms", "0") == "1") Out(c.X, "sms", Fmt.Phone(p.S("phone")), t, o.L("id"), "text"); }

    // ---- yuborish ----
    byte[] Pdf(long order) => s.Db.Read(x => { var c = s.Sys(x); var lay = ResultApi.Layout(x, order); using var d = Docs.Blank(lay, ResultApi.BlankData(c, order, null, true, lay.S("lang", "uz"))); return d.Pdf("Natija"); });
    async Task Send()
    {
        while (!cts.IsCancellationRequested)
        {
            try
            {
                var L = s.Db.Read(x => x.Q("SELECT * FROM outbox WHERE status=0 AND next<=? ORDER BY id LIMIT 20", Dt.Now)); foreach (var m in L)
                {
                    string err = ""; try { await (m.S("channel") switch { "tg" => Tg(m), "sms" => Sms(m), "mail" => Mail(m), "hook" => Integration.Post(http, s, m), "conn" => s.Connect.Send(m), "sup" => Sup(m), _ => Task.CompletedTask }); } catch (Exception e) { err = e.GetBaseException().Message; if (err.Length > 300) err = err[..300]; }
                    s.Db.Write(x => { int t = m.I("tries") + 1; bool code = m.S("kind") == "code", dead = t >= 6 || err.StartsWith("!") || code && Dt.Now - m.L("at") > 600; x.X("UPDATE outbox SET status=?,tries=?,err=?,sent=?,next=? WHERE id=?", err == "" ? 1 : dead ? 2 : 0, t, err, err == "" ? Dt.Now : null, code ? Dt.Now + 30 : Dt.Now + (long)(60 * Math.Pow(3, t)), m.L("id")); if (code && (err == "" || dead)) x.X("UPDATE outbox SET text=? WHERE id=?", NotifyApi.Hide(m.S("text")), m.L("id")); if (err != "" && dead) s.Bus.Touch("outbox"); return 0; });
                }
                await Task.Delay(L.Count > 0 ? 300 : 3000, cts.Token);
            }
            catch (OperationCanceledException) { break; } catch (Exception e) { s.Log("Xabar yuborish: " + e.Message); try { await Task.Delay(15000, cts.Token); } catch { break; } }
        }
    }
    string TgUrl(string m) => $"{cfg.S("tg_api", "https://api.telegram.org").TrimEnd('/')}/bot{cfg.S("tg_token")}/{m}";
    async Task<Rec> TgCall(string m, HttpContent c) { using var r = await http.PostAsync(TgUrl(m), c, cts.Token); var o = Rec.Parse(await r.Content.ReadAsStringAsync(cts.Token)); if (!o.B("ok")) throw new Exception((o.L("error_code") is 400 or 403 ? "!" : "") + "Telegram: " + o.S("description", r.StatusCode.ToString())); return o; }
    async Task Tg(Rec m) { if (cfg.S("tg_token") == "") throw new Exception("!Telegram bot sozlanmagan"); if (m.S("kind") is "res" or "part") { var f = new MultipartFormDataContent { { new StringContent(m.S("addr")), "chat_id" }, { new StringContent(m.S("text")), "caption" }, { new ByteArrayContent(Pdf(m.L("order_id"))), "document", "natija_" + m.L("order_id") + ".pdf" } }; await TgCall("sendDocument", f); } else await TgCall("sendMessage", new StringContent(Msg(m).Json(), Encoding.UTF8, "application/json")); }
    /// <summary>Yordam murojaati: xabar raqami saqlanadi, shunga yozilgan javob dasturga qaytadi.</summary>
    async Task Sup(Rec m) { if (cfg.S("tg_token") == "") throw new Exception("!Telegram bot sozlanmagan"); var r = await TgCall("sendMessage", new StringContent(Rec.Of("chat_id", m.L("addr"), "text", m.S("text").Length > 4000 ? m.S("text")[..4000] : m.S("text")).Json(), Encoding.UTF8, "application/json")); var id = r.R("result")?.S("message_id") ?? ""; s.Db.Write(x => x.X("UPDATE ticket_msgs SET ext=? WHERE id=(SELECT MAX(id) FROM ticket_msgs WHERE ticket_id=? AND side=0 AND COALESCE(ext,'')='')", id, Val.L(m.S("kind")))); }
    static Rec Msg(Rec m) { var r = Rec.Of("chat_id", m.L("addr"), "text", m.S("text")); if (Reminder.Keys(m.S("kind")) is { } k) r["reply_markup"] = k; return r; }
    /// <summary>SMS shlyuzi: istalgan HTTP xizmat. {phone}, {text} o'rniga qiymat qo'yiladi.</summary>
    async Task Sms(Rec m) { var u = cfg.S("sms_url"); if (u == "") throw new Exception("!SMS xizmati sozlanmagan"); var basic = cfg.S("sms_user") != "" ? Convert.ToBase64String(Encoding.UTF8.GetBytes(cfg.S("sms_user") + ":" + cfg.S("sms_pass"))) : ""; string tok = cfg.S("sms_token"); if (cfg.S("sms_login_url") != "") { tok = await SmsToken(); basic = ""; } string F(string t, bool esc) => t.Replace("{id}", m.S("id")).Replace("{phone}", "998" + m.S("addr")).Replace("{text}", esc ? Uri.EscapeDataString(m.S("text")) : m.S("text").Replace("\"", "'").Replace("\n", " ")).Replace("{from}", cfg.S("sms_from")); var q = new HttpRequestMessage(cfg.S("sms_body") == "" ? HttpMethod.Get : HttpMethod.Post, F(u, true)); if (tok != "") q.Headers.TryAddWithoutValidation("Authorization", "Bearer " + tok); else if (basic != "") q.Headers.TryAddWithoutValidation("Authorization", "Basic " + basic); if (cfg.S("sms_body") != "") { var b = F(cfg.S("sms_body"), !cfg.S("sms_body").TrimStart().StartsWith("{\"")); q.Content = new StringContent(b, Encoding.UTF8, b.TrimStart().StartsWith("{") ? "application/json" : "application/x-www-form-urlencoded"); } using var r = await http.SendAsync(q, cts.Token); if ((int)r.StatusCode == 401) smsTok = ("", default); if (!r.IsSuccessStatusCode) throw new Exception("SMS: " + (int)r.StatusCode + " " + (await r.Content.ReadAsStringAsync())[..Math.Min(150, (int)(r.Content.Headers.ContentLength ?? 0))]); }
    (string t, DateTime till) smsTok;
    /// <summary>Kaliti muddatli shlyuzlar (masalan Eskiz): login va parol bilan yangi kalit olinadi.</summary>
    async Task<string> SmsToken() { if (smsTok.t != "" && smsTok.till > DateTime.UtcNow) return smsTok.t; using var r = await http.PostAsync(cfg.S("sms_login_url"), new FormUrlEncodedContent(new Dictionary<string, string> { ["email"] = cfg.S("sms_user"), ["password"] = cfg.S("sms_pass") }), cts.Token); var o = Rec.Parse(await r.Content.ReadAsStringAsync(cts.Token)); var t = o.R("data")?.S("token") is { Length: > 0 } a ? a : o.S("token"); if (t == "") throw new Exception("!SMS xizmatiga kirib bo'lmadi: login yoki parol noto'g'ri"); smsTok = (t, DateTime.UtcNow.AddDays(20)); return t; }
    async Task Mail(Rec m) { if (cfg.S("smtp_host") == "") throw new Exception("!E-mail sozlanmagan"); using var c = new SmtpClient(cfg.S("smtp_host"), cfg.I("smtp_port", 587)) { EnableSsl = cfg.S("smtp_ssl", "1") == "1", Credentials = new NetworkCredential(cfg.S("smtp_user"), cfg.S("smtp_pass")), Timeout = 30000 }; using var msg = new MailMessage(cfg.S("smtp_from", cfg.S("smtp_user")), m.S("addr"), m.S("kind") == "text" ? cfg.S("clinic_name") : m.S("text"), (m.S("kind") == "text" ? m.S("text") : "Natija ilovada.") + "\n\n" + cfg.S("clinic_name") + "\n" + cfg.S("clinic_phone")); if (m.S("kind") is "res" or "part") msg.Attachments.Add(new Attachment(new MemoryStream(Pdf(m.L("order_id"))), "natija.pdf", "application/pdf")); await c.SendMailAsync(msg, cts.Token); }

    // ---- bot ----
    string named = ""; /// <summary>Bot nomini Telegramning o'zi aytadi: chekdagi QR shu nomga ochiladi, qo'lda xato yozilsa ham to'g'rilanadi.</summary>
    async Task Poll()
    {
        long off = 0; while (!cts.IsCancellationRequested)
        {
            if (cfg.S("tg_token") == "" || cfg.S("tg_on", "1") != "1") { TgState = "o'chiq"; try { await Task.Delay(10000, cts.Token); } catch { break; } continue; }
            if (named != cfg.S("tg_token") || cfg.S("tg_bot") == "") try { var me = (await TgCall("getMe", new StringContent("{}", Encoding.UTF8, "application/json"))).R("result")?.S("username") ?? ""; named = cfg.S("tg_token"); if (me != "" && cfg.S("tg_bot").TrimStart('@') != me) { s.Db.Write(x => { x.SetPut("tg_bot", me); return 0; }); s.Bus.Touch("settings"); Reload(); } } catch (OperationCanceledException) { if (cts.IsCancellationRequested) break; } catch (Exception e) { TgState = e.GetBaseException().Message.TrimStart('!'); }
            try { var r = await TgCall("getUpdates", new StringContent(Rec.Of("offset", off, "timeout", 25, "allowed_updates", new List<object?> { "message", "callback_query" }).Json(), Encoding.UTF8, "application/json")); TgState = "ishlayapti"; foreach (var u in r.Rs("result")) { off = u.L("update_id") + 1; if (u.R("message") is { } m) await Handle(m); if (u.R("callback_query") is { } cq) { long cc = cq.R("message")?.R("chat")?.L("id") ?? 0; if (TgCab.Press(s, cc, cq.S("data")) is { } tc) { await TgCall("answerCallbackQuery", new StringContent(Rec.Of("callback_query_id", cq.S("id")).Json(), Encoding.UTF8, "application/json")); if (tc.pdf != null) await TgCall("sendDocument", new MultipartFormDataContent { { new StringContent(cc.ToString()), "chat_id" }, { new ByteArrayContent(tc.pdf), "document", tc.name } }); else { var rm = Rec.Of("chat_id", cc, "text", tc.t); if (tc.kb != null) rm["reply_markup"] = tc.kb; await TgCall("sendMessage", new StringContent(rm.Json(), Encoding.UTF8, "application/json")); } continue; } var ans = Reminder.Press(s, cq.R("message")?.R("chat")?.L("id") ?? 0, cq.S("data")); await TgCall("answerCallbackQuery", new StringContent(Rec.Of("callback_query_id", cq.S("id")).Json(), Encoding.UTF8, "application/json")); if (ans != "") await TgCall("sendMessage", new StringContent(Rec.Of("chat_id", cq.R("message")!.R("chat")!.L("id"), "text", ans).Json(), Encoding.UTF8, "application/json")); } } }
            catch (OperationCanceledException) { if (cts.IsCancellationRequested) break; } catch (Exception e) { TgState = e.GetBaseException().Message.TrimStart('!'); try { await Task.Delay(20000, cts.Token); } catch { break; } }
        }
    }
    async Task Handle(Rec m)
    {
        long chat = m.R("chat")?.L("id") ?? 0, from = m.R("from")?.L("id") ?? 0; if (chat == 0) return; var t = m.S("text").Trim(); if (SupApi.Reply(s, chat, m) is { } sr) { await TgCall("sendMessage", new StringContent(Rec.Of("chat_id", chat, "text", sr).Json(), Encoding.UTF8, "application/json")); return; } if (t.StartsWith("/id")) { await TgCall("sendMessage", new StringContent(Rec.Of("chat_id", chat, "text", "Bu suhbat raqami: " + chat).Json(), Encoding.UTF8, "application/json")); return; } if (m.R("chat")!.S("type") != "private") return; async Task Say(string x, object? kb = null) { var r = Rec.Of("chat_id", chat, "text", x); if (kb != null) r["reply_markup"] = kb; await TgCall("sendMessage", new StringContent(r.Json(), Encoding.UTF8, "application/json")); }
        var ask = Rec.Of("keyboard", new List<object?> { new List<object?> { Rec.Of("text", "Telefon raqamimni yuborish", "request_contact", true) } }, "resize_keyboard", true);
        if (m.R("contact") is { } k)
        {
            if (k.L("user_id") != from) { await Say("Faqat o'zingizning raqamingizni yuboring."); return; } var ph = Fmt.Phone(k.S("phone_number")); int n = s.Db.Write(x => { int a = x.X("UPDATE patients SET tg_chat=?,tg_from=NULL WHERE pkey=? AND merged_to IS NULL", chat, ph); foreach (var (tb, id) in new[] { "doctors", "orgs", "users" }.SelectMany(tb => x.Q($"SELECT id,phone FROM {tb} WHERE active=1").Where(r => Fmt.Phone(r.S("phone")) == ph && ph.Length == 9).Select(r => (tb, r.L("id"))))) { x.X($"UPDATE {tb} SET tg_chat=? WHERE id=?", chat, id); a++; } x.Audit(0, "telegram", 0, "link", ph); return a; });
            await Say(n > 0 ? "Raqamingiz ulandi. Natija tayyor bo'lganda shu yerga keladi. Oxirgi natija: /natija" : "Bu raqam bo'yicha bemor topilmadi. Ro'yxatdan o'tishda shu raqamni ayting.", (n > 0 ? TgCab.Menu(s, chat) : null) ?? Rec.Of("remove_keyboard", true)); return;
        }
        if (t.StartsWith("/start r_")) { var (tx, _) = s.Db.Write(x => TgCab.Bind(x, chat, t[9..], cfg.S("clinic_name"))); await Say(tx, TgCab.Menu(s, chat)); return; }
        if (t.StartsWith("/start t_")) { var v = s.Db.Read(x => (Rec)ResultApi.Verify(s.Sys(x), Rec.Of("code", t[7..]))); await Say(v.B("ok") ? "Blank haqiqiy: natija laboratoriya bazasidagi bilan bir xil." : v.S("msg")); return; }
        if (t.StartsWith("/natija")) { var o = s.Db.Write(x => { var id = x.L("SELECT o.id FROM orders o JOIN patients p ON p.id=o.patient_id WHERE (o.tg_chat=? OR p.tg_chat=? AND o.at>=COALESCE(p.tg_from,0)) AND o.status IN(2,3,4) AND (o.pay_org=1 OR o.debt_ok>0 OR o.total-o.disc<=o.paid) AND EXISTS(SELECT 1 FROM order_items i JOIN tests t ON t.id=i.test_id WHERE i.order_id=o.id AND i.status IN(6,7) AND t.restricted=0) ORDER BY o.at DESC LIMIT 1", chat, chat); if (id > 0) Out(x, "tg", chat.ToString(), "Buyurtma " + x.S("SELECT no FROM orders WHERE id=?", id), id, "res"); return id; }); if (o == 0) await Say("Tayyor natija topilmadi. Raqamingiz ulanmagan bo'lsa, pastdagi tugmani bosing.", ask); return; }
        if (TgCab.Text(s, chat, t) is { } cb) { await Say(cb.t, cb.kb); return; }
        if (!t.StartsWith("/") && t.Length is > 1 and < 60 && Reminder.Price(s, t) is { } pr) { await Say(pr, Reminder.Keys("price")); return; }
        if (TgCab.Menu(s, chat) is { } mn) { await Say(cfg.S("clinic_name") + "\nTugmalardan birini tanlang. Narxni bilish uchun analiz nomini yozing.", mn); return; }
        await Say(cfg.S("clinic_name") + "\nNatijalarni shu yerda olish uchun telefon raqamingizni yuboring.\nNarxni bilish uchun analiz nomini yozing.", ask);
    }
}

public static class NotifyApi
{
    [Rpc("send.order", "res.send", true, Topics = "orders outbox")] public static object SendOrder(Ctx c, Rec a) { int n = c.S.Notifier.Enqueue(c, a.L("id"), "res", true); if (n == 0) throw new JohaException("Yuboriladigan manzil yo'q: bemor Telegram botga ulanmagan, e-mail yoki telefon kiritilmagan"); c.Audit("orders", a.L("id"), "send", n); return n; }
    /// <summary>Kirish kodi hech bir oynada ko'rinmaydi, yuborilgach bazada ham qolmaydi.</summary>
    internal static string Hide(string t) => System.Text.RegularExpressions.Regex.Replace(t, @"\d{4,}", "•••••");
    [Rpc("send.list", "res.send")] public static object List(Ctx c, Rec a) { var L = c.X.Q("SELECT b.id,b.at,b.channel,b.addr,b.text,b.status,b.tries,b.err,b.sent,b.kind,o.no FROM outbox b LEFT JOIN orders o ON o.id=b.order_id WHERE b.at>=? AND b.channel<>'hook' ORDER BY b.id DESC LIMIT 1000", a.L("from")); foreach (var r in L) if (r.S("kind") == "code") r["text"] = Hide(r.S("text")); return L; }
    [Rpc("send.retry", "res.send", true, Topics = "outbox")] public static object Retry(Ctx c, Rec a) => c.X.X("UPDATE outbox SET status=0,tries=0,next=? WHERE status=2 AND id IN " + Cx.In(a.Ids("ids")), c.Now);
    [Rpc("send.state", "sys.settings|res.send")] public static object State(Ctx c, Rec a) => c.S.Notifier.TgState;
    /// <summary>Tanlangan bemorlarga xabar (faqat rozilik berganlar).</summary>
    [Rpc("send.mass", "sys.settings", true, Topics = "outbox")] public static object Mass(Ctx c, Rec a) { var t = a.S("text").Trim(); if (t.Length < 5) throw new JohaException("Xabar matnini yozing"); int n = 0; foreach (var p in c.X.Q("SELECT DISTINCT p.id,p.tg_chat,p.phone,p.email FROM patients p JOIN orders o ON o.patient_id=p.id WHERE p.consent=1 AND p.merged_to IS NULL AND o.at>=? AND o.at<? LIMIT 20000", a.L("from"), a.L("to", c.Now))) { var tg = p.L("tg_chat"); var ph = Fmt.Phone(p.S("phone")); bool ml = tg == 0 && a.B("mail") && p.S("email").Contains('@'); if (tg == 0 && !ml && !(a.B("sms") && ph.Length == 9)) continue; if (ml) { if (!a.B("dry")) c.X.Ins("outbox", Rec.Of("at", c.Now, "channel", "mail", "addr", p.S("email"), "text", t, "status", 0, "kind", "text", "next", c.Now + n / 20)); n++; continue; } if (!a.B("dry")) c.X.Ins("outbox", Rec.Of("at", c.Now, "channel", tg > 0 ? "tg" : "sms", "addr", tg > 0 ? tg.ToString() : ph, "text", t, "status", 0, "kind", "text", "next", c.Now + n / 20)); n++; } if (!a.B("dry")) c.Audit("outbox", 0, "mass", Rec.Of("n", n, "text", t)); return n; }
}
