# 06. Analyzer Manager va qurilma integratsiyasi

Asosiy manba: ishlab chiqaruvchining 16 betlik administrator qo'llanmasi [S32] va joriy sahifa [S02]. Bu bo'lim tadqiqotning eng yaxshi dalillangan texnik qismi.

## 1. Arxitektura

Analyzer Manager (AM) — analizatorlar va LIS/MIS o'rtasidagi **mustaqil middleware** [V: S02]. Laboratoriyadagi Windows kompyuterda tray ilovasi sifatida fon rejimida ishlaydi, 32-bit [V: S32, S34].

```mermaid
flowchart LR
  classDef real fill:#e8f3ff,stroke:#1b6ec2,color:#0b2540
  classDef ext fill:#f4f4f4,stroke:#777,color:#222
  A1["Analizator RS-232"]:::ext
  A2["Analizator TCP/LAN"]:::ext
  A3["Analizator USB"]:::ext
  MOXA["RS-232 ↔ LAN<br/>konverter (MOXA)"]:::ext
  subgraph AM["Analyzer Manager"]
    TM["Task Manager<br/>har qurilmaga alohida jarayon"]:::real
    DRV["Qurilma drayveri<br/>(model bo'yicha)"]:::real
    MAP["Kod moslash<br/>ikki yo'nalish"]:::real
    OVR["Overriding<br/>qiymat va material"]:::real
    LOG["Loglar: Hardware, DAO, Manager"]:::real
    DAO["LIS ulagichi: 6 rejim"]:::real
    TM --> DRV --> MAP --> OVR --> DAO
    DRV --> LOG
    DAO --> LOG
  end
  LIS[("LIS / MIS")]:::ext
  A1 --> TM
  A1 --> MOXA --> TM
  A2 --> TM
  A3 --> TM
  DAO <--> LIS
```

Bloklar [V: S32, S34]; ichki ketma-ketlik (TM → DRV → MAP → OVR → DAO) [I].

### Asosiy oynalar [V: S32]

