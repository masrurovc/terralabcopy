# 07. Natija dvigateli va tibbiy mantiq

> **Klinik ogohlantirish.** Bu hujjat dasturiy mexanizmni tasvirlaydi. Har qanday chegara, qoida yoki izoh laboratoriya mutaxassisi tomonidan tasdiqlanishi shart. Misollardagi raqamlar **me'yor emas**.

## 1. TerraLab'da nima bor

| Imkoniyat | Holat | Dalil |
|---|---|---|
| Me'yor: jins, yosh | Bor; chaqaloqlar uchun kunlarda | [V: S01, S33] |
| Me'yor: sikl fazasi, homiladorlik haftasi | Bor | [V: S01, S33] |
| Me'yor: **tashxis** | Bor | [V: S33] |
| Metodikaga bog'liq me'yor | Bor, alohida sozlanadi | [V: S33] |
| Kritik chegaralar | Parametrda quyi/yuqori kritik | [V: S33] |
| Kritik xabar jurnali | Bor | [V: S01] |
| Me'yordan tashqari belgisi | Avtomatik, qo'lda o'zgartirish mumkin | [V: S33] |
| Formula | Qisqa kodlar bilan, avtomatik qayta hisoblash (sozlama) | [V: S33] |
| Suyultirish | Koeffitsient va qayta hisoblash | [V: S33] |
| Ikki darajali ko'rsatkich | Bakteriya → antibiotiklar | [V: S33] |
| Medianalar (MoM) | Parametrda mediana jadvali | [V: S33] |
| Qayta o'lchash tarixi | Bor | [V: S01, S33] |
| Tuzatish tarixi | Kim, nima, qachon; sabab bilan | [V: S01] |
| Autoverifikatsiya | Bor, qoidalar laboratoriyada | [V: S01] |
| Trend / dinamik hisobot | Jadval + grafik | [V: S01] |
| Leykotsit hisoblagich | Klaviatura orqali | [V: S01] |
| S/I/R | EUCAST/CLSI | [V: S04] |
| **Delta check** | TerraLab uchun aniq dalil topilmadi (blogda umumiy tushuncha) | [U] |
| **Birlik konvertatsiyasi** | Dalil topilmadi | [U] |
| **Refleks test** | Dalil topilmadi | [U] |
| O'nlik aniqlik sozlamasi | Dalil topilmadi | [U] |

## 2. Natija modeli

TerraLab har parametrda **matn** va **son** qiymatini birga saqlaydi [V: S33]. Tavsiya etilgan kengaytma [P]:

| Tur | Misol | Saqlash |
|---|---|---|
| Miqdoriy | `5.4` | `value_num=5.4` |
| Chegarali | `<0.01` | `comparator="<"`, `value_num=0.01` |
| Titr | `1:160` | `value_text`, `value_num=160`, `scale=TITER` |
| Ordinal | `++`, `trace` | kod + tartib raqami |
| Nominal | `A(II) Rh+` | kod |
| Sifat | `виявлено / не виявлено` | kod: detected / not_detected / indeterminate |
| Tavsifiy | mikroskopiya matni | rich text + shablon |
| Ierarxik | izolyat → antibiotik | parent-child |
| Fayl | gistogramma | file_id |

## 3. Me'yorni tanlash

### TerraLab usuli [V: S33]
1. Majburiy **asosiy me'yor** (hamma uchun).
2. Qo'shimcha me'yor turlari: har mezon yonida "Враховувати" bayrog'i.
3. Buyurtmaga test qo'shilganda mos me'yor qo'yiladi. Keyin "Оновити норми" yoki "Застосувати обрану норму" bilan qo'lda almashtirish mumkin.

Bir nechta qo'shimcha me'yor mos kelganda ustuvorlik qoidasi yozilmagan [U].

### Taklif [P]

```mermaid
flowchart TB
  S[Natija qiymati] --> C["Kontekst: jins, yosh kunlarda, hafta, faza,<br/>tashxis, metodika, analizator, namuna turi"]
  C --> F["Faol diapazonlar: valid_from ≤ olingan sana ≤ valid_to"]
  F --> M{Mos keladiganlar}
  M -->|0 ta| B[Asosiy me'yor]
  M -->|1 ta| U[Qo'llash]
  M -->|2+| P[Eng ko'p mezon mos kelgani]
  P -->|teng| E["Xato: katalog nashr qilinmasin"]
  B --> U
  U --> SN[Snapshot natijaga yoziladi]
```

- Yosh **namuna olingan sana** bo'yicha.
- Noaniqlik katalogni nashr qilishda topiladi, natija kiritishda emas.
- Ma'lumot yetishmasa (homiladorlik haftasi yo'q) → ogohlantirish, taxmin qilinmaydi.
- **Klinik qaror chegarasi** (HbA1c, xolesterin) me'yor diapazonidan alohida tur.

### Misollar: qanday ko'rsatiladi

| Test | Xususiyat | Dvigateldan talab |
|---|---|---|
| Gemoglobin | Jins, yosh, homiladorlikka bog'liq | Kun darajasidagi yosh; g/L va g/dL |
| Glyukoza | Namuna turi (zardob, qon, siydik) va usulga qarab **boshqa test**; mmol/L va mg/dL alohida LOINC (14749-6 va 2345-7) [V: S12] | LOINC'ni kattalik turiga bog'lash |
| Kreatinin | Jins, yosh; eGFR hosila | Formula versiyasi saqlanadi |
| TTG | Homiladorlik trimestri, yosh | Metodikaga bog'liq me'yor |
| Umumiy bilirubin | Chaqaloqda soat/kun muhim | Kun darajasi yetmasligi mumkin |

