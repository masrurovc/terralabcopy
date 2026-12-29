# 04. Ma'lumotlar bazasi arxitekturasi

## 1. TerraLab haqida aniq ma'lum bo'lgani

| Fakt | Dalil |
|---|---|
| DBMS: Firebird SQL 2.5; server Windows, Linux va boshqalarda | [V: S30, S33] |
| Bitta markaziy baza, "bir marta kiritish" tamoyili | [V: S38, S39] |
| O'rnatish = vendorning **etalon bazasini** zaxiradan tiklash (tayyor nomenklatura va blanklar bilan) | [V: S33], [C: S39] |
| Baza tuzilmasi "modifikatsiya uchun ochiq" | [V: S01, S16] |
| Tashqi tizim jadvalga emas, **interfeys protseduralariga** murojaat qiladi | [V: S31] |
| Bo'lim identifikatori 32 belgili hex (GUID) | [V: S32 skrinshoti] |
| Ma'lumotni bir necha tilda takrorlash | [V: S16, S33] |
| Markaz ↔ masofaviy baza replikatsiyasi | [V: S34] |

**To'liq jadval sxemasi ochiq emas [U].** Quyidagi ERD bizning konseptual modelimiz.

### Analyzer Manager bilan DB shartnomasi [V: S32]

Qo'llanmadagi skrinshotda LIS bilan aloqa quyidagi protseduralar orqali sozlangani ko'rinadi:

| Vazifa | Protsedura | Kirish → chiqish |
|---|---|---|
| Vazifani olish | `AM_GET_TASK_FOR_BARCODE` | shtrix-kod → ko'rsatkich, material, suyultirish |
| Natija yozuvini topish | `AM_GET_RESULT_ID_RECORD` | shtrix-kod + ko'rsatkich → ID |
| Natijani yozish | `AM_UPDATE_RESULT_BY_ID` | ID, qiymat, me'yordan tashqari belgisi, raqam, qurilma |
| Yangi o'lchov | `APPLY_NEW_MEASURE_FOR_DT` | ID |
| Grafik yozuvini topish | `AM_GET_GRAPHIC_RESULT_ID_RECORD` | shtrix-kod, ko'rsatkich → ID, bo'lim |
| Grafikni yozish | `AM_UPDATE_GRAPHIC_RESULT_BY_ID` | ID, fayl tanasi, nom, qurilma |

**Me'moriy ahamiyati:** AM LIS ichki sxemasini bilmaydi. Shu sababli u begona LIS bilan ham ishlaydi. Yangi tizimda bu shartnomani SQL emas, **versiyalangan API** qilish kerak [P].

### GUID nega muhim [I]
Hex GUID kalitlar bir necha bazada mustaqil yozuv yaratishga imkon beradi, ya'ni replikatsiya konfliktini kamaytiradi. Biz uchun: **UUIDv7** (tartiblangan) [P].

## 2. TerraLab obyektlarining tiklangan modeli

Qo'llanmalardagi formalardan yig'ilgan maydonlar (jadval nomlari shartli):

| Obyekt | Ko'ringan maydonlar | Dalil |
|---|---|---|
| Bemor | F.I.Sh., jins, tug'ilgan sana, aloqa, individual chegirma, karta, narx turi | [V: S33] |
| Agent (shifokor) | F.I.Sh., tashkilot, bonus turi va qiymati | [V: S33] |
| Tashkilot | nom, aloqa, narx turi, bonus turi, logotip, tashqi probirka belgisi, agentlar ro'yxati | [V: S33] |
| Xodim | F.I.Sh., lavozim, aloqa, elektron imzo | [V: S33] |
| Bo'lim | nom, 4 belgi (qabulxona, moliya, ombor, laboratoriya), GIS kodi, tashkilot, shahar, manzil, **hisobdan chiqarish bo'limi**, narx turi, material yetkazish vaqti (soat), standart e-mail, qo'shimcha raqam prefiksi/hisoblagichi/nolga tushirish davri | [V: S33] |
| Nomenklatura (umumiy) | nom, kod, birlik, minimal qoldiq, xizmat/sotuvda/manipulyatsiya belgilari, hisob narxi, sotish narxi, soliq guruhi, tannarx, tartib | [V: S33] |
| Nomenklatura (laboratoriya) | bajaruvchi bo'lim, bajaruvchi tashkilot, probirka, blank, metodika, manipulyatsiya, minimal hajm, biomaterial, bajarish kunlari, oxirgi olish vaqti, faqat ish kunlari | [V: S33] |
| Me'yor turi | nom + har mezon uchun "hisobga olish" bayrog'i: jins, yosh (dan/gacha), tashxis, sikl fazasi, homiladorlik haftasi | [V: S33] |
| Parametr | nom, qisqa nom (analizator va formula kodi), birlik, tartib, quyi/yuqori chegara, quyi/yuqori **kritik**, me'yor matni, spravochnik kodi, GIS kodi, suyultirish, mediana jadvali, standart qiymat, **2-daraja** ko'rsatkichlar | [V: S33] |
| Buyurtma | bemor, sana, raqam, agent, to'lovchi, shartnoma, bo'lim, menejer, izoh, fiskal belgisi, tashxis | [V: S33] |
| Buyurtma qatori | test, birlik, soni, bazaviy narx, narx, summa, reja sanasi, bajarilgan sana, rang, shoshilinch, bekor qilingan, tashqi probirka | [V: S22a, S33] |
| Run | sana, raqam, bo'lim, tarkib | [V: S33] |
| Natija | qiymat (matn), qiymat (son), tavsif, me'yor matni, me'yordan tashqari, sana, bajaruvchi, nazoratchi, metodika, tarix | [V: S33] |
| QC kartasi | sana, faol, test, metodika, analit, birlik, 3 darajagacha nazorat materiali, grafik turi | [V: S33] |
| Nazorat materiali | nom, lot, chegaralar, attestatlangan qiymat, yaroqlilik | [V: S33] |
| Hujjatlar | kirim, ko'chirish, hisobdan chiqarish, inventarizatsiya, kassa | [V: S33] |

