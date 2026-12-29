# 15. Texnik arxitektura va mustaqil tahlil

**Rang kelishuvi barcha diagrammalarda:** ko'k (uzluksiz chiziq) = TerraLab'da dalillangan; qizil (uzuq chiziq) = bizning taklif; kulrang = tashqi tizim. ERD, ketma-ketlik va holat diagrammalarida ranglar o'rniga izoh ishlatilgan.

Manba fayllari: [`diagrams/`](diagrams/).

## 1. Yuqori darajali arxitektura

TerraLab yadrosi 2 qatlamli: klient to'g'ridan-to'g'ri Firebird bilan gaplashadi, mantiqning bir qismi bazada. Atrofida bir nechta mustaqil fon dasturi bor. TerraLab Pro va LIS orasidagi aniq kanal ochiq emas [U]. Taklifda klient bazani ko'rmaydi va laboratoriya ichidagi ishlar edge agentga o'tadi.

Fayl: [`system_architecture.mmd`](diagrams/system_architecture.mmd)

```mermaid
flowchart TB
  classDef real fill:#e8f3ff,stroke:#1b6ec2,color:#0b2540
  classDef prop fill:#fdeef0,stroke:#b3203a,color:#3d0a14,stroke-dasharray:5 3
  classDef ext fill:#f4f4f4,stroke:#777,color:#222
  subgraph REAL["TERRALAB — dalillangan (2020-2026)"]
    direction TB
    R1["Terra.exe — Win32 qalin klient"]:::real
    R2[("Firebird SQL<br/>saqlangan protseduralar")]:::real
    R3["Analyzer Manager — Win32"]:::real
    R4["Integratsiya shinasi — Java"]:::real
    R5["Sender / Fiscal / Replicator"]:::real
    R6["TerraLab Pro — veb"]:::real
    R7["MyLab REST + webhook"]:::real
    R1 --> R2
    R3 --> R2
    R4 --> R2
    R5 --> R2
    R4 <--> R7
    R6 <-->|kanal noma'lum| R4
  end
  subgraph PROP["TAKLIF — mustaqil yangi tizim"]
    direction TB
    P1["Veb klient + PWA"]:::prop
    P2["API gateway + OIDC"]:::prop
    P3["Modulli monolit<br/>Order · Sample · Result · QC · Stock · Finance"]:::prop
    P4[("PostgreSQL + RLS")]:::prop
    P5["Outbox + workerlar"]:::prop
    P6[("Fayl ombori S3")]:::prop
    P7["Edge Agent<br/>analizator, yorliq, offline navbat"]:::prop
    P8["Integratsiya adapterlari<br/>FHIR, HL7, eHealth, fiskal"]:::prop
    P1 --> P2 --> P3 --> P4
    P3 --> P5 --> P8
    P3 --> P6
    P7 <-->|mTLS| P2
  end
  DEV[Analizatorlar]:::ext
  MIS[MIS / HIS]:::ext
  DEV <--> R3
  DEV <--> P7
  MIS <--> R7
  MIS <--> P8
```

## 2. Modul arxitekturasi

Domen chegaralari bizning taklifimiz; ko'k bloklar imkoniyati TerraLab'da dalillangan.

Fayl: [`module_architecture.mmd`](diagrams/module_architecture.mmd)

