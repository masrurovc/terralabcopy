using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Graphics;
using Android.OS;
using Android.Provider;
using Android.Security.Keystore;
using AndroidX.Core.Content;
using Avalonia;
using Avalonia.Android;
using Java.Security;
using Javax.Crypto;
using Javax.Crypto.Spec;
using JohaLab.Mobile;
namespace JohaLab.Droid;

[Activity(Label = "JohaLAB", Theme = "@style/Joha", MainLauncher = true, Exported = true, ScreenOrientation = ScreenOrientation.Portrait, ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode | ConfigChanges.Density, WindowSoftInputMode = Android.Views.SoftInput.AdjustResize)]
public class MainActivity : AvaloniaMainActivity<App>, IPlat
{
    TaskCompletionSource<string?>? scan; Java.IO.File? shot;
    protected override void OnCreate(Bundle? b) { Api.Plat = this; Api.LoadCfg(); base.OnCreate(b); }
    protected override AppBuilder CustomizeAppBuilder(AppBuilder b) => base.CustomizeAppBuilder(b).With(new Avalonia.Media.FontManagerOptions { DefaultFamilyName = "avares://JohaLab.Mobile/Assets/Fonts#Joha Text" });
    public string Dir => FilesDir!.AbsolutePath; Android.Net.Uri Uri_(Java.IO.File f) => FileProvider.GetUriForFile(this, "uz.johalab.mobil.fayl", f)!; Java.IO.File Tmp(string n) { var d = new Java.IO.File(CacheDir, "natija"); d.Mkdirs(); foreach (var o in d.ListFiles() ?? Array.Empty<Java.IO.File>()) if (Java.Lang.JavaSystem.CurrentTimeMillis() - o.LastModified() > 3600_000) o.Delete(); return new Java.IO.File(d, n); }
    /// <summary>Blank vaqtinchalik papkaga yoziladi, bir soatdan keyin o'chiriladi.</summary>
    public async Task OpenPdf(byte[] b, string name) { var f = Tmp(name); await System.IO.File.WriteAllBytesAsync(f.AbsolutePath, b); var u = Uri_(f); var i = new Intent(Intent.ActionView); i.SetDataAndType(u, "application/pdf"); i.AddFlags(ActivityFlags.GrantReadUriPermission); try { StartActivity(i); } catch (ActivityNotFoundException) { var s = new Intent(Intent.ActionSend); s.SetType("application/pdf"); s.PutExtra(Intent.ExtraStream, u); s.AddFlags(ActivityFlags.GrantReadUriPermission); StartActivity(Intent.CreateChooser(s, name)); } }
    public Task<string?> Scan() { scan?.TrySetResult(null); scan = new(); shot = Tmp("kod.jpg"); var i = new Intent(MediaStore.ActionImageCapture); i.PutExtra(MediaStore.ExtraOutput, Uri_(shot)); i.AddFlags(ActivityFlags.GrantWriteUriPermission); try { StartActivityForResult(i, 71); } catch (ActivityNotFoundException) { scan.TrySetResult(null); throw new ApiError("Telefonda kamera ilovasi topilmadi, raqamni qo'lda yozing"); } return scan.Task; }
    protected override void OnActivityResult(int code, Result res, Intent? d) { base.OnActivityResult(code, res, d); if (code != 71) return; var t = scan; var f = shot; if (res != Result.Ok || f == null) { t?.TrySetResult(null); return; } _ = Task.Run(() => { string? r = null; try { var o = new BitmapFactory.Options { InJustDecodeBounds = true }; BitmapFactory.DecodeFile(f.AbsolutePath, o); int k = 1; while (Math.Max(o.OutWidth, o.OutHeight) / k > 2200) k *= 2; using var m = BitmapFactory.DecodeFile(f.AbsolutePath, new BitmapFactory.Options { InSampleSize = k }); if (m != null) { var px = new int[m.Width * m.Height]; m.GetPixels(px, 0, m.Width, 0, 0, m.Width, m.Height); var rgb = new byte[px.Length * 3]; for (int i = 0; i < px.Length; i++) { rgb[i * 3] = (byte)(px[i] >> 16); rgb[i * 3 + 1] = (byte)(px[i] >> 8); rgb[i * 3 + 2] = (byte)px[i]; } r = Mobile.Scan.Decode(rgb, m.Width, m.Height); } } catch { } finally { f.Delete(); } if (r == null) App.Say(Til.T("Shtrix-kod o'qilmadi. Yaqinroqdan, yorug' joyda qayta oling."), true); t?.TrySetResult(r); }); }
    // ---- maxfiy kalit Android Keystore ichida, ilovadan tashqariga chiqmaydi ----
    static IKey Key_() { var ks = KeyStore.GetInstance("AndroidKeyStore")!; ks.Load(null); if (ks.GetKey("joha", null) is { } k) return k; var g = KeyGenerator.GetInstance("AES", "AndroidKeyStore")!; g.Init(new KeyGenParameterSpec.Builder("joha", KeyStorePurpose.Encrypt | KeyStorePurpose.Decrypt).SetBlockModes("GCM")!.SetEncryptionPaddings("NoPadding")!.Build()); return g.GenerateKey()!; }
    public string Protect(string s) { var c = Cipher.GetInstance("AES/GCM/NoPadding")!; c.Init(CipherMode.EncryptMode, Key_()); return Convert.ToBase64String(c.GetIV()!) + "." + Convert.ToBase64String(c.DoFinal(System.Text.Encoding.UTF8.GetBytes(s))!); }
    public string Unprotect(string s) { try { var p = s.Split('.'); var c = Cipher.GetInstance("AES/GCM/NoPadding")!; c.Init(CipherMode.DecryptMode, Key_(), new GCMParameterSpec(128, Convert.FromBase64String(p[0]))); return System.Text.Encoding.UTF8.GetString(c.DoFinal(Convert.FromBase64String(p[1]))!); } catch (Java.Lang.Exception) { throw new ApiError("Qaytadan kiring", "login"); } }
    public void Vibrate() { try { if (GetSystemService(VibratorService) is Vibrator v) { if (Build.VERSION.SdkInt >= BuildVersionCodes.O) v.Vibrate(VibrationEffect.CreateOneShot(60, VibrationEffect.DefaultAmplitude)); } } catch { } }
}