> **Nozik topilma:** natija **ikki maydonda** saqlanadi: matn va son ("Результат" va "Результат число") [V: S33]. Bu `<0.01`, `1:80`, "виявлено" kabi qiymatlarni statistikaga yaroqli son bilan birga saqlashning to'g'ri usuli.

## 3. Konseptual ERD [P]

To'liq fayl: [`diagrams/database_erd.mmd`](diagrams/database_erd.mmd). Quyida yadro qismi:

```mermaid
erDiagram
  ORGANIZATION ||--o{ BRANCH : "ega"
  BRANCH ||--o{ DEPARTMENT : "tarkibi"
  PATIENT ||--o{ LAB_ORDER : "beradi"
  DOCTOR ||--o{ LAB_ORDER : "yo'naltiradi"
  LAB_ORDER ||--|{ ORDER_ITEM : "qatorlar"
  TEST ||--o{ ORDER_ITEM : "buyurtiladi"
  TEST_PACKAGE ||--|{ TEST_PACKAGE_ITEM : "tarkib"
  LAB_ORDER ||--o{ SAMPLE : "namunalar"
  SAMPLE ||--o{ SAMPLE_EVENT : "tarix"
  SAMPLE ||--o{ SAMPLE : "alikvot"
  ORDER_ITEM ||--o{ RESULT : "natija"
  RESULT ||--|{ RESULT_VALUE : "parametr qiymati"
  TEST ||--|{ PARAMETER : "ko'rsatkichlar"
  PARAMETER ||--o{ REFERENCE_RANGE : "me'yorlar"
  RESULT ||--o{ RESULT_VALIDATION : "tasdiqlar"
  ANALYZER ||--o{ ANALYSIS_RUN : "ishlaydi"
  ANALYSIS_RUN ||--o{ RESULT : "hosil qiladi"
```

## 4. Entitylar tahlili

Ustunlar: **TerraLab'dagi izi** (dalil) va **bizdagi asosiy maydonlar** [P].

