# JohaLAB 1.3.0: sinov hujjatlari (ISO/IEC 25051 uchun)

## Sinov rejasi

- **Maqsad:** mahsulot tavsifidagi har bandni takrorlanadigan sinov bilan tasdiqlash.
- **Usul:** avtomatik to'plamlar har o'zgarishdan keyin to'liq o'tkaziladi. Bitta xato bo'lsa ham nusxa chiqarilmaydi.
- **Muhit:** Linux, 4 yadro, .NET 10. O'rnatgich Wine 11 da, mobil ilova Android 13 emulyatorida. Haqiqiy Windows va qurilma sinovi laboratoriyada o'tkaziladi (oxirgi jadval).
- **Mas'ul:** muallif. Mustaqil sinovchi hali jalb qilinmagan.
- **Qabul mezoni:** hamma avtomatik sinov o'tgan, zaif tashqi paket yo'q, oynalar xatosiz ochilgan.

## Sinov tavsifi

| To'plam | Nimani tekshiradi | Buyruq |
|---|---|---|
| core | Hisob, me'yor, formula, bayroq, QC qoidalari, hujjat, tarjima, litsenziya | `dotnet run -c Release -- core` |
| wire | HL7, ASTM va boshqa analizator tillari | `… wire` |
| flow | Buyurtmadan natija berishgacha, huquq, kassa, ombor, jurnal, yangilanish | `… flow PAPKA` |
| clinic | Navbat, qabul, muolaja, operatsiya, statsionar, 1.0.0 bazasidan ko'chish | `… clinic PAPKA` |
| ext | Tashqi baza, fayl, FHIR, 1C, CRM, analizator grafigi | `… ext PAPKA` |
| pay | Payme, Click, fiskal chek, telefoniya, E-IMZO (hammasi sun'iy server bilan) | `… pay PAPKA` |
| sys | Zaxira server, serversiz buyurtma, laboratoriyalararo almashuv (alohida jarayonlar) | `… sys PAPKA` |
| rep | Kub, SQL himoyasi, shakllar | `… rep PAPKA` |
| cab | Hamkor, shifokor va bemor kabineti, litsenziya, yordam markazi | `… cab PAPKA` |
| rol | Lavozimlar chegarasi, kompyuter va printer qoidalari, chekdagi QR, skaner, yorliq buyruqlari, qog'ozlar ko'rinishi | `… rol PAPKA` |

## Sinov natijalari

Sana: 31.12.2026. Nusxa: 1.3.0. Hamma to'plam xatosiz o'tdi.

| To'plam | O'tdi | Xato |
|---|--:|--:|
| core | 163 | 0 |
| wire | 34 | 0 |
| flow | 261 | 0 |
| clinic | 159 | 0 |
| ext | 72 | 0 |
| pay | 30 | 0 |
| sys | 30 | 0 |
| rep | 205 | 0 |
| cab | 93 | 0 |
| rol | 121 | 0 |
| **Jami** | **1168** | **0** |

Tezlik (220 000 buyurtma, 5,9 mln natija, Linux, 4 yadro, o'rta qiymat):

| Amal | Vaqt |
|---|--:|
| Shtrix-kod bo'yicha topish | 0,2 ms |
| Yangi buyurtma saqlash | 1,6 ms |
| Kunlik buyurtmalar ro'yxati | 8,8 ms |
| Natijani ochish, oldingisi bilan | 3,6 ms |
| Hajm hisoboti, 1 yil | 0,57 s |
| Kub: bo'lim va guruh, oylar, 1 yil | 1,2 s |
| Kub: har tahlil, 4 ko'rsatkich, 1 yil | 3,6 s |

Mobil ilova: har kirish turida 160 marta tasodifiy bosish (jami 640), Android 13 emulyatorida o'rnatish va kirish. Sinov davomida topilgan xatolar tuzatildi: kirish turi almashganda qulash; kirish kodi xodimlar ro'yxatida ko'rinishi; band raqam qayta berilishi.

## Standart bandlariga moslik

Band raqamlari standartning ochiq mundarijasidan. To'liq matnni baholovchi bilan birga ko'rib chiqing.

| Band | Mazmuni | Holat |
|---|---|---|
| 5.1 | Mahsulot tavsifiga talablar | [3-hujjat](3_mahsulot_tavsifi.md) |
| 5.2 | Foydalanuvchi hujjatiga talablar | [Qo'llanma](../QOLLANMA.txt), dastur ichidagi yordam |
| 5.3 | Dastur sifatiga talablar | 3-hujjatdagi jadval va yuqoridagi natijalar |
| 6 | Sinov rejasi, tavsifi, natijasi | Shu hujjat |
| 7 | Muvofiqlikni baholash | Baholovchi tashkilot bajaradi |

## Laboratoriyada to'ldiriladigan jadval

| № | Tekshiruv | Kutilgan natija | Haqiqiy natija | Sana, kim |
|--:|---|---|---|---|
| 1 | Windows 11 da serverni o'rnatish, qayta yuklash | Xizmat o'zi ishga tushadi, kirish oynasi ochiladi | | |
| 2 | Ikkinchi kompyuterdan ulanish | Server o'zi topiladi | | |
| 3 | Har bir analizatordan 20 ta namuna | Natija qog'ozdagi bilan bir xil | | |
| 4 | Chek va yorliq printeri | Matn kesilmaydi, shtrix-kod skanerda o'qiladi | | |
| 5 | Zaxiradan boshqa kompyuterda tiklash | Buyurtmalar soni bir xil | | |
| 6 | Asosiy serverni o'chirib, zaxiraga o'tish | Ish 5 daqiqada davom etadi | | |
| 7 | Payme va Click sinov to'lovi | Buyurtma to'langan bo'ladi | | |
| 8 | E-IMZO bilan bitta blank imzolash | Imzo tekshiruvdan o'tadi | | |
| 9 | Fiskal chek | Chek soliq.uz da ko'rinadi | | |
| 10 | 5 xodim bir vaqtda bir hafta ishlashi | Yo'qolgan yoki takrorlangan yozuv yo'q | | |
