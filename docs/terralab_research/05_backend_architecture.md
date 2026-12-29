# 05. Backend arxitekturasi

## 1. Qisqa javob

| Savol | Javob | Ishonch |
|---|---|---|
| Ma'lumotlar bazasi | **Firebird SQL 2.5** (Classic yoki SuperClassic) | [V: S30, S33, S34] (2020–2021), [V: S08] Firebird 2026 da ham |
| Asosiy klient | `Terra.exe`: **Windows x86 (32-bit)** "qalin klient" | [V: S30, S33] |
| Klient tili | **Delphi (Object Pascal, VCL)** | [C: S24 + UI izlari] |
| Hisobotlar | **FastReport** (`.fr3`) | [V: S08, S33] |
| Integratsiya shinasi | **Java** ilova (Windows/Linux) | [V: S34] |
| Fiskal server | **Java Servlet, Apache Tomcat 8** | [V: S34] |
| Tashqi API | **REST/HTTP (POST, GET), JSON + PDF**, webhook | [V: S31] |
| Arxitektura uslubi | **2 qatlamli** klient-server, mantiqning bir qismi saqlangan protseduralarda | [V: S31, S32, S38] |
| miniLIS Cloud | Java/Hibernate ehtimoli | [I: S22f] |
| TerraLab Pro steki | Noma'lum | [U] |
| Yangi QC / Microbiology steki | Noma'lum | [U] |

## 2. Dalillar zanjiri

**Firebird.** Ishlab chiqaruvchi imzolagan spetsifikatsiya DBMS'ni nomma-nom aytadi va Ubuntu 16+ da Linux serverni tavsiya qiladi [V: S30]. Administrator qo'llanmasida `aliases.conf`, TCP 3050 port, `gbak`, IBExpert/FlameRobin bor [V: S33]. Videodagi status satrida `127.0.0.1/3050:terralab` ko'rinadi [V: S22a]. 2026-yilgi vakansiyada "Firebird bazalari bilan ishlash" vazifa sifatida yozilgan [V: S08]. **Hozirgi versiya raqami (2.5, 3, 4 yoki 5) noma'lum** [U].

**Delphi.** Kompaniya "Програміст Delphi" izlagan: SQL, FastReport, Git/SVN va **ketma-ket portlar** tajribasi [V: S24]. Mustaqil UI izlari: sozlamalarda `clLime`, `clMoneyGreen`, `clWhite` (VCL rang konstantalari) [V: S33]; `FJOR_CHECKS`, `FJOR_RESULTS`, `FDIC_ORG`, `FDIC_CLIENTS`, `FMAIN` kabi forma kodlari [V: S33]; guruhlash panelli jadval va ichki "skin"lar [V: S20]. Birgalikda juda kuchli, lekin manba kodi ko'rilmagan, shuning uchun [C].

**miniLIS Cloud.** URL'larda `ff80818150dd…` shaklidagi 32 xonali hex identifikatorlar bor; bu naqsh Hibernate `UUIDHexGenerator` uchun xos. Chop etilgan hisobotda "null" so'zi va `18.0` ko'rinishidagi sonlar Java belgilari [I: S22f].

**Vebsaytlar.** EQA portali va miniLIS saytida Yii2/Yii izlari (`/assets/<hash>/`, `yii.js`) [I: S20, S48]. Bu faqat shu veb-resurslarga tegishli, LIS yadrosiga emas.

## 3. Komponentlar

