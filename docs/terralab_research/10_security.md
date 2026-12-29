# 10. Xavfsizlik va enterprise talablari

## 1. TerraLab'da tasdiqlangan mexanizmlar

| Mavzu | Holat | Dalil |
|---|---|---|
| RBAC | Foydalanuvchi guruhlari, **70+ alohida huquq** | [V: S01] |
| Bo'lim darajasida kirish | Guruh bo'yicha bo'limlarga kirish | [V: S01, S16] |
| Jadval, funksiya, hisobot darajasi | Bo'lim × ko'rish/qo'shish/o'zgartirish/o'chirish; funksiya va hisobotga guruh | [V: S33] |
| Texnik va klinik validatsiya huquqi alohida | Bor | [V: S01] |
| Parol siyosati, sessiya timeout | Bor (joriy) | [V: S01] |
| Audit jurnali | Buyurtma va natijalar o'zgarishi; foydalanuvchi faolligi | [V: S01] |
| Tahrir muddati cheklovi | "Buyurtmani tahrirlash taqiqi (kun)" guruh sozlamasi | [V: S33] |
| Cheklangan natijalar | Ommaviy yuborishdan chiqarilgan | [V: S01] |
| Davlat attestatsiyasi | KSZI (Ukraina) | [V: S01], [C: S26] |
| Tarmoq | OpenVPN / IPSec / TS Gateway, firewall, murakkab parol, blokirovka tavsiyasi | [V: S30] |
| Zaxira | Avtomatik backup, kamida 2 muqobil joy | [V: S01, S30] |
| MIS kanali | Lokal tarmoq yoki VPN | [V: S31] |
| Elektron imzo | eHealth hisobotida malakali imzo | [V: S09] |
| MFA, SSO/OIDC/LDAP | Topilmadi | [U] |
| Bazani diskda shifrlash (TDE) | Topilmadi. Firebird 2.5 da ichki DB shifrlash yo'q (3.0 dan paydo bo'lgan) | [U], umumiy bilim |
| Klient ↔ DB trafik shifrlash | Topilmadi; hujjat VPN talab qiladi | [U] |
| Ma'lumot saqlash muddati siyosati | Namuna uchun bor; elektron yozuv uchun topilmadi | [V: S01], [U] |

### Ko'rilgan guruh huquqlari (qo'llanma skrinshoti) [V: S33]

**Umumiy:** tizim administratori · hisobot dizayneri · bo'limni o'zgartirish · sanani o'zgartirish · qo'lda chegirma · fiskal amal tanlash · standart fiskal amal · bekor qilingan pozitsiyani tiklash · ustun sozlash · fiskallik filtrini o'zgartirish · buyurtma pozitsiyasini o'chirish · ma'lumot eksporti · hisobotda eksport · hisobot chop · hisobot tahriri · takroriy to'lov · tahrir taqiqi (kun).

**Natija kiritish:** bajaruvchini / bo'limni / nazoratchini almashtirish · dastlabki bajarish · bajarilgan deb belgilash · qo'shimcha raqam · run tanlash · me'yorni yangilash · tanlangan me'yorni qo'llash · metodikani almashtirish · suyultirishga qayta hisob · natijalar tarixi · yangi o'lchov · 2-daraja natija · ommaviy o'zgartirish · blankda to'ldirish · fayllar · formula · ФНПД o'zgartirish · **yopilgan tahlilni qayta ochish**.

## 2. Aniqlangan arxitektura xavflari [I]

| Xavf | Asos | Bizning yechim [P] |
|---|---|---|
| Barcha foydalanuvchi bitta DB hisobi bilan ulanadi | [V: S33] | API qatlami; klient bazani ko'rmaydi |
| DB xizmat paroli ish stansiyasidagi matnli `.ini` faylda | [V: S33] | Klientda DB siri yo'q |
| Hujjatlarda zaif standart parollar (qiymati bu yerda yozilmadi) | [V: S32, S33] | Birinchi kirishda majburiy almashtirish, standart parol yo'q |
| Administrator UI'dan xom SQL yoza oladi | [V: S33] | Deklarativ kengaytma, read-only replika |
| Buyurtma logi eski versiyada **o'chirib qo'yiladigan** sozlama | [V: S33] | Audit o'chirilmaydi |
| MIS uchun DB'ga to'g'ridan-to'g'ri ODBC varianti | [V: S31] | Faqat API |

Bu ro'yxat 2019–2021 hujjatlariga asoslangan; joriy versiyada tuzatilgan bo'lishi mumkin.

## 3. Ruxsat modeli [P]

```mermaid
flowchart LR
  classDef real fill:#e8f3ff,stroke:#1b6ec2,color:#0b2540
  classDef prop fill:#fdeef0,stroke:#b3203a,color:#3d0a14
  U[Foydalanuvchi]:::real --> G[Guruh / rol]:::real
  G --> P1[Bo'lim va jadval huquqi]:::real
  G --> P2[Funksiya huquqi]:::real
  G --> P3[Hisobot huquqi]:::real
  G --> P4[Bo'limlar ro'yxati]:::real
  U --> S["Qamrov: tenant / filial / bo'lim"]:::prop
  S --> D{Siyosat dvigateli}:::prop
  P1 & P2 & P3 & P4 --> D
  A["Atributlar: sezgir test,<br/>davolovchi shifokor, vaqt"]:::prop --> D
  D --> R[Ruxsat / rad + audit]:::prop
```

