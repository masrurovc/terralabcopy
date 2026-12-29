# 13. Hisobot tizimi

## 1. Dvigatel
**FastReport** (Delphi ekotizimidagi hisobot generatori), shablonlar `.fr3` [V: S08, S33, S22a]. Dizayner LIS ichida, alohida litsenziya talab qilinmaydi [C: S38, S39].

## 2. "База звітів" tuzilmasi [V: S33]

| Maydon | Vazifasi |
|---|---|
| Nom | |
| **Guruh kodi** | Hisobot qaysi oynada chiqishini belgilaydi: `FJOR_CHECKS` (buyurtmalar), `FJOR_RESULTS` (natijalar), `FMAIN` (Hisobotlar menyusi) |
| Tizimiy | Vendor yoki foydalanuvchi hisoboti |
| Avtochop + printer | Bir bosishda, tanlangan printerga |
| Ko'rinadigan | |
| Masshtab indeksi | |
| Izoh | |
| Guruhlar | Kim ishlata oladi |

**Naqsh:** kontekstga bog'langan hisobot. Yangi hisobot qo'shish kod o'zgartirmaydi: u avtomatik kerakli oynaning "Chop" menyusida paydo bo'ladi. Shu g'oyani saqlang [P].

## 3. Hujjat turlari

| Tur | Misollar | Dalil |
|---|---|---|
| Natija blanki | Bo'lim bo'yicha shablon, kumulyativ, ko'p tilli, lotin/ingliz | [V: S01, S35] |
| Buyurtma | Kvitansiya: shtrix-kod, xizmatlar, qarz, reja sanasi | [V: S22b] |
| Yorliq | Probirka, alikvot, jo'natma; dizayner ichida | [V: S01, S22a] |
| Ish ro'yxati | Qo'lda metodikalar uchun | [V: S16] |
| Ichki va tashqi jurnallar | Majburiy registrlar, epidemiologik formalar | [V: S11, S17] |
| Moliya | Kirim/chiqim orderi, akt, hisob-faktura | [V: S16] |
| Ombor | Aylanma-saldo vedomosti | [V: S16] |
| QC | Nazorat kartasi | [V: S16, S33] |
| Boshqaruv | Statistika, TAT, rentabellik | [V: S01] |

## 4. Eksport
Hisobot: Word, Excel, OpenOffice, CSV, PDF, HTML, JPEG, DBF. Jadval: Excel [V: S01]. Shablonlar versiyalanadi va tiklanadi (yangi) [V: S01].

## 5. Blank shakllanishi [V: S33]
1. Har testda "Бланк результату" ko'rsatilgan. Bo'sh bo'lsa natija **chiqmaydi**.
2. Buyurtma testlari blanklar bo'yicha guruhlanadi; holat `(bajarilgan/jami)`.
3. Qisman chop mumkin; chop vaqti yoziladi.
4. E-mail avtomatik xat; MIS'ga PDF havolasi [V: S31].

## 6. Statistika va BI
- Tayyor: hajm, bo'lim, xodim, logistika vaqti, o'z vaqtida bajarish, patologik natijalar, metodika, QC, operativ [V: S16].
- **TerraLab Cube** (2021): alohida Windows ilova; yorliqlar Slice / Diagram / Cube; saqlangan so'rovlar `.csql`; o'lchovlar: shahar, tashkilot, shifokor, yil, oy; ko'rsatkich: soni [V: S22d]. Interfeys FastCube komponentiga o'xshaydi [I].

## 7. Boshqaruv ko'rsatkichlari (KPI)

| KPI | Formula [P] | TerraLab |
|---|---|---|
| TAT | chiqarilgan − qabul qilingan (yoki olingan) | [V: S01] |
| O'z vaqtida | `released_at ≤ due_at` ulushi | [V: S16] |
| Rad ulushi | rad etilgan / qabul qilingan | [V: S01, 8.8.2] |
| Identifikatsiya xatosi | | [V: S01] |
| Xodim yuklamasi | amallar soni / smena | [V: S01] |
| Test marjasi | narx − (reagent + sarf) | [V: S01] |
| Avtoverifikatsiya ulushi | avto / jami | taklif |
| Rerun ulushi | | taklif |
| Kritik xabar vaqti | | taklif |

## 8. Taklif [P]

```mermaid
flowchart LR
  T["Shablon v1..n<br/>HTML/CSS + ma'lumot sxemasi"] --> R[Render xizmati]
  D[Tasdiqlangan natija snapshoti] --> R
  R --> P["PDF/A + SHA-256 + QR"]
  P --> S[(O'zgarmas ombor)]
  S --> DL[Yetkazish]
  P -. QR .-> V[Haqiqiylikni tekshirish sahifasi]
```

- Shablon holati: qoralama → ko'rib chiqish → nashr. Eski PDF eski shablon bilan qoladi.
- QR: hujjat haqiqiyligini tekshiradi, bemor ma'lumotini ochmaydi.
- Ko'p til: test nomi, birlik, me'yor matni va izoh alohida tarjima.
- Statistika uchun alohida read-replika yoki ClickHouse (keyinroq).
- Yorliqlar: ZPL/TSPL to'g'ridan-to'g'ri, PDF orqali emas.
