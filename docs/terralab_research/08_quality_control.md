# 08. Sifat nazorati va laboratoriya standartlari

## 1. Ikki avlod QC

| | Yadrodagi eski QC (v3.0, 2019–2021) | TerraLab Quality Control (2024 dan) |
|---|---|---|
| Dalil | [V: S16, S33] | [V: S05], [C: S41] |
| Grafiklar | Levey-Jennings dinamik va statik, kumulyativ, dublikat, kunlik o'rtacha | Levey-Jennings, **EWMA**, Z-score, R-karta |
| Westgard | Tugma bosilganda, daraja bo'yicha: 1₂s, 1₃s, 2₂s, R₄s, 4₁s, 10x | **Kiritilishi bilan avtomatik**; kengaytirilgan to'plam |
| Shewhart | Bor (eski ro'yxat) | Tilga olinmagan [U] |
| Darajalar | 3 tagacha | Har daraja alohida shtrix-kod bilan |
| Sigma, TEa, QGI, RMSD | Yo'q | Bor |
| O'lchov noaniqligi | Yo'q | Bor (ISO/TS 20914, Nordtest) |
| Hodisa jurnali | Preanalitik xatolar jurnali | Lot, flakon, kalibrlash, servis grafikda |
| Qarorni kim qabul qiladi | Xodim ("Прийнято" belgisi) | Xodim |

Eski va yangi modul bir vaqtda mavjud bo'lishi yoki almashtirilgani [U]. Tenderlarda QC moduli **alohida litsenziya** sifatida sotiladi [V: S41, S42].

## 2. Ma'lumot ierarxiyasi [V: S05]

Nazorat materiali → Lot (muddat, attestatlangan qiymatlar) → Daraja (o'z shtrix-kodi) → Analizatordagi analit (metodika, sifat maqsadi, qoidalar) → O'lchov.

## 3. Westgard qoidalari

| Qoida | Holat (TerraLab) | Mazmuni [V: S05] |
|---|---|---|
| 1₂s | Ogohlantirish | Bitta natija ±2SD dan tashqari; o'zi rad etmaydi |
| 1₃s | Rad | Bitta natija ±3SD dan tashqari |
| 2₂s | Rad | Ketma-ket ikki natija bir tomonda 2SD dan tashqari |
| R₄s | Rad | Bir run ichida biri +2SD dan yuqori, biri −2SD dan past |
| 4₁s | Rad | Ketma-ket to'rttasi bir tomonda 1SD dan tashqari |
| 10x | Rad | Ketma-ket o'ntasi o'rtachaning bir tomonida |
| 7T | Trend | Klassik to'plamga kirmaydi: yettita ketma-ket bir yo'nalishda |

Qo'shimcha: 1ks, 2of3₂s, 3₁s, 6x, 8x, 9x, 12x, darajalararo qoidalar; tayyor to'plamlar: Westgard, Westgard Sigma Rules, maxsus [V: S05]. 1₂s'ni faqat ogohlantirish sifatida ishlatish Westgard tavsiyasiga mos: N=2 da yolg'iz 1₂s taxminan 9% yaxshi run'ni noto'g'ri rad etadi [R02].

```mermaid
flowchart TB
  M[QC o'lchovi] --> Z["z = (x − maqsad) / SD"]
  Z --> W{1₂s buzildimi?}
  W -->|yo'q, faqat ogohlantirish rejimida| OK[Qabul]
  W -->|ha| R{"1₃s, 2₂s, R₄s, 4₁s, 10x"}
  R -->|hech biri| WN[Ogohlantirish, qabul]
  R -->|biri| RJ[Rad: nuqta belgilanadi, hodisa, bildirishnoma]
  RJ --> INV[Sabab: reagent, kalibrlash, material, operator]
  INV --> CA[Tuzatuvchi harakat]
  CA --> M
  RJ --> IMP["Ta'sirlangan bemor natijalarini ko'rib chiqish [P]"]
```

> **Tavsiya [P]:** kompyuterda 1₂s "darvoza" sifatida shart emas; barcha rad qoidalarini mustaqil tekshiring. 4₁s va 10x bitta nuqta 2SD ichida bo'lsa ham buzilishi mumkin [R02 mazmuni]. Yuqoridagi diagramma klassik qo'lda oqimni ko'rsatadi.

## 4. Metrikalar

| Metrika | Formula | TerraLab |
|---|---|---|
| CV% | SD / o'rtacha × 100 | [V] |
| Bias% | (o'rtacha − maqsad) / maqsad × 100 | [V] |
| Sigma | (TEa% − \|Bias%\|) / CV% | [V: S05] |
| Maqsad | σ > 3 | [V: S05] |
| TE% | TEa% bilan solishtiriladi | [V]; aniq formula [U] (odatda \|Bias\| + 1.65·CV) |
| QGI | Bias% / (1.5 × CV%) | nomi [V]; formula umumiy bilim |
| Z-score | (x − maqsad) / SD | [V] |
| EWMA | zᵢ = λxᵢ + (1−λ)zᵢ₋₁ | nomi [V]; λ qiymati [U] |
| Noaniqlik | u_c = √(u_Rw² + u_ref² + u_bias²), U = k·u_c | komponentlar [V: S05]; k=2 odatiy |

## 5. Hodisalar va texnik xizmat [V: S05]
Lot almashishi, yangi flakon, kalibrlash (sana, kim, natija), analizator xizmat ko'rsatish yozuvi (ishga tushirilgandan boshlab), ish vaqtida grafikni to'xtatib turish, QC sozlamalari o'zgarish jurnali.

## 6. Tashqi sifat baholash (EQA)

Ikki narsani ajrating:
1. **LIS ichida:** EQA qatnashuvi va natijalari yozuvi [V: S01, 7.3.7.3].
2. **Alohida milliy platforma** (`eqa.phc.org.ua`), TerraLab yozgan, egasi davlat markazi [V: S10]: dastur, tur, ishtirokchi portali (5 tagacha analizator/usul), tur yopilgach tahrir yo'q, ISO 13528 statistikasi, <10 qatnashchili guruhda Grubbs va Tukey, anonim kodlar, sertifikat.

EQA platformasi LIS modulining bir qismi emas.

## 7. Standartlar: nima bevosita, nima tavsiya

| Standart | TerraLab bilan aloqasi | Yangi loyiha uchun |
|---|---|---|
| ISO 15189:2022 | Talablarning ~30% ini "bevosita qo'llaydi" (vendor bahosi) [V: S01]. **Dastur akkreditatsiya olmaydi, laboratoriya oladi** [V: S26] | Funksiyalarni bandlarga bog'lash |
| ISO/IEC 25051:2016 | Sertifikat (2021–2022) ko'rildi [V: S37]; saytda hozir ham ko'rsatilgan [V: S01], joriy nusxa ko'rilmadi | Ixtiyoriy |
| ISO/IEC 12119:2003 | Eski sertifikat (25051 dan oldingi) [V: S22a] | Bekor qilingan, kerak emas |
| KSZI (Ukraina davlat axborot himoyasi) | Attestatlangan [V: S01] | O'zbekistonda mahalliy talab alohida |
| ISO/TS 20914, Nordtest | QC modulida [V: S05] | Tavsiya |
| ISO/IEC 17043, ISO 13528 | Faqat EQA platformasida [V: S10] | Doiradan tashqari |
| EUCAST / CLSI M100 | Mikrobiologiya [V: S04] | Versiyalash shart; EUCAST 16.1 2026-12-31 gacha amal qiladi [V: S14] |
| LOINC | 2000+ atama tarjimasi [V: S12]; LIS katalogida LOINC maydoni borligi [U] | Birinchi kundan qo'llash |
| IEC 62304, IEC 82304-1, ISO 14971 | Dalil topilmadi [U] | Qaror qo'llab-quvvatlash funksiyalari bo'lsa ko'rib chiqish |

## 8. QC ↔ bemor natijasi bog'lanishi
TerraLab QC buzilganda bemor natijasini **bloklashi** haqida dalil yo'q [U]. Taklif [P]: siyosat bilan boshqariladigan uch daraja: ogohlantirish, avtoverifikatsiyani to'xtatish, chiqarishni bloklash (mudir istisno bera oladi, sababi yoziladi).

## 9. Reagent lot nazorati [P]
Yangi lot: qabul → eski/yangi lot parallel solishtirish → tasdiq → faol. Har natijaga faol reagent, kalibrator va QC lot identifikatori yoziladi (6.6 bandi: lotlar har natijaga kuzatiladi [V: S01]).
