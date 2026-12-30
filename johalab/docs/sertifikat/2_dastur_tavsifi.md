# JohaLAB 1.2.0: dastur tavsifi

| | |
|---|---|
| Nomi, versiyasi | JohaLAB, 1.2.0 |
| Muallif va huquq egasi | Jahonbek Murodullayev |
| Vazifasi | Laboratoriya va klinika ishini yuritish: buyurtma, namuna, natija, sifat nazorati, kassa, ombor, hisobot |
| Turi | Mijoz-server, Windows ilovasi. Android uchun qo'shimcha ilova bor. Brauzerda ishlamaydi |

## Tarkibi

| Fayl | Nima qiladi | Qayerda ishlaydi |
|---|---|---|
| `JohaLAB.Server.exe` | Baza, qoidalar, analizatorlar, xabarlar, zaxira | Windows xizmati, 64 bit. Linux nusxasi ham bor (systemd) |
| `JohaLAB.exe` | Xodimning ish o'rni | Windows 10, 11 |
| `JohaLAB.Server.exe --agent` | Boshqa kompyuterga ulangan analizatorni uzatadi | Windows xizmati («JohaLAB Agent») |
| `uz.johalab.mobil` | Bemor, shifokor, hamkor va rahbar uchun ilova | Android 7.0 va yangi |

## Yozilgan vositalar

C# 14, .NET 10. Oynalar: Avalonia 11.3.24. Hujjat va grafik: SkiaSharp 2.88.9. Baza: SQLite. Tashqi bazalar: Npgsql, MySqlConnector, ODBC. Shtrix-kod: ZXing.Net, QRCoder. Hammasi ochiq litsenziyada, ro'yxat `README.md` da. Yig'ish buyrug'i: `tools/build.sh`.

## Tuzilishi

To'liq chizma va qarorlar: [ARXITEKTURA.md](../ARXITEKTURA.md). Qisqasi: mijoz serverga bitta HTTPS manzil (`/rpc`) orqali murojaat qiladi, har murojaatda huquq serverda tekshiriladi, yozuvlar bitta navbatda bazaga tushadi va jurnalga yoziladi.

## Tarmoq vazifalari

| Port yoki manzil | Yo'nalish | Nima uchun | Sukut bo'yicha |
|---|---|---|---|
| TCP 47100 | kiradi | Ish o'rinlari, agent, mobil ilova, REST API, zaxira server (hammasi HTTPS) | yoqilgan |
| UDP 47101 | kiradi | Ish o'rni serverni tarmoqdan topishi | yoqilgan |
| Analizator portlari | kiradi yoki chiqadi | HL7, ASTM, HTTP. Port har analizatorga alohida beriladi | qo'shilganda |
| Telegram, SMS, SMTP | chiqadi | Natija va eslatma | o'chiq |
| Payme, Click, fiskal modul | chiqadi | To'lov va chek | o'chiq |
| MIS, 1C, FHIR, tashqi baza, Jira | ikki tomonlama | «Tashqi ulanishlar» oynasidagi har ulanish | o'chiq |
| Asterisk AMI | chiqadi | Telefoniya | o'chiq |
| `wss://127.0.0.1:64443` | shu kompyuter ichida | E-IMZO dasturi | imzo bosilganda |

Dastur o'zicha yangilanmaydi va muallif serveriga ulanmaydi: bunday server yo'q.

## Nazorat summasi

Har yig'ishda `dist/SHA256SUMS.txt` chiqadi: o'rnatgich, Linux to'plami, APK va papkadagi har bir `JohaLAB*` faylning SHA-256 qiymati. Arizaga aynan topshirilgan nusxaning shu faylini qo'shing.