| Entity | TerraLab'dagi izi | Asosiy maydonlar [P] | Bog'lanishlar |
|---|---|---|---|
| Patient | Клієнти [V] | mrn, name, sex, birth_date, phones, national_id(shifrlangan) | 1:N Order |
| Doctor | Агенти [V] | name, organization_id, specialty, commission_scheme_id | N:1 Organization |
| Organization | Організації [V] | type[], price_list_id, credit_limit, balance | 1:N Doctor, Order |
| Branch | Alohida obyekt emas, bo'lim orqali [I] | code, city, timezone, legal_entity_id | 1:N Department |
| Department | Підрозділи [V] | roles[reception, lab, stock, cash], write_off_department_id | N:1 Branch |
| User | Користувачі [V] | login, employee_id, locale, mfa | N:M Role |
| Role | Групи користувачів [V] | name, flags | N:M Permission |
| Permission | 70+ huquq [V: S01] | resource, action, scope | |
| Order | Замовлення клієнтів [V] | number, patient_id, doctor_id, payer_id, priority, status, clinical_context | 1:N OrderItem |
| OrderItem | Деталізація [V] | test_version_id, parent_item_id, price, due_at, urgent, canceled_at | 1:N Result |
| Test | Номенклатура (послуга) [V] | code, loinc, specimen_type_id, container_id, min_volume, department_id | 1:N Parameter |
| TestCategory | Kategoriya daraxti [V] | parent_id, code, sort | |
| TestPackage | Калькуляція [V] | code, price, items | N:M Test |
| Sample | Probirka (Ш/К) [V] | barcode, parent_id, container_id, status, collected_at, received_at | 1:N SampleEvent |
| SampleType | Біоматеріал + Типи пробірок [V] | **ikkiga ajrating:** specimen_type va container_type(color, volume, stock_item_id) | |
| SampleEvent | Alohida sanalar [V]; to'liq jurnal "har harakat" [V: S01] | sample_id, type, at, by, location | append-only |
| Analyzer | AM Hardwares [V] | model_id, serial, department_id, driver, status | 1:N Connection |
| AnalyzerConnection | COM/TCP sozlamalari [V] | transport, port, baud, framing, timers, secret_ref | |
| AnalysisRun | Постановка [V] | number, department_id, analyzer_id, position map | N:M Sample |
| Result | Заповнення результатів [V] | order_item_id, attempt, status, method_id, performed_by | 1:N ResultValue |
| ResultParameter | Параметри [V] | value_text, value_num, comparator, unit_id, flag, range_snapshot | N:1 Parameter |
| ReferenceRange | Тип норми + Параметри норми [V] | sex, age_days_min/max, preg_week_min/max, phase, diagnosis_id, low, high, crit_low, crit_high, text, valid_from/to | |
| ResultValidation | Попередньо/Виконано [V] | level, by, at, decision, rule_id, comment | append-only |
| QualityControl | Контрольні карти [V] | qc_chart(target, sd, rules), qc_result(value, z, violations) | N:1 QCLot |
| Reagent | Nomenklatura tovari [V] | item_id, lot, expiry, opened_at, on_board_until | |
| Inventory | Hujjatlar [V] | stock_document, stock_movement (ledger) | |
| Payment | Каса, Типи оплати [V] | order_id, method, amount, fiscal_receipt | |
| Invoice | Рахунки, акти [V: S16] | payer_id, period, lines, status | |
| Report | Бланки [V] | order_id, template_version_id, version, file_id, amended | |
| AuditLog | Jurnal [V: S01] | actor, action, entity, before, after, ip, at | append-only, hash zanjiri |

## 5. Muhim loyihalash qoidalari [P]

1. **Snapshot.** Me'yor, birlik, metodika, narx va test nomi natija/buyurtma qatoriga nusxalanadi. TerraLab'da "Оновити норми" alohida qo'lda amal [V: S33], bu snapshot yondashuvini bildiradi [I].
2. **O'chirish yo'q.** Bekor qilish holat bilan; klinik yozuvga `DELETE` berilmaydi.
3. **Hodisa jurnali.** `sample_event`, `result_validation`, `audit_log` faqat qo'shiladi.
4. **Natija urinishlari.** Har rerun yangi `attempt`; faqat bittasi `is_current`.
5. **Ledger.** Ombor va pul qoldig'i yig'indidan hisoblanadi, tahrir qilinmaydi.
6. **Vaqt.** `timestamptz`, filial vaqt mintaqasi alohida.
7. **Yosh.** Kunlarda saqlang; namuna olingan sana bo'yicha hisoblang. TerraLab eski versiyada yillar, yangisida chaqaloqlar uchun kunlar [V: S33, S01].
8. **Kodlar.** Test uchun LOINC, namuna uchun SNOMED CT (yoki HL7 0487), birlik uchun UCUM.
9. **Partition.** `result_value`, `sample_event`, `audit_log`, `instrument_message` oy bo'yicha.
10. **Tenant.** `tenant_id` + RLS yoki tenantga alohida sxema; qaror ochiq ([12](12_multibranch_architecture.md)).

## 6. Tranzaksiya chegaralari [P]

| Amal | Bitta tranzaksiyada | Outbox hodisasi |
|---|---|---|
| Buyurtma | order, items, samples, price snapshot | `order.created` |
| Qabul | sample status, event | `sample.received` |
| Import | raw message, result, values, flag | `result.imported` |
| Tasdiq | validation, status, reagent sarfi | `result.approved` |
| Nashr | report versiyasi, delivery jobs | `report.published` |

**Eslatma:** TerraLab omborni real vaqtda emas, **inventarizatsiya hisoboti shakllanganda** yakuniy hisobdan chiqaradi ([14](14_inventory_finance.md)). Biz sarfni darhol ledger'ga yozib, davriy solishtirishni saqlashni taklif qilamiz.
