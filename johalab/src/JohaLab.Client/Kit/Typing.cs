using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace JohaLab.Client;

/// <summary>Maydonga yozayotgandagi yordam: ism bosh harfi va sana nuqtalari.</summary>
public static class Typing
{
    static bool Put(TextBox t, string add, Func<string, string> fix) { string now; var s = t.Text ?? ""; int a = Math.Min(t.SelectionStart, t.SelectionEnd), b = Math.Max(t.SelectionStart, t.SelectionEnd); if (a == b) a = b = Math.Clamp(t.CaretIndex, 0, s.Length); a = Math.Clamp(a, 0, s.Length); b = Math.Clamp(b, a, s.Length); var n = s[..a] + add + s[b..]; if (t.MaxLength > 0 && n.Length > t.MaxLength) { now = s; return false; } now = fix(n); int at = b == s.Length ? now.Length : Math.Min(a + add.Length, now.Length); t.Text = now; t.CaretIndex = t.SelectionStart = t.SelectionEnd = at; return true; }
    /// <summary>Familiya, ism, sharif: birinchi harf o'zi katta bo'ladi, «o'g'li» va «qizi» kichik qoladi. Yozib bo'lgach KARIMOV ham Karimov bo'ladi.</summary>
    public static void Names(TextBox t) { t.AddHandler(InputElement.TextInputEvent, (_, e) => { if (string.IsNullOrEmpty(e.Text) || t.IsReadOnly) return; Put(t, e.Text, Yozish.IsmJonli); e.Handled = true; }, RoutingStrategies.Tunnel); t.LostFocus += (_, _) => { var s = t.Text ?? ""; var n = Yozish.Ism(s); if (n != s) t.Text = n; }; }
    /// <summary>Sana: faqat raqam teriladi, nuqtalar o'zi qo'yiladi. O'chirishda nuqta qaytib kelmaydi.</summary>
    public static void Date(TextBox t) { t.AddHandler(InputElement.TextInputEvent, (_, e) => { if (string.IsNullOrEmpty(e.Text) || t.IsReadOnly) return; e.Handled = true; if (!e.Text.All(c => char.IsAsciiDigit(c) || c is '.' or ',' or '/' or '-' or ' ')) return; var s = t.Text ?? ""; bool end = Math.Max(Math.Max(t.SelectionStart, t.SelectionEnd), t.CaretIndex) >= s.Length; Put(t, e.Text, n => end ? Yozish.Sana(n) : n.Length > 10 ? s : n); }, RoutingStrategies.Tunnel); }
    /// <summary>Telefon: +998 va oraliqlar o'zi qo'yiladi, qo'yib yozilgan (paste) raqam ham joylashadi. Faqat +998 qolsa, maydon bo'shatiladi.</summary>
    public static void Phone(TextBox t)
    {
        t.Watermark = "+998 90 123 45 67"; bool lk = false; void Fix() { var s = t.Text ?? ""; var n = Yozish.Telefon(s).TrimEnd(); if (n is "+" or "+9" or "+99" or "+998") n = ""; if (n != s) { lk = true; t.Text = n; lk = false; } }
        t.AddHandler(InputElement.TextInputEvent, (_, e) => { if (string.IsNullOrEmpty(e.Text) || t.IsReadOnly) return; var s = t.Text ?? ""; bool end = Math.Max(Math.Max(t.SelectionStart, t.SelectionEnd), t.CaretIndex) >= s.Length; lk = true; Put(t, e.Text, n => end || t.SelectionStart != t.SelectionEnd ? Yozish.Telefon(n) : n); lk = false; e.Handled = true; }, RoutingStrategies.Tunnel);
        t.PropertyChanged += (_, e) => { if (e.Property != TextBox.TextProperty || lk || e.NewValue is not string n || n.Length - ((e.OldValue as string)?.Length ?? 0) < 4) return; Avalonia.Threading.Dispatcher.UIThread.Post(Fix); }; t.LostFocus += (_, _) => Fix();
    }
}
