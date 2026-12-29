# 03. Laboratoriya biznes jarayonlari

Har bir jarayon bir xil sakkiz maydon bilan berilgan. TerraLab xatti-harakati `[V]/[C]/[I]`, "DB o'zgarishi" qatorlari esa **konseptual** (bizning modelimiz, [P]), chunki TerraLab jadval nomlari ochiq emas.

## Umumiy yo'l

```mermaid
flowchart LR
  A[Buyurtma] --> B[To'lov yoki kafil]
  B --> C[Yorliq]
  C --> D[Namuna olish]
  D --> E[Tashish]
  E --> F[Qabul va saralash]
  F -->|yaroqsiz| X[Rad etish va qayta olish]
  X --> D
  F --> G[Alikvot, qayta yorliqlash]
  G --> H[Постановка: ish ro'yxati]
  H --> I[Analizator / qo'lda / tashqi lab]
  I --> J[Texnik validatsiya]
  J -->|shubhali| K[Qayta o'lchash]
  K --> I
  J --> L[Klinik validatsiya]
  L --> M[Blank va PDF]
  M --> N[Yetkazish: 9 kanal]
  F --> S[Saqlash va utilizatsiya]
```

**Asosiy TerraLab tushunchalari** [V: S33]

| Ukraincha atama | Ma'nosi | Domen ekvivalenti |
|---|---|---|
| Клієнт | Bemor (mijoz) | Patient |
| Агент | Yo'naltiruvchi shifokor yoki vositachi (bonus oladi) | Referring doctor |
| Організація | Buyurtmachi, to'lovchi, tashqi laboratoriya yoki yetkazib beruvchi | Organization |
| Підрозділ | Hisob birligi; belgilar bilan qabulxona/laboratoriya/ombor/moliya bo'ladi | Department |
| Номенклатура | Yagona katalog: test, manipulyatsiya, tovar | Catalog item |
| Калькуляція | Paket tarkibi va sarf me'yori | Bill of materials |
| Постановка | Birga bajariladigan namunalar guruhi (run) | Analysis run / worklist |
| Перемаркування | Birlamchi probirkadan ikkilamchi probirkalar ajratish | Aliquoting / relabeling |
| СІТО | Shoshilinch, ustama narx bilan | STAT |
| ФНПД | Tekshiruvni o'tkazib bo'lmaslik omili | Rejection reason |
| Дефектура | Preanalitik xato turi | Nonconformity type |
| Попередньо виконано / Виконано | Dastlabki / yakuniy bajarilgan | Technically / finally validated |

---

## A. Buyurtma va katalog

### 1. Patient registration
- **Boshlanish:** bemor murojaati, call-markaz, veb-buyurtma yoki MIS yo'llanmasi.
- **Ishtirokchilar:** registrator; bemorning o'zi (portal/ilova).
- **Ketma-ketlik:** qidirish → topilsa tanlash → bo'lmasa yangi karta (F.I.Sh., jins, tug'ilgan sana, aloqa, individual chegirma) [V: S33].
- **Tizim avtomatik:** familiya + telefon bo'yicha dublikat qidiradi va mavjud kartani taklif qiladi (COVID moduli) [V: S35]; yoshni hisoblaydi [V: S35].
- **Foydalanuvchi:** tasdiqlaydi yoki yangi karta ochadi, kerak bo'lsa lotin yozuvini kiritadi [V: S35].
- **DB [P]:** `patient`, `patient_identifier`, `patient_consent` INSERT.
- **Xatolar:** dublikat, noto'g'ri tug'ilgan sana (me'yor buziladi), aloqa ma'lumoti yo'q.
- **Yakun:** faol bemor kartasi.

### 2. Patient identification
- **Boshlanish:** qabul, namuna olish yoki natija berish payti.
- **Ishtirokchilar:** registrator, hamshira.
- **Ketma-ketlik:** karta skaneri yoki buyurtma raqami → ism + ikkinchi identifikator solishtirish.
- **Tizim avtomatik:** chegirma kartasi yoki shtrix-kod bo'yicha topish [V: S33]; eHealth yo'llanmasidagi bemorni lokal karta bilan moslash [V: S09, S41].
- **Foydalanuvchi:** og'zaki tasdiq oladi (ISO 15189 7.2.4 mohiyati; laboratoriya SOP'i).
- **DB [P]:** `identification_event` (kim, qachon, qaysi usul).
- **Xatolar:** WBIT (boshqa odam qoni probirkada), egizaklar, bir xil ism.
- **Yakun:** shaxs ↔ buyurtma bog'langan. TerraLab'da majburiy ikki identifikator nazorati bor-yo'qligi [U].

