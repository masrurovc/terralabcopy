# 11. API va tashqi integratsiyalar

## 1. Holat jadvali

| Integratsiya | Holat | Dalil |
|---|---|---|
| **Ommaviy API hujjati** | **Public documentation not found.** TerraLab Pro "published API" borligini aytadi, lekin havola yo'q | [V: S03], [U] |
| MyLab REST API | Bor: HTTP POST/GET + webhook | [V: S31] |
| Ichki REST (integratsiya shinasi) | Bor: metodlar har loyihada alohida ishlab chiqiladi | [V: S31] |
| ODBC / saqlangan protseduralar | Bor | [V: S31] |
| Fayl yoki oraliq baza | Bor: CSV, XML, JSON; FTP, SMB; MS SQL, MySQL, PostgreSQL | [V: S31] |
| API autentifikatsiyasi | Topilmadi. MIS–LIS kanali VPN/lokal tarmoqqa tayanadi | [U], [V: S31] |
| HL7 v2 | Bor (LIS va AM) | [V: S01, S32] |
| **FHIR** | LIS uchun dalil topilmadi. FHIR faqat LOINC terminologiya servisi kontekstida tilga olingan | [U], [V: S12] |
| Analizatorlar | [06](06_analyzer_integration.md) | [V] |
| SMS, e-mail | Bor (Sender) | [V: S01, S34] |
| Telegram | TerraLab Bot | [V: S01], [C: S45] |
| Viber | Lab-Service'da `MyLabResults` boti Telegram va Viber'da. TerraLab bilan aloqasi [I] | [C: S47] |
| To'lov shlyuzlari | TerraLab Pro: onlayn to'lov; provayder nomlari yo'q | [V: S03] |
| Fiskal registrator | Bor | [V: S01, S34] |
| Telefoniya | TerraLab Pro: call-markaz ATS | [V: S03] |
| Buxgalteriya | Bor, jumladan 1C (AM sahifasida) | [V: S01, S02] |
| MIS / HIS | "30+ tayyor integratsiya" (vendor) | [V: S01] |
| Milliy eHealth (Ukraina) | Ishlab turibdi | [V: S09], [C: S41] |
| WHONET | Bor | [V: S04], [C: S44] |
| cobas infinity | Bor (AM ro'yxatida, tenderda ham) | [V: S02], [C: S43] |

### Nomma-nom tasdiqlangan MIS'lar
Doctor Eleks [V: S26], MED-LINK [C: S27], MedInfoService (2020-08 dan) [C: S28], Medstar [C: S38], Helsi, Askep, MedEir [C: S45]. Har birining sifati va qamrovi mustaqil tekshirilmagan.

## 2. To'rt integratsiya sxemasi [V: S31]

```mermaid
flowchart TB
  classDef real fill:#e8f3ff,stroke:#1b6ec2,color:#0b2540
  MIS[MIS / HIS]:::real
  LIS[LIS TerraLab]:::real
  subgraph S1["1. MyLab orqali (standart)"]
    ML[MyLab]:::real
  end
  subgraph S2["2. Fayl yoki oraliq baza"]
    SH[FTP / SMB]:::real
    MDB[(MS SQL, MySQL, PostgreSQL)]:::real
  end
  subgraph S3["3. Ichki REST"]
    BUS[Integratsiya shinasi]:::real
  end
  subgraph S4["4. ODBC"]
    SP[Interfeys protseduralari]:::real
  end
  MIS -->|HTTP POST| ML
  ML -->|webhook| MIS
  ML <--> LIS
  MIS <--> SH & MDB
  SH & MDB <--> LIS
  MIS <-->|sinxron| BUS <--> LIS
  MIS -->|SQL Execute| SP --> LIS
```

| | MyLab | Fayl / baza | Ichki REST | ODBC |
|---|---|---|---|---|
| Rejim | Asinxron + webhook | Asinxron | Sinxron | Sinxron |
| Standartlashgan | Ha | Yo'q | Yo'q, har safar yangi | Yo'q |
| Bog'liqlik darajasi | Past | O'rta | O'rta | Yuqori |
| Internet kerak | Ha | Yo'q | Yo'q | Yo'q |

Vendor aytishicha almashinuv algoritmi holatlarning **~80%** ini qoplaydi, **20%** lokal moslashtiriladi [V: S26].

## 3. MIS ↔ LIS funksional shartnomasi [V: S31]

**LIS tomonida (MIS chaqiradi):**
1. Nomenklaturani olish (bajarish muddati izohi bilan).
2. Buyurtma ro'yxatga olish: bo'lim, bemor, shifokor yoki tashkilot (MIS ID'lari bilan), izoh, **MKB-10** kodi, shoshilinch belgisi, ixtiyoriy transport shtrix-kodi. Javob: LIS shtrix-kodi.
3. Buyurtma raqami bo'yicha test qo'shish.

**MyLab'da qo'shimcha:** buyurtma holati, mavjud blanklar ro'yxati, blank natijalari, yagona PDF blank.

**MIS tomonida (LIS chaqiradi):** holat o'zgardi · test natijasi tayyor · PDF asl nusxa tayyor.

**Holatlar:** laboratoriyada → ishda → qisman bajarilgan → bajarilgan → bekor qilingan.

**Natija:** test bo'yicha guruhlangan JSON + PDF havolasi (fayl muassasa omborida).

**Qoidalar:**
- MIS katalogi LIS katalogi bilan **oldindan moslangan** bo'lishi shart, davriy sinxronlanadi.
- Narx va to'lov tekshiruvi MIS tomonida.
- Statsionar: yorliq MIS'da, raqam noyobligi 30+ kun. Ambulator: LIS raqam qaytaradi, namuna manipulyatsiya xonasida olinadi.
- Add-on cheklovlari: [03](03_business_workflows.md).

**Ichki va tashqi integratsiya** [V: S26]: ichki = shifoxonaning o'z laboratoriyasi (3 tomon); tashqi = begona laboratoriya (4 tomon). Ikkalasida shifokor faqat MIS'da, laborant faqat LIS'da ishlaydi.

## 4. eHealth moduli [V: S09, S41]

```mermaid
sequenceDiagram
  participant D as Shifokor
  participant E as Markaziy eHealth
  participant L as LIS + eHealth moduli
  participant V as Laboratoriya mutaxassisi
  D->>E: E-yo'llanma
  L->>E: Raqam bo'yicha qidirish, ishga olish
  L->>L: Bemor, shifokor, tashkilotni moslash
  L->>L: Buyurtma yaratish
  L->>L: Natija va validatsiya
  L->>L: Diagnostik hisobot qoralamasi
  V->>L: Malakali elektron imzo
  L->>E: Hisobot + kuzatuvlar
  L->>E: Yo'llanmani yopish
  E-->>D: Natija ko'rinadi
```

Moslash: test → xizmat kodi; parametr → kuzatuv kodi; analizator → muassasa uskunalar reyestri. Xato yuborilgan hisobotni qaytarib olish mumkin. Qog'oz yo'llanma va o'zi kelgan bemor uchun ham ishlaydi.

**O'zbekiston uchun [P]:** milliy tizimga ulanish spetsifikatsiyasi alohida o'rganilishi kerak [U]; modulni almashtiriladigan "country adapter" qiling.

## 5. Tavsiya etilgan API dizayni [P]

| Jihat | Qaror |
|---|---|
| Uslub | REST + OpenAPI 3.1, versiya `/v1` |
| Auth | OAuth2 client credentials, tashkilotga scope |
| Yozish | `Idempotency-Key` majburiy |
| Hodisalar | Imzolangan webhook (HMAC), qayta urinish, dead-letter, qayta yuborish UI |
| Standart | FHIR R4: `ServiceRequest`, `Specimen`, `Observation`, `DiagnosticReport`, `Patient`; HL7 v2 `OML^O21` / `ORU^R01` ko'prigi |
| Kod | LOINC, UCUM, SNOMED CT |
| Katalog | `GET /tests?updated_since=` + moslash UI |
| Kuzatuv | Har integratsiya uchun salomatlik, kechikish, xato navbati |

**Eng muhim saboq:** TerraLab'da "integratsiya monitoringi" support xizmatining faxri [V: S26]. Uni birinchi versiyadan mahsulot ichiga qo'ying va mijozga ham ko'rsating.

### Eksport holati naqshi
WHONET holatlarini (`OK, EMPTY_OK, ERROR, CHANGED`) umumlashtiring: `PENDING → SENT → ACKED | FAILED`, natija tuzatilsa avtomatik `STALE`.