```mermaid
flowchart LR
  classDef real fill:#e8f3ff,stroke:#1b6ec2,color:#0b2540
  classDef prop fill:#fdeef0,stroke:#b3203a,color:#3d0a14,stroke-dasharray:5 3
  subgraph PLATFORM["Platforma"]
    IAM[Foydalanuvchi va huquq]:::real
    AUD[Audit]:::real
    NUM[Numerator]:::real
    REP[Hisobot va shablon]:::real
    NOT[Bildirishnoma]:::real
    CFG[Feature flag / litsenziya]:::real
    OBS[Integratsiya monitoringi UI]:::prop
  end
  subgraph CATALOG["Katalog"]
    TST[Test va paket]:::real
    REF[Me'yor]:::real
    PRC[Narx ro'yxati]:::real
    COD[LOINC / UCUM moslash]:::prop
    VER[Katalog versiyalash]:::prop
  end
  subgraph LABX["Laboratoriya"]
    ORD[Buyurtma]:::real
    SMP[Namuna]:::real
    RUN[Run / ish ro'yxati]:::real
    RES[Natija dvigateli]:::real
    VAL[Validatsiya]:::real
    QCX[Sifat nazorati]:::real
    MIC[Mikrobiologiya]:::real
    DLT[Delta check va refleks]:::prop
  end
  subgraph BIZ["Biznes"]
    FIN[Kassa va hisob-kitob]:::real
    INV[Ombor]:::real
    CRM[Kontragent]:::real
    HRX[Xodim va tabel]:::real
  end
  subgraph EDGE["Chekka"]
    ANL[Analizator drayverlari]:::real
    QUE[Offline navbat va dedup]:::prop
    PRT[Yorliq chop etish agenti]:::prop
  end
  ORD --> SMP --> RUN --> RES --> VAL --> REP --> NOT
  TST --> ORD
  REF --> RES
  PRC --> FIN
  ORD --> FIN
  RES --> INV
  ANL --> QUE --> RES
  ANL --> QCX
  QCX -.-> VAL
  DLT -.-> VAL
  MIC --> RES
  CRM --> PRC
```

## 3. Ma'lumotlar bazasi ERD

To'liq konseptual model. TerraLab'ning haqiqiy sxemasi emas. Izohi: [04](04_database_architecture.md).

Fayl: [`database_erd.mmd`](diagrams/database_erd.mmd)

