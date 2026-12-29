# Eski nashrlar: LITE va miniLIS

**Holat:** eski liniya. Joriy saytda (2026-12) yo'q [V: S06]; rasmiy yopilgani e'lon qilinmagan [U]

| Jihat | Ma'lumot |
|---|---|
| **Asosiy vazifasi** | LITE: kichik laboratoriya uchun soddalashtirilgan LIS. miniLIS: bepul boshlang'ich tizim [V: S16, S18, S20] |
| **Kimlar foydalanadi** | Kichik laboratoriya; bitta shifokor |
| **Qanday muammoni hal qiladi** | PRO narxi va murakkabligi |
| **Boshqa modullar bilan aloqasi** | Ikkalasi AM bilan ishlagan [V: S16] |
| **Asosiy funksiyalari** | 208 dan 96 (LITE) va 35 (miniLIS) funksiya; jadval [02](../02_ecosystem_modules.md) §3 |
| **Foydalanuvchi interfeysi** | LITE interfeysi PRO bilan bir xil ko'rinadi [V: S22b, S22c]; miniLIS alohida |
| **Ishlash jarayoni** | Buyurtma → natija → QC → chop |
| **Kiruvchi ma'lumot** | Bemor, test, narx |
| **Chiquvchi ma'lumot** | Blank, yorliq, e-mail |
| **Avtomatlashtirish** | miniLIS: autovalidatsiya, QC qoidalari [V: S16] |
| **Integratsiya** | miniLIS HL7 yo'q; LITE bor [V: S16] |
| **Texnik xususiyatlari** | miniLIS Desktop: lokal tarmoq, `.fdb` baza [V: S32]; Cloud: Java/Hibernate [I]. LITE to'lovi yo'llanmalar soniga qarab [V: S18] |
| **Cheklovlari va noma'lumlar** | LITE oxirgi izi: 2019-03 tender, 3 ulanish, 26 040 UAH paket [C: S42] |

## Saboq [P]
miniLIS "bepul → pullik" voronka edi (Cloud: 2500 yozuvgacha bepul, Pro oyiga 49 EUR [C: S23]). Hozir bulut ilovasi ishlamaydi. Bepul mahsulot qilishdan oldin uni saqlash xarajatini hisoblang.

---
Dalil teglari va manba ID'lari: [18_source_registry.md](../18_source_registry.md)