Ko'k — TerraLab'da bor, qizil — taklif.

**Vazifalarni ajratish (SoD):** natijani kiritgan shaxs uni yakuniy tasdiqlay olmasin (siyosat bilan); kassir o'z smenasini o'zi yopib tekshirmasin; katalogni o'zgartirgan shaxs nashr qilmasin.

**Break-glass:** shoshilinch kirish sabab bilan, darhol bildirishnoma va keyingi ko'rib chiqish.

## 4. Tibbiy ma'lumotlar maxfiyligi: talablar

### Texnik [P]
1. TLS 1.2+ hamma joyda; ichki xizmatlar mTLS.
2. Diskda shifrlash + sezgir maydonlar uchun ustun darajasi (JShShIR, telefon, OIV natijasi).
3. Sirlar vault'da; repoda va konfiguratsiyada yo'q.
4. MFA administrator va masofaviy kirish uchun majburiy.
5. Audit: kim **ko'rgani** ham yoziladi, append-only, hash zanjiri, alohida saqlash.
6. Eksport va ommaviy chop alohida huquq va log bilan.
7. SMS/Telegram'da natijaning o'zi emas, havola + tasdiqlash. TerraLab ham SMS odatda faqat tayyorlik haqida ekanini yozadi [V: S13].
8. Test muhitida haqiqiy bemor ma'lumoti yo'q. (TerraLab demo videosida haqiqiyga o'xshash ismlar ko'rinadi: takrorlamaslik kerak bo'lgan xato.)
9. Yo'q qilish: retention jobi, huquqiy ushlab turish (legal hold).

### O'zbekiston huquqi (yuridik maslahat emas)
"Shaxsga doir ma'lumotlar to'g'risida"gi qonunning 27¹-moddasi 2026-03-26 da yangilangan (O'RQ-1125) [R04]:
- Mamlakat hududida **majburiy** saqlanadi: biometrik ma'lumotlar, **genetik ma'lumotlar**, telekom foydalanuvchilari ma'lumoti.
- Qolgan shaxsiy ma'lumot chet elda saqlanishi mumkin, agar shartlardan biri bajarilsa: adekvat himoya qiluvchi davlat; tasdiqlangan shartnomaviy/korporativ qoidalar; tan olingan xalqaro standartga muvofiqlik.
- Majburiy hududiy saqlanadigan bazalar davlat reyestrida ro'yxatdan o'tadi (20-modda).

**Amaliy xulosa [P]:** genetik/PCR-genetik testlar bo'lsa, ma'lumot O'zbekistonda saqlansin. Eng sodda yo'l — butun tizimni mahalliy data-markazda joylashtirish. Sog'liqni saqlash sohasidagi maxsus me'yorlar (tibbiy sir, yozuv saqlash muddati) alohida huquqshunos bilan tekshirilishi kerak [U].

## 5. Ishonchlilik

| Talab | TerraLab | Taklif [P] |
|---|---|---|
| Uzilishda ishlash | Masofaviy punktlar aloqa uzilganda ishlayveradi, keyin sinxronlanadi [V: S01] | Edge navbat + downtime tartibi |
| RPO / RTO | Topilmadi [U] | RPO ≤5 daq. (WAL arxiv), RTO ≤1 soat |
| Zaxira sinovi | Topilmadi [U] | Oylik avtomatik tiklash testi |
| Bir vaqtda foydalanuvchi | Litsenziya bilan cheklangan; tenderlarda 5–23 ulanish [C: S38–S41] | Texnik cheklov yo'q, yuklama testi bilan isbot |
| Yirik hajm | "Katta hajm uchun mo'ljallangan" [V: S01]; benchmark yo'q [U] | Maqsadni mijoz bilan belgilash, partition |

### Bir vaqtda tahrirlash [P]
Optimistik blokirovka (`version`), natija kiritishda qator darajasidagi "band" belgisi, tasdiqlashda `SELECT … FOR UPDATE`, idempotent import.

### Downtime tartibi [P]
Oldindan chop etilgan yorliqlar zaxirasi, qog'oz buyurtma shabloni, edge navbat, tiklangandan keyin orqaga kiritish rejimi (`entered_at` va `occurred_at` alohida).

## 6. Muvofiqlik tekshiruv ro'yxati [P]
- [ ] Tahdid modeli (STRIDE) · [ ] Rol matritsasi mijoz bilan tasdiqlangan · [ ] Pen-test · [ ] Zaxiradan tiklash dalili · [ ] Audit to'liqligi testi · [ ] Ma'lumotlar xaritasi · [ ] Rozilik matnlari (uz/ru) · [ ] Hodisaga javob rejasi · [ ] Yetkazib beruvchilar (SMS, Telegram) baholangan