```mermaid
erDiagram
  TENANT ||--o{ ORGANIZATION : "ega"
  ORGANIZATION ||--o{ BRANCH : "filiallar"
  BRANCH ||--o{ DEPARTMENT : "bo'limlar"
  DEPARTMENT |o--o{ DEPARTMENT : "hisobdan chiqarish bo'limi"
  ORGANIZATION ||--o{ DOCTOR : "ishlaydi"

  APP_USER ||--o{ USER_ROLE : ""
  ROLE ||--o{ USER_ROLE : ""
  ROLE ||--o{ ROLE_PERMISSION : ""
  PERMISSION ||--o{ ROLE_PERMISSION : ""
  USER_ROLE }o--o| BRANCH : "qamrov"
  USER_ROLE }o--o| DEPARTMENT : "qamrov"

  PATIENT ||--o{ LAB_ORDER : "beradi"
  DOCTOR |o--o{ LAB_ORDER : "yo'naltiradi"
  ORGANIZATION |o--o{ LAB_ORDER : "to'laydi"
  BRANCH ||--o{ LAB_ORDER : "qabul qiladi"
  LAB_ORDER ||--|{ ORDER_ITEM : "qatorlar"
  ORDER_ITEM |o--o{ ORDER_ITEM : "paket bolalari"

  TEST_CATEGORY |o--o{ TEST_CATEGORY : "daraxt"
  TEST_CATEGORY ||--o{ TEST : "guruhlaydi"
  TEST ||--o{ TEST_VERSION : "versiyalar"
  TEST_VERSION ||--o{ ORDER_ITEM : "buyurtiladi"
  TEST_PACKAGE ||--|{ TEST_PACKAGE_ITEM : "tarkib"
  TEST ||--o{ TEST_PACKAGE_ITEM : ""
  TEST_VERSION ||--|{ PARAMETER : "ko'rsatkichlar"
  PARAMETER |o--o{ PARAMETER : "2-daraja"
  PARAMETER ||--o{ REFERENCE_RANGE : "me'yorlar"
  METHOD |o--o{ REFERENCE_RANGE : "metodika bo'yicha"
  UNIT ||--o{ PARAMETER : "birlik"
  SPECIMEN_TYPE ||--o{ TEST_VERSION : "biomaterial"
  CONTAINER_TYPE ||--o{ TEST_VERSION : "probirka"
  STOCK_ITEM |o--o{ CONTAINER_TYPE : "ombor pozitsiyasi"

  LAB_ORDER ||--o{ SAMPLE : "namunalar"
  SAMPLE |o--o{ SAMPLE : "alikvot"
  CONTAINER_TYPE ||--o{ SAMPLE : ""
  SAMPLE ||--|{ SAMPLE_EVENT : "tarix"
  SAMPLE ||--o{ SAMPLE_TEST : ""
  ORDER_ITEM ||--o{ SAMPLE_TEST : ""
  REJECTION_REASON |o--o{ SAMPLE_TEST : "rad etish"
  SHIPMENT ||--o{ SAMPLE : "jo'natma"
  STORAGE_LOCATION |o--o{ SAMPLE : "saqlash"

  ANALYZER_MODEL ||--o{ ANALYZER : ""
  DEPARTMENT ||--o{ ANALYZER : "joylashgan"
  ANALYZER ||--|{ ANALYZER_CONNECTION : "ulanish"
  ANALYZER ||--o{ ANALYZER_CODE_MAP : "kod moslash"
  PARAMETER ||--o{ ANALYZER_CODE_MAP : ""
  ANALYZER ||--o{ INSTRUMENT_MESSAGE : "xom xabarlar"
  DEPARTMENT ||--o{ ANALYSIS_RUN : "Постановка"
  ANALYZER |o--o{ ANALYSIS_RUN : ""
  ANALYSIS_RUN ||--o{ RUN_POSITION : ""
  SAMPLE ||--o{ RUN_POSITION : ""

  ORDER_ITEM ||--o{ RESULT : "urinishlar"
  RESULT ||--|{ RESULT_VALUE : "qiymatlar"
  PARAMETER ||--o{ RESULT_VALUE : ""
  INSTRUMENT_MESSAGE |o--o{ RESULT_VALUE : "manba"
  RESULT ||--o{ RESULT_VALIDATION : "tasdiqlar"
  APP_USER ||--o{ RESULT_VALIDATION : ""
  RESULT_VALUE ||--o{ CRITICAL_NOTIFICATION : "ogohlantirish"
  RESULT ||--o{ RESULT_AMENDMENT : "tuzatish"

  QC_MATERIAL ||--o{ QC_LOT : ""
  QC_LOT ||--o{ QC_LEVEL : ""
  QC_LEVEL ||--o{ QC_CHART : ""
  ANALYZER ||--o{ QC_CHART : ""
  PARAMETER ||--o{ QC_CHART : ""
  QC_CHART ||--o{ QC_RESULT : "o'lchovlar"
  QC_RESULT ||--o{ QC_VIOLATION : "qoida buzilishi"
  ANALYZER ||--o{ ANALYZER_EVENT : "kalibrlash, servis"

  STOCK_ITEM ||--o{ STOCK_LOT : "lotlar"
  STOCK_LOT ||--o{ STOCK_MOVEMENT : "ledger"
  STOCK_DOCUMENT ||--|{ STOCK_MOVEMENT : "hujjat"
  DEPARTMENT ||--o{ STOCK_MOVEMENT : "ombor"
  TEST_VERSION ||--o{ CONSUMPTION_NORM : "sarf me'yori"
  METHOD |o--o{ CONSUMPTION_NORM : ""
  STOCK_ITEM ||--o{ CONSUMPTION_NORM : ""

  LAB_ORDER ||--o{ PAYMENT : "to'lovlar"
  CASH_DESK ||--o{ PAYMENT : ""
  ORGANIZATION ||--o{ INVOICE : "hisob-faktura"
  INVOICE ||--|{ INVOICE_LINE : ""
  ORDER_ITEM |o--o| INVOICE_LINE : ""
  PRICE_LIST ||--o{ PRICE_LIST_ITEM : ""
  TEST ||--o{ PRICE_LIST_ITEM : ""

  LAB_ORDER ||--o{ REPORT : "blanklar"
  REPORT_TEMPLATE ||--o{ REPORT : ""
  REPORT ||--o{ DELIVERY_JOB : "yetkazish"
  APP_USER ||--o{ AUDIT_LOG : "amal"

  PATIENT {
    uuid id PK
    string mrn UK
    string full_name
    string sex
    date birth_date
    bytes national_id_enc
  }
  LAB_ORDER {
    uuid id PK
    string number UK
    uuid patient_id FK
    string priority
    string status
    jsonb clinical_context
    timestamptz created_at
  }
  ORDER_ITEM {
    uuid id PK
    uuid order_id FK
    uuid test_version_id FK
    uuid parent_item_id FK
    numeric price
    timestamptz due_at
    boolean urgent
    timestamptz canceled_at
  }
  SAMPLE {
    uuid id PK
    string barcode UK
    uuid parent_sample_id FK
    string status
    timestamptz collected_at
    timestamptz received_at
    timestamptz dispose_after
  }
  RESULT {
    uuid id PK
    uuid order_item_id FK
    int attempt
    boolean is_current
    string status
    string source
    uuid method_id FK
  }
  RESULT_VALUE {
    uuid id PK
    uuid result_id FK
    uuid parameter_id FK
    string value_text
    numeric value_num
    string comparator
    string unit
    string flag
    jsonb range_snapshot
  }
  REFERENCE_RANGE {
    uuid id PK
    uuid parameter_id FK
    string sex
    int age_days_min
    int age_days_max
    int preg_week_min
    int preg_week_max
    string cycle_phase
    numeric low
    numeric high
    numeric crit_low
    numeric crit_high
    string text_range
    date valid_from
    date valid_to
  }
```

