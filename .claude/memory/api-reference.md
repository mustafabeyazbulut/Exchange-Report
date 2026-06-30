---
name: api-reference
description: Microsoft Graph Reports API endpoint'leri ve CSV kolon yapıları
metadata:
  type: reference
---

# Graph Reports API Referansı

## Kullanılan Endpoint'ler

| Metot | Graph Endpoint | Açıklama |
|-------|---------------|----------|
| GetEmailActivityAsync | getEmailActivityCounts(period) | Günlük gönderilen/alınan/okunan mail sayısı |
| GetActiveUsersAsync | getEmailActivityUserCounts(period) | Aktif kullanıcı sayısı |
| GetMailboxStorageAsync | getMailboxUsageStorage(period) | Toplam depolama kullanımı |
| GetMailboxCountAsync | getMailboxUsageMailboxCounts(period) | Toplam + aktif mailbox sayısı |
| GetQuotaStatusAsync | getMailboxUsageQuotaStatusMailboxCounts(period) + getMailboxUsageDetail(period) | Kota özeti + per-mailbox detayı |
| GetClientUsageAsync | getEmailAppUsageAppsUserCounts(period) | İstemci bazlı kullanım |
| GetOutlookVersionsAsync | getEmailAppUsageVersionsUserCounts(period) | Outlook sürüm dağılımı |

## CSV Kolon Yapıları

### getEmailActivityCounts
- [0] Report Refresh Date
- [1] Send
- [2] Receive
- [3] Read
- [4] Meeting Created
- [5] Meeting Interacted
- [6] Report Date

### getMailboxUsageStorage
- [0] Report Refresh Date
- [1] Storage Used (Byte)
- [2] Report Date

### getMailboxUsageMailboxCounts
- [0] Report Refresh Date
- [1] Total
- [2] Active
- [3] Report Date

### getMailboxUsageQuotaStatusMailboxCounts
- [0] Report Refresh Date
- [1] Under Limit
- [2] Warning Issued
- [3] Send Prohibited
- [4] Send/Receive Prohibited
- [5] Report Date

### getMailboxUsageDetail
- [0] Report Refresh Date
- [1] User Principal Name
- [2] Display Name
- [3] Is Deleted (True/False)
- [4] Deleted Date
- [5] Created Date
- [6] Last Activity Date
- [7] Item Count
- [8] Storage Used (Byte)
- [9] Issue Warning Quota (Byte)
- [10] Prohibit Send Quota (Byte)
- [11] Prohibit Send/Receive Quota (Byte)

### getEmailAppUsageAppsUserCounts
- [0] Report Refresh Date
- [1] Mail For Mac
- [2] Outlook For Mac
- [3] Outlook For Windows
- [4] Outlook For Mobile
- [5] Other For Mobile
- [6] Outlook For Web
- [7] POP3 App
- [8] IMAP4 App
- [9] SMTP App
- [10] Report Date

## API Kısıtları

- Minimum periyot: D7 (7 gün) — D1 veya saatlik yok
- "Bugün" = D7 sorgula + `TakeLast(1)` ile son satır
- Gönderilen/alınan mail boyutu: **HİÇBİR ENDPOINT'TE YOK**
- Saatlik granülarite: **MEVCUT DEĞİL**
- getMailboxUsageDetail büyük organizasyonlarda yavaş olabilir — Dashboard'da kullanılmaz
