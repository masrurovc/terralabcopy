# 01. Mahsulotga umumiy nazar

## 1. TerraLab nima

TerraLab — klinik (tibbiy) laboratoriyalar uchun **LIS** (Laboratory Information System). Bozorda "LIMS" nomi bilan ham sotilgan, lekin vazifasi bo'yicha LIS: markazda bemor, buyurtma va klinik natija turadi [V: S01, S13].

Tizim uch qatlamni birlashtiradi [V: S01]:

1. **Laboratoriya jarayoni**: preanalitika → analitika → postanalitika.
2. **Laboratoriya biznesi**: narx, kassa, hisob-kitob, ombor, xodimlar.
3. **Tashqi dunyo**: analizatorlar, shifoxona tizimlari (MIS/HIS), milliy eHealth, bemor va shifokor.

## 2. Ishlab chiqaruvchi

| Ko'rsatkich | Qiymat | Dalil |
|---|---|---|
| Yuridik shaxs | ТОВ «Терралаб Ай Ті» (Xmelnitskiy, Ukraina), ЄДРПОУ 39376596 | [V: S15, S30] |
| Bog'liq shaxslar | Terra Systems OÜ (Tallinn); ТОВ «Терралаб Софт» tenderlarda alohida taklif bergan | [V: S20], [C: S23], [V: S41] |
| Tashkil topgan | Saytda 2010; 2021-yilgi intervyuda 2011 | **Ziddiyat**: [V: S07] va [V: S26] |
| Xodimlar | 80+ (2026); ~50 (2021) | [V: S06, S26] |
| Ofislar | Ukraina, Estoniya, O'zbekiston | [V: S07] |
| Mijozlar | 300+ laboratoriya, 10+ mamlakat (vendor bayonoti) | [V: S06] |
| Hajm | Yiliga 14+ mln bemor, 80+ mln tahlil (vendor bayonoti) | [V: S06] |
| Mustaqil tasdiq | 2018–2026 yillarda 376 ta davlat xaridi | [C: S42] |

### O'zbekiston bozori

Rasmiy mijozlar ro'yxatida Toshkent, Andijon, Farg'ona, Guliston, Qarshi, Koson va Kukdaladan 16 ta yozuv bor, jumladan OITSga qarshi kurashish respublika markazi, Gematologiya va Pediatriya respublika markazlari [V: S06]. 2018 — O'zbekiston Markaziy Osiyodagi birinchi mamlakat [V: S07]. **Xulosa [I]:** TerraLab bu bozorda haqiqiy raqobatchi, shuning uchun yangi mahsulotda mahalliy moslashuv (til, to'lov, DMED/soliq integratsiyasi) farqlovchi omil bo'ladi.

## 3. Tarixiy rivojlanish

| Yil | Voqea | Dalil |
|---|---|---|
| 2010–2011 | "Astra-Dia" (Zakarpattya) laboratoriya tarmog'i uchun birinchi prototip | [V: S26, S07] |
| 2012 | Texnik shart ТУ У 72.2-38100496-001:2012, dastur nomi "Terra" | [V: S37] |
| 2013 | MIS funksiyalaridan voz kechib, faqat LIS'ga ixtisoslashish; Gruziya, Armaniston | [V: S26, S07] |
| 2014–2017 | miniLIS (Desktop, Cloud), PRO va LITE nashrlari | [V: S20–S22] |
| 2018 | O'zbekiston; MyLab portali | [V: S07], [C: S46] |
| 2020 | eHealth ulanishi, TerraLab COVID (5 kunda ishga tushirilgan), v3.0.20 | [V: S11, S22a] |
| 2021 | TerraLab Cube (OLAP), Doctor Eleks integratsiyasi | [V: S22d, S26] |
| 2023 | Yangi **TerraLab Pro** ishlab chiqish boshlandi | [V: S07] |
| 2024 | EQA platformasi, Microbiology va Quality Control modullari boshlandi | [V: S07] |
| 2026 | v3.0.56: namuna saralash, natija trendlari, qo'shimcha test taklifi, bildirishnomalar | [V: S01] |

**Muhim kuzatuv [I]:** 2020-12 dagi 3.0.20 dan 2026 dagi 3.0.56 gacha bitta "3.0" avlodi. Ya'ni yadro 5+ yil davomida evolyutsion yangilangan, qayta yozilmagan; yangilik alohida modullar shaklida qo'shilgan.

## 4. Nom chalkashligi: ikki xil "PRO"