## 4. Bemordan natijagacha

Asosiy oqim TerraLab hujjatlariga mos.

Fayl: [`patient_to_result.mmd`](diagrams/patient_to_result.mmd)

```mermaid
sequenceDiagram
  autonumber
  actor P as Bemor
  participant R as Registrator
  participant L as LIS
  participant H as Hamshira
  participant S as Saralash
  participant AM as Analyzer Manager
  participant A as Analizator
  participant T as Laborant
  participant V as Validator
  P->>R: Murojaat yoki yo'llanma
  R->>L: Bemorni topish yoki yaratish
  R->>L: Testlar, shoshilinchlik, klinik kontekst
  L-->>R: Narx, reja sanasi, probirkalar
  P->>R: To'lov
  L-->>R: Kvitansiya va yorliqlar
  P->>H: Namuna topshirish
  H->>L: Skaner, manipulyatsiyani belgilash
  H->>S: Jo'natma
  S->>L: Qabul skaneri
  alt Yaroqsiz namuna
    S->>L: Sabab (ФНПД)
    L-->>P: SMS, qayta olish
  else Yaroqli
    S->>L: Alikvot, qayta yorliqlash
    A->>AM: Shtrix-kod so'rovi
    AM->>L: Vazifani olish
    L-->>AM: Testlar, suyultirish
    AM-->>A: Buyurtma
    A->>AM: Natija, bayroq, grafik
    AM->>L: Natijani yozish
    L->>L: Me'yor, bayroq, formula
    T->>L: Texnik validatsiya yoki rerun
    V->>L: Klinik validatsiya
    L->>L: Blank PDF, [P] QR va hash
    L-->>P: Telegram, portal, SMS, e-mail, qog'oz
  end
```

## 5. Namuna hayotiy sikli

Holat nomlari taklif. `PRE_LABELED` holati COVID tajribasidan: namuna buyurtmadan oldin mavjud bo'lishi mumkin.

Fayl: [`sample_lifecycle.mmd`](diagrams/sample_lifecycle.mmd)

