# JohaLAB

Laboratoriya boshqaruv tizimi: server, Windows ish o'rinlari va analizatorlar. Muallif: Jahonbek Murodullayev.

- [Qo'llanma: o'rnatish, birinchi kunlar, zaxira](docs/QOLLANMA.txt)
- [Funksiyalar holati: 175 tadan nima bor, nima yo'q](docs/FUNKSIYALAR.md)
- [Tuzilma va qarorlar](docs/ARXITEKTURA.md)
- [Sertifikatlash uchun hujjatlar](docs/sertifikat/README.md)

## Yig'ish

Linux yoki WSL: .NET SDK 10, `makensis`, `python3` (`cairosvg`, `pillow`).

```bash
./tools/build.sh
```

Natija: `dist/JohaLAB-Setup-<versiya>.exe`. Tez sinov uchun `TEZ=1 ./tools/build.sh` (siqilmaydi).

Linux server paketi va nazorat summalari:

```bash
./tools/bulut.sh
```

```bash
./tools/summa.sh
```

Android ilovasi (.NET `android` workload va Android SDK kerak):

```bash
cd src/JohaLab.Android && dotnet build -c Release -p:AndroidSdkDirectory=$ANDROID_HOME
```

## Sinov

```bash
cd tests/JohaLab.Tests && dotnet run -c Release -- all
```

## Uchinchi tomon

Avalonia (MIT), .NET (MIT), SkiaSharp (MIT), QRCoder (MIT), ZXing.Net (Apache 2.0), PDFium (BSD va Apache 2.0), Npgsql (PostgreSQL License), MySqlConnector (MIT), SQLite (ochiq mulk), Golos Text va Unbounded (OFL), Lucide ikonlari (ISC). TerraLab kodi, dizayni yoki belgisi ishlatilmagan.
