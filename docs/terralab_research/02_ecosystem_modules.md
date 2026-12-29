# 02. Ekotizim va modullar

Har bir modulning alohida texnik kartasi [`modules/`](modules/) papkasida.

## 1. Tekshirilgan ro'yxat

Topshiriqdagi 16 yo'nalishning har biri dalilga solishtirildi:

| # | Yo'nalish | Holat | Amalda nima | Karta |
|---|---|---|---|---|
| 1 | LIS TerraLab | **Bor** [V: S01] | Yadro mahsulot | [lis_terralab](modules/lis_terralab.md) |
| 2 | TerraLab PRO | **Ikki xil ma'no** [V: S03, S17] | Eski: LIS nashri. Yangi: front-desk tizimi | [terralab_pro](modules/terralab_pro.md) |
| 3 | TerraLab LITE | **Eski nashr** [V: S16, S18] | Joriy saytda yo'q; oxirgi iz 2019-yilgi tender | [editions_lite_minilis](modules/editions_lite_minilis.md) |
| 4 | Analyzer Manager | **Bor** [V: S02, S32] | Mustaqil middleware | [analyzer_manager](modules/analyzer_manager.md) |
| 5 | Quality Control | **Bor** [V: S05] | 2024 dan yangi modul; yadroda eski QC ham bor | [quality_control](modules/quality_control.md) |
| 6 | Microbiology | **Bor** [V: S04, S44] | LIS moduli, WHONET | [microbiology](modules/microbiology.md) |
| 7 | Laboratory Automation | **Alohida mahsulot emas** [V: S01] | Saralash, alikvot, autoverifikatsiya funksiyalari. Konveyer (TLA) boshqaruvi haqida dalil yo'q [U] | [lis_terralab](modules/lis_terralab.md) |
| 8 | Web portals | **Bor** [V: S01, S03] | Bemor, shifokor, tashkilot | [web_portals_mylab](modules/web_portals_mylab.md) |
| 9 | Patient portal | **Bor** [V: S01, S16] | MyLab/portal | shu |
| 10 | Doctor portal | **Bor** [V: S01, S03] | Buyurtma + natija | shu |
| 11 | Financial Management | **Bor** [V: S01, S33] | LIS ichida | [finance](modules/finance.md) |
| 12 | Inventory Management | **Bor** [V: S01, S33] | LIS ichida | [inventory](modules/inventory.md) |
| 13 | Reporting System | **Bor** [V: S01, S33] | FastReport asosida | [reporting](modules/reporting.md) |
| 14 | Laboratory Statistics | **Bor** [V: S01, S22d] | Hisobotlar + TerraLab Cube | [statistics_cube](modules/statistics_cube.md) |
| 15 | Multi-branch | **Bor** [V: S01, S34] | "Підрозділ" modeli + Replicator | [multibranch_replicator](modules/multibranch_replicator.md) |
| 16 | Administrative Management | **Bor** [V: S01, S33] | Foydalanuvchi, guruh, sozlama, xodim | [administration](modules/administration.md) |

### Qo'shimcha topilgan komponentlar

| Komponent | Vazifa | Dalil | Karta |
|---|---|---|---|
| **TerraLab eHealth** | Milliy eHealth: e-yo'llanma, diagnostik hisobot | [V: S01, S09, S41] | [ehealth](modules/ehealth.md) |
| **TerraLab Bot** | Telegram orqali natija | [V: S01], [C: S45] | [telegram_bot](modules/telegram_bot.md) |
| **Integratsiya shinasi** | MIS, MyLab, buxgalteriya almashinuvi (Java) | [V: S31, S34] | [integration_bus](modules/integration_bus.md) |
| **Sender** | SMS va e-mail navbatini jo'natuvchi fon dasturi | [V: S34] | shu |
| **Fiscal Manager / Fiscal Server** | Fiskal registrator (Win32 / Java Servlet, Tomcat 8) | [V: S34] | [finance](modules/finance.md) |
| **Replicator** | Beqaror aloqada markaz ↔ masofaviy baza | [V: S34] | [multibranch_replicator](modules/multibranch_replicator.md) |
| **TerraLab phlebotomist** | Manipulyatsiya xonasi uchun alohida litsenziyalanadigan nashr | [V: S38, S39] | [lis_terralab](modules/lis_terralab.md) |
| **TerraLab COVID / TerraLabCovid** | PCR versiyasi; offlayn yo'llanma kiritish dasturi | [V: S11, S35, S36] | [covid_and_eqa](modules/covid_and_eqa.md) |
| **EQA platformasi** | Milliy tashqi sifat baholash (alohida veb-tizim, egasi davlat markazi) | [V: S10, S48] | shu |
| **miniLIS Desktop / Cloud** | Bepul boshlang'ich LIS | [V: S20–S22] | [editions_lite_minilis](modules/editions_lite_minilis.md) |