```mermaid
stateDiagram-v2
  [*] --> EXPECTED: buyurtma saqlandi
  [*] --> PRE_LABELED: oldindan yorliq (PCR oqimi)
  PRE_LABELED --> RECEIVED: buyurtma keyin bog'lanadi
  EXPECTED --> COLLECTED: manipulyatsiya belgilandi
  EXPECTED --> NOT_COLLECTED: olinmadi
  COLLECTED --> IN_TRANSIT: jo'natmaga qo'shildi
  COLLECTED --> RECEIVED: joyida qabul
  IN_TRANSIT --> RECEIVED: qabul skaneri
  IN_TRANSIT --> LOST: keldi/kutilgan farqi
  RECEIVED --> REJECTED: ФНПД
  RECEIVED --> ALIQUOTED: qayta yorliqlash
  RECEIVED --> IN_PROCESS: bo'limga kelish
  ALIQUOTED --> IN_PROCESS
  RECEIVED --> SENT_OUT: tashqi laboratoriya
  SENT_OUT --> COMPLETED: natija keldi
  IN_PROCESS --> COMPLETED: barcha testlar tugadi
  IN_PROCESS --> REJECTED: hajm yetmadi, quyqa (clot)
  COMPLETED --> STORED: shtativ pozitsiyasi
  STORED --> RETRIEVED: add-on yoki rerun
  RETRIEVED --> IN_PROCESS
  RETRIEVED --> STORED
  STORED --> DISPOSED: muddat tugadi
  REJECTED --> RECOLLECTION: qayta olish so'rovi
  NOT_COLLECTED --> RECOLLECTION
  LOST --> RECOLLECTION
  RECOLLECTION --> [*]: yangi namuna, asl buyurtma
  DISPOSED --> [*]
```

## 6. Analizator integratsiyasi

Izohi: [06](06_analyzer_integration.md).

Fayl: [`analyzer_integration.mmd`](diagrams/analyzer_integration.mmd)

```mermaid
flowchart LR
  classDef real fill:#e8f3ff,stroke:#1b6ec2,color:#0b2540
  classDef prop fill:#fdeef0,stroke:#b3203a,color:#3d0a14,stroke-dasharray:5 3
  classDef ext fill:#f4f4f4,stroke:#777,color:#222
  subgraph DEV["Qurilmalar"]
    D1["RS-232"]:::ext
    D2["TCP / LAN"]:::ext
    D3["USB"]:::ext
    D4["Fayl"]:::ext
  end
  subgraph EDGE["Laboratoriya kompyuteri"]
    PR["Har qurilmaga alohida jarayon"]:::real
    FR["Freymlash: Frame va Parse taymerlari"]:::real
    PA["Protokol: ASTM 1394, HL7, xos"]:::real
    CM["Kod moslash: host↔qurilma"]:::real
    OV["Qiymat va material almashtirish"]:::real
    LG["Loglar va xom ma'lumot"]:::real
    QU[("Lokal navbat")]:::prop
    DD["Takrorni aniqlash"]:::prop
    HB["Heartbeat"]:::prop
  end
  subgraph CORE["LIS"]
    GT["Vazifani olish"]:::real
    WR["Natijani yozish"]:::real
    GR["Grafik yozish"]:::real
    UN["Moslanmagan natijalar"]:::prop
    QC["QC"]:::real
    MN["Monitoring"]:::prop
  end
  D1 & D2 & D3 & D4 <--> PR --> FR --> PA --> CM --> OV --> DD --> QU
  PA --> LG
  QU --> WR
  QU --> GR
  QU --> QC
  QU --> UN
  GT --> CM
  HB --> MN
```

## 7. Natija validatsiyasi

Izohi: [07](07_result_engine.md).

Fayl: [`result_validation.mmd`](diagrams/result_validation.mmd)