```mermaid
flowchart TB
  classDef win fill:#e8f3ff,stroke:#1b6ec2,color:#0b2540
  classDef java fill:#fff1dc,stroke:#c47a00,color:#3b2500
  classDef db fill:#e9f7ec,stroke:#2d8a4e,color:#0d2e18
  classDef ext fill:#f4f4f4,stroke:#777,color:#222
  subgraph WS["Ish stansiyalari"]
    T["Terra.exe — Win32"]:::win
    CUBE["TerraLab Cube — Win32"]:::win
    FM["Fiscal Manager — Win32"]:::win
  end
  DB[("Firebird 2.5<br/>jadvallar + saqlangan protseduralar")]:::db
  DB2[("Masofaviy Firebird")]:::db
  AM["Analyzer Manager — Win32"]:::win
  SND["Sender — Win32<br/>SMS + e-mail"]:::win
  REPL["Replicator — Win32"]:::win
  BUS["Integratsiya shinasi — Java"]:::java
  FS["Fiscal Server — Java Servlet<br/>Tomcat 8"]:::java
  ML["MyLab — REST + webhook"]:::ext
  MIS["MIS / HIS"]:::ext
  DEV["Analizatorlar"]:::ext
  SMTP["SMTP / SMS provayder"]:::ext
  T & CUBE --> DB
  FM --> FS
  T --> FS
  AM --> DB
  DEV <--> AM
  SND --> DB
  SND --> SMTP
  REPL --> DB
  REPL --> DB2
  BUS --> DB
  BUS <--> ML
  BUS <--> MIS
  ML <--> MIS
```

Barcha tugunlar [V: S30–S34, S22d]. TerraLab Cube'ning bazaga to'g'ridan-to'g'ri ulanishi va FM→FS yo'nalishi [I].

## 4. Joylashtirish talablari (vendor, 2020–2021) [V: S30, S34]

| Komponent | Minimal | Tavsiya | OT |
|---|---|---|---|
| DB server | i5 4–6 yadro, 8–16 GB, 256 SSD + 1 TB | i7 6–8 yadro, 16–32 GB, 2×256 SSD RAID1 + 2×1 TB RAID1 | Linux (tavsiya) yoki Windows Server 2012+ |
| Ish stansiyasi | i3, 4 GB | i5, 8 GB, SSD | Windows 8/10; Linux + Wine |
| Analyzer Manager | 4 GB, RS-232/USB portlar | 8 GB | Windows |
| Integratsiya shinasi, Fiscal Server | 4 GB | 8 GB | Linux yoki Windows |

- Tarmoq ≥100 Mbit/s, 20+ klientda serverga 1 Gbit/s; **ping ≤10 ms**; Wi-Fi tavsiya etilmaydi.
- Masofaviy ish: RDP (terminal server) yoki replikatsiya.
- Masofaviy ulanish faqat OpenVPN, IPSec yoki TS Gateway orqali.
- Zaxira nusxaning kamida 2 ta muqobil joyi; server boshqa maqsadda ishlatilmasin.
- 2026 da vendor bulut yoki lokal joylashtirishni taklif qiladi [V: S01]; bulut varianti arxitekturasi [U].

### Bulut nima bo'lishi mumkin [I]
2020-yilgi videoda LIS masofaviy ish stoli orqali ishlatilgan [V: S22a]. Demak "bulut" yadro uchun hosting + RDP bo'lishi ehtimoli katta, haqiqiy SaaS emas. Buni vendor tasdiqlamagan.

## 5. Klientning ishga tushishi [V: S33]

1. `Terra.ini`: ulanish satri `host/port:alias`, xizmat foydalanuvchisi, ish stansiyasi ID'si.
2. Xizmat foydalanuvchisi `U_SYSCONNECT` orqali birinchi ulanish.
3. Foydalanuvchi login/paroli **ilova darajasida** tekshiriladi.
4. `U_SYSWORK` bilan qayta ulanish va ishlash. Replikatsiya uchun `U_SYSREPL`.
5. Litsenziya: tashkilotga bog'langan aktivatsiya kodi; ayrim parametrlar almashsa qayta so'raydi.

**Natija:** barcha odam foydalanuvchilar bazaga **bitta texnik hisob** orqali kiradi, ya'ni DB darajasida shaxsni ajratib bo'lmaydi; audit ilova mantiqiga tayanadi [I].

## 6. Kengaytirish mexanizmlari [V: S33]