## 2. Joriy besh asosiy mahsulot (2026)

LIS TerraLab · Analyzer Manager · TerraLab Pro · Microbiology · Quality Control [V: S06]. Microbiology LIS **ichki moduli** sifatida ishlaydi; Analyzer Manager va TerraLab Pro **boshqa vendor LIS'i bilan ham** ishlay oladi [V: S02–S04].

## 3. Nashrlar solishtirmasi (eski liniya, ~2017–2020)

Rasmiy jadvaldagi 208 funksiya sanab chiqildi [V: S16]. Raqam = mavjud funksiyalar soni.

| Guruh | Jami | miniLIS | LITE | PRO |
|---|--:|--:|--:|--:|
| Preanalitika | 28 | 6 | 16 | 28 |
| Analizatorlar (AM) | 8 | 4 | 4 | 8 |
| Postanalitika | 35 | 10 | 27 | 35 |
| Sifat nazorati | 13 | 8 | 10 | 13 |
| Laboratoriya statistikasi | 10 | 0 | 5 | 10 |
| Kontragentlar | 16 | 0 | 6 | 16 |
| Moliya | 18 | 0 | 3 | 18 |
| Ombor | 18 | 0 | 0 | 18 |
| Mijozlar bilan ishlash | 9 | 0 | 1 | 9 |
| Xodimlar monitoringi | 10 | 1 | 1 | 10 |
| Administratsiya | 16 | 1 | 5 | 16 |
| Ma'lumotlar bazasi | 17 | 2 | 12 | 17 |
| Boshqa | 10 | 3 | 6 | 10 |
| **Jami** | **208** | **35** | **96** | **208** |

**LITE'da yo'q, PRO'da bor bo'lgan asosiy narsalar** [V: S16]: tashqi tizimdan buyurtma importi, manipulyatsiya ish joyi, autsorsing, shtativdagi pozitsiya, **individual me'yorni avtomatik tanlash**, hisoblanadigan ko'rsatkichlar, fayl biriktirish, analizatordan QC va gistogramma, butun ombor, kassa ish joyi, foydalanuvchi guruhlari va huquqlari, hisobot dizayneri, veb-portal, replikatsiya.

**Dars [P]:** nashrlarni kod tarmog'i bilan emas, **feature flag / litsenziya** bilan ajrating. PRO va LITE videolarida interfeys bir xil ko'rinadi [V: S22b, S22c], ya'ni TerraLab ham bitta dastur va turli "funksional sxema" ishlatgan bo'lishi mumkin [I].

## 4. Modullararo bog'liqlik

```mermaid
flowchart TB
  classDef real fill:#e8f3ff,stroke:#1b6ec2,color:#0b2540
  classDef ext fill:#f4f4f4,stroke:#777,color:#222
  subgraph FRONT["Front-office"]
    PRO["TerraLab Pro"]:::real
    PORT["Portallar / MyLab"]:::real
    BOT["TerraLab Bot"]:::real
  end
  subgraph CORE["LIS TerraLab yadrosi"]
    PRE[Preanalitika]:::real --> ANA[Analitika]:::real --> POST[Postanalitika]:::real
    CAT[Nomenklatura va me'yorlar]:::real
    FIN[Moliya]:::real
    INV[Ombor]:::real
    MIC[Mikrobiologiya]:::real
    QC[Quality Control]:::real
    REP[Hisobot dizayneri]:::real
  end
  AM["Analyzer Manager"]:::real
  BUS["Integratsiya shinasi"]:::real
  EH["TerraLab eHealth"]:::real
  DEV[(Analizatorlar)]:::ext
  MIS[(MIS / HIS)]:::ext
  GOV[(Milliy eHealth)]:::ext
  WHO[(WHONET)]:::ext
  PRO <--> PRE
  POST --> PORT & BOT
  CAT --> PRE & ANA & FIN & INV
  ANA --> INV
  PRE --> FIN
  AM <--> ANA
  AM --> QC
  DEV <--> AM
  MIC --> WHO
  BUS <--> PRE & POST
  MIS <--> BUS
  POST --> EH --> GOV
  POST --> REP
```

Barcha tugunlar dalillangan [V: S01–S05, S31, S34]; o'q yo'nalishlari ayrim joylarda soddalashtirilgan [I].

## 5. Foydalanuvchi rollari

Tizimda rol nomlari emas, **guruh** ishlatiladi, ularni administrator tuzadi [V: S33]. Hujjatlarda uchraydigan ish joylari: registrator (qabulxona), protsedura hamshirasi, saralovchi, laborant, shifokor-laborant (validator), kassir, omborchi, menejer, buxgalter, sifat menejeri, laboratoriya mudiri, administrator, mikrobiolog, tashqi shifokor, bemor, kontragent [V: S01, S03, S05, S33].