```mermaid
flowchart TB
  classDef real fill:#e8f3ff,stroke:#1b6ec2,color:#0b2540
  classDef prop fill:#fdeef0,stroke:#b3203a,color:#3d0a14,stroke-dasharray:5 3
  IN["Natija: analizator yoki qo'lda"]:::real
  IN --> NR["Me'yor qo'yish, 'За межами норми'"]:::real
  NR --> FX["Formula va suyultirish"]:::real
  FX --> CR{"Kritik chegara?"}:::real
  CR -->|ha| LOGC["Kritik xabar jurnali"]:::real
  CR -->|yo'q| QCG{"QC holati yaroqlimi?"}:::prop
  LOGC --> MAN
  QCG -->|yo'q| MAN
  QCG -->|ha| DLT{"Delta, bayroq, mantiqiy moslik"}:::prop
  DLT -->|shubha| MAN["Qo'lda ko'rib chiqish"]:::real
  DLT -->|o'tdi| AR{"Autoverifikatsiya qoidasi"}:::real
  AR -->|mos| REL
  AR -->|mos emas| MAN
  MAN --> RR{"Qayta o'lchash kerakmi?"}:::real
  RR -->|ha| HIS["Нове вимірювання: eski qiymat tarixda"]:::real --> IN
  RR -->|yo'q| TV["1. Texnik: Попередньо виконано"]:::real
  TV --> SOD["Boshqa shaxs tasdiqlashi shart (SoD)"]:::prop
  SOD --> CV["2. Klinik: Виконано yoki blank validatsiyasi"]:::real
  CV --> REL["Chiqarildi: tahrir yopiq"]:::real
  REL --> RS{"Cheklangan testmi?"}:::real
  RS -->|ha| HND["Faqat maxsus berish"]:::real
  RS -->|yo'q| DEL["9 kanal"]:::real
  REL -.->|qayta ochish huquqi| AM["Tuzatish: versiya, sabab"]:::real
  AM --> NTF["Yuborilgan kanallarga qayta xabar"]:::prop
```

## 8. Sifat nazorati

Izohi: [08](08_quality_control.md).

Fayl: [`quality_control.mmd`](diagrams/quality_control.mmd)

```mermaid
flowchart TB
  classDef real fill:#e8f3ff,stroke:#1b6ec2,color:#0b2540
  classDef prop fill:#fdeef0,stroke:#b3203a,color:#3d0a14,stroke-dasharray:5 3
  MT[Nazorat materiali]:::real --> LT[Lot: muddat, qiymatlar]:::real --> LV[Daraja: shtrix-kod]:::real
  LV --> CH["Analit × analizator × metodika<br/>TEa, qoidalar to'plami"]:::real
  AMX[Analyzer Manager]:::real --> ME[O'lchov]:::real
  HND[Qo'lda kiritish]:::real --> ME
  CH --> ME
  ME --> ZS["Z-score, LJ, EWMA"]:::real
  ZS --> RU{Qoidalar}:::real
  RU -->|toza| AC[Qabul]:::real
  RU -->|1-2s| WN[Ogohlantirish]:::real
  RU -->|rad qoidasi| RJ["Hodisa + bildirishnoma"]:::real
  RJ --> DC{"Xodim qarori"}:::real
  DC -->|rad| BL["Bemor natijasi siyosati:<br/>ogohlantir / avtotasdiqni to'xtat / blokla"]:::prop
  DC -->|qabul| AC
  BL --> CAPA["Sabab va tuzatuvchi harakat"]:::prop
  CAPA --> LB["Oxirgi yaxshi QC dan keyingi<br/>bemor natijalarini ko'rib chiqish"]:::prop
  EV["Lot, flakon, kalibrlash, servis"]:::real --> ZS
  AC --> SG["Sigma, Bias, CV, noaniqlik"]:::real
```

## 9. Ko'p filialli arxitektura

Izohi: [12](12_multibranch_architecture.md).

Fayl: [`multibranch_architecture.mmd`](diagrams/multibranch_architecture.mmd)

```mermaid
flowchart TB
  classDef real fill:#e8f3ff,stroke:#1b6ec2,color:#0b2540
  classDef prop fill:#fdeef0,stroke:#b3203a,color:#3d0a14,stroke-dasharray:5 3
  subgraph T["TerraLab"]
    F1["Punkt: VPN/RDP klient"]:::real --> C[(Markaziy baza)]:::real
    F2["Punkt: lokal klient"]:::real --> L[(Lokal baza)]:::real
    L <-->|Replicator| C
    F3["Punkt: TerraLab Pro"]:::real <--> C
    C --> D["Bo'lim: qabulxona + lab + ombor + kassa"]:::real
  end
  subgraph P["Taklif"]
    TN[Tenant]:::prop --> LE[Yuridik shaxs]:::prop --> BR[Filial]:::prop --> DP[Bo'lim va imkoniyatlari]:::prop
    BR --> ED["Edge Agent: offline navbat"]:::prop
    ED <--> CL["Markaziy API"]:::prop --> PG[("PostgreSQL + RLS")]:::prop
    RT["Yo'naltirish: test × filial × vaqt → bajaruvchi lab"]:::prop --> CL
  end
```