| Mexanizm | Tavsif | Dars |
|---|---|---|
| **Додаткові функції** | Nom, forma kodi, SQL tanasi, parametrlar (nom, kod, tur, spravochnik), tasdiqlash so'rovi, guruh huquqlari | Kuchli, lekin SQL'ni UI'dan yozish xavfli |
| **Додаткові колонки** | Istalgan jadvalga SQL ustun | shu |
| **Додаткові умови** | Istalgan jadvalga qo'shimcha filtr | shu |
| **База звітів** | FastReport shablonlari, forma kodiga bog'langan, avtochop, printer | Yaxshi naqsh |
| **Нумератори** | Hujjat turlari va EAN raqamlari | Yaxshi naqsh |

TerraLab moslashuvchanligining asosiy manbai shu: yangi ekran yozmasdan mijozga moslash mumkin. **Taklif [P]:** xuddi shu qiymatni xavfsiz variantda bering: deklarativ custom field, saqlangan filtr, sandboxed ifoda tili (CEL yoki JSONLogic), versiyalanadigan shablon. Xom SQL faqat read-only replikada.

## 7. So'ralgan boshqa texnologiyalar

| Mavzu | TerraLab'da | Ishonch |
|---|---|---|
| GraphQL, WebSocket | Dalil topilmadi | [U] |
| Message broker (RabbitMQ, Kafka) | Dalil topilmadi. Sender navbati jadval ko'rinishida (yuborilgan / jami soni ko'rinadi) | [U], [I: S33] |
| Kesh | Dalil topilmadi | [U] |
| Fayl ombori | "Репозитарій" fayl katalogi; PDF uchun alohida saqlash joyi | [V: S31, S33] |
| Multi-tenancy | LIS: har mijozga alohida baza (litsenziya "bitta baza uchun"). miniLIS Cloud: laboratoriya subdomeni | [V: S41], [I: S22f] |
| Fon vazifalar | Analyzer Manager, Sender, Replicator, shina doimiy ishlaydi | [V: S34] |
| Replikatsiya | Replicator, xizmat foydalanuvchisi `U_SYSREPL` | [V: S33, S34] |
| Zaxira | Avtomatik backup; `gbak`/IBExpert | [V: S01, S33] |
| Autentifikatsiya | LIS: login/parol. Pro ilovasi: e-mail/parol, "30 kun eslab qolish" | [V: S33, S03] |
| Audit | Buyurtma va natija o'zgarishlari jurnali; eski versiyada buyurtma logi **sozlama bilan yoqiladi** | [V: S01, S33] |

## 8. Tavsiya etilgan backend [P]

> TerraLab'dan mustaqil taklif. Asosiy maqsad: TerraLab funksionalligini saqlab, uning 2 qatlamli cheklovini olib tashlash.

| Qaror | Tavsiya | Nega |
|---|---|---|
| Uslub | **Modulli monolit** + alohida edge agent | Laboratoriya tranzaksiyalari bir-biriga zich bog'langan; mikroservis erta |
| DB | PostgreSQL 16+ | RLS, partition, JSONB, mantiqiy replikatsiya |
| Til | TypeScript (NestJS), C# (.NET) yoki Java (Spring) | Jamoa ko'nikmasi hal qiladi; tibbiy integratsiya kutubxonalari .NET va Java'da kuchliroq (HAPI, NHapi) |
| Navbat | Avval PostgreSQL outbox + worker, keyin zarurat bo'lsa RabbitMQ | Exactly-once effekti uchun outbox shart |
| Real-time | WebSocket/SSE faqat ish ro'yxati va analizator holati uchun | |
| Fayl | S3-mos ombor (MinIO), SHA-256, versiyalash | |
| Auth | OIDC (Keycloak yoki o'xshash), MFA, xizmatlar uchun mTLS | |
| Analizator | Lokal **edge agent** (offline navbat) | TerraLab ham AM'ni laboratoriya ichida ushlaydi |
| Hisobot | HTML → PDF (Chromium) + versiyali shablon | FastReport'ga litsenziya bog'liqligi yo'q |

Bu qarorlar foydalanuvchi bilan kelishilishi kerak (ochiq savollar: [17](17_unknowns_and_gaps.md) §4).
