# TerraLab tadqiqoti: bilimlar bazasi

LIS TerraLab platformasining ochiq manbalar asosidagi texnik tadqiqoti. Maqsad: mustaqil LIS/LIMS loyihalash uchun tekshirilgan bilim. **Kod yo'q, development boshlanmagan.**

Tadqiqot sanasi: 2026-12-29 · Til: o'zbek · Holat: 1-nashr

## 60 soniyada

- **Nima:** Ukraina kompaniyasining (2010–2011 dan) klinik laboratoriya tizimi; vendor bayonoticha 300+ laboratoriya. O'zbekistonda 16 ta mijoz yozuvi bor.
- **Nima bilan qurilgan:** Delphi'dagi 32-bitli Windows klient, Firebird bazasi, FastReport, Java integratsiya shinasi, alohida Analyzer Manager. Yangi veb mahsulotlar (TerraLab Pro) yadro atrofida.
- **Eng kuchli joyi:** analizatorlar (saytda 589 yozuv), me'yor modeli, laboratoriya biznesi (narx, ombor, kontragent), sozlanuvchanlik.
- **Eng zaif joyi:** desktop yadro, ommaviy API hujjati yo'qligi, SQL asosidagi moslashtirish.
- **Bizning imkoniyat:** veb-LIS, ishonchli analizator navbati, ochiq API, mahalliy moslashuv.

## O'qish tartibi

| Kim uchun | Yo'l |
|---|---|
| Rahbar | README → [01](01_product_overview.md) → [15](15_technical_architecture.md) §12–14 → [17](17_unknowns_and_gaps.md) §4 |
| Arxitektor | [05](05_backend_architecture.md) → [04](04_database_architecture.md) → [15](15_technical_architecture.md) → [06](06_analyzer_integration.md) |
| Backend | [03](03_business_workflows.md) → [04](04_database_architecture.md) → [07](07_result_engine.md) → [11](11_api_integrations.md) |
| Frontend | [09](09_frontend_ux.md) → [03](03_business_workflows.md) |
| Domen eksperti | [03](03_business_workflows.md) → [07](07_result_engine.md) → [08](08_quality_control.md) → [19](19_glossary.md) |

## Mundarija

| # | Hujjat | Mazmun |
|---|---|---|
| 01 | [Mahsulot](01_product_overview.md) | Kompaniya, tarix, ikki xil "PRO", narx |
| 02 | [Ekotizim](02_ecosystem_modules.md) | Modullar, nashrlar solishtirmasi |
| 03 | [Jarayonlar](03_business_workflows.md) | 28 ta jarayon + qo'shimchalar |
| 04 | [Ma'lumotlar bazasi](04_database_architecture.md) | Dalillar, konseptual ERD |
| 05 | [Backend](05_backend_architecture.md) | Stek, komponentlar, kengaytirish |
| 06 | [Analizatorlar](06_analyzer_integration.md) | Analyzer Manager, protokollar |
| 07 | [Natija dvigateli](07_result_engine.md) | Me'yor, validatsiya, mikrobiologiya |
| 08 | [Sifat nazorati](08_quality_control.md) | Westgard, Sigma, ISO |
| 09 | [Frontend va UX](09_frontend_ux.md) | Ko'rilgan ekranlar |
| 10 | [Xavfsizlik](10_security.md) | Huquqlar, xavflar, qonun |
| 11 | [API va integratsiya](11_api_integrations.md) | 4 sxema, MIS shartnomasi, eHealth |
| 12 | [Ko'p filial](12_multibranch_architecture.md) | |
| 13 | [Hisobotlar](13_reporting_system.md) | |
| 14 | [Ombor va moliya](14_inventory_finance.md) | |
| 15 | [Texnik arxitektura](15_technical_architecture.md) | 10 diagramma, 20 xulosa, imkoniyatlar |
| 16 | [Funksiyalar katalogi](16_feature_catalog.md) | 175 ta funksiya |
| 17 | [Noma'lumlar](17_unknowns_and_gaps.md) | Bo'shliqlar, ochiq qarorlar |
| 18 | [Manbalar](18_source_registry.md) | Dalil teglari, URL'lar |
| 19 | [Lug'at](19_glossary.md) | Uk/ru/uz/en |
| — | [`modules/`](modules/) | Har modulga alohida karta |
| — | [`diagrams/`](diagrams/) | Mermaid manbalari |

## Dalil teglari

`[V]` rasman tasdiqlangan · `[C]` bir necha mustaqil manba · `[I]` texnik xulosa · `[U]` noma'lum · `[P]` bizning taklif. `S..`/`R..` — [manbalar reyestri](18_source_registry.md).

## Foydalanish qoidalari

1. `[I]` va `[P]` ni TerraLab fakti sifatida keltirmang.
2. Chuqur texnik dalillar **2019–2021** hujjatlaridan; joriy versiya farq qilishi mumkin.
3. Klinik qoida va chegaralar laboratoriya mutaxassisi tasdig'isiz ishlatilmaydi.
4. TerraLab matni, ekrani, ikonkasi, nomi va logotipini ko'chirmang. Vendor qo'llanmalari bu repoda saqlanmagan.
5. Yangi topilmani qo'shganda manba ID va teg qo'ying.
