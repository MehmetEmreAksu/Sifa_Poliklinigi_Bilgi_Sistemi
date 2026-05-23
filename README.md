# Şifa Polikliniği Bilgi Sistemi

YTÜ Yazılım Mühendisliği Dönem Projesi (2025-2026 Bahar) — Konu 1: Şifa Polikliniği Bilgi Sistemi

## Ekip

| Ad Soyad | No | Rol |
|---|---|---|
| Yahya Asım Döner | 23011083 | Proje Yöneticisi / Sistem Analisti |
| Mustafa Selim Gündüz | 22011065 | Veritabanı Yöneticisi |
| İsmayil Sultanli | 23011906 | Backend Geliştirici |
| Mehmet Emre Aksu | 23011608 | Frontend Geliştirici |
| Berkan Okyay | 22011074 | Test / QA |

## Teknolojiler

- **.NET 9** (ASP.NET Core MVC)
- **Entity Framework Core 9** + **PostgreSQL** (Npgsql)
- **Cookie Authentication** (rol bazlı yetkilendirme)
- **xUnit** (birim testler)
- **Bootstrap 5** (frontend)

## Kullanılan Tasarım Kalıpları (OOP)

| Kalıp | Nerede |
|---|---|
| **Strategy** | `IOdemeStrategy` → `NakitOdemeStrategy`, `KrediKartiOdemeStrategy` |
| **Repository** | EF Core `PoliklinikDbContext` |
| **Dependency Injection** | Tüm controller/service'lerde constructor injection |
| **Adapter / Mock** | `ISigortaService` + `MockSigortaService` (SGK simülasyonu) |
| **Service Layer** | `RandevuService`, `OdemeServisi` |

## Kurulum

### 1) Gereksinimler
- .NET 9 SDK
- PostgreSQL 14+
- Visual Studio 2022 (veya VS Code + C# extension)

### 2) Veritabanı bağlantı bilgisini ayarla
`SifaPoliklinigi.Web/appsettings.Development.json` dosyasını oluştur (`.example` uzantılı örnekten kopyala) ve postgres şifreni yaz:
```json
{
  "ConnectionStrings": {
    "PoliklinikDb": "Host=localhost;Port=5432;Database=sifa_poliklinigi;Username=postgres;Password=SIFRENIZ"
  }
}
```
> Bu dosya `.gitignore`'da, repo'ya gitmez.

### 3) Veritabanını oluştur
```powershell
cd SifaPoliklinigi.Web
dotnet ef database update
```
Uygulama ilk açıldığında **mock veriler otomatik yüklenir** (4 klinik, 8 doktor, 10 hasta, 20 randevu, 11 kullanıcı).

### 4) Çalıştır
Visual Studio: `SifaPoliklinigi.sln` → **F5**

Komut satırı:
```powershell
cd SifaPoliklinigi.Web
dotnet run
```

## Test Kullanıcıları

| Kullanıcı | Şifre | Rol |
|---|---|---|
| `admin` | `admin123` | Admin (her şey) |
| `sekreter` | `sekreter123` | Sekreter (hasta, randevu) |
| `vezne` | `vezne123` | Veznedar (ödeme) |
| `mehmet.yilmaz` | `123456` | Doktor (Göz) |
| `ayse.demir` | `123456` | Doktor (Göz) |
| `ali.kaya` | `123456` | Doktor (Üroloji) |
| `fatma.sahin` | `123456` | Doktor (Üroloji) |
| `hasan.celik` | `123456` | Doktor (Ortopedi) |
| `zeynep.aydin` | `123456` | Doktor (Ortopedi) |
| `mustafa.arslan` | `123456` | Doktor (Psikiyatri) |
| `elif.dogan` | `123456` | Doktor (Psikiyatri) |

## Yetki Matrisi

| Modül | Admin | Sekreter | Doktor | Veznedar |
|---|---|---|---|---|
| Klinik / Doktor / Kullanıcı yönetimi | ✅ | ❌ | ❌ | ❌ |
| Hasta görme | ✅ | ✅ | ✅ | ✅ |
| Hasta ekle/düzenle | ✅ | ✅ | ❌ | ❌ |
| Randevu oluştur/iptal | ✅ | ✅ | ❌ | ❌ |
| Muayene (sadece kendi randevuları) | ✅ | ❌ | ✅ | ❌ |
| Ödeme/Vezne | ✅ | ❌ | ❌ | ✅ |

## Modüller

- **Klinikler** — CRUD
- **Doktorlar** — CRUD (klinik dropdown)
- **Hastalar** — Kayıt, arama, detay (randevu+muayene+reçete+rapor geçmişi)
- **Randevular** — Slot bulma + alternatif tarih önerisi, oluşturma, iptal
- **Muayene** — Tanı/tedavi/doktor notu + çoklu reçete (ilaç satırları) + çoklu rapor (istirahat günleri) + yazdır
- **Vezne** — Sigorta sorgu (SGK mock) + indirim hesaplama (Strategy) + Nakit/Kart + makbuz
- **Kullanıcılar** — Admin için CRUD + rol bazlı erişim

## Testler

```powershell
cd SifaPoliklinigi.Tests
dotnet test
```

## Proje Yapısı

```
SifaPoliklinigi/
├── SifaPoliklinigi.sln
├── SifaPoliklinigi.Web/         # ASP.NET Core MVC
│   ├── Controllers/             # Backend (İsmayil)
│   ├── Models/                  # Domain (sınıf diyagramından)
│   ├── Services/                # Business logic + design patterns
│   ├── Data/                    # DbContext + MockSeeder (Mustafa Selim)
│   ├── Views/                   # Frontend (Mehmet Emre)
│   └── Migrations/              # EF Core migrations
└── SifaPoliklinigi.Tests/       # xUnit testler (Berkan)
```