| Oyna | Vazifa |
|---|---|
| **Task Manager** | Qurilma, seriya raqami, holat (Working/Stopped), **PID**; to'xtatish, qayta ishga tushirish, log ko'rish |
| **Configurator → General** | LIS ulanish turi, log papkasi va hajmi, jarayonni qayta ishga tushirish taymeri |
| **Configurator → Hardwares** | Qurilmalar ro'yxati va 5 yorliqli muharrir |
| **Registration** | `.reg` so'rov → `.lic` javob; litsenziya muddati va qurilmalar soni bilan |
| **About** | Versiya (qo'llanmada 1.0.14.0), muddat, ro'yxatdan o'tgan qurilmalar |

**Muhim me'moriy topilma:** har bir analizator **alohida OT jarayoni** (o'z PID'i bilan) va `Process rerun timeout` sozlamasi bor. Bitta drayver qulasa, boshqalari ishlayveradi; o'lgan jarayon avtomatik qayta ko'tariladi (jarayon izolyatsiyasi [V], avtomatik qayta ishga tushirish mexanizmi [I]).

## 2. LIS bilan aloqa: 6 rejim [V: S32]

| Rejim | Qo'llanishi | Sozlamalar |
|---|---|---|
| **ODBC** | Istalgan SQL bazasi | Ulanish satri + 6 ta SQL shabloni |
| **Terra2 DB** | LIMS TerraLab 2.0 | Baza yo'li, login, rol, kodirovka |
| **MiniLIS** | miniLIS Desktop | Alias, yangi buyurtma yaratish belgisi |
| **HTTP** | miniLIS Cloud | URL (laboratoriya tokeni bilan), MLLP belgisi |
| **TCP** | HL7 orqali begona LIS | URL, **MLLP** belgisi, FrameTimer, ParseTimer, javob kutish (s) |
| **Text files** | Fayl almashinuvi | Papka |

Joriy sayt HL7, XML, HTTP POST/GET, ODBC va umumiy baza variantlarini sanaydi [V: S02]. ODBC'dagi 6 SQL vazifasi: [04](04_database_architecture.md) §1. Har qurilma uchun SQL'ni alohida qayta yozish mumkin ("ODBC SQL overriding").

## 3. Qurilma sozlamalari [V: S32]

| Yorliq | Mazmun |
|---|---|
| **General** | Model (ro'yxatdan), seriya raqami; **ikki alohida jadval**: host → qurilma kodlari va qurilma → host kodlari; nusxalash tugmalari |
| **Overriding** | Natija almashtirish (`neg` → "негативний"); material kodi almashtirish (`suvorotka` → `SU`) |
| **Communication** | COM port, baud (masalan 9600), parity, data bits, stop bits, CTS, DSR, DTR, RTS, Frame timer, Parsing timer |
| **Other** | Yangi o'lchov boshlash, me'yorni qurilmadan olish, bo'lim ID'lari, qo'shimcha SQL, grafik uzatish |
| **ODBC SQL overriding** | Faqat ODBC rejimida |

**Nega ikki jadval kerak:** Sysmex'ga `HGB` buyuriladi, lekin natijada `IG#_RESEARCH` kabi tadqiqot parametrlari ham qaytadi. Buyurtma kodi va natija kodi 1:1 emas.

## 4. Ish rejimlari

### 4.1 Host query (avtomatik) [V: S32, S13]

```mermaid
sequenceDiagram
  autonumber
  participant A as Analizator
  participant AM as Analyzer Manager
  participant L as LIS
  A->>A: Probirka shtrix-kodini o'qiydi
  A->>AM: So'rov (barcode)
  AM->>L: AM_GET_TASK_FOR_BARCODE
  L-->>AM: ko'rsatkich, material, suyultirish
  AM->>AM: host → qurilma kod moslash
  AM-->>A: Test buyurtmasi
  A->>A: O'lchov
  A->>AM: Natija (barcode, kod, qiymat, bayroq)
  AM->>AM: qurilma → host kod, overriding
  AM->>L: AM_GET_RESULT_ID_RECORD, so'ng AM_UPDATE_RESULT_BY_ID
  opt Grafik yoki gistogramma
    AM->>L: AM_UPDATE_GRAPHIC_RESULT_BY_ID
  end
```

### 4.2 Run (Постановка) rejimi [V: S32]
Shtrix-kod o'qimaydigan yoki partiya bilan ishlaydigan qurilmalar uchun: operator run raqamini kiritadi → AM LIS'dan pozitsiya, shtrix-kod va testlarni oladi → qurilmaga yuklaydi. To'liq avtomat emas.

### 4.3 Natija olish [V: S32, S02]
- Avtomatik (o'lchov tugagach) yoki qo'lda (qurilma xotirasidan).
- Qurilmada tasdiqlangandan keyin yoki har parametr tayyor bo'lishi bilan.
- **QC ajratish:** protokolda nazorat belgisi bo'lsa AM uni QC deb uzatadi; bo'lmasa oddiy natija kabi yuboriladi va LIS o'zi QC sifatida taniydi.

## 5. So'ralgan jihatlar holati

| Jihat | Holat | Dalil |
|---|---|---|
| Ikki tomonlama aloqa | Bor | [V: S02, S32] |
| HL7 | Bor: TCP + MLLP; HL7 ACK talab qilinadi | [V: S32], [C: S38–S41] |
| ASTM 1394 | Bor | [V: S34], [C: S38–S41] |
| ASTM E1381 (past qatlam) | Bevosita yozilmagan; Frame timer bor | [I] |
| RS-232, LAN, USB | Bor | [V: S34], [C: S38] |
| Virtual COM (MOXA) | Tavsiya etiladi; kabel odatda ≤10 m | [V: S34] |
| Shtrix-kod skaneri yo'q qurilmaga tashqi skaner | Mumkin | [C: S38–S41] |
| Xom ma'lumot arxivi | Bor | [C: S38–S41] |
| Uzilishni kuzatish | Holat oynasi; analizator holat xabarlari | [V: S02, S32] |
| Avtomatik qayta ulanish | `Process rerun timeout` | [I: S32] |
| Integratsiya monitoringi | Vendor supportida alohida monitoring tizimi bor | [V: S26] |
| **Xabar navbati** | Topilmadi | [U] |
| **Takroriy xabarni bloklash** | Topilmadi | [U] |
| **LIS uzilganda offline bufer** | Hujjatlarda "ichki zaxiralash tizimi" talabi bor, mexanizm yozilmagan | [U], talab [C: S38] |
| Xavfsizlik (TLS) | Topilmadi | [U] |

## 6. Qo'llab-quvvatlanadigan analizatorlar

> **Raqamlarni aralashtirmang.** Har biri boshqa davr va manba.

| Manba | Son | Davr |
|---|---|---|
| miniLIS sayti / LIMSWiki | "100 dan ortiq" | ~2017–2020 [C: S23] |
| `terralab.ge` ro'yxati | 154 qator (sanaldi) | eski sayt [V: S19] |
| Prozorro texnik tavsifi | **185** model (raqamlangan) | 2020-06 [V: S34] |
| Joriy sayt da'vosi | "600+" | 2026 [V: S02] |
| Joriy saytdagi ro'yxatni **sanaganda** | **589** yozuv, 164 ishlab chiqaruvchi guruhi | 2026-12-29, bizning sanoq |

589 ichida qurilma bo'lmagan yozuvlar ham bor: cobas infinity (IT tizim), CFX96 Manager, DT-Integrator, MYLA. To'liq ro'yxat: [`modules/analyzer_compatibility_list.md`](modules/analyzer_compatibility_list.md).

| Ishlab chiqaruvchi | Yozuvlar | Misollar |
|---|--:|---|
| Mindray | 54 | BC-5000, BC-6800, BS-240, CL-1200i |
| Sysmex | 30 | XN-350/550/1000i, CA-600, CS-2500, UF-1000i |
| Roche | 22 | cobas 6000/8000/Pro/Pure, e411, c311, b221 |
| Siemens | 20 | Atellica Solution, ADVIA Centaur, IMMULITE 2000 |
| Beckman Coulter | 17 | AU480/680/5810, DxI 800, DxH 900 |
| HUMAN | 17 | HumaStar 600, HumaCount 5D |
| Erba | 15 | ELite 580, XL-200/640 |
| Bio-Rad | 14 | D-10, CFX96, IH-500 |

Ro'yxatdagi mavjudlik **ikki tomonlama** ulanishni kafolatlamaydi: imkoniyat qurilma modeliga bog'liq [V: S32].

## 7. Protokollar: ishlash prinsipi

> Quyidagi tavsif sanoat bilimi. CLSI standartlari pullik bo'lgani uchun matni o'qilmadi [R03]; amalga oshirishda asl standart va **har bir qurilmaning host interface manual**i bilan tekshiring.

### 7.1 ASTM E1381 / CLSI LIS01-A2 (past qatlam)
- Jo'natuvchi `ENQ` yuboradi, qabul qiluvchi `ACK` (tayyor) yoki `NAK` (band).
- Freym: `STX` + freym raqami (0–7) + matn + `ETB` (davomi bor) yoki `ETX` (oxirgi) + 2 hex nazorat yig'indisi + `CR LF`.
- Nazorat yig'indisi: freym raqamidan `ETB/ETX`gacha baytlar yig'indisining past 8 biti.
- Har freymga `ACK`; xatoda `NAK` va qayta yuborish; oxirida `EOT`.
- Ikki tomon birga `ENQ` yuborsa ziddiyat: odatda **qurilma ustun**, host kutadi.

### 7.2 ASTM E1394 / CLSI LIS02-A2 (yozuvlar)
`H` sarlavha · `P` bemor · `O` buyurtma · `R` natija · `C` izoh · `Q` so'rov · `M` ishlab chiqaruvchi · `L` yakun.
Host query: qurilma `H, Q, L` → LIS `H, P, O…, L` → qurilma `H, P, O, R…, L`.

### 7.3 HL7 v2.x + MLLP
MLLP: `<VT>` xabar `<FS><CR>`. Ko'p analizatorlar `ORU^R01` ishlatadi. Zamonaviy profil **IHE LAW** (HL7 v2.5.1) [R01]:

| Tranzaksiya | Xabar | Javob |
|---|---|---|
| LAB-27 so'rov | `QBP^Q11` | `RSP^K11` |
| LAB-28 buyurtma | `OML^O33` | `ORL^O34` |
| LAB-29 natija | `OUL^R22` | `ACK^R22` |

LAW'da so'rovga javob ikki bosqichli: avval tasdiq (`RSP`), keyin alohida `OML^O33`; ish bo'lmasa "Negative Query Response". TerraLab'ning LAW qo'llab-quvvatlashi [U].

### 7.4 RS-232, USB, TCP
RS-232: baud/parity/bit/stop va oqim nazorati qo'l bilan mos bo'lishi shart. USB ko'pincha virtual COM. TCP'da kim server, kim klient ekanini qurilma belgilaydi; ikkisini ham qo'llang.

## 8. Tavsiya etilgan arxitektura [P]

> TerraLab ichki tuzilishi emas. AM'da topilmagan narsalar (navbat, dedup, offline, kuzatuv) shu yerda qo'shilgan.

```mermaid
flowchart TB
  classDef prop fill:#fdeef0,stroke:#b3203a,color:#3d0a14
  subgraph LAB["Laboratoriya LAN — Edge Agent"]
    T["Transport: serial, TCP server/client, fayl"]:::prop
    F["Freymlash: LIS01, MLLP, xom"]:::prop
    P["Parser: LIS02, HL7, vendor drayver"]:::prop
    N["Normalizatsiya → kanonik model"]:::prop
    Q[("Lokal navbat SQLite/WAL")]:::prop
    C["Ish ro'yxati keshi"]:::prop
    T --> F --> P --> N --> Q
    C --> P
  end
  subgraph SRV["Server"]
    I["Ingest API — idempotent"]:::prop
    R[("Xom xabarlar — o'zgarmas")]:::prop
    M["Moslash va qoidalar"]:::prop
    U["Moslanmagan natijalar navbati"]:::prop
    RES["Result engine"]:::prop
    MON["Monitoring va ogohlantirish"]:::prop
  end
  Q -->|mTLS, at-least-once| I
  I --> R --> M --> RES
  M -->|topilmadi| U
  SRV -->|ish ro'yxati push| C
  LAB -->|heartbeat 30 s| MON
```

### Kanonik xabar maydonlari
`message_id, analyzer_id, received_at, raw_sha256, sample_barcode, rack/position, device_code, value_raw, value_num, comparator, unit, flags[], abnormal, measured_at, operator, reagent_lot, is_qc, qc_lot, qc_level, sequence`

### Takroriy xabarni aniqlash
1. Transport: bir xil `raw_sha256` + qurilma + 10 daqiqa → e'tiborsiz (ACK beriladi).
2. Biznes kalit: `(analyzer, barcode, device_code, measured_at)` takror → o'tkazib yuborish.
3. Kalit boshqa, qiymat boshqa → **rerun** deb yozish, hech qachon ustidan yozmaslik.

### Xatolar matritsasi

| Holat | Harakat |
|---|---|
| Checksum xato | `NAK`, 6 martagacha qayta urinish, keyin uzish |
| Noma'lum shtrix-kod | "Moslanmagan" navbat; laborant qo'lda bog'laydi |
| Kod moslanmagan | Xomni saqlash, administrator ogohlantirish |
| Buyurtmada yo'q test | Siyosat: rad / refleks / qo'lda qaror |
| Birlik mos emas | Bloklash (avtomatik konvertatsiya faqat tasdiqlangan juftlikda) |
| Natija allaqachon tasdiqlangan | Ustidan yozmaslik; yangi urinish va ogohlantirish |
| Server uzildi | Lokal navbat; ish ro'yxati keshdan |
| Heartbeat yo'q 2 daq. | Ogohlantirish |

### Drayver standarti
Drayver = `manifest` (model, transport, protokol, imkoniyatlar) + parser + **yozib olingan xabarlar to'plami (golden files)**. Har drayver simulyator bilan CI'da tekshiriladi. Birinchi navbatda generik ASTM va generik HL7 dvigateli, model farqlari konfiguratsiyada.

### Boshlash uchun qurilmalar
O'zbekistonda keng tarqalganini mijoz bilan aniqlash kerak (ochiq savol). Texnik jihatdan Mindray (HL7), Sysmex (ASTM/xos), Roche cobas (ASTM) uchligi asosiy protokollarni qamrab oladi.
