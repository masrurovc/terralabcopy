# 14. Ombor va moliya

Asosiy manba: 29 betlik "Ведення складського обліку" va administrator qo'llanmasi [S33].

## 1. Ombor modeli [V: S33]

**Hujjatlar:** xarid so'rovi → kirim nakladnoyi → ko'chirish → hisobdan chiqarish akti → inventarizatsiya. Har biri "shapka + qatorlar", va faqat **"Провести документ"** (o'tkazish) dan keyin qoldiqqa ta'sir qiladi; bekor qilish mumkin.

**Kirim qatori:** pozitsiya, birlik, soni, narx, summa, **yaroqlilik muddati**. Hisob narxi = o'rtacha (kirim + inventarizatsiya qoldig'i).

### Hisobdan chiqarish mantiqi

| Holat | Qachon | Qaysi bo'limdan |
|---|---|---|
| Tovar buyurtmaga qo'shilgan | Qo'shilganda | Qabulxona |
| Tovar testga kalkulyatsiya orqali bog'langan | Test **bajarilganda** | Bajaruvchi bo'lim |
| Test N marta bajarilgan (rerun) | Har bajarishga mutanosib | Bajaruvchi bo'lim |
| Kalkulyatsiya faqat ma'lum metodika uchun | Shu metodika ishlatilganda | Bajaruvchi bo'lim |
| Probirka turi tovarga bog'langan | Test buyurtmaga qo'shilganda | Namuna olgan bo'lim |
| Bo'limda "hisobdan chiqarish bo'limi" ko'rsatilgan | Doim | O'sha bo'lim |
| Tashqi probirka belgisi | Belgi qo'yilganda | **Kontragent** balansi |

```mermaid
flowchart TB
  classDef real fill:#e8f3ff,stroke:#1b6ec2,color:#0b2540
  O[Buyurtma]:::real --> T{Probirka tashqimi?}:::real
  T -->|ha| K[Kontragent balansidan]:::real
  T -->|yo'q| Q[Qabulxona omboridan probirka]:::real
  O --> E[Test bajarildi]:::real
  E --> M{Metodika mos?}:::real
  M -->|ha| L["Laboratoriya omboridan:<br/>norma × bajarishlar soni"]:::real
  L --> I[Inventarizatsiya vedomosti]:::real
  K --> I
  Q --> I
  I --> F["Hisoblangan ↔ haqiqiy, farq"]:::real
  F --> A[Avtomatik hisobdan chiqarish akti]:::real
```

> **Muhim nozik jihat.** Ishlatilgan tovar real vaqtda "sarflangan" deb **hisoblanadi**, lekin rasman hisobdan **inventarizatsiya vedomosti** yaratilganda chiqadi. Har vedomost oldingisidan keyingi davrni qamraydi. Ya'ni aniq real-vaqt qoldig'i vedomostgacha taxminiy [I].

### Boshqa funksiyalar
Minimal qoldiq va ogohlantirish, xarid rejalash, sarf prognozi, onlayn monitoring, muddat nazorati, aylanma-saldo, kontragentlardagi probirkalar inventarizatsiyasi [V: S01, S16, S33].

### Taklif [P]
- O'zgarmas `stock_movement` ledger; sarf darhol yoziladi, inventarizatsiya faqat tuzatish yozadi.
- FEFO (muddati yaqin birinchi), lot kuzatuvi, ochilgan flakon va bortdagi muddat.
- **Yashirin sarf** alohida: kalibrlash, QC, o'lik hajm, takror. TerraLab rerun'ni hisoblaydi; QC va kalibrlash sarfi avtomatik ekani [U].
- Analizatordan reagent hisoblagichini olish (qurilma bersa).

## 2. Moliya

### Narx [V: S33, S16]
Bazaviy narx → narx turlari: tashkilot, bemor guruhi, bo'lim, shifokor (bonus). СІТО ustamasi foizda (pozitsiya yoki umumiy), sozlama bilan bazaviy narxdan. Chegirma: karta, jamg'arma, individual, buyurtmaga qo'lda (huquq bilan). Bir vaqtda qaysi biri ustun ekani yozilmagan [U].

### Kassa
Istalgan sondagi kassa; kirim/chiqim; kassalararo ko'chirish; to'lov turlari (bo'lim bo'yicha cheklangan), aralash to'lov, qaytim, qaytarish, valyuta kursi; fiskal chek; moddalar (qarzga ta'siri belgisi bilan); hisobdor xodimlar; moliyaviy inventarizatsiya [V: S16, S33].

### Kontragentlar
Saldo, debitor/kreditor, kredit limiti, akt va hisob-faktura (e-mail bilan), mas'ul menejer, o'zaro hisob-kitob vedomosti: mijoz, agent, tashkilot, xodim [V: S01, S16, S33].

### Autsorsing
Har testda sotish summasi va **xarid summasi**, to'lov shu jurnaldan [V: S33].

### Shifokor bonuslari: huquqiy ogohlantirish
Tizimda "агент" bonuslari bor: foiz, avtomatik qayta hisoblash [V: S33]. Yo'llanma uchun haq to'lash ko'p mamlakatda **taqiqlangan yoki cheklangan**. Yangi mahsulotda bu funksiyani standart holatda o'chiq qiling va O'zbekiston qonunchiligini huquqshunos bilan tekshiring [P].

### Fiskalizatsiya
Ikki komponent: Fiscal Manager (Win32) va Fiscal Server (Java, Tomcat 8) [V: S34]. O'zbekiston uchun onlayn-kassa/virtual kassa adapteri kerak bo'ladi [P].

### Taklif: pul modeli [P]
Ikki tomonlama yozuv (double-entry) ledger; `numeric(18,2)`; to'lov va buyurtma alohida holatlar; qaytarish yangi yozuv; smena (Z-hisobot); har narx uchun qaysi qoida ishlagani yoziladi.

## 3. Tannarx zanjiri
`kalkulyatsiya (norma) × hisob narxi → test tannarxi → marja (test, bo'lim, mijoz)` [V: S01, S33]. Ish haqi, uskuna amortizatsiyasi va QC ulushi kiritilishi topilmadi [U].