## 10. Ruxsatlar arxitekturasi

Izohi: [10](10_security.md).

Fayl: [`permission_architecture.mmd`](diagrams/permission_architecture.mmd)

```mermaid
flowchart LR
  classDef real fill:#e8f3ff,stroke:#1b6ec2,color:#0b2540
  classDef prop fill:#fdeef0,stroke:#b3203a,color:#3d0a14,stroke-dasharray:5 3
  U[Foydalanuvchi]:::real -->|bir nechta| G[Guruh]:::real
  G --> B["Bo'lim ekrani: ko'rish, qo'shish, o'zgartirish, o'chirish"]:::real
  G --> F["Funksiya: 70+ huquq"]:::real
  G --> H["Hisobotlar"]:::real
  G --> D["Laboratoriya bo'limlari"]:::real
  G --> E["Tahrir muddati (kun)"]:::real
  U --> S["Qamrov: tenant, filial"]:::prop
  X["Sezgir test atributi"]:::prop --> PE
  M["MFA va sessiya xavfi"]:::prop --> PE
  B & F & H & D & E --> PE{"Siyosat dvigateli"}:::prop
  S --> PE
  PE -->|ruxsat| OK[Amal]:::real
  PE -->|rad| NO[403]:::prop
  OK --> AU["Audit"]:::real
  NO --> AU
  BG["Break-glass: sabab bilan"]:::prop --> PE
```

## 11. TerraLab arxitekturasini baholash

| Qaror | O'z davrida nega oqilona edi | Bugun nimaga to'sqinlik qiladi |
|---|---|---|
| Delphi + Firebird qalin klient | Tez, arzon, internet shart emas | Veb, mobil, SaaS, tez yangilanish |
| Mantiq saqlangan protseduralarda | Bir joyda, AM va MIS uchun shartnoma | Test yozish, versiyalash, gorizontal kengayish |
| Bitta DB hisobi + ilova huquqi | Sodda boshqaruv | Zaif perimetr |
| Alohida fon dasturlar | Bittasi qulasa qolgani ishlaydi | Kuzatish va o'rnatish murakkab |
| SQL bilan moslashtirish | Har mijozga tez moslash | Yangilashda buzilish, xavfsizlik |
| Yangi veb mahsulotlarni yadro atrofida qurish | Mijozni yo'qotmasdan modernizatsiya | Ikki avlod UI va ma'lumot dublikati [I] |

## 12. Yigirmata texnik xulosa

