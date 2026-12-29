# 09. Frontend va foydalanuvchi tajribasi

> Faqat rasmiy skrinshot, video kadr yoki qo'llanmadagi rasmda **ko'ringan** narsalar `[V]`. Skrinshotlar repoga ko'chirilmagan (mualliflik huquqi va bemor ma'lumoti sababli).

## 1. To'rtta turli interfeys

| Interfeys | Texnologiya | Ko'rilgan davr | Dalil |
|---|---|---|---|
| **LIS TerraLab** (`Terra.exe`) | Windows desktop, MDI | 2016, 2019, 2020 | [V: S22a–c, S33] |
| **TerraLab Pro** | Veb + mobil | 2024 sanali maketlar | [V: S03] |
| **miniLIS Cloud** | Veb SPA | 2015 | [V: S22f] |
| **Analyzer Manager** | Windows tray + dialoglar | 2019 | [V: S32] |

Joriy saytdagi Quality Control va Microbiology fotosuratlarida monitorda brauzer interfeysi tasvirlangan (qizil yon panel). Ular **reklama illyustratsiyasi**, haqiqiy ekran isboti emas [I]. LIS'ning 2021 dan keyingi interfeysi ko'rilmadi [U].

## 2. LIS TerraLab desktop

### Qobiq [V]
- Yuqori menyu: **Журнали · Лабораторія · Довідники · Звіти · Сервіс · ?**
- Ikki qatorli ikonka paneli, 2016 yilda ~55 ta, 2020 da qisqartirilgan bitta qator.
- MDI oynalar; foydalanuvchi skin, shrift, til, ustunlarni sozlaydi [V: S01].
- Pastda status satri: ulanish manzili va foydalanuvchi.
- Bosh ekran (2016): 10 kunlik tushum va mijoz dinamikasi, bo'limlar bo'yicha sotuv (30 kun / bugun), bajarilgan xizmatlar.

### Takrorlanuvchi naqsh: "jurnal" oynasi [V: S22a, S33]
```text
┌ Filtr qatori: Дата з | по | Підрозділ | Номер | [Пошук] [Видалити] ┐
├ Amallar paneli: + nusxa tahrir o'chirish yangilash | filtr | ustun | Excel | chop | avtochop | ...
├ Master jadval (hujjatlar)
├ Amallar paneli (detal)
├ Detal jadval (tanlangan hujjat qatorlari)
└ Pastda qatorlar soni
```
Deyarli barcha bo'limlar shu qolipda. O'rganish oson, lekin zich.

### Ekranlar tahlili

