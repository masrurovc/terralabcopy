namespace JohaLab.Server;

/// <summary>Klinika bo'limlari: navbat, yozilish, ko'rik, diagnostika, muolaja, operatsiya, qabul bo'limi, statsionar.</summary>
public static partial class ClinicApi
{
    /// <summary>Buyurtmadagi xonali xizmatlar uchun bugungi navbat raqamlarini beradi. Bitta xonaga bitta raqam.</summary>
    public static void Enqueue(Ctx c, long order, long appt = 0)
    {
        var x = c.X; var o = x.Must("orders", order); long day = Dt.Ymd(DateTime.Today); foreach (var room in x.Ids("SELECT DISTINCT t.room_id FROM order_items i JOIN tests t ON t.id=i.test_id WHERE i.order_id=? AND i.status<6 AND t.kind>=3 AND t.room_id>0", order))
        { if (x.L("SELECT COUNT(*) FROM queue WHERE order_id=? AND room_id=? AND status<3", order, room) > 0) continue; long no = x.L("SELECT COALESCE(MAX(no),0)+1 FROM queue WHERE day=? AND room_id=?", day, room); x.Ins("queue", Rec.Of("day", day, "room_id", room, "no", no, "order_id", order, "patient_id", o.L("patient_id"), "status", 0, "at", c.Now, "by", c.Uid, "cito", o.B("cito"), "appt_id", appt)); }
    }
}
