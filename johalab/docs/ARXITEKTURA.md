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
| `src/JohaLab.Mobile`, `src/JohaLab.Android` | Mobil ilova: sahifalar umumiy, Android qismi kamera, kalit ombori va PDF ochish uchun |
| `tools/Litsenziya` | Muallif uchun litsenziya yaratish dasturi. Yopiq kalit omborda yo'q |
| `tools/Tarjima` | Koddan tarjima qilinadigan matnlarni yig'adi, tarjimasi yo'g'ini ko'rsatadi |
| `tests/JohaLab.Tests` | Avtomatik sinovlar, 10 yillik hajm sinovi, demo baza |
| `tests/JohaLab.MobShots` | Mobil sahifalarni ekransiz ochadi, suratga oladi, tasodifiy bosadi |
| `tests/JohaLab.Shots` | Oynalarni ekransiz ochib, suratga oladi va ish qadamlarini sinaydi |
| `installer`, `tools/build.sh`, `tools/bulut.sh`, `tools/summa.sh` | NSIS o'rnatgichi, Linux paketi, nazorat summalari |

## Asosiy qarorlar

- **Web yo'q.** Brauzer so'roviga server 404 qaytaradi. Mijoz haqiqiy Win32 dastur, ichida brauzer yo'q.
- **SQLite.** Alohida baza serveri o'rnatilmaydi, bitta faylni ko'chirish oson. Yozuv bitta navbatda, o'qish parallel. 24 mln natijada sinalgan. Bir vaqtda yuzlab xodim yozadigan yirik tarmoq uchun bu tanlov qayta ko'rilishi kerak.
- **Joy tejash.** Natijalar sonli ustunda, takror matnlar (me'yor matni) bitta nusxada, jurnal siqilgan, analizator xom xabarlari kunlik siqilgan faylda va muddati bilan, bir xil biriktirma bir marta saqlanadi. O'lchangan: bir buyurtmaga 2,7 KB, kuniga 300 buyurtmada yiliga 0,3 GB.
- **Huquq serverda tekshiriladi.** Mijoz tugmani yashirishi faqat qulaylik uchun.
- **Jurnal hash-zanjirda.** Bazaga tashqaridan tegilsa, tekshiruv ko'rsatadi.
- **Sertifikat.** Server birinchi ishga tushganda o'zi yaratadi, ishchi o'rin izini eslab qoladi, almashsa ogohlantiradi.
- **Nofaol narsa ish oynasida ko'rinmaydi.** Nofaol analiz, tur, xona va xodim faqat ma'lumotnomada turadi. Ishlatilgan yozuv o'chirilmaydi, nofaol qilinadi.
- **Buyurtma holati hisoblanadi.** Holat tahlillar holatidan chiqariladi; muolaja va operatsiyada blank yo'q, bajarilishi bilan yopiladi.
- **Lavozim ikki qismdan iborat.** Huquq (nima qila oladi) serverda tekshiriladi, oynalar ro'yxati (menyuda nima ko'rinadi) alohida saqlanadi. Registrator pul ololmaydi, kassir natija ko'rmaydi: bu standart, administrator o'zgartira oladi.
- **Kompyuter serverda ro'yxatda turadi.** Har kirishda o'zini va printerlarini aytadi. Qog'oz qayerdan chiqishi `print_rules` jadvalidagi qoidadan: xodimning shu kompyuteri, xodim, kompyuter, lavozim, hammaga. Boshqa kompyuterdagi printerga topshiriq server orqali boradi.
- **Qog'oz bitta joyda chiziladi.** Ekran, PDF va printer bitta `Doc` dan oladi, shuning uchun muharrirda ko'ringani chiqqanining o'zi. Chek va yorliq printerning o'z nuqtasida, qora-oq chiziladi.
- **Chekdagi QR imzolangan.** Buyurtma raqami server kaliti bilan imzolanadi, raqamni bilgan odam boshqaning natijasini ocholmaydi.
- **Yangilanish.** `Upgrade.cs` bazani bir marta ko'taradi, oldin to'liq nusxa olinadi. Qo'lda o'zgartirilgan nom va narxlarga tegilmaydi.
- **Zaxira server o'zgarishlar oqimidan yashaydi.** Har jadvalda trigger o'zgargan qatorni `repl_log` ga yozadi, zaxira 1–2 soniyada tortib oladi. Yozuv faqat bitta serverda bo'ladi: ikki tomonlama yozish natijalarda ziddiyat keltirgani uchun ataylab qilinmagan.
- **Foydalanuvchi SQL si qutida ishlaydi.** Alohida faqat-o'qish ulanishi, SQLite ruxsat tekshiruvchisi parol va kalit ustunlarini yopadi, vaqt chegarasi bor.
- **Hamma oyna bitta Windows oynasi ichida.** `Kit/Mdi.cs` (`Desk`, `Mdi`, `MiniBar`) oynalarni o'zi boshqaradi: chegaradan chiqarmaydi, yig'ilganini pastki chapga qo'yadi. Kichik oyna (`Shell.Sub`) ochgan oynasiga bog'langan, u yopilsa birga yopiladi. Muloqotlar ham (`Kit/Dlg.cs`) shu oyna ustida chiziladi. Alohida Windows oynasi faqat kirish ekrani, u yerdan ochilgan serversiz qabul va kutish zali tablosi uchun.
- **Jadval bitta sinf.** Hamma ro'yxat `Kit/JGrid.cs`: qotirilgan ustun, qiymat filtri, «Jami» qatori va eksport bir joyda yozilgan. Ustun holati har xodimga alohida saqlanadi.
- **Tugmalar bitta tavsifdan.** `Cmd` tugmaning nomi, belgisi, izohi, shartini saqlaydi; `Ribbon` ularni kenglikka moslab joylaydi. Bemorga oid amallar `Views/OrderTools.cs` da, ro'yxat, kassa va natija berish oynalari shundan oladi.
- **Jins taxmini faqat yordam.** `Core/Jins.cs` sharif (qizi, o'g'li, -ovna, -ovich), ism va familiya oxiriga qaraydi, topolmasa shu bazadagi adashlaridan so'raydi. Belgilar bir-biriga zid bo'lsa, bo'sh qoldiradi: me'yor jinsga bog'liq.
- **Til bitta faylda.** `Core/til.tsv`: o'zbekcha, ruscha, inglizcha. Kirill avtomatik o'giriladi. Bemor ismi va natija qiymati hech qachon tarjima qilinmaydi.
- **Kabinet alohida huquqda.** Hamkor, shifokor va bemor seansi faqat `cab.*` amallarini chaqira oladi, qolgan hammasi serverda rad etiladi.
- **Litsenziya imzolangan fayl.** Ochiq kalit dasturda, yopig'i muallifda. Muddat tugasa ham eski natijalar ochiq qoladi.
- **Shablon va me'yorlar ma'lumot, kod emas.** Tahlil, me'yor, formula, refleks, avtotasdiq, blank va yorliq dastur ichida o'zgartiriladi.

## Raqamlar (Linux, 4 yadro; Windows'da o'lchanmagan)

900 015 buyurtma, 24,29 mln natija: baza 2,45 GB, siqilgan zaxira 722 MB, kundalik amallar o'rtacha 48 ms gacha, yangi buyurtma 2 ms, yillik hisobot 0,5 s. Eng og'ir boshqaruv oynasi (bajarilish vaqti, 30 kun) 0,4 s. Server xotirasi 1.0.0 da 206 MB edi, 1.1.0 da qayta o'lchanmagan.

1.2.0 da 220 000 buyurtma va 5,9 mln natijada: kundalik amallar 40 ms gacha, bir yillik kub 1,2 s, har tahlil bo'yicha 4 ko'rsatkichli yillik kub 3,6 s. O'lchov sinovlari bilan birga server xotirasi 327 MB. Kub xom jadvaldan hisoblanadi, 10 yillik bazada bir necha soniya kutiladi.