| Ekran | Holat | Ko'ringan elementlar | Dalil |
|---|---|---|---|
| Login | Ko'rildi (qo'llanma) | login, parol | [V: S33] |
| Dashboard | Ko'rildi | 6 grafik; yangi versiyada [U] | [V: S22b] |
| Bemorlar ro'yxati | Tavsif + rasm | qidiruv, jadval, forma | [V: S33] |
| Bemor profili | "Карта клієнта" | aloqa, chegirma; tibbiy tarix tabi [U] | [V: S33] |
| Buyurtmalar jurnali | **To'liq ko'rildi** | Дата, Номер, Клієнт, Підрозділ, Менеджер, Агент, Організація, Терміново, Стать | [V: S22a] |
| Buyurtma detali | **To'liq ko'rildi** | Аналіз, birlik, soni, narx, summa, reja sanasi, bajarilgan sana, shoshilinch, bekor qilingan, **rang (probirka qopqog'i)**, tashqi probirka, kasallik sanasi | [V: S22a] |
| Buyurtma formasi | Ko'rildi | "Загальні" / "Лабораторія" tablari, detal, to'lov zonasi (summa, to'langan, saldo) | [V: S33] |
| Manipulyatsiya | Ko'rildi | katta raqam maydoni, 4 katta tugma, manipulyatsiyalar, probirkalar (rang, hajm, soni), testlar | [V: S33] |
| Yorliq chop etish | **To'liq ko'rildi** | preview, 4 ustun, har probirkadan 2 nusxa | [V: S22a] |
| Qayta yorliqlash | Ko'rildi | skaner maydoni, natijaviy qatorlar | [V: S33] |
| Ish ro'yxati (Постановки) | Tavsif + rasm | master/detal | [V: S33] |
| Natija kiritish | **Ko'rildi** | 8 filtr, ~25 amal tugmasi, yuqorida testlar, pastda ko'rsatkichlar | [V: S33] |
| Validatsiya | Tavsif | "Валідація результатів" → "Валідувати бланк" | [V: S35] |
| Natijalar | Ko'rildi | blank bo'yicha guruh, `(5/5) Виконано`, holat rangi | [V: S33] |
| QC | Ko'rildi | grafik chapda, o'lchovlar o'ngda, N, X, SD, CV, B | [V: S33] |
| Ombor | Rasmlar bilan | hujjat jurnallari, "Провести документ" | [V: S33] |
| Moliya | Rasmlar bilan | kassa, to'lov, narxlar, bonus | [V: S33] |
| Foydalanuvchilar/guruhlar | **Ko'rildi** | bo'lim × Ko'rish/Qo'shish/O'zgartirish/O'chirish matritsasi | [V: S33] |
| Filial boshqaruvi | Alohida ekran topilmadi | "Підрозділи" orqali | [V: S33], [U] |
| Hisobotlar bazasi | Tavsif + rasm | dizayner tugmasi | [V: S33] |
| Namuna kuzatuvi (tracking) | Funksiya bor, ekran ko'rilmadi | | [V: S01], [U] |
| Analizator dashboard | Faqat AM Task Manager | qurilma, holat, PID | [V: S32] |

### Rang semantikasi [V: S33]
Yashil: buyurtma to'liq bajarilgan; och yashil: qisman; oq: bajarilmagan (sozlanadi). Test qatoridagi rang esa **probirka qopqog'i** rangini bildiradi. Bitta jadvalda ikki xil ma'noli rang chalkashtirishi mumkin [I].

### Klaviatura [V: S33, S35, S21]
Bo'sh joy: belgilash; F2: spravochnikdan qidirish; F6: tarjima (miniLIS'da ommaviy belgilash); Ctrl+A / Ctrl+D: hammasini belgilash / bekor qilish; Ctrl+P: chop.

## 3. TerraLab Pro (veb) [V: S03, maketlar]

- **Qobiq:** tor qizil ikonkali yon panel, oq ishchi maydon, yumaloq burchakli kartalar, ko'p bo'sh joy.
- **Buyurtma sahifasi:** raqam, holat menyusi ("New"), "Print", "Synchronization" (LIS bilan), bemor satri, qabulxona bo'limi, "Self-referral". Tablar: Services, Planning visits (ogohlantirish belgisi bilan), Analysis, Samples, Clinical data, Recommended services, Results. Jadval: kod, xizmat, jami/to'langan, chegirma, yo'llanma turi, yo'llagan tashkilot. Tugmalar: Payment, Add discount.
- **Doctor's visits:** yuqorida kabinetlar bo'yicha vaqt chizig'i (15 daqiqa), pastda **kanban**: Scheduled, Walk-in, Awaiting, In progress, Performed. Kartada holat ikonkalari; kechikkan vaqt qizil.
- **Mobil:** login (e-mail, parol, til), mijoz kartasi (Personal data, Guardianship...), buyurtmalar ro'yxati, to'lov holati oynasi.
- Tab nomlarining bir qismi perspektivali past aniqlikdagi rasmdan o'qilgan, kichik xato ehtimoli bor.

**Kuzatuv:** Pro shifokor ko'rigi, UZI kabi **laboratoriya bo'lmagan** xizmatlarni ham qamrab oladi (konsultatsiya qatori ko'rinadi). Ya'ni mahsulot "laboratoriya front-deski"dan kichik klinika CRM'iga kengaymoqda [I].

## 4. miniLIS Cloud (2015) [V: S22f]
Ko'k yuqori panel, chapda hisoblagichli ikonkalar, uch katta doira tugma (buyurtma, laboratoriya jarayoni, QC), davr bo'yicha KPI kartalar. Buyurtma: tahrir → chop → natija tablari. Marshrutlar: `/#/dashboard`, `/#/orders/view/{id}`, `/#/labprocess/view/{id}`, `/#/qualitycontrol/editor`. Bu tajriba saytda davom ettirilmagan; bulut ilovasi 2026-12 da ishlamaydi (404) [V].

## 5. UX kuchli va zaif tomonlari [I]

| Kuchli | Zaif |
|---|---|
| Bir xil "jurnal" qolipi, skanerga mos | Belgisiz ikonkalar ko'p, o'rganish qiyin |
| Klaviatura bilan tez ishlash | Mobil/planshet yo'q (desktop yadro) |
| Bitta buyurtmadan boshqa bo'limlarga tez o'tish | Bir oynada ~25 amal |
| Foydalanuvchi o'zi ustunlarni tanlaydi | Rangning ikki xil ma'nosi |
| Qayta yorliqlash va manipulyatsiya ekranlari sodda | Xatolik va holat matni kam |

## 6. Yangi loyiha uchun ekranlar xaritasi [P]

> Vizual dizaynni ko'chirmang; quyidagi tuzilma vazifalardan kelib chiqqan.

| Rol | Bosh ekran | Eng ko'p bajariladigan ish |
|---|---|---|
| Registrator | Bugungi buyurtmalar + "Yangi buyurtma" | ≤60 s da buyurtma, to'lov, yorliq |
| Hamshira | Navbat + skaner maydoni | Skaner → probirkalar → tasdiq |
| Qabul | Jo'natma skaneri, kutilgan/keldi | Ommaviy qabul, rad etish |
| Laborant | Bo'lim ish ro'yxati | Klaviatura bilan natija kiritish |
| Validator | Istisnolar navbati | Faqat e'tibor talab qiladigan natijalar |
| Sifat menejeri | QC holati (qizil/sariq/yashil) | Buzilish → sabab → harakat |
| Mudir | KPI: TAT, rad ulushi, yuklama, tushum | Kechikkanlarni ko'rish |
| Administrator | Katalog, foydalanuvchi, integratsiya salomatligi | |

**Tamoyillar:** skaner har sahifada ishlaydi; rang hech qachon yagona signal emas (belgi + matn); jadval virtualizatsiyasi; saqlangan filtrlar; har o'zgarishda "kim/qachon"; o'zbek (lotin/kirill), rus, ingliz; brauzerda yorliq chop etish uchun lokal agent; WCAG 2.2 AA.
