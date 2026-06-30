# Exchange Mail Akışı

ASP.NET Core dashboard for Microsoft 365 Exchange Online mail flow reports via Microsoft Graph API.

## Features

- **TV Dashboard Mode** — Full-screen, scroll-free layout designed for wall-mounted monitors
- **Mail Activity** — Sent/received mail counts with grouped bar chart trend
- **Top Senders & Receivers** — Top 8 users by send/receive count per period
- **Quota Status** — Mailbox quota breakdown (Normal / Warning / Send Prohibited / S/R Prohibited)
- **Storage Tracking** — Total mailbox storage usage
- **Client Usage** — Mail client breakdown (Outlook, OWA, Mobile, SMTP, IMAP, POP3)
- **Bilingual Labels** — Turkish / English on all KPIs and sections
- **5-minute cache** — All Graph API responses cached via `IMemoryCache`
- **Period selector** — Today / 7 / 30 / 90 / 180 days

## Tech Stack

- ASP.NET Core MVC (.NET 8)
- Microsoft Graph SDK v5
- Chart.js
- Bootstrap 5 + Bootstrap Icons
- xUnit + Moq (tests)

## Prerequisites

- .NET 8 SDK
- Microsoft 365 tenant with Exchange Online
- Azure AD app registration with the following **application permissions**:
  - `Reports.Read.All`

## Setup

**1. Clone the repo**

```bash
git clone https://github.com/MBEYAZBULUT/exchange-report.git
cd exchange-report
```

**2. Configure Azure AD credentials**

Edit `ExchangeReport/appsettings.json` and fill in your values:

```json
{
  "AzureAd": {
    "TenantId": "YOUR_TENANT_ID",
    "ClientId": "YOUR_CLIENT_ID",
    "ClientSecret": "YOUR_CLIENT_SECRET"
  }
}
```

Or use environment variables / [.NET User Secrets](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets):

```bash
dotnet user-secrets set "AzureAd:TenantId"     "your-tenant-id"
dotnet user-secrets set "AzureAd:ClientId"     "your-client-id"
dotnet user-secrets set "AzureAd:ClientSecret" "your-client-secret"
```

**3. Run**

```bash
dotnet run --project ExchangeReport
```

Open `https://localhost:5001` in your browser.

## Azure AD App Registration

1. Go to [Azure Portal](https://portal.azure.com) → **App registrations** → **New registration**
2. Add a **Client secret** under *Certificates & secrets*
3. Under *API permissions*, add:
   - `Reports.Read.All` (Application permission)
4. Grant admin consent

## Project Structure

```
ExchangeReport/
├── Controllers/         # Home, QuotaStatus, MailActivity, etc.
├── Models/ViewModels/   # DashboardViewModel, TopUserRow, etc.
├── Services/            # IGraphReportService, GraphReportService
├── Views/
│   ├── Home/            # Index.cshtml, _DashboardData.cshtml
│   └── Shared/          # _Layout.cshtml, _SidebarNav.cshtml
└── wwwroot/             # CSS, JS, Bootstrap (local, no CDN)

ExchangeReport.Tests/    # xUnit tests for parsers and models
```

## License

MIT
