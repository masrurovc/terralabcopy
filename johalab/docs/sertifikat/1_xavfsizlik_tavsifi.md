# JohaLAB 1.3.0: axborot xavfsizligi tavsifi

Har chora yonida koddagi joyi va avtomatik sinovi ko'rsatilgan. Sinov nomi «—» bo'lsa, u ko'rib tekshirilgan, avtomatik sinovi yo'q.

## Himoya qilinadigan narsalar

| Nima | Qayerda | Nega muhim |
|---|---|---|
| Bemor ma'lumoti va natijalar | Server bazasi `johalab.db`, biriktirma fayllar | Tibbiy sir, natija o'zgarsa davolash xato bo'ladi |
| Parol, tashqi tizim kalitlari | Server bazasi | Kirish huquqini beradi |
| Zaxira nusxalar | Sozlangan papka | Bazaning to'liq nusxasi |
| Amallar jurnali | Server bazasi | Kim nima qilganini isbotlaydi |

## Xavf modeli

| Xavf | Chora | Qolgan xavf |
|---|---|---|
| Tarmoqdan tinglash | Faqat HTTPS. Ishchi o'rin sertifikat izini eslab qoladi, almashsa ulanmaydi | Birinchi ulanish ishonchli tarmoqda qilinsin |
| Parol tanlash | PBKDF2-SHA512, 210 000 takror, tasodifiy tuz; xato urinishda vaqtincha qulflash; oddiy parol rad etiladi | Ikki bosqichli kirish yo'q |
| Birovning huquqidan foydalanish | Huquq serverda tekshiriladi, seans tugaydi, ekran qulflanadi, bitta kompyuterga cheklash mumkin | Xodim ochiq qoldirgan ekran, qulflash vaqtini qo'ying |
| Natijani keyin o'zgartirish | Tasdiqlangan natija faqat sabab bilan ochiladi, jurnal hash-zanjirda, blankdagi QR o'zgarishni ko'rsatadi | Server administratori bazani butunlay almashtira oladi; zanjir boshini boshqa joyda saqlang |
| Bazani o'g'irlash | Zaxira AES-256 bilan shifrlanadi, baza papkasi faqat administratorga ochiq | Ishlab turgan baza diskda shifrlanmagan: BitLocker yoki LUKS yoqing |
| SQL orqali zarar | Foydalanuvchi SQL si faqat o'qiydi, parol va kalit ustunlari yopiq, vaqt chegarasi bor | «SQL» huquqi bemor ma'lumotini ko'rsatadi, cheklab bering |
| Serverning ishdan chiqishi | Kunlik nusxa, zaxira server, serversiz qabul | Zaxira nusxa boshqa binoda ham tursin |
| Zararli dastur | Maxsus himoya yo'q | Antivirus va Windows yangilanishi buyurtmachida |
| Internetdan hujum | Manzillar ro'yxati, kabinetga tashqaridan kirish sukut bo'yicha yopiq, so'rov soni cheklangan | Mustaqil kirish sinovi (pentest) o'tkazilmagan |

## Choralar va dalillar

| Talab guruhi | Qanday bajarilgan | Kodda | Sinov to'plami |
|---|---|---|---|
| Tanish va kirish | Alohida login, parol siyosati, birinchi kirishda majburiy almashtirish, seans muddati | `Server/Rpc.cs`, `Api/SysApi.cs` | flow, cab |
| Huquqni ajratish | 26 tayyor lavozim, har amalga alohida huquq, bo'lim va filial cheklovi; o'zida yo'q huquqni berib bo'lmaydi | `Core/Perm.cs` | flow |
| Tashqi kirish | Hamkor, shifokor va bemor faqat o'z buyurtmasini ko'radi, maxfiy tahlil hech qachon chiqmaydi | `Api/CabApi.cs` | cab |
| Hisobga olish | Har o'zgarish kim, qachon, eski va yangi qiymat bilan; SHA-256 zanjir | `Server/Db.cs` | flow |
| Butunlik | Zaxira nusxasi olingach ochib tekshiriladi, baza va jurnal zanjirini tekshirish tugmasi, blank QR kodi | `Server/Jobs.cs` | flow |
| Kriptografiya | TLS (tizim kutubxonasi), AES-256-CBC, PBKDF2, SHA-256, ECDSA P-256 (litsenziya). Milliy O'z DSt algoritmlari **ishlatilmagan** | shu fayllar | core, cab |
| Elektron imzo | E-IMZO orqali PKCS#7, kalit va parol JohaLAB'ga kelmaydi | `Client/Views/Money2.cs`, `Server/EPay.cs` | pay (sun'iy E-IMZO bilan) |
| Uzluksizlik | Zaxira server, serversiz qabul, tiklash buyrug'i | `Server/Replica.cs`, `Client/Views/Offline.cs` | sys |
| Tashqi paketlar | Zaiflik ro'yxati bo'yicha tekshirilgan (`dotnet list package --vulnerable`), 30.12.2026 da topilgani yo'q | `*.csproj` | — |

Milliy kriptografiya talabi: davlat idorasi O'z DSt algoritmlarini so'rasa, tarmoq himoyasini sertifikatlangan VPN shlyuz bilan qilish kerak bo'ladi.

## Shaxsiy ma'lumotlar

- Bemor xabar olishga rozilik bermasa, unga avtomatik xabar ketmaydi (kartadagi belgi); xodim qo'lda yuborishi mumkin.
- Ma'lumot faqat laboratoriya serverida. Muallifga yoki uchinchi tomonga o'zi yuborilmaydi. Yordam so'rovidagi texnik ma'lumotda bemor ma'lumoti yo'q.
- Tashqariga ketadigan yo'llar: Telegram, SMS, pochta, to'lov tizimi, ulangan MIS. Har biri alohida yoqiladi va jurnalga yoziladi.

## Buyurtmachi bajaradigan ishlar

1. Tayyor hisoblarni o'chirish yoki parolini almashtirish.
2. Serverni internetga ochmaslik, filialni VPN orqali ulash.
3. Disk shifrlash, antivirus, Windows yangilanishi, xonaga kirish nazorati.
4. Xavfsizlikka mas'ul shaxs, hodisa bo'lganda harakat tartibi, xodimlardan maxfiylik majburiyati.
5. Yilda kamida ikki marta zaxiradan tiklab ko'rish.
