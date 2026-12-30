# JohaLAB: funksiyalar holati

Solishtirish asosi: [TerraLab funksiyalar katalogi](../../docs/terralab_research/16_feature_catalog.md), 175 ta funksiya. Katalog ochiq manbalardan yig'ilgan, shuning uchun TerraLab'ning ichki, e'lon qilinmagan imkoniyatlari bu yerda yo'q.

**Bor** degani: funksiya kodda yozilgan va ishlaydi. Haqiqiy laboratoriyada, haqiqiy analizator va printerda hali hech biri sinalmagan (pastdagi «Nima sinalgan» bo'limiga qarang).

| Guruh | Bor | Qisman | Yo'q |
|---|--:|--:|--:|
| Yadro | 34 | 0 | 0 |
| Kengaytirilgan klinik imkoniyatlar | 25 | 2 | 0 |
| Tarmoq va biznes | 24 | 3 | 1 |
| Integratsiyalar | 10 | 7 | 6 |
| Avtomatlashtirish | 19 | 0 | 0 |
| Hisobot | 14 | 1 | 1 |
| Xavfsizlik | 10 | 0 | 3 |
| Boshqaruv | 8 | 3 | 4 |
| **Jami** | **144** | **16** | **15** |

## Yadro

| ID | Funksiya | Holat | Izoh |
|---|---|---|---|
| COR-001 | Buyurtma ro'yxatga olish | bor |  |
| COR-002 | Shoshilinch (СІТО) | bor |  |
| COR-003 | Add-on test | bor |  |
| COR-004 | Pozitsiyani bekor qilish | bor |  |
| COR-005 | Klinik kontekst | bor |  |
| COR-006 | Kvitansiya va yo'llanma blanki | bor | Chek (58 va 80 mm), bo'sh va to'ldirilgan yo'llanma, navbat taloni |
| COR-007 | Bemor kartasi | bor |  |
| COR-008 | Dublikat qidirish | bor |  |
| COR-009 | Test katalogi | bor |  |
| COR-010 | Paketlar (Калькуляція) | bor |  |
| COR-011 | Metodikalar | bor |  |
| COR-012 | Shtrix-kod yorliqlari | bor |  |
| COR-013 | Namuna olish ish joyi | bor |  |
| COR-014 | Qisman namuna olish | bor |  |
| COR-015 | Qabul vaqti | bor |  |
| COR-016 | Rad etish sabablari (ФНПД) | bor |  |
| COR-017 | Qayta olish | bor |  |
| COR-018 | Alikvotlash | bor |  |
| COR-019 | Bo'limlar bo'yicha saralash | bor |  |
| COR-020 | Qo'shimcha raqam | bor |  |
| COR-021 | Run (Постановка) | bor |  |
| COR-022 | Qo'lda ish ro'yxati | bor |  |
| COR-023 | Jadvalda kiritish | bor |  |
| COR-024 | Skaner bilan ketma-ket kiritish | bor |  |
| COR-025 | Blank ko'rinishida kiritish | bor | Natija yozilganda blank yonida jonli ko'rinadi |
| COR-026 | Ommaviy qiymat | bor |  |
| COR-027 | Tavsifiy natija va shablon | bor |  |
| COR-028 | Ikki darajali natija | bor | Izolyat va antibiotiklar |
| COR-029 | Natija spravochnigi | bor |  |
| COR-030 | Izoh va fayl biriktirish | bor |  |
| COR-031 | Qayta o'lchash | bor |  |
| COR-032 | Ko'p bosqichli validatsiya | bor |  |
| COR-033 | Blankni butunlay validatsiya qilish | bor |  |
| COR-034 | Namuna manzili | bor | Shtativ, katak, muddat |

## Kengaytirilgan klinik imkoniyatlar

| ID | Funksiya | Holat | Izoh |
|---|---|---|---|
| ADV-001 | Jins va yosh bo'yicha me'yor | bor |  |
| ADV-002 | Sikl fazasi, homiladorlik haftasi | bor |  |
| ADV-003 | Tashxis bo'yicha me'yor | bor |  |
| ADV-004 | Kritik chegaralar | bor |  |
| ADV-005 | Medianalar jadvali | bor | MoM, oraliq hafta hisoblanadi |
| ADV-006 | Kritik natija jurnali | bor |  |
| ADV-007 | Kumulyativ natija va trend | bor |  |
| ADV-008 | Leykotsit hisoblagich | bor |  |
| ADV-009 | Cheklangan natijalar | bor |  |
| ADV-010 | Tuzatish tarixi | bor |  |
| ADV-011 | Levey-Jennings | bor |  |
| ADV-012 | EWMA va Z-score | bor |  |
| ADV-013 | Kumulyativ, dublikat, kunlik o'rtacha | bor |  |
| ADV-014 | Westgard qoidalari | bor |  |
| ADV-015 | Westgard Sigma Rules, maxsus to'plam | bor |  |
| ADV-016 | Shewhart qoidalari | bor | 3-1s, 6x, 7T, 9x qoidalari |
| ADV-017 | Sigma, TEa, Bias, QGI, RMSD | bor |  |
| ADV-018 | O'lchov noaniqligi | bor |  |
| ADV-019 | Hodisa va servis jurnali | bor |  |
| ADV-020 | Ikki analizatorni solishtirish | bor |  |
| ADV-021 | Preanalitik xatolar jurnali | bor |  |
| ADV-022 | Izolyat va taksonomiya | bor |  |
| ADV-023 | S/I/R talqini | qisman | Hisoblash tayyor, lekin EUCAST/CLSI jadvali kiritilmagan. Ular litsenziyali, o'zingiz yuklaysiz |
| ADV-024 | Ekspert qoidalar | bor |  |
| ADV-025 | Rezistentlik belgilari | bor |  |
| ADV-026 | Lokal breakpoint va fayldan yangilash | qisman | Mahalliy jadval va fayldan yuklash bor, tayyor jadval yo'q |
| ADV-027 | Tashqi laboratoriya | bor |  |

## Tarmoq va biznes

| ID | Funksiya | Holat | Izoh |
|---|---|---|---|
| ENT-001 | Ko'p punktli tuzilma | bor |  |
| ENT-002 | Jo'natma shtrix-kodi | bor |  |
| ENT-003 | Replikatsiya | yo'q | Bitta markaziy server, nusxalanadigan bazalar yo'q |
| ENT-004 | Uzilishda ishlash | qisman | Analizator agenti uzilishda navbatga yozadi. Ishchi o'rin serversiz ishlamaydi |
| ENT-005 | Kontragentlardagi probirka balansi | bor |  |
| ENT-006 | Tashkilot, guruh, punkt narxi | bor |  |
| ENT-007 | Shifokor bonuslari | bor | Bonus turlari: xizmat turi, guruh yoki analiz bo'yicha foiz yoki so'm; ko'p shifokorga birdan beriladi |
| ENT-008 | Chegirma kartalari va dasturlari | bor |  |
| ENT-009 | Kassir ish joyi | bor |  |
| ENT-010 | Aralash to'lov, qaytim, qaytarish | bor |  |
| ENT-011 | Valyuta kursi | bor | To'lovda valyuta va kurs yoziladi |
| ENT-012 | Kassalararo ko'chirish, moddalar | bor |  |
| ENT-013 | Moliyaviy inventarizatsiya | bor | Smena yopishda sanalgan va hisobdagi naqd |
| ENT-014 | Saldo va kredit limiti | bor |  |
| ENT-015 | Akt va hisob-faktura | bor |  |
| ENT-016 | Kirim, ko'chirish, akt | bor |  |
| ENT-017 | Lot va muddat | bor |  |
| ENT-018 | Minimal qoldiq, xarid rejasi, prognoz | bor |  |
| ENT-019 | Test tannarxi | bor |  |
| ENT-020 | Inventarizatsiya | bor |  |
| ENT-021 | Tabel | bor | Kirish va chiqish vaqtidan o'zi to'ladi |
| ENT-022 | Vazifalar jurnali | bor |  |
| ENT-023 | Yuklama tahlili | bor |  |
| ENT-024 | TerraLab Pro qabulxonasi | bor | Buyurtma, to'lov, vaqtga yozish, xonalar ish jadvali |
| ENT-025 | Shifokor qabuli kanbani | bor | Navbat, chaqirish, tablo, ko'rik bayoni, shablonlar |
| ENT-026 | Qo'shimcha test taklifi | bor |  |
| ENT-027 | Bemor va shifokor portali | qisman | Bemor va shifokorga natija Telegram bot orqali boradi. Web portal ataylab qilinmagan |
| ENT-028 | Mijoz klinika kabineti | qisman | Hamkor klinika API orqali buyurtma yuborib, natija oladi. Alohida kabinet yo'q |

## Integratsiyalar

| ID | Funksiya | Holat | Izoh |
|---|---|---|---|
| INT-001 | Ikki tomonlama aloqa | bor |  |
| INT-002 | HL7 (TCP/MLLP) | bor |  |
| INT-003 | ASTM 1394 | bor |  |
| INT-004 | RS-232, LAN, USB | qisman | RS-232 va LAN. USB faqat virtual COM-port bo'lib ko'rinsa |
| INT-005 | ODBC, HTTP, fayl ulagichlari | qisman | Fayl papkasi bor. ODBC va HTTP ulagich yo'q |
| INT-006 | Kod moslash ikki yo'nalishda | bor |  |
| INT-007 | Bayroq, grafik, gistogramma | qisman | Bayroq yoziladi. Grafik va gistogramma natijaga biriktirilmaydi, xom xabarda qoladi |
| INT-008 | QC natijasini uzatish | bor |  |
| INT-009 | 600+ model | qisman | 166 model ro'yxatda, birortasi haqiqiy qurilmada sinalmagan. HL7/ASTM standartidagi boshqa modellar ham ulanishi mumkin |
| INT-010 | MyLab REST API | bor | O'z API: /api/v1 |
| INT-011 | Webhook | bor | HMAC imzo bilan |
| INT-012 | Fayl yoki oraliq baza | qisman | REST API va CSV/XML/JSON chiqarish bor. Oraliq baza orqali almashuv yo'q |
| INT-013 | ODBC + saqlangan protseduralar | yo'q |  |
| INT-014 | 30+ tayyor integratsiya | yo'q | Tayyor MIS ulagichlari yo'q, API bor |
| INT-015 | E-yo'llanma va diagnostik hisobot | yo'q | DMED va boshqa davlat tizimi: shartnoma va hujjat kerak |
| INT-016 | WHONET eksporti | bor |  |
| INT-017 | Telegram bot | bor | Token kiritilishi kerak |
| INT-018 | SMS va e-mail | bor | SMS shlyuzi va pochta sozlanishi kerak |
| INT-019 | Mobil ilova | yo'q | Mobil ilova yo'q |
| INT-020 | Fiskal registrator | yo'q | Fiskal registrator uchun qurilma va sertifikat kerak |
| INT-021 | Buxgalteriya (1C) | qisman | Hujjatlar Excel, XML va CSV ga chiqadi. 1C bilan to'g'ridan aloqa yo'q |
| INT-022 | Onlayn to'lov, telefoniya, marketing | qisman | Marketing tahlili, eslatmalar va baho so'rash bor. Onlayn to'lov va telefoniya uchun shartnoma kerak |
| INT-023 | cobas infinity | yo'q |  |

## Avtomatlashtirish

| ID | Funksiya | Holat | Izoh |
|---|---|---|---|
| AUT-001 | Probirka turi va sonini hisoblash | bor |  |
| AUT-002 | Minimal hajm | bor |  |
| AUT-003 | Manipulyatsiya turini tanlash | bor | Venadan, barmoqdan, kateterdan, bemor o'zi topshirdi, surtma |
| AUT-004 | Shtativ pozitsiyasi | bor |  |
| AUT-005 | Saqlash muddati qoidalari | bor |  |
| AUT-006 | Rejadagi tayyor sana | bor |  |
| AUT-007 | TAT kechikish signali | bor |  |
| AUT-008 | Me'yorni avtomatik tanlash | bor |  |
| AUT-009 | Me'yordan tashqari belgisi | bor |  |
| AUT-010 | Formula | bor |  |
| AUT-011 | Autoverifikatsiya | bor |  |
| AUT-012 | Standart salbiy natija | bor | Seriyada qolganlarga bir xil natija |
| AUT-013 | Ijrochi va validatorni yozish | bor |  |
| AUT-014 | Test bo'yicha sarf | bor |  |
| AUT-015 | Avtomatik yuborish | bor |  |
| AUT-016 | Rad etishda SMS | bor |  |
| AUT-017 | Boshlanish vaqtini yozish | bor |  |
| AUT-018 | Parametr tayyor bo'lishi bilan yuborish | bor |  |
| AUT-019 | Tizim bildirishnomalari | bor |  |

## Hisobot

| ID | Funksiya | Holat | Izoh |
|---|---|---|---|
| REP-001 | Shablonlar | bor |  |
| REP-002 | Testlarni blankka taqsimlash | bor |  |
| REP-003 | Ommaviy chop | bor | «Natija berish» oynasida Probel bilan belgilab |
| REP-004 | Chop vaqti | bor |  |
| REP-005 | O'rnatilgan dizayner | bor | Jonli ko'rinish bilan, blank bo'laklari almashtiriladi |
| REP-006 | Yorliq dizayneri | bor |  |
| REP-007 | Shablon versiyalari | bor |  |
| REP-008 | 8 format | bor |  |
| REP-009 | Hajm, bo'lim, xodim, metodika | bor |  |
| REP-010 | Logistika vaqti, o'z vaqtida bajarish | bor |  |
| REP-011 | Patologik natijalar | bor |  |
| REP-012 | Bakteriologik natijalar | bor |  |
| REP-013 | Davlat shakllari | yo'q | Rasmiy shakl namunalari berilmagan |
| REP-014 | TerraLab Cube | qisman | Hisobot tuzuvchi: 3 qator, 1 ustun, 11 ko'rsatkich, 24 tayyor shablon. To'liq OLAP kub emas |
| REP-015 | Daromad/xarajat tahlili | bor | Moddalar, oldingi davr bilan solishtirish, yillik jadval, rentabellik |
| REP-016 | Aylanma-saldo | bor |  |

## Xavfsizlik

| ID | Funksiya | Holat | Izoh |
|---|---|---|---|
| SEC-001 | Guruhlar va 70+ huquq | bor | 83 ta huquq, 25 tayyor lavozim, har biriga tayyor login |
| SEC-002 | Bo'lim, jadval, funksiya, hisobot darajasi | bor |  |
| SEC-003 | Texnik va klinik validatsiya alohida | bor |  |
| SEC-004 | Tahrir muddati | bor |  |
| SEC-005 | Yopilgan tahlilni qayta ochish | bor |  |
| SEC-006 | Parol siyosati, sessiya vaqti | bor |  |
| SEC-007 | Buyurtma va natija o'zgarishi | bor | Hash-zanjir: jurnalga keyin tegilsa bilinadi |
| SEC-008 | Foydalanuvchi faolligi | bor |  |
| SEC-009 | Avtomatik zaxira | bor | Siqilgan, parol bilan shifrlanadi |
| SEC-010 | KSZI attestati | yo'q | Davlat attestati, dastur funksiyasi emas |
| SEC-011 | ISO/IEC 25051 | yo'q | Sertifikat, dastur funksiyasi emas |
| SEC-012 | Malakali elektron imzo | yo'q | E-IMZO ulanmagan |
| SEC-013 | Xodim imzosi rasmi blankda | bor |  |

## Boshqaruv

| ID | Funksiya | Holat | Izoh |
|---|---|---|---|
| ADM-001 | Global va stansiya sozlamalari | bor |  |
| ADM-002 | Numeratorlar | bor |  |
| ADM-003 | Standart qiymatlar, rang belgilari | bor |  |
| ADM-004 | Bayram va ish kunlari | bor |  |
| ADM-005 | Skin, shrift, MDI, til | qisman | Yorug' va tungi ko'rinish, ko'p oynali ish, yozuv o'lchami 90–140%. Shrift turini tanlash yo'q |
| ADM-006 | Ustunlarni sozlash | bor |  |
| ADM-007 | Ko'p tilli interfeys va blank | qisman | Blank o'zbek, rus, ingliz tilida. Oynalar o'zbekcha, boshqa til uchun «Tarjimon» oynasi tayyor, tarjimaning o'zi kiritilmagan |
| ADM-008 | Qo'shimcha funksiyalar (SQL) | yo'q | Xavfsizlik uchun SQL bajarish ochilmagan |
| ADM-009 | Qo'shimcha ustun va shart (SQL) | yo'q | Xavfsizlik uchun SQL bajarish ochilmagan |
| ADM-010 | Ochiq tuzilma, import/eksport | bor | Baza SQLite, tuzilmasi ochiq. Narx, talqin chegarasi, bemorlar va eski natijalar CSV dan yuklanadi |
| ADM-011 | Repozitoriy | bor | Sifat menejmenti yozuvlariga SOP va hujjat fayllari |
| ADM-012 | SMS va e-mail kampaniyalari | bor | Telegram, SMS, e-mail; faqat rozilik bergan bemorga |
| ADM-013 | Bulut yoki lokal | qisman | Lokal server. Bulutga VPN orqali qo'yish mumkin, sinalmagan |
| ADM-014 | Ulanish, qurilma, modul bo'yicha | yo'q | Litsenziya cheklovi qo'yilmagan |
| ADM-015 | 24/7, Jira portali, Viber/Telegram bot | yo'q | Tashkiliy xizmat |

## Klinika dasturidan ko'chirilgan bo'limlar

Hammasi JohaLAB oynasi sifatida qaytadan yozilgan, web emas.

| Klinikadagi bo'lim | JohaLAB'da | Qo'shilgani |
|---|---|---|
| Bosh sahifa, vazifalar | Bosh sahifa, Vazifalar | Bugungi oqim, e'tibor talab qiladigan ishlar |
| Bemorlar | Bemorlar | Klinika tarixi: ko'rik, muolaja, operatsiya, yotish va eski arxiv bitta ro'yxatda; CSV dan yuklash |
| Registratura | Yangi buyurtma, Buyurtmalar | Analizlar daraxti va turlari shu oynada qo'shiladi, tahrirlanadi, o'chiriladi; pasport skaneri |
| Vaqtga yozish | Vaqtga yozish | Xonalar ustuni, tanaffus, sudrab ko'chirish |
| Shifokor qabuli, diagnostika | Shifokor qabuli, Diagnostika xonalari | Navbat, tablo, 238 ta bayon shabloni va tayyor ibora |
| Namuna olish, jo'natma | Namuna olish va qabul qilish, Jo'natmalar | Olish usuli, shtativ arxivi |
| Natija kiritish, laboratoriya | Natija kiritish, Natija berish | Jonli blank, Probel bilan belgilash, blankdan yashirish |
| Muolaja, operatsiya | Muolaja xonasi, Operatsiya bloki | O'rinlar xaritasi, xavfsizlik ro'yxati, sterilizatsiya jurnali |
| Qabul bo'limi, statsionar | Qabul bo'limi, Kunduzgi statsionar | Triaj, koyka xaritasi, hamshira posti |
| Kassa, xarajatlar | Kassa, Xarajat va rentabellik | Qarzdan kechish (sabab va jurnal bilan), yillik jadval |
| Bonus, mutaxassislar ulushi, marketing | Shifokor bonuslari, Mutaxassislar ulushi, Marketing | Bonus turlari, kim kamaydi va kim yangi |
| Hisobot, hisobot tuzuvchi | Tayyor hisobotlar (24), Hisobot tuzuvchi | 24 tayyor shablon |
| Tahlil va nazorat, bajarilish vaqti | Tahlil va nazorat, Bajarilish vaqti | Muhim o'zgarishlar o'zi topiladi, bosqichlar vaqti |
| Sifat nazorati, sifat menejmenti | Ichki nazorat, Solishtirish, Sifat menejmenti | Westgard, EWMA, CUSUM |
| LIS ko'prigi | Analizatorlar, Kelgan xabarlar | Brauzer va ko'prik dasturisiz, serverning o'zida |
| Narxlar, ombor | Narxlar, Qoldiq va xarid rejasi, Hujjatlar, Aylanma-saldo | Test bo'yicha avtomatik sarf |
| Terra arxivi | Eski natijalar arxivi | CSV dan yuklash, familiya va sana bo'yicha topish, chop etish |
| Telegram | Sozlamalar: Natija yuborish, Eslatmalar | Qabul eslatmasi tugmalar bilan, baho, narx so'rovi |
| Tizim holati | Tizim holati | Har muammoning yechimi va tegishli oynasi |

Katalog: 925 ta analiz va xizmat, 360 tasi faol. Klinikada nofaol bo'lgani JohaLAB'da ham nofaol: faqat «Tahlillar katalogi» ro'yxatida turadi, administrator faol qilsa daraxt va tanlovlarda ko'rinadi. Nofaol xizmat turi va xonalar ham shunday.

## Katalogda «tasdiqlanmagan» deb qolgan, JohaLAB'da bor narsalar

TerraLab'da bular borligi ochiq manbalardan topilmagan. Bu TerraLab'da yo'q degani emas.

- Delta tekshiruvi (oldingi natijadan farq, chegarasi ko'rsatkichga qo'yiladi)
- Refleks tahlil (natijaga qarab yangi tahlil o'zi qo'shiladi)
- Birliklarni o'girish (g/dL → g/L kabi) va mos kelmagan birlikni rad etish
- Nazorat rad etilganda bemor natijasini tasdiqlashni to'xtatish
- Analizator xabarlari navbati va takrorni aniqlash
- FHIR R5 ko'rinishida chiqarish, LOINC maydoni
- CUSUM grafigi, Passing-Bablok va Bland-Altman solishtirish
- Blank haqiqiyligini QR kod bilan tekshirish: bazadagi natija o'zgartirilsa kod mos kelmaydi

## Nima sinalgan

| Nima | Qanday | Natija |
|---|---|---|
| Hisob-kitob va qoidalar | 504 ta avtomatik sinov | hammasi o'tdi |
| 1.0.0 dan yangilanish | 665 buyurtmali 1.0.0 bazasi | ma'lumot saqlandi, oldin nusxa olindi |
| Oynalar | 54 oyna va asosiy muloqotlar ochilib, suratdan tekshirildi; buyurtma, natija, tasdiq, namuna, navbat, muolaja va operatsiya ish qadamlari sinaldi | xatosiz |
| Katta baza | 900 015 buyurtma, 24,3 mln natija (8,2 yil, kuniga 300) | baza 2,45 GB, kundalik amallar 50 ms dan tez, eng og'ir tahlil oynasi 0,5 s (Linux, 4 yadro) |
| O'rnatgich va dastur | Wine 11 (Windows emulyatsiyasi) | o'rnatildi, xizmat va oynalar ishladi |

## Nima sinalmagan

- Haqiqiy Windows 10/11 yoki Windows Server. Wine ikki joyda Windows'dan farq qildi (parol hisoblash va sertifikat yaratish), ular sinov uchun aylanib o'tildi.
- Haqiqiy analizator, chek printeri, yorliq printeri, skaner.
- Telegram, SMS va pochta orqali haqiqiy yuborish. Eslatma va tugmalar mantig'i serverda sinalgan, haqiqiy bot bilan emas.
- Bir vaqtda ko'p kompyuterdan uzoq ishlash (server ichida 16 parallel yozuv sinalgan).

## Klinik ma'lumotlar

Tahlillar ro'yxati va me'yorlar eski «Klinika» dasturidan olingan boshlang'ich to'plam. Me'yor, kritik chegara, formula va avtomatik tasdiqlash qoidalarini ishga tushirishdan oldin laboratoriya shifokori ko'rib, tasdiqlashi shart.
