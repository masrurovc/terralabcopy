# JohaLAB: funksiyalar holati

Solishtirish asosi: [TerraLab funksiyalar katalogi](../../docs/terralab_research/16_feature_catalog.md), 175 ta funksiya. Katalog ochiq manbalardan yig'ilgan, shuning uchun TerraLab'ning ichki, e'lon qilinmagan imkoniyatlari bu yerda yo'q.

**Bor** degani: funksiya kodda yozilgan va ishlaydi. Haqiqiy laboratoriyada, haqiqiy analizator va printerda hali hech biri sinalmagan (pastdagi «Nima sinalgan» bo'limiga qarang).

| Guruh | Bor | Qisman | Tashqi idora beradi |
|---|--:|--:|--:|
| Yadro | 34 | 0 | 0 |
| Kengaytirilgan klinik imkoniyatlar | 27 | 0 | 0 |
| Tarmoq va biznes | 28 | 0 | 0 |
| Integratsiyalar | 23 | 0 | 0 |
| Avtomatlashtirish | 19 | 0 | 0 |
| Hisobot | 16 | 0 | 0 |
| Xavfsizlik | 11 | 0 | 2 |
| Boshqaruv | 14 | 1 | 0 |
| **Jami** | **172** | **1** | **2** |

Oldingi versiyada (1.1.0) 144 bor, 16 qisman, 15 yo'q edi.

## Yadro

| ID | Funksiya | Holat | Izoh |
|---|---|---|---|
| COR-001 | Buyurtma ro'yxatga olish | bor |  |
| COR-002 | Shoshilinch (СІТО) | bor |  |
| COR-003 | Add-on test | bor |  |
| COR-004 | Pozitsiyani bekor qilish | bor |  |
| COR-005 | Klinik kontekst | bor |  |
| COR-006 | Kvitansiya va yo'llanma blanki | bor | Ro'yxat cheki registratorda, "To'landi" cheki QR kod bilan kassada (58 va 80 mm), bo'sh va to'ldirilgan yo'llanma, navbat taloni. Ko'rinishi muharrirda sozlanadi |
| COR-007 | Bemor kartasi | bor |  |
| COR-008 | Dublikat qidirish | bor |  |
| COR-009 | Test katalogi | bor |  |
| COR-010 | Paketlar (Калькуляція) | bor |  |
| COR-011 | Metodikalar | bor |  |
| COR-012 | Shtrix-kod yorliqlari | bor | GoDEX (EZPL), Zebra (ZPL), Xprinter va TSC (TSPL). Qaysi probirkaga chiqishi tanlanadi |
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
| ADV-023 | S/I/R talqini | bor | EUCAST Excel faylini o'zi o'qiydi (sinovda shu tuzilishdagi namuna fayl ishlatilgan). Jadval dastur ichida yo'q: uni eucast.org dan yuklaysiz. CLSI pullik, CSV dan kiritiladi |
| ADV-024 | Ekspert qoidalar | bor |  |
| ADV-025 | Rezistentlik belgilari | bor |  |
| ADV-026 | Lokal breakpoint va fayldan yangilash | bor | Mahalliy chegara, EUCAST Excel va CSV dan yangilash, eski standartni nofaol qilish |
| ADV-027 | Tashqi laboratoriya | bor |  |

## Tarmoq va biznes

| ID | Funksiya | Holat | Izoh |
|---|---|---|---|
| ENT-001 | Ko'p punktli tuzilma | bor |  |
| ENT-002 | Jo'natma shtrix-kodi | bor |  |
| ENT-003 | Replikatsiya | bor | Zaxira server: har o'zgarish 1–2 soniyada nusxalanadi, bir bosishda asosiy bo'ladi. Filiallar uchun ikki tomonlama yozish yo'q |
| ENT-004 | Uzilishda ishlash | bor | Serversiz qabul: buyurtma, to'lov va yorliq shu kompyuterda, aloqa tiklangach bazaga o'tadi. Analizator agenti ham navbatga yozadi |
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
| ENT-027 | Bemor va shifokor portali | bor | Mobil ilova va Telegram bot: natija, PDF, dinamika, yozilish. Web portal ataylab qilinmagan |
| ENT-028 | Mijoz klinika kabineti | bor | Hamkor klinika Windows dasturi yoki ilovadan buyurtma beradi, kuryer ro'yxati, natija va hisobini ko'radi |

## Integratsiyalar

| ID | Funksiya | Holat | Izoh |
|---|---|---|---|
| INT-001 | Ikki tomonlama aloqa | bor |  |
| INT-002 | HL7 (TCP/MLLP) | bor |  |
| INT-003 | ASTM 1394 | bor |  |
| INT-004 | RS-232, LAN, USB | bor | RS-232, tarmoq, USB (qurilma nomi bo'yicha topiladi, port raqami almashsa ham ishlaydi) |
| INT-005 | ODBC, HTTP, fayl ulagichlari | bor | HTTP qabul va so'rov, ODBC baza, fayl papkasi |
| INT-006 | Kod moslash ikki yo'nalishda | bor |  |
| INT-007 | Bayroq, grafik, gistogramma | bor | Grafik va gistogramma natijaga biriktiriladi va blankga chiqadi |
| INT-008 | QC natijasini uzatish | bor |  |
| INT-009 | 600+ model | bor | 512 model ro'yxatda, boshqasi HL7, ASTM yoki o'zingiz yozgan qoida bilan. Birortasi haqiqiy qurilmada sinalmagan |
| INT-010 | MyLab REST API | bor | O'z API: /api/v1 |
| INT-011 | Webhook | bor | HMAC imzo bilan |
| INT-012 | Fayl yoki oraliq baza | bor | CSV, XML, JSON, HL7 fayl; MS SQL, PostgreSQL, MySQL, Oracle, Firebird, Access orqali oraliq jadval |
| INT-013 | ODBC + saqlangan protseduralar | bor | Buyurtma va natija saqlangan protsedura chaqiruvi bilan. PostgreSQL da sinalgan, ODBC yo'li SQLite drayveri bilan tekshirilgan |
| INT-014 | 30+ tayyor integratsiya | bor | 45 ta tayyor sozlama: MIS, FHIR, baza, 1C, CRM, SMS, pochta, to'lov, telefoniya. Haqiqiy tizimga ulanib ko'rilmagan |
| INT-015 | E-yo'llanma va diagnostik hisobot | bor | FHIR R5 yo'llanma va hisobot, DHP qo'llanmasining ochiq loyihasi (0.16.0) bo'yicha. Ulanish uchun Uzinfocom kaliti kerak |
| INT-016 | WHONET eksporti | bor |  |
| INT-017 | Telegram bot | bor | Token kiritilishi kerak. Bemor to'langan chekdagi QR bilan telefon raqamisiz ulanadi, natija o'zi boradi |
| INT-018 | SMS va e-mail | bor | SMS shlyuzi va pochta sozlanishi kerak |
| INT-019 | Mobil ilova | bor | Android ilovasi: bemor, shifokor, hamkor, xodim. iPhone uchun yo'q |
| INT-020 | Fiskal registrator | bor | E-POS va istalgan HTTP fiskal modul shablon orqali. Maydon nomlari E-POS bilan tasdiqlanmagan |
| INT-021 | Buxgalteriya (1C) | bor | 1C: OData, HTTP xizmat, CommerceML fayli |
| INT-022 | Onlayn to'lov, telefoniya, marketing | bor | Payme, Click, Click Pass; Asterisk va bulutli ATS; marketing. Kalit va shartnoma o'zingizdan |
| INT-023 | cobas infinity | bor | HL7 orqali, qabul qiluvchi nomi bilan. Haqiqiy cobas infinity bilan sinalmagan |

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
| REP-013 | Davlat shakllari | bor | O'zingizning Excel shaklingiz belgilar bilan o'zi to'ladi. Rasmiy shakl namunasi ochiq manbada topilmadi, 4 ta namuna rasmiy emas |
| REP-014 | TerraLab Cube | bor | 4 kub, 8 qator va 4 ustun darajasi, issiqlik xaritasi, grafik, ichiga kirish |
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
| SEC-010 | KSZI attestati | idora beradi | Bu davlat qog'ozi, kod bilan olinmaydi. Ariza uchun [hujjatlar](sertifikat/README.md) tayyor |
| SEC-011 | ISO/IEC 25051 | idora beradi | Bu ham qog'oz. Mahsulot tavsifi va sinov [hujjatlari](sertifikat/README.md) tayyor, baholovchi kerak |
| SEC-012 | Malakali elektron imzo | bor | E-IMZO orqali PKCS#7 imzo, tekshiruvi bilan. Haqiqiy kalit bilan sinalmagan |
| SEC-013 | Xodim imzosi rasmi blankda | bor |  |

## Boshqaruv

| ID | Funksiya | Holat | Izoh |
|---|---|---|---|
| ADM-001 | Global va stansiya sozlamalari | bor |  |
| ADM-002 | Numeratorlar | bor |  |
| ADM-003 | Standart qiymatlar, rang belgilari | bor |  |
| ADM-004 | Bayram va ish kunlari | bor |  |
| ADM-005 | Skin, shrift, MDI, til | bor | 5 rang to'plami, shrift, zichlik, 4 til. Ichki oynalar yig'iladi, suriladi, o'lchami o'zgaradi, yarim ekranga joylashadi. Ajratilgani ham JohaLAB ichida qoladi, yig'ilgani pastda chapda turadi |
| ADM-006 | Ustunlarni sozlash | bor |  |
| ADM-007 | Ko'p tilli interfeys va blank | bor | O'zbekcha (lotin, kirill), ruscha, inglizcha: 3800 matn. Ruscha va inglizchani tilshunos ko'rmagan |
| ADM-008 | Qo'shimcha funksiyalar (SQL) | bor | Parametrli SQL so'rovlar, lavozim huquqi bilan, faqat o'qiydi |
| ADM-009 | Qo'shimcha ustun va shart (SQL) | bor | Ro'yxatlarga SQL ustun va shart, tayyor misollari bilan |
| ADM-010 | Ochiq tuzilma, import/eksport | bor | Baza SQLite, tuzilmasi ochiq. Narx, talqin chegarasi, bemorlar va eski natijalar CSV dan yuklanadi |
| ADM-011 | Repozitoriy | bor | Sifat menejmenti yozuvlariga SOP va hujjat fayllari |
| ADM-012 | SMS va e-mail kampaniyalari | bor | Telegram, SMS, e-mail; faqat rozilik bergan bemorga |
| ADM-013 | Bulut yoki lokal | bor | Windows server yoki Linux server paketi (bulut). Linux'da o'rnatib sinaldi |
| ADM-014 | Ulanish, qurilma, modul bo'yicha | bor | Muddat, kompyuter, analizator va bo'lim bo'yicha imzolangan litsenziya, muallif uchun yaratish dasturi |
| ADM-015 | 24/7, Jira portali, Viber/Telegram bot | qisman | Yordam markazi, Jira'ga murojaat va Telegram bor. Viber yo'q: u serverga internetdan ochiq manzil talab qiladi. 24 soat navbatchilikni odam bajaradi |

## Klinika dasturidan ko'chirilgan bo'limlar

Hammasi JohaLAB oynasi sifatida qaytadan yozilgan, web emas.

| Klinikadagi bo'lim | JohaLAB'da | Qo'shilgani |
|---|---|---|
| Bosh sahifa, vazifalar | Bosh sahifa, Vazifalar | Bugungi oqim, e'tibor talab qiladigan ishlar |
| Bemorlar | Bemor kartalari | Kelishlari, to'lagani va qarzi; klinika tarixi: ko'rik, muolaja, operatsiya, yotish va eski arxiv bitta ro'yxatda; CSV dan yuklash |
| Registratura | Yangi buyurtma, Bemorlar ro'yxati | To'lov chizig'i, UZS summa, «Jami», 30 dan ortiq tugma; Analizlar daraxti va turlari shu oynada qo'shiladi, tahrirlanadi, o'chiriladi; pasport skaneri |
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
- Jadvallar Excel kabi: ustun suriladi, qotiriladi, qiymat bo'yicha filtrlanadi, «Jami» qatori doim ekranda
- Bemor tahlillari kichik oynada: chiqqani yashil, chiqmagani qizil chiziq, tanlanganlari bitta PDF bo'lib ochiladi
- Telefon raqami o'zi formatlanadi, jins ism-familiyadan tanlanadi (ziddiyat bo'lsa bo'sh qoladi)
- Blank haqiqiyligini QR kod bilan tekshirish: bazadagi natija o'zgartirilsa kod mos kelmaydi
- Printer yo'naltirish: har qog'oz turi hammaga, lavozimga, kompyuterga yoki xodimga alohida, boshqa kompyuterdagi printerga ham
- Qog'ozlar muharriri: blank, chek, talon va yorliq elementi ekranda suriladi va kattalashtiriladi, reklama matni, rasm va QR qo'shiladi
- Probirka skanerlansa o'zi qabul qilinib, natija maydoni ochiladi
- Ichki PDF ko'ruvchi: qidirish, kattalashtirish, sahifa tanlab chop etish
- Server manzili almashsa, mijoz uni sertifikat izi bo'yicha qayta topadi
- Natijaga tushib qolgan shtrix-kod qoldig'i jadvalda ham, serverda ham rad etiladi; boshqa xodimning o'zgarishi yozilayotgan qiymatni uzmaydi

## Nima sinalgan

| Nima | Qanday | Natija |
|---|---|---|
| Hisob-kitob, qoidalar, ulanishlar | 1168 ta avtomatik sinov, 10 to'plam | hammasi o'tdi |
| Bemorning yo'li | Registrator yozadi, kassir to'lov oladi, laborant probirkani skanerlaydi: uch alohida hisob bilan, sichqoncha va klaviatura orqali | o'tdi |
| Lavozimlar | 24 lavozim hisobi bilan kirildi, har birining hamma oynasi ochildi | hech birida ortiqcha oyna yo'q, xatosiz |
| Serverni topish | Ajratilgan tarmoqlarda: bitta tarmoq, VPN orqali, UDP yopilgan VPN, server manzili almashgan | to'rttasida ham topildi, 0,5–7,7 s |
| GoDEX, Zebra, TSC yorlig'i | Printerga ketadigan buyruqdagi rasm qayta o'qildi (203 va 300 dpi) | shtrix-kod o'qildi |
| Tashqi ulanishlar | Haqiqiy PostgreSQL; FHIR, 1C, CRM, Payme, Click, E-IMZO, Asterisk, fiskal modul esa sun'iy server bilan | o'tdi |
| Zaxira server va serversiz qabul | Ikki alohida server jarayoni, biri o'chirildi, ikkinchisi asosiy qilindi | ma'lumot yo'qolmadi |
| Yangilanish | 1.0.0 bazasi (665 buyurtma) avtomatik sinovda, 1.1.0 o'rnatilgan nusxa Wine'da | ma'lumot saqlandi, oldin nusxa olindi |
| Oynalar | 60 dan ortiq oyna va muloqotlar ochilib, suratdan tekshirildi; ish qadamlari sinaldi | xatosiz |
| Tarjima | Asosiy oynalar ruscha, inglizcha va kirillda suratdan tekshirildi | xatosiz |
| Mobil ilova | Android 13 emulyatorida o'rnatildi, xodim bo'lib kirildi. Bemor, shifokor, hamkor va xodim sahifalari ekransiz rejimda 640 marta tasodifiy bosildi | bitta qulash topildi va tuzatildi |
| Linux server | Shu yerda o'rnatilib ishga tushirildi | ishladi, `systemd` qismi sinalmagan |
| Katta baza | 900 015 buyurtma, 24,3 mln natija (8,2 yil, kuniga 300), 1.1.0 da | baza 2,45 GB, kundalik amallar 50 ms dan tez, eng og'ir tahlil oynasi 0,5 s (Linux, 4 yadro) |
| O'rnatgich va dastur | Wine 11 (Windows emulyatsiyasi), 1.3.0 | o'rnatildi (server va ishlash kompyuteri), 1.0.0 bazasi 1.2.0 orqali 1.3.0 ga ko'tarildi, 667 buyurtma va 10 116 natija saqlandi. Dasturga kirildi: bemor tahlillari kichik oynada ochildi, tanlangan ikki natija ichki PDF oynasida chiqdi, oyna chegaradan tashqariga tortilganda ham JohaLAB ichida qoldi, yig'ilganlari pastda chapda turdi, telefon va jins o'zi to'ldi |
| Yangi oynalar va jadvallar | Ustunni surish, qotirish, filtr, «Jami», kichik oynalar, yopish va yig'ish: sichqoncha va klaviatura orqali avtomatik qadamlar, 1120–1440 px | o'tdi |

## Nima sinalmagan

- Haqiqiy Windows 10/11 yoki Windows Server. Wine ikki joyda Windows'dan farq qildi (parol hisoblash va sertifikat yaratish), ular sinov uchun aylanib o'tildi.
- Haqiqiy analizator, chek printeri, GoDEX yoki boshqa yorliq printeri, pistolet, telefon kamerasi. Yorliq buyruqlari GoDEX'ning EZPL qo'llanmasi bo'yicha yozilgan, printerning o'zida chiqarib ko'rilmagan.
- Haqiqiy Payme, Click, fiskal modul, E-IMZO kaliti, DHP, 1C, Asterisk, Telegram, SMS va pochta. Hammasida kalit yoki shartnoma kerak.
- Oracle, Firebird, MS SQL va Access bilan almashuv: kod umumiy ODBC yo'lidan yuradi, bu bazalarning o'zida ishlatib ko'rilmagan.
- Bir vaqtda ko'p kompyuterdan uzoq ishlash (server ichida 16 parallel yozuv sinalgan).
- Mustaqil xavfsizlik sinovi (pentest).

## Klinik ma'lumotlar

Tahlillar ro'yxati va me'yorlar eski «Klinika» dasturidan olingan boshlang'ich to'plam. Me'yor, kritik chegara, formula va avtomatik tasdiqlash qoidalarini ishga tushirishdan oldin laboratoriya shifokori ko'rib, tasdiqlashi shart.
