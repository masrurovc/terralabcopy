# 12. Ko'p filialli arxitektura

## 1. TerraLab'da qanday

| Fakt | Dalil |
|---|---|
| Tarmoq uchun bitta tizim: filiallararo logistika, umumiy narx va chegirma, tarmoq hisobotlari | [V: S01] |
| Tuzilma: qabulxonalar, laboratoriyalar, omborlar | [V: S01] |
| Markaziy obyekt **Підрозділ**: bitta bo'lim bir vaqtda qabulxona + moliya + ombor + laboratoriya bo'lishi mumkin | [V: S33] |
| Bo'limda shahar, manzil, tashkilot, o'z narx turi, material yetkazish vaqti, o'z raqamlash prefiksi | [V: S33] |
| Hisobdan chiqarish boshqa bo'limga yo'naltirilishi mumkin | [V: S33] |
| Kontragent punktlari uchun probirka balansi | [V: S33] |
| Aloqa: markazga VPN/RDP yoki **Replicator** | [V: S30, S34] |
| Aloqa uzilsa punkt ishlayveradi, keyin sinxron | [V: S01] |
| TerraLab Pro: har punkt o'z ish jarayoni, LIS bilan avtomatik almashinuv | [V: S03] |

**Alohida "Filial" obyekti topilmadi** [U]: bo'lim va tashkilot kombinatsiyasi vazifasini bajaradi [I].

### Replikatsiya haqida noma'lum [U]
Yo'nalish (bir yoki ikki tomonlama), konflikt qoidasi, chastota, qaysi jadvallar. Ma'lum bo'lgani: alohida doimiy Win32 dastur, o'z DB foydalanuvchisi, "beqaror kanal" uchun [V: S33, S34].

## 2. Uch topologiya

```mermaid
flowchart TB
  classDef real fill:#e8f3ff,stroke:#1b6ec2,color:#0b2540
  classDef prop fill:#fdeef0,stroke:#b3203a,color:#3d0a14
  subgraph A["A. Markaziy + RDP — TerraLab"]
    a1[Filial klienti]:::real -->|VPN/RDP| a2[(Markaziy Firebird)]:::real
  end
  subgraph B["B. Replikatsiya — TerraLab"]
    b1[Filial klienti]:::real --> b2[(Lokal Firebird)]:::real
    b2 <-->|Replicator| b3[(Markaziy Firebird)]:::real
  end
  subgraph C["C. Bulut + edge — taklif"]
    c1[Brauzer]:::prop --> c2[API]:::prop --> c3[(PostgreSQL)]:::prop
    c4[Edge agent<br/>yorliq, analizator, offline navbat]:::prop --> c2
  end
```

| | A | B | C |
|---|---|---|---|
| Internet uzilsa | To'xtaydi | Ishlaydi | Edge vazifalari ishlaydi, qolgani cheklangan |
| Konflikt | Yo'q | Bor | Kam (navbat, idempotent) |
| Yangilash | O'rta | Qiyin | Oson |
| Narx | O'rta | Yuqori | Past |

## 3. Taklif [P]

### Ierarxiya
`Tenant → Yuridik shaxs → Filial → Bo'lim → Ish joyi`. TerraLab'ning "bitta bo'limda bir necha rol" g'oyasini saqlang: `department.capabilities = {reception, collection, laboratory, stock, cash}`.

### Nima umumiy, nima lokal

| Markazda | Filial ustidan yozishi mumkin |
|---|---|
| Test katalogi, parametr, LOINC | Bajaruvchi laboratoriya, TAT, yetkazish vaqti |
| Me'yor | Faqat analizator/metodikaga bog'liq variant |
| Narx ro'yxati | Filial narxi |
| Rol shablonlari | Foydalanuvchi va qamrov |
| Blank shabloni | Logotip, manzil, til |

### Namuna yo'naltirish
Qoida: `(test, filial, vaqt) → bajaruvchi laboratoriya`. Muddat = tashish vaqti + laboratoriya kesish vaqti (cut-off) + bajarish kunlari − bayramlar. Bu formulaning barcha tarkibiy qismlari TerraLab'da ham bor [V: S33].

### Multi-tenancy qarori (ochiq)

| Variant | Qachon |
|---|---|
| Bitta baza + `tenant_id` + RLS | SaaS, ko'p kichik laboratoriya |
| Tenantga alohida baza | Yirik tarmoq, davlat, on-premise |

Kod ikkalasini ham qo'llasin: ulanish tenant bo'yicha tanlanadi, RLS doim yoqilgan.

### Filiallararo ko'rinish
Standart holatda filial faqat o'z buyurtmalarini ko'radi. Bemor tarixi butun tarmoqda ko'rinishi **siyosat** va rozilik bilan. Bajaruvchi laboratoriya faqat o'ziga yuborilgan namunani ko'radi.
