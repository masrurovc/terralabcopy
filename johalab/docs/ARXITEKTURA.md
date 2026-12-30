# JohaLAB: tuzilma

```
 Ishchi o'rin (JohaLAB.exe)          Server (JohaLAB.Server.exe, Windows xizmati)
 Avalonia, Win32 oyna, web emas  -->  HTTPS 47100, bitta /rpc nuqtasi  -->  SQLite (WAL)
                                      analizator portlari (TCP, COM, papka)  <--  analizatorlar
 Analizator agenti (xizmat)      -->  navbat bilan uzatadi
                                      Telegram, SMS, e-mail, REST API (ixtiyoriy)
```

| Loyiha | Vazifasi |
|---|---|
| `src/JohaLab.Core` | Jadvallar tavsifi, huquqlar, me'yor tanlash, bayroq, formula, QC, HL7/ASTM, blank, yorliq, chiqarish formatlari |
| `src/JohaLab.Server` | Baza, RPC, analizatorlar, xabarlar, zaxira, API |
| `src/JohaLab.Client` | Windows mijozi: `Kit` (jadval, forma, grafik, chop etish), `Views` (oynalar), `Shell` |
| `tests/JohaLab.Tests` | Avtomatik sinovlar, 10 yillik hajm sinovi, demo baza |
| `tests/JohaLab.Shots` | Oynalarni ekransiz ochib, suratga oladi va ish qadamlarini sinaydi |
| `installer`, `tools/build.sh` | NSIS o'rnatgichi va yig'ish |

## Asosiy qarorlar

- **Web yo'q.** Brauzer so'roviga server 404 qaytaradi. Mijoz haqiqiy Win32 dastur, ichida brauzer yo'q.
- **SQLite.** Alohida baza serveri o'rnatilmaydi, bitta faylni ko'chirish oson. Yozuv bitta navbatda, o'qish parallel. 24 mln natijada sinalgan. Bir vaqtda yuzlab xodim yozadigan yirik tarmoq uchun bu tanlov qayta ko'rilishi kerak.
- **Joy tejash.** Natijalar sonli ustunda, takror matnlar (me'yor matni) bitta nusxada, jurnal siqilgan, analizator xom xabarlari kunlik siqilgan faylda va muddati bilan, bir xil biriktirma bir marta saqlanadi. O'lchangan: bir buyurtmaga 2,7 KB, kuniga 300 buyurtmada yiliga 0,3 GB.
- **Huquq serverda tekshiriladi.** Mijoz tugmani yashirishi faqat qulaylik uchun.
- **Jurnal hash-zanjirda.** Bazaga tashqaridan tegilsa, tekshiruv ko'rsatadi.
- **Sertifikat.** Server birinchi ishga tushganda o'zi yaratadi, ishchi o'rin izini eslab qoladi, almashsa ogohlantiradi.
- **Nofaol narsa ish oynasida ko'rinmaydi.** Nofaol analiz, tur, xona va xodim faqat ma'lumotnomada turadi. Ishlatilgan yozuv o'chirilmaydi, nofaol qilinadi.
- **Buyurtma holati hisoblanadi.** Holat tahlillar holatidan chiqariladi; muolaja va operatsiyada blank yo'q, bajarilishi bilan yopiladi.
- **Yangilanish.** `Upgrade.cs` bazani bir marta ko'taradi, oldin to'liq nusxa olinadi. Qo'lda o'zgartirilgan nom va narxlarga tegilmaydi.
- **Shablon va me'yorlar ma'lumot, kod emas.** Tahlil, me'yor, formula, refleks, avtotasdiq, blank va yorliq dastur ichida o'zgartiriladi.

## Raqamlar (Linux, 4 yadro; Windows'da o'lchanmagan)

900 015 buyurtma, 24,29 mln natija: baza 2,45 GB, siqilgan zaxira 722 MB, kundalik amallar o'rtacha 48 ms gacha, yangi buyurtma 2 ms, yillik hisobot 0,5 s. Eng og'ir boshqaruv oynasi (bajarilish vaqti, 30 kun) 0,4 s. Server xotirasi 1.0.0 da 206 MB edi, 1.1.0 da qayta o'lchanmagan.