### 3. Order creation
- **Boshlanish:** identifikatsiyalangan bemor.
- **Ishtirokchilar:** registrator, shifokor (portal), MIS (API), TerraLab Pro foydalanuvchisi.
- **Ketma-ketlik:** "shapka" (bemor, agent, to'lovchi tashkilot, bo'lim, shartnoma, izoh) → "Laboratoriya" yorlig'i (tashxis va me'yorga ta'sir qiluvchi ma'lumot) → testlar (bittalab, ommaviy yoki qisqa kod bilan) → chegirma → to'lov [V: S33].
- **Tizim avtomatik:** raqam (numerator), sana, bo'lim, menejer; har pozitsiya uchun **rejadagi tayyor bo'lish sanasi**; narx; paketni tarkibiy testlarga yoyish [V: S33, S22a].
- **Foydalanuvchi:** "Терміново" (СІТО) va "Скасована позиція" belgilarini qo'yadi [V: S33].
- **DB [P]:** `order`, `order_item` (paket sarlavhasi + bolalar), `order_event`.
- **Xatolar:** mavjud shtrix-kod raqami takrorlansa ogohlantirish [V: S35]; bir-birini istisno qiluvchi testlar (PCR va IFA birga bo'lmaydi, COVID formasi) [V: S35].
- **Yakun:** ro'yxatdan o'tgan, to'lov holati ma'lum buyurtma.

### 4. Test catalog management
- **Boshlanish:** yangi xizmat, metodika yoki narx o'zgarishi.
- **Ishtirokchilar:** administrator, laboratoriya mudiri.
- **Ketma-ketlik:** kategoriya daraxti → pozitsiya: umumiy (nom, kod, narx, soliq guruhi, tartib, tannarx) → laboratoriya (bajaruvchi bo'lim/tashkilot, probirka, blank, metodika, manipulyatsiya, minimal hajm, biomaterial, bajarish kunlari) → me'yor turlari → parametrlar → ikkinchi daraja [V: S33].
- **Tizim avtomatik:** 2-til tarjimalarini saqlash [V: S33]; tannarxni kalkulyatsiyadan hisoblash [V: S01, S33].
- **DB [P]:** `test`, `test_version`, `parameter`, `reference_range`, `test_method`.
- **Xatolar:** blank ko'rsatilmasa natija berishda chiqmaydi [V: S33]; me'yor o'zgarganda eski buyurtma buzilishi mumkin (shuning uchun versiyalash kerak [P]).
- **Yakun:** sotuvda (`У продажу`) turgan faol pozitsiya.

### 5. Test packages
- **Boshlanish:** marketing yoki klinik panel ehtiyoji.
- **Ketma-ketlik:** pozitsiya yaratish → "Калькуляція"da tarkibiy xizmat va tovarlarni qo'shish [V: S33].
- **Tizim avtomatik:** buyurtmada paket narxi bir qatorda, tarkibiy testlar **0 narx** bilan alohida qator bo'lib tushadi, har birining o'z probirka rangi va muddati bor [V: S22a].
- **DB [P]:** `test_package`, `test_package_item`; `order_item.parent_item_id`.
- **Xatolar:** ikki paketda bir xil test (S22a kadrida aynan shunday holat ko'rinadi: TTG ikki paketda alohida qator) → dublikatni aniqlash kerak [P].
- **Yakun:** paket sotuvda.

## B. Namuna

### 6. Sample registration
- **Boshlanish:** buyurtma saqlandi yoki tashqi namuna keldi.
- **Tizim avtomatik:** test talablari bo'yicha probirka turi, soni, minimal hajm [V: S01, S33].
- **Foydalanuvchi:** kerak bo'lsa probirka kodini almashtiradi; tashqi klientniki bo'lsa "Зовнішня пробірка" [V: S33].
- **DB [P]:** `sample` (status=`EXPECTED`), `sample_test`.
- **Xatolar:** hajm yetishmasligi.
- **Yakun:** kutilayotgan probirkalar ro'yxati.

### 7. Barcode generation
- **Boshlanish:** probirkalar aniqlandi yoki yorliqlar oldindan zaxiralanadi.
- **Tizim avtomatik:** raqam numeratordan; EAN-13/EAN-8 numeratorlari alohida [V: S33]; miniLIS'da Codabar, Code 39, Code 128, Interleaved 2 of 5 [V: S20/terralab.ge skrinshoti]. Yorliqda: sana-vaqt, ism, probirka turi, biomaterial, bo'lim qisqartmasi, buyurtma raqami, foydalanuvchi [V: S22a].
- **Foydalanuvchi:** chop etadi; pandemiyada har raqamdan uch nusxa oldindan chop etilgan (1 yo'llanma + 2 paket) [V: S11, S35].
- **Jihoz:** 40×25 mm (ba'zan 30×20) yorliq, Zebra/Gprinter/Unisystem printerlar [V: S30].
- **DB [P]:** `barcode_sequence`, `label_print_event`.
- **Xatolar:** takror raqam, printer o'chgan.
- **Yakun:** noyob identifikatorli yorliq.

### 8. Sample collection
- **Boshlanish:** bemor manipulyatsiya xonasida.
- **Ishtirokchilar:** hamshira.
- **Ketma-ketlik:** buyurtma raqami yoki probirka skaneri → ekranda manipulyatsiyalar, probirka turi/rangi/hajmi/soni, testlar → olish → "Відмітити маніпуляцію" [V: S33].
- **Tizim avtomatik:** sana-vaqt; qisman bajarishni belgilash [V: S33]; masofaviy bo'lim kodi bo'yicha filtr [V: S33 sozlamasi].
- **DB [P]:** `sample.status=COLLECTED`, `collected_at/by`, `sample_event`.
- **Xatolar:** olinmadi, bemor tayyorlanmagan, probirka turi boshqa.
- **Yakun:** olingan namuna.

### 9. Sample transportation
- **Boshlanish:** punktda namunalar to'plandi.
- **Tizim avtomatik:** jo'natma shtrix-kodi, kutilgan/qabul qilingan sanog'i [V: S01]; bo'lim uchun yetkazish vaqti (soat) TAT hisobiga kiradi [V: S33]; logistika vaqti statistikasi [V: S16].
- **Foydalanuvchi:** jo'natmani yopadi, kuryerga beradi.
- **DB [P]:** `shipment`, `shipment_item`, `shipment_event` (harorat ixtiyoriy).
- **Xatolar:** yo'qolgan probirka, harorat buzilishi. Harorat datchigi integratsiyasi [U].
- **Yakun:** yetib kelgan jo'natma.

### 10. Sample reception
- **Boshlanish:** laboratoriyaga kelish.
- **Tizim avtomatik:** qabul vaqti va bo'lim (ish joyi)ga kelish vaqti alohida qayd etiladi [V: S16]; saralash yo'nalishi va shtativ pozitsiyasi [V: S01, S16].
- **Foydalanuvchi:** skanerlaydi, ko'rikdan o'tkazadi.
- **DB [P]:** `sample.status=RECEIVED`, `received_at/by`.
- **Xatolar:** reyestrda yo'q namuna, ortiqcha yoki yetishmagan probirka.
- **Yakun:** qabul qilingan namuna.

### 11. Sample rejection
- **Boshlanish:** gemoliz, quyqa (clot), lipemiya, kam hajm, yorliq xatosi.
- **Ketma-ketlik:** test(lar)ga **ФНПД** (sabab) biriktirish → ixtiyoriy ravishda preanalitik xatolar jurnaliga yozish (xodim, xato, bo'lim, vaqt, matn, yechim) [V: S33].
- **Tizim avtomatik:** har bir sababning **xatti-harakat bayroqlari** bor: narxni bekor qilish, testni ishda qoldirish, materialni hisobdan chiqarish, bemorga SMS [V: S33].
- **DB [P]:** `sample.status=REJECTED`, `rejection_reason_id`, `nonconformity`.
- **Xatolar:** qisman yaroqsizlik (kaliy uchun yaroqsiz, boshqasi uchun yaroqli) → rad etish **test darajasida** bo'lishi kerak.
- **Yakun:** rad etilgan pozitsiya, qayta olish so'rovi.

> **Loyiha uchun qimmatli g'oya:** sabablar katalogi oddiy matn emas, siyosat (policy) obyektidir.

### 12. Sample processing
- **Boshlanish:** bir probirka bir necha bo'limga kerak.
- **Ketma-ketlik:** birlamchi shtrix-kod skaneri → tizim ikkilamchi probirkalar sonini bo'limlar soniga qarab aniqlaydi → yorliqlar chop etiladi [V: S33].
- **Muhim nozik jihat:** eski versiyada ikkilamchi probirkalar **birlamchi bilan bir xil** shtrix-kod oladi; ixtiyoriy qo'shimcha raqam (`Дод. номер`) bo'lim ichidagi tartib uchun [V: S33].
- **DB [P]:** `sample.parent_sample_id`, `aliquot_no`.
- **Xatolar:** hajm yetmasligi, noto'g'ri bo'lim.
- **Yakun:** bo'limlarga tarqatilgan alikvotlar.

## C. Analitika

### 13. Test assignment
- **Boshlanish:** namuna bo'limga keldi.
- **Ketma-ketlik:** Постановка yaratish (sana, raqam, bo'lim) → shtrix-kod skaneri yoki ro'yxatdan qo'shish → natija kiritishga o'tish [V: S33, S35].
- **Tizim avtomatik:** metodikani avtomatik tanlash, o'zgartirish imkoni bilan [V: S16]; ish ro'yxati chop etish [V: S16].
- **DB [P]:** `analysis_run`, `analysis_run_item(position)`.
- **Yakun:** ishga tayyor run.

### 14. Analyzer processing
Batafsil: [06](06_analyzer_integration.md).
- **Boshlanish:** probirka analizatorga qo'yildi.
- **Ikki rejim** [V: S32]: (a) **host-query** — analizator shtrix-kodni o'qib, AM orqali LIS'dan testlarni so'raydi; (b) **run rejimi** — operator run raqamini AM'ga beradi, AM butun ro'yxatni yuklaydi.
- **Tizim avtomatik:** boshlanish vaqti [V: S02].
- **DB [P]:** `instrument_message`, `worklist_download`.
- **Xatolar:** javob yo'q, noma'lum shtrix-kod, kod moslanmagan.
- **Yakun:** o'lchov bajarildi.

### 15. Manual result entry
- **Boshlanish:** qo'lda metodika.
- **Uch interfeys** [V: S33]: (1) jadvalda kiritish; (2) "Внесення результатів": test va ko'rsatkichni tanlab, faqat shtrix-kod skanerlab ketma-ket kiritish; (3) blank ko'rinishida to'ldirish. Bundan tashqari ommaviy qiymat berish [V: S33, S35].
- **Tizim avtomatik:** me'yordan chiqish belgisi, formula hisoblash, suyultirishga qayta hisob [V: S33]; mikroskopiyada leykotsit hisoblagichi (tugma bosish → foiz) [V: S01].
- **DB [P]:** `result`, `result_history`.
- **Xatolar:** noto'g'ri namuna, vergul/nuqta, birlik.
- **Yakun:** kiritilgan, validatsiya qilinmagan natija.

### 16. Automatic result import
- **Tizim avtomatik:** shtrix-kod + ko'rsatkich kodi bo'yicha yozuvni topadi, qiymat, bayroq, qurilma nomini yozadi; bayroqlar, grafik va gistogrammalar alohida [V: S32]. Har parametr tayyor bo'lishi bilan yuboriladi [V: S02].
- **DB [P]:** `instrument_message(raw)` → `result(source=INSTRUMENT)`.
- **Xatolar:** mos yozuv yo'q, kod moslanmagan, takroriy xabar.
- **Yakun:** import qilingan natija.

## D. Validatsiya

```mermaid
stateDiagram-v2
  [*] --> Kutilmoqda
  Kutilmoqda --> Kiritilgan: analizator yoki qo'lda
  Kiritilgan --> DastlabkiBajarilgan: texnik validatsiya
  Kiritilgan --> QaytaOlchash: Нове вимірювання
  DastlabkiBajarilgan --> QaytaOlchash
  QaytaOlchash --> Kiritilgan: eski qiymat tarixda
  DastlabkiBajarilgan --> Bajarilgan: klinik validatsiya
  Kiritilgan --> Bajarilgan: autovalidatsiya qoidasi
  Bajarilgan --> Berilgan: chop / yuborish
  Bajarilgan --> Kiritilgan: "Повторне відкриття аналізу" huquqi
  Kutilmoqda --> OtkazibBolmaydi: ФНПД
  Berilgan --> [*]
```

"DastlabkiBajarilgan", "Bajarilgan", qayta ochish huquqi va tarix [V: S33, S35]; o'tishlarning to'liq qoidalari [I].

### 17. Result validation (texnik)
- **Boshlanish:** natija kiritilgan.
- **Ishtirokchilar:** laborant.
- **Ketma-ketlik:** tekshirish → qayta o'lchash yoki "Попередньо виконано".
- **Tizim avtomatik:** xodim va vaqt [V: S33]; ayrim funksiyalar qiymat + bayroq + tasdiqni bir amalda bajaradi [V: S35].
- **Xatolar:** QC muvaffaqiyatsiz bo'lsa bloklash bor-yo'qligi [U].
- **Yakun:** texnik tasdiqlangan.

### 18. Clinical validation
- **Boshlanish:** texnik tasdiq.
- **Ishtirokchilar:** shifokor-laborant (alohida huquq) [V: S01].
- **Ketma-ketlik:** ro'yxat bo'yicha "Виконано" yoki "Валідація результатів" oynasida **butun blankni** tasdiqlash [V: S35].
- **Tizim avtomatik:** dinamik jadval va trend grafigi me'yor chegaralari bilan [V: S01].
- **Yakun:** berishga ruxsat etilgan natija.

### 19. Autoverification
- **Fakt:** "avtomatik ko'rib chiqish va chiqarish laboratoriya sozlagan qoidalar asosida" [V: S01]; global sozlamada "tahlilni avtomatik yopish" bor [V: S33].
- **Noma'lum:** qoida tili, delta-check, QC holati bilan bog'lanish [U].
- **Taklif [P]:** [07](07_result_engine.md) §9.

### 20. Critical result management
- **Fakt:** parametrda quyi/yuqori **kritik** chegaralar bor [V: S33]; alohida xabardor qilish jurnali: kimga, qachon [V: S01].
- **Ketma-ketlik:** kritik qiymat → xodimga ogohlantirish → shifokorga qo'ng'iroq → qayd (kim, kimga, qachon, qiymat, qiyinchilik) [V: S13 umumiy tavsif].
- **DB [P]:** `critical_notification`.
- **Xatolar:** bog'lanib bo'lmadi → eskalatsiya [P].

### 21. Result approval
- **Boshlanish:** klinik tasdiq.
- **Tizim avtomatik:** chiqarish vaqti, imzo rasmi (xodim kartasidagi elektron imzo) [V: S33]; eHealth hisobotida malakali elektron imzo (КЕП) [V: S09].
- **Qoida:** tasdiqlangan natijani "Результати аналізів" oynasida o'zgartirib bo'lmaydi [V: S33].
- **Yakun:** nashr etilgan (published) natija.

## E. Yetkazish va saqlash

### 22. Result delivery
- **Boshlanish:** blank to'liq yoki qisman tayyor.
- **Tizim avtomatik:** qoidalar bo'yicha 9 kanal: qog'oz, e-mail, SMS, Telegram, bemor portali, shifokor portali, mobil ilova, MIS, eHealth [V: S01]. **Cheklangan natijalar** (masalan, OIV) ommaviy avtomatik yuborishdan chiqariladi [V: S01].
- **DB [P]:** `delivery_job`, `delivery_attempt`.
- **Xatolar:** manzil xato, provayder ishlamaydi, balans tugadi (SMS balans ogohlantirishi bor [V: S33]).
- **Yakun:** yetkazilgan, ochilgani qayd etilgan.

### 23. PDF report generation
- **Ketma-ketlik:** testlar "Бланк результату" bo'yicha guruhlanadi → shablon → PDF/chop [V: S33].
- **Tizim avtomatik:** blanklarga taqsimlash, chop vaqti, ko'p til, tashkilot logotipi [V: S16, S33]; MIS'ga PDF **havolasi** beriladi, fayl alohida omborda [V: S31].
- **DB [P]:** `report(version, file_id, sha256)`.
- **Xatolar:** qisman tayyor blank, tuzatilgan natija → "amended" belgisi.

### 24. Sample storage
- **Tizim avtomatik:** muzlatkich → tokcha → shtativ → pozitsiya; skanerlab to'ldirish, keyingi bo'sh katakka o'tish [V: S01].
- **DB [P]:** `storage_location` daraxti, `sample_storage`.
- **Yakun:** manzilli namuna.

### 25. Sample disposal
- **Boshlanish:** muddat tugadi. Muddat test, probirka turi va harorat bo'yicha alohida qoida [V: S01].
- **Holatlar:** yaroqli, muddati o'tgan, olingan, bo'sh [V: S01].
- **DB [P]:** `sample.status=DISPOSED`, dalolatnoma.
- **Xatolar:** ochiq shikoyat yoki add-on kutilayotgan namuna → utilizatsiyani bloklash [P].

### 26. Repeated testing (rerun)
- **Boshlanish:** shubhali natija.
- **Ketma-ketlik:** "Нове вимірювання" → oldingi qiymatlar tarixga → yangi o'lchov, metodikani almashtirish mumkin [V: S16, S33].
- **Tizim avtomatik:** **har bir bajarish reagentni hisobdan chiqaradi** (tarixdagi bajarishlar soniga mutanosib) [V: S33].
- **DB [P]:** `result_history`, `reagent_consumption`.

### 27. Recollection management
- **Boshlanish:** rad etilgan namuna.
- **Fakt:** qayta olish asl buyurtmaga bog'lanadi [V: S01]; bemorga SMS [V: S16].
- **DB [P]:** `recollection_request(original_sample_id, reason, status)`.
- **Xatolar:** bemor kelmadi → muddat tugashi, pul qaytarish.

### 28. Laboratory quality control
Batafsil: [08](08_quality_control.md).
- **Boshlanish:** smena boshi, yangi lot, kalibratsiya yoki jadval.
- **Ketma-ketlik:** nazorat materiali → o'lchov → grafik → qoida → qabul/rad → sabab va harakat.
- **Fakt:** qabul/rad qarori **laboratoriya xodimida** qoladi [V: S05].

---

## Qo'shimcha jarayonlar

### Add-on (дозамовлення)
Mavjud namunaga test qo'shish. Ikki usul: LIS ichida "Перемаркувати дозамовлення" (yangi buyurtmani bir xil shtrix-kodga birlashtirish) [V: S33] yoki MIS API orqali. API'da qo'shish **mumkin emas**: ertasi kun boshlangan bo'lsa; test allaqachon bor bo'lsa; "yo'llanma" (hali buyurtma emas) holatida [V: S31].

### Autsorsing
Testda "Організація-виконавець" ko'rsatilsa, u avtomatik "Виконання аналізів організаціями" jurnaliga tushadi → qayta yorliqlash → jo'natilgan deb belgilash → natija → xarid summasi va hisob-kitob [V: S33].

### PCR ommaviy oqimi (COVID)
Oldindan yorliq → paketni qabul qilish → ro'yxatga olish **keyin** (shtrix-kod kalit) → run → "Прапорець" bilan faqat ijobiylarni belgilash, qolgani avtomatik "salbiy" → ikki bosqichli validatsiya → e-mail [V: S11, S35]. **Dars:** jarayon tartibi qat'iy bo'lmasligi kerak; namuna buyurtmadan oldin mavjud bo'la olishi zarur [P].

### Amalga oshirish (implementation)
Audit → loyiha hujjati → o'rnatish → o'qitish va analizator ulash → pilot → ishga tushirish; odatda 2–6 oy [V: S01]. Bitta analizator bir necha kunda [V: S02].

## Jarayon ↔ ISO 15189:2022 bandlari

| Jarayon | Band | Dalil |
|---|---|---|
| Buyurtma | 7.2.3 | [V: S01] |
| Namuna olish | 7.2.4 | [V: S01] |
| Tashish / qabul | 7.2.5 / 7.2.6 | [V: S01] |
| Saqlash | 7.2.7 | [V: S01] |
| Me'yorlar | 7.3.5 | [V: S01] |
| IQC / EQA | 7.3.7.2 / 7.3.7.3 | [V: S01] |
| Ko'rib chiqish va chiqarish | 7.4.1.2 | [V: S01] |
| Kritik natija | 7.4.1.3 | [V: S01] |
| Autoverifikatsiya | 7.4.1.5 | [V: S01] |
| Hisobot / tuzatish | 7.4.1.6 / 7.4.1.8 | [V: S01] |
| Nomuvofiqlik | 7.5 | [V: S01] |
| Ma'lumot boshqaruvi, uzilish rejasi | 7.6.2–7.6.5 | [V: S01] |

Vendor o'zi baholashicha tizim standart talablarining **taxminan 30%** ini bevosita qo'llaydi [V: S01, S05].
