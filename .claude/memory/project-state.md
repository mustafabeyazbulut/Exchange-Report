---
name: project-state
description: ExchangeReport projesinin mevcut teknik durumu, mimarisi ve tamamlanan özellikler
metadata:
  type: project
---

# ExchangeReport — Proje Durumu

ASP.NET Core MVC (.NET 8) ile yapılmış Exchange Online raporlama uygulaması. Microsoft Graph SDK v5 + Azure.Identity (Client Credentials flow) kullanıyor.

## Tech Stack

- **Framework**: ASP.NET Core MVC .NET 8
- **Graph**: Microsoft.Graph 5.105.0 + Azure.Identity 1.21.0
- **UI**: Tabler UI Kit 1.0.0-beta17 (Bootstrap 5 superset) — tamamen lokal `wwwroot/lib/tabler/`
- **Icons**: Bootstrap Icons 1.11.3 — lokal `wwwroot/lib/bootstrap-icons/`
- **Charts**: Chart.js 4.4.4 — lokal `wwwroot/lib/chart.js/`
- **Font**: Inter (Regular/SemiBold/Bold woff2) — lokal `wwwroot/lib/inter/`
- **Kural**: Hiçbir CDN/dış URL yok, her şey lokal

## Proje Yapısı

```
ExchangeReport/
├── Configuration/AzureAdConfig.cs         — TenantId, ClientId, ClientSecret
├── Controllers/
│   ├── ReportControllerBase.cs            — TryGetReport<T> hata yakalama base class
│   ├── HomeController.cs                  — Dashboard
│   ├── MailActivityController.cs
│   ├── ActiveUsersController.cs
│   ├── MailboxStorageController.cs
│   ├── MailboxCountController.cs
│   ├── QuotaStatusController.cs
│   ├── ClientUsageController.cs
│   └── OutlookVersionsController.cs
├── Services/
│   ├── IGraphReportService.cs             — 8 metot interface
│   └── GraphReportService.cs             — Lazy init + IMemoryCache caching
├── Models/
│   ├── ReportPeriod.cs                   — Enum + extensions
│   └── ViewModels/                        — Her rapor için ViewModel
├── Views/
│   ├── Shared/
│   │   ├── _Layout.cshtml
│   │   ├── _SidebarNav.cshtml
│   │   ├── _PeriodSelector.cshtml
│   │   └── ConfigError.cshtml
│   ├── Home/Index.cshtml                  — Dashboard (6 KPI + health bar + grafikler)
│   └── QuotaStatus/Index.cshtml          — Doughnut + at-risk mailbox tablosu
└── wwwroot/
    ├── css/site.css                       — Tam dark premium tema (~800 satır)
    └── js/site.js                         — Chart defaults + countup animasyon + CSV export
```

## Kritik Tasarım Kararları

### GraphServiceClient Lazy Init
`ClientSecretCredential` constructor'da değil, ilk Graph API çağrısında oluşturuluyor. Aksi halde appsettings'te placeholder değerler varken uygulama başlarken crash ediyor.

### IMemoryCache Caching (5 dakika TTL)
Tüm 8 servis metodu `GetCachedAsync<T>` wrapper üzerinden çalışıyor. Cache key: `email_activity_Daily`, `quota_status_D7` gibi.

Dashboard için `FetchQuotaSummaryOnlyAsync` kullanılıyor (hafif) — tam mailbox detayı çekmiyor. Kota detayı (`getMailboxUsageDetail`) sadece QuotaStatus sayfasında çalışıyor.

### ReportPeriod Enum
- `Daily` → Graph API D7 sorgusu + `TakeLast(1)` — "Bugün" olarak gösterilir
- `D7`, `D30`, `D90`, `D180` → direkt API parametresi
- Default: `Daily` (tüm controller'larda `period ?? "daily"`)

### Period Seçici Etiketleri
- Bugün (Daily) — varsayılan
- 7 Gün (D7)
- 30 Gün (D30)
- 90 Gün (D90)
- 180 Gün (D180)

**Önemli**: "Son 24 Saat" gibi bir seçenek eklenEMEZ — Graph Reports API saatlik veri döndürmüyor, sadece günlük agregat.

**Önemli**: Gönderilen/alınan mail boyutu (size) metriği Graph Reports API'de yok — hiçbir endpoint'te mevcut değil.

## Dashboard Özellikleri

- **Sistem sağlık çubuğu**: Mail Akışı / Kota Durumu / Depolama / Aktif Kullanıcı — renk kodlu (ok/warn/crit), kritik durumda kırmızı pulse
- **6 KPI kartı**: Gönderilen · Alınan · Aktif Kullanıcı · Toplam Mailbox · Depolama · Kota Uyarısı
- **Countup animasyonu**: Sayfa yüklenince KPI sayıları 0'dan animasyonlu sayar
- **Kart giriş animasyonu**: er-animate-in / er-fade-up — kademeli fade-up
- **Hover glow**: Her kart kendi stat rengiyle parlar
- **Grafikler**: Mail aktivitesi line chart (gradient fill, 300px) + Kota doughnut + Depolama area chart

## QuotaStatus Özellikleri

- Özet tablo + doughnut chart (4 kategori)
- **At-risk mailbox tablosu**: `getMailboxUsageDetail` API'den çekiliyor, storage >= warningQuota olan mailbox'lar listelenir
- Progress bar ile doluluk yüzdesi (sarı/turuncu/kırmızı)
- `MailboxAtRiskRow`: DisplayName, UPN, StorageUsedGB, QuotaGB, UsagePercent, Status, StatusCss

## Hata Yönetimi

`ReportControllerBase.TryGetReport<T>` — tüm controller'lar bunu kullanıyor. Azure AD hataları, ArgumentException, genel hatalar yakalanıp `ConfigError.cshtml` view'ına yönlendiriliyor.

## Stil Sistemi (CSS Tokens)

```
--er-bg: #081224        -- Ana arka plan
--er-surface: #0f2040   -- Kart yüzeyi
--er-accent: #3b82f6    -- Mavi vurgu
--er-green: #10b981
--er-yellow: #f59e0b
--er-orange: #f97316
--er-red: #ef4444
--er-teal: #06b6d4
--er-purple: #8b5cf6
```

Dot-grid arka plan texture: `body::before` radial-gradient.

**Why:** Kullanıcı profesyonel enterprise dashboard istiyor, AdminDroid/ManageEngine seviyesi.
**How to apply:** Yeni özellik eklerken dark theme token'larını kullan, CDN kullanma, lokal library zorunlu.
