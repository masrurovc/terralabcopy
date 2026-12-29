# 17. Noma'lumlar va bo'shliqlar

Yashirilmagan ro'yxat: nima topilmadi, nega, va uni qanday aniqlash mumkin.

## 1. Texnik noma'lumlar

| # | Savol | Holat | Qanday aniqlash |
|---|---|---|---|
| U1 | Firebird'ning **hozirgi** versiyasi | 2021 gacha 2.5; 2026 da faqat "Firebird" | Demo yoki vendordan so'rash |
| U2 | To'liq DB sxemasi, jadvallar soni | Ochiq emas | Aniqlashga urinmaslik; o'zimizniki kerak |
| U3 | TerraLab Pro steki, hostingi | Topilmadi | Demo |
| U4 | Yangi QC va Microbiology: desktopmi, vebmi | Rasmlar illyustratsiya | Demo |
| U5 | Analyzer Manager'da navbat, dedup, offline bufer | Topilmadi | Demo savoli |
| U6 | API autentifikatsiyasi va sxemasi | Public documentation not found | Hamkorlik so'rovi |
| U7 | FHIR, IHE LAW, LOINC maydonlari | LIS uchun dalil yo'q | Demo |
| U8 | Replikatsiya yo'nalishi va konflikt qoidasi | Topilmadi | Demo |
| U9 | Bulut varianti arxitekturasi | Faqat "cloud" so'zi | Demo |
| U10 | Unumdorlik chegarasi | Benchmark yo'q | — |
| U11 | MFA, SSO, TDE | Topilmadi | Demo |

## 2. Funksional noma'lumlar

| # | Savol |
|---|---|
| U12 | Autoverifikatsiya qoidalari tili va shartlari |
| U13 | Delta check bor-yo'qligi |
| U14 | Refleks testlar |
| U15 | Birlik konvertatsiyasi, yaxlitlash |
| U16 | Bir nechta me'yor mos kelganda ustuvorlik |
| U17 | QC buzilishi bemor natijasini bloklaydimi |
| U18 | Kritik xabar eskalatsiyasi |
| U19 | Chegirmalar ustuvorligi |
| U20 | QC va kalibrlash reagent sarfi |
| U21 | Laboratoriya konveyeri (TLA) boshqaruvi |
| U22 | Patologiya, sitologiya, genetika modullarining chuqurligi (nomi bor, tavsifi yo'q) |
| U23 | Jo'natma harorati datchigi |
| U24 | Interfeys tillari ro'yxati (o'zbekcha bormi) |

## 3. Tadqiqot cheklovlari

1. **YouTube videolari to'liq ko'rilmadi.** Platforma bot tekshiruvini talab qildi, uni chetlab o'tmadik. Kanaldagi 27 videodan 14 tasining ommaviy kadrlari (3–4 tadan) ko'rib chiqildi, qolganlarining faqat sarlavhasi olindi. Ovoz va subtitr tahlil qilinmadi.
2. **Internet arxivi ochilmadi.** Eski holat `terralab.ge` va PDF'lar orqali tiklandi.
3. **Ijtimoiy tarmoqlar** (Facebook, LinkedIn) kirish talab qiladi.
4. **Vaqt farqi.** Chuqur texnik hujjatlar 2019–2021; marketing sahifalari 2026. Oradagi 5 yillik o'zgarish to'liq ko'rinmaydi.
5. **Tender talabi ≠ amalga oshirilgan funksiya.**
6. **Mustaqil foydalanuvchi sharhi deyarli yo'q.** Saytdagi sharhlar vendor tomonidan tanlangan.
7. ISO va CLSI matnlari pullik; bandlar ikkilamchi manbadan.
8. Skaner qilingan hujjatlar ko'z bilan o'qildi; mayda xatolar ehtimoli bor.
9. 376 xariddan 198 tasining tafsiloti olindi; 20 ga yaqin hujjat to'liq, yana ~14 tasi qidiruv orqali qisman o'qildi.

## 4. Loyiha uchun ochiq qarorlar (egasi: siz)

Bular tadqiqotda emas, **sizning biznes qaroringizda**. Development boshlanishidan oldin shu tartibda hal qilish kerak:

1. **Kim uchun?** Bitta laboratoriya, tarmoq, SaaS yoki davlat?
2. **Birinchi mijoz bormi?** Uning analizatorlari qaysi model?
3. **Joylashtirish:** bulut, lokal yoki gibrid? (genetik ma'lumot talabi [10](10_security.md))
4. **MVP chegarasi:** faqat laboratoriya jarayonimi yoki kassa va ombor ham?
5. **Tillar:** uz-lotin, uz-kirill, rus, ingliz?
6. **Qonuniy integratsiyalar:** fiskal, milliy sog'liqni saqlash tizimi, to'lov tizimlari.
7. **Jamoa steki:** qaysi tilda kuchlisiz?
8. **Ma'lumot ko'chirish:** TerraLab'dan o'tadigan mijoz bo'ladimi?
9. **Klinik ekspert:** qoidalarni kim tasdiqlaydi?
10. **Shifokor bonuslari** kerakmi va qonuniymi?

## 5. Zidiyatlar

| Mavzu | A | B | Qabul qilingan |
|---|---|---|---|
| Tashkil topgan yil | 2010 [S07] | 2011 [S26] | 2010–2011 deb yozish |
| Eng yangi versiya | 3.0.5 (qo'llanma, 2021-12 da topshirilgan) | 3.0.20 (2020-12 video) | Qo'llanma eskiroq nashr; joriysi 3.0.56 [S01] |
| Analizatorlar | 100+ / 185 / 600+ | | Har biri o'z sanasi bilan |
| "PRO" | LIS nashri | Front-desk tizimi | [01](01_product_overview.md) §4 |
| COVID ishga tushirish | 5 kun [S11] | 6 kun [S26] | ~5–6 kun |
