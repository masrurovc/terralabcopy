# Modul: Ko'p filiallilik va Replicator

**Holat:** faol [V: S01, S34]. Tahlil: [12](../12_multibranch_architecture.md)

| Jihat | Ma'lumot |
|---|---|
| **Asosiy vazifasi** | Tarmoqni bitta tizimda yuritish, beqaror aloqada ishlash |
| **Kimlar foydalanadi** | Tarmoq rahbariyati, administrator, punkt xodimi |
| **Qanday muammoni hal qiladi** | Uzoq punkt va internet uzilishi |
| **Boshqa modullar bilan aloqasi** | Bo'lim modeli, logistika, narx, ombor |
| **Asosiy funksiyalari** | Jo'natma, umumiy narx, tarmoq hisoboti, replikatsiya |
| **Foydalanuvchi interfeysi** | Bo'limlar spravochnigi [V: S33] |
| **Ishlash jarayoni** | Punkt lokal bazada ishlaydi → aloqa tiklangach almashinuv |
| **Kiruvchi ma'lumot** | Lokal o'zgarishlar |
| **Chiquvchi ma'lumot** | Markaziy konsolidatsiya |
| **Avtomatlashtirish** | Fon rejimida almashinuv [V: S34] |
| **Integratsiya** | — |
| **Texnik xususiyatlari** | Win32 xizmat, `U_SYSREPL` foydalanuvchisi [V: S33, S34] |
| **Cheklovlari va noma'lumlar** | Yo'nalish, konflikt, chastota [U]; 'Filial' obyekti yo'q [I] |

---
Dalil teglari va manba ID'lari: [18_source_registry.md](../18_source_registry.md)