> **Tadqiqotdagi eng xavfli tuzoq.** Quyidagilar **boshqa-boshqa mahsulot**:

| Nom | Davr | Nima | Dalil |
|---|---|---|---|
| **LIMS TerraLab PRO** | ~2016–2024 | To'liq LIS'ning yuqori **nashri** (LITE bilan yonma-yon) | [V: S16, S17], [C: S42] |
| **TerraLab Pro** | 2023 dan | Qabulxona, call-markaz va namuna olish punktlari uchun **alohida veb-tizim** | [V: S03, S07] |

Eski PRO funksiyalarini (ombor, kassa, QC) yangi TerraLab Pro'ga tegishli deb yozish xato bo'ladi.

## 5. Qiymat taklifi

| Muammo | TerraLab yechimi | Dalil |
|---|---|---|
| Qo'lda ko'chirish xatolari | Shtrix-kod va analizator bilan ikki tomonlama aloqa | [V: S01, S02] |
| Noto'g'ri probirka | Test → probirka turi, hajmi, soni avtomatik | [V: S01, S33] |
| Me'yorni noto'g'ri tanlash | Jins, yosh, tashxis, sikl fazasi, homiladorlik haftasi bo'yicha avtomatik me'yor | [V: S01, S33] |
| Tannarx noaniq | Kalkulyatsiya va avtomatik hisobdan chiqarish | [V: S33] |
| Natija kechikishi | Rejadagi tayyor bo'lish sanasi, TAT nazorati | [V: S01, S33] |
| Bir necha filial | Markaziy baza, RDP yoki replikatsiya | [V: S30, S34] |

## 6. Kuchli va zaif tomonlar

**Kuchli [I, dalillar asosida]:**
- 589 ta analizator modeli saytda nomma-nom ko'rsatilgan (vendor "600+" deydi) [V: S02].
- Laboratoriya biznesi (narx, kontragent, ombor, bonus) LIS yadrosiga chuqur singdirilgan.
- Moslashuvchanlik: administrator SQL asosida funksiya, ustun va shart qo'sha oladi; hisobot dizayneri ichida [V: S33].
- 15+ yillik domen tajribasi va ISO 15189 konsaltingi.

**Zaif [I]:**
- Yadro 2 qatlamli "qalin klient", 32-bitli Windows ilova; Wi-Fi tavsiya etilmaydi, ping ≤10 ms talab qilinadi [V: S30].
- Firebird 2.5 (hujjatlar bo'yicha 2020–2021 holati) eski avlod; hozirgi versiya [U].
- MIS bilan integratsiyaning ~20% har safar qo'lda moslashtiriladi [V: S26].
- Ommaviy API hujjati topilmadi [U].
- Interfeys zich: ikki qator belgisiz ikonkalar, MDI oynalar [V: S22].

## 7. Litsenziyalash modeli

Narx **bir vaqtdagi ulanishlar soni**, **analizatorlar soni** va **modullar** bo'yicha yillik ijara shaklida [V: S38–S43]. Eski saytda abadiy va oylik litsenziya ham taklif qilingan; LITE uchun yo'llanmalar soniga qarab to'lov bor edi [V: S17, S18].

Prozorro **boshlang'ich (kutilgan)** narxlaridan namunalar, UAH [C: S42]:

| Xarid | Sana | Summa |
|---|---|---|
| TerraLab 5 ulanish + Analyzer Manager 4 qurilma, 1 yil | 2025-03 | 96 700 |
| 1 baza + QC moduli 1 ulanish, 1 yil | 2025-03 | 40 740 |
| eHealth moduli | 2025-02 / 2026-01 | 84 000 / 169 500 |
| Helsi MIS integratsiyasi | 2026-01 | 71 856 |
| Mikrobiologiya moduli + WHONET | 2026-09 | 138 000 |
| TerraLab Bot xizmati | 2026-12 | 36 000 |
| 37 analizator, eHealth, 11 ta yangi ulanish, xizmat ko'rsatish | 2026-05 | 1 945 527 |
| Joriy etish (150 000) + 4 analizator ulash (10 200 dan) | 2021-06 | 190 800 |

Bu summalar shartnoma narxi emas; turli tarkibli paketlarni bevosita solishtirib bo'lmaydi.

## 8. Bog'liq hujjatlar

Modullar: [02](02_ecosystem_modules.md) · Jarayonlar: [03](03_business_workflows.md) · Texnik stek: [05](05_backend_architecture.md) · Noma'lumlar: [17](17_unknowns_and_gaps.md)
