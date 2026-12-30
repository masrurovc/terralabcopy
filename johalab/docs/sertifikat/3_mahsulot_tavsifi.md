# JohaLAB 1.2.0: mahsulot tavsifi (ISO/IEC 25051 uchun)

Bu matn sotib oluvchiga mahsulotni sinamasdan baholash imkonini beradi. Undagi har gap tekshiriladigan bo'lishi kerak, shuning uchun reklama iborasi yo'q.

## Belgilash

Mahsulot: JohaLAB, versiya 1.2.0. Yetkazib beruvchi: Jahonbek Murodullayev. Kimga: klinik laboratoriya, poliklinika va kunduzgi statsionar. Tili: o'zbek (lotin va kirill), rus, ingliz. Blank: o'zbek, rus, ingliz.

## Kerakli muhit

| | Eng kam talab |
|---|---|
| Server | Windows 10, 11 yoki Server 2016 va yangisi, 64 bit; 8 GB xotira; SSD. Yoki Ubuntu 22.04, Debian 12 |
| Ish o'rni | Windows 10 yoki 11, 64 bit; 4 GB xotira; ekran 1366 × 768 |
| Mobil ilova | Android 7.0 |
| Tarmoq | Mahalliy tarmoq. Internet faqat Telegram, SMS, to'lov va tashqi ulanishlar uchun |

## Chegaralar

- Bitta server, bitta baza. 900 015 buyurtma va 24,3 mln natijada o'lchangan (Linux, 4 yadro). Undan kattasi sinalmagan.
- Bir vaqtda yuzlab xodim yozadigan tarmoq uchun mo'ljallanmagan.
- iOS ilovasi yo'q.
- Klinik me'yor va qoidalar boshlang'ich to'plam. Ularni laboratoriya shifokori tasdiqlamaguncha bemorga natija berilmaydi.
- Dastur tashxis qo'ymaydi va shifokor qarorini almashtirmaydi.

## Sifat xususiyatlari

| Xususiyat | Nima aytiladi | Qanday tekshiriladi |
|---|---|---|
| Funksional yaroqlilik | Funksiyalar ro'yxati [FUNKSIYALAR.md](../FUNKSIYALAR.md) da, holati bilan | Avtomatik sinovlar, 4-hujjat |
| Unumdorlik | Kundalik amal o'rtacha 50 ms dan kam, yillik hisobot 0,5 s (yuqoridagi hajmda) | `bench` buyrug'i |
| Moslik | HL7 v2, ASTM, FHIR R4/R5, REST, ODBC, CSV, XML | wire, ext to'plamlari |
| Qulaylik | Sichqonchasiz ishlash, har oynada F1, yozuv o'lchami 90–140%, yuqori kontrast | Ko'rib tekshirish; matn kontrasti kamida 4,5 : 1 |
| Ishonchlilik | Kunlik nusxa, zaxira server, serversiz qabul | sys to'plami |
| Xavfsizlik | [1-hujjat](1_xavfsizlik_tavsifi.md) | flow, cab to'plamlari |
| Kuzatib borish | Bitta kod bazasi, sxema bitta faylda, yangilanish avtomatik | clinic to'plami (1.0.0 dan yangilanish) |
| Ko'chirish | Windows va Linux server, bazani faylda ko'chirish | sys to'plami |

## Hujjatlar va yordam

Qo'llanma dastur bilan birga keladi va «Yordam markazi» oynasida ochiladi. Murojaat shu oynadan yuboriladi. Javob muddati shartnomada yoziladi.