TerraLab blankida: ko'rsatkich, birlik, natija, me'yor matni; me'yordan tashqari qiymat kulrang fon va tagchiziq bilan [V: S20 skrinshoti].

## 4. Bayroqlar [P]

`N, L, H, LL, HH, A, AA` (HL7 0078) + `S, I, R, SDD, WT, NWT` (AST). Qurilma bayrog'i alohida maydonda, LIS bayrog'i bilan aralashtirilmaydi.

## 5. Kritik qiymatlar
**Fakt:** chegara + jurnal [V]. **Taklif [P]:** holat mashinasi `DETECTED → CONFIRMED → NOTIFYING → ACKNOWLEDGED | ESCALATED`; "read-back" tasdig'i; vaqt maqsadi; takroriy kritiklarni (dializ bemori) susaytirish siyosati, mudir tasdig'i bilan.

## 6. Delta check [P]
Tur: mutlaq farq, foiz, tezlik (kuniga). Taqqoslash oynasi va oldingi natija **bir xil metodika + birlik** bo'lsa. Buzilganda avtoverifikatsiya to'xtaydi. Foyda: almashib qolgan namunani topish (WBIT) [V: S13 umumiy tavsif].

## 7. Birliklar [P]
UCUM kodlari. Konvertatsiya **analitga xos** (molyar massa) va faqat tasdiqlangan juftliklar uchun. Yaxlitlash faqat ko'rsatishda; saqlashda xom qiymat. Yaxlitlashdan **oldin** me'yor bilan solishtiring va ko'rsatilgan qiymat bilan ziddiyatni sinovda tekshiring.

## 8. Hisoblanadigan ko'rsatkichlar
**Fakt:** formula parametr qisqa kodlariga tayanadi, avtomatik qayta hisoblanadi [V: S33].
**Taklif [P]:** xavfsiz ifoda tili; bog'liqlik grafigi (siklsiz); birliklar tekshiruvi; formula versiyasi; kirish qiymati `<LOD` bo'lsa natija "hisoblanmaydi".

## 9. Autoverifikatsiya

TerraLab qoidalar tili ochiq emas [U]. Taklif [P]:

```mermaid
flowchart TB
  R[Yangi natija] --> Q{QC joriymi va qabul qilinganmi?}
  Q -->|yo'q| H[Qo'lda ko'rib chiqish]
  Q -->|ha| D{Qurilma bayrog'i bormi?}
  D -->|ha| H
  D -->|yo'q| L{O'lchash diapazonida?}
  L -->|yo'q| X[Suyultirish yoki rerun]
  L -->|ha| K{Kritikmi?}
  K -->|ha| H
  K -->|yo'q| DE{Delta o'tdimi?}
  DE -->|yo'q| H
  DE -->|ha| CO{Mantiqiy moslik?}
  CO -->|yo'q| H
  CO -->|ha| AV["Avto-tasdiq<br/>qoida versiyasi yoziladi"]
```

- Har qaror **qaysi qoida versiyasi** bilan qabul qilingani yoziladi (ISO 15189 7.4.1.5 [V: S01]).
- **Shadow mode**: avval faqat tavsiya, odam qarori bilan solishtirish.
- Bitta tugma bilan butun avtoverifikatsiyani o'chirish.
- Cheklangan testlar (OIV va boshqalar) hech qachon avto-chiqarilmaydi.

## 10. Tuzatish (amendment)
**Fakt:** versiya tarixi va sabab [V: S01]; yopiq natijani qayta ochish alohida huquq [V: S33].
**Taklif [P]:** asl PDF o'chirilmaydi; yangi versiya "TUZATILGAN" belgisi, eski va yangi qiymat; allaqachon yuborilgan kanallarga qayta xabar; kritik o'zgarishda shifokorga majburiy qo'ng'iroq.

## 11. Mikrobiologiya mantiqi [V: S04]
- Oqim: ekish → izolyat (to'liq taksonomiya) → AST paneli (avtomatik) → talqin → hisobot → WHONET.
- Kirish: zona diametri yoki MIC; usul: disk, MIC, gradient strip.
- Breakpoint: EUCAST yoki CLSI, **versiya** tanlanadi; infeksiya joyi (meningit, endokardit, siydik yo'li) namuna turiga bog'langan.
- Toifalar: S, I, R, SDD, WT, NWT. EUCAST'da "I" = "oshirilgan ta'sirda sezgir", CLSI'da "oraliq".
- Ekspert qoidalar: bir preparat natijasidan boshqasini chiqarish.
- Rezistentlik belgilari: ESBL, MRSA/mecA, karbapenemaza, klindamitsin induksiyasi.
- WHONET eksport holatlari: `OK`, `EMPTY_OK`, `ERROR`, `CHANGED` (yuborilgandan keyin o'zgargan).

`CHANGED` holati — tashqi tizimlarga yuboriladigan **har qanday** ma'lumot uchun qo'llash kerak bo'lgan ajoyib naqsh [P].

## 12. Test ma'lumotlar to'plami [P]
Ishlab chiqishda: chegara qiymatlari (aynan `low`, `high`), chaqaloq 0/1/28/29 kun, kabisa yili, jinsi noma'lum, homiladorlik haftasi yo'q, `<LOD`, vergul/nuqta, manfiy, juda katta son, bir vaqtda ikki rerun.