1. **Yadro 2 qatlamli:** 32-bitli Windows klient + Firebird [V: S30, S33].
2. **Firebird 2.5** 2020–2021 da rasman hujjatlangan; 2026 da ham Firebird, versiyasi noma'lum [V: S30, S08].
3. **Delphi** bilan yozilgani vakansiya va UI izlari bilan tasdiqlanadi [C: S24, S33].
4. **Integratsiya qatlami Java'da**, yadrodan alohida [V: S34].
5. **Analyzer Manager LIS'ga bog'liq emas:** 6 xil ulagich bilan ishlaydi [V: S32].
6. AM ↔ LIS shartnomasi **oltita protsedura**ga sig'adi: vazifani ol, natija ID'sini top, yoz, yangi o'lchov, grafikni top, grafikni yoz [V: S32].
7. **Har analizator alohida OT jarayoni** — nosozlik izolyatsiyasi [V: S32].
8. Kod moslash **ikki alohida jadval** (buyurtma va natija) [V: S32].
9. Natija **matn va son** sifatida birga saqlanadi [V: S33].
10. Me'yor mezonlari: jins, yosh, **tashxis**, faza, homiladorlik haftasi, metodika [V: S33].
11. Rad etish sababi **siyosat obyekti**: narx, sarf, SMS xatti-harakati bilan [V: S33].
12. Reja sanasi formulasi: bajarish kunlari + kesish vaqti + yetkazish soati + bayramlar [V: S33].
13. Bo'lim **ko'p imkoniyatli** obyekt: qabulxona, laboratoriya, ombor, kassa [V: S33].
14. Rerun reagentni **qayta** sarflaydi; rasmiy hisobdan chiqarish inventarizatsiya bilan [V: S33].
15. MIS integratsiyasining **to'rt yo'li** bor, standarti MyLab REST + webhook [V: S31].
16. Tashqi tizim uchun buyurtma holatlari **beshta** [V: S31].
17. Integratsiyaning ~20% qo'lda moslanadi, vendor alohida **monitoring** yuritadi [V: S26].
18. Moslashuvchanlik manbai: UI orqali **SQL funksiya, ustun, shart** va FastReport [V: S33]. Kuchli va xavfli.
19. Yangi QC eskisidan keskin boy: EWMA, Sigma, noaniqlik, avtomatik qoidalar [V: S05].
20. **Topilmagan joylar imkoniyat:** ommaviy API, FHIR, MFA, delta/refleks, analizator navbati va dedup [U].

## 13. TerraLab'dan yaxshiroq tizim uchun imkoniyatlar [P]

| # | Imkoniyat | Nega ustunlik beradi | Murakkablik |
|---|---|---|---|
| 1 | Brauzerda to'liq LIS, o'rnatishsiz | RDP va Windows kerak emas | O'rta |
| 2 | Analizatorlar uchun ishonchli navbat, dedup, "moslanmagan natijalar" ekrani | Natija yo'qolmaydi | O'rta |
| 3 | Mijozga ochiq integratsiya monitoringi | Supportga qo'ng'iroq kamayadi | Past |
| 4 | Ochiq API + OpenAPI + sandbox + FHIR | Hamkorlar o'zi ulanadi | O'rta |
| 5 | Istisno bo'yicha validatsiya (faqat shubhalilar) | Validator vaqti tejaladi | O'rta |
| 6 | Versiyalangan katalog va me'yor, nashrdan oldin ziddiyat tekshiruvi | Xavfsiz o'zgartirish | O'rta |
| 7 | Avtoverifikatsiya shadow rejimi va qoida statistikasi | Ishonch bosqichma-bosqich | O'rta |
| 8 | Telegram-birinchi yetkazish, tasdiqlangan havola bilan | Mahalliy bozorga mos | Past |
| 9 | O'zbek/rus/ingliz, fiskal va mahalliy to'lov | Raqobatchi importdan farq | O'rta |
| 10 | QR bilan tekshiriladigan PDF | Soxtalashtirishga qarshi | Past |
| 11 | O'zgarmas audit va "kim ko'rdi" | Maxfiylik | Past |
| 12 | Drayver simulyatori va golden-file testlar | Yangi analizatorni tez ulash | O'rta |
| 13 | Sarfni real vaqtda ledger'ga yozish, QC sarfi bilan | Aniq tannarx | O'rta |
| 14 | O'z-o'ziga xizmat: Excel'dan katalog importi, sozlash ustasi | 2–6 oy o'rniga haftalar | O'rta |

Raqobatda hal qiluvchi qiyinchilik **funksiyalar soni emas**, balki analizator drayverlari kutubxonasi va joriy etish tajribasi: TerraLab bu ikkisini 15 yil yig'gan [I].

## 14. Tavsiya etilgan ketma-ketlik [P]

`Katalog va me'yor → buyurtma/namuna → qo'lda natija va validatsiya → PDF → edge agent + 2 drayver → yetkazish → QC → moliya → ombor → filial → MIS`

Har bosqich haqiqiy laboratoriyada sinovdan o'tkazilsin. MVP tarkibi: [16](16_feature_catalog.md) oxirida. Ochiq qarorlar: [17](17_unknowns_and_gaps.md) §4.
