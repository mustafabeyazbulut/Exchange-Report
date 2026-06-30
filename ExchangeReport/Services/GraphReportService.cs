using Azure.Identity;
using ExchangeReport.Configuration;
using ExchangeReport.Models;
using ExchangeReport.Models.ViewModels;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Microsoft.Graph;

namespace ExchangeReport.Services;

public class GraphReportService : IGraphReportService
{
    private readonly IOptions<AzureAdConfig> _config;
    private readonly IMemoryCache _cache;
    private GraphServiceClient? _graph;
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5);

    public GraphReportService(IOptions<AzureAdConfig> config, IMemoryCache cache)
    {
        _config = config;
        _cache  = cache;
    }

    private GraphServiceClient Graph
    {
        get
        {
            if (_graph is null)
            {
                var c = _config.Value;
                var credential = new ClientSecretCredential(c.TenantId, c.ClientId, c.ClientSecret);
                _graph = new GraphServiceClient(credential,
                    new[] { "https://graph.microsoft.com/.default" });
            }
            return _graph;
        }
    }

    private async Task<T> GetCachedAsync<T>(string key, Func<Task<T>> fetch)
    {
        if (_cache.TryGetValue(key, out T? cached) && cached is not null)
            return cached;
        var result = await fetch();
        _cache.Set(key, result, CacheDuration);
        return result;
    }

    private static async Task<List<string[]>> ReadCsvAsync(Stream? stream)
    {
        if (stream is null) return new List<string[]>();
        using var reader = new StreamReader(stream);
        var content = await reader.ReadToEndAsync();
        var lines = content.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        return lines.Select(l => l.TrimEnd('\r').Split(',')).ToList();
    }

    // ─── Public API ──────────────────────────────────────────────────────────

    public Task<EmailActivityViewModel> GetEmailActivityAsync(ReportPeriod period) =>
        GetCachedAsync($"email_activity_{period}", () => FetchEmailActivityAsync(period));

    public Task<ActiveUsersViewModel> GetActiveUsersAsync(ReportPeriod period) =>
        GetCachedAsync($"active_users_{period}", () => FetchActiveUsersAsync(period));

    public Task<MailboxStorageViewModel> GetMailboxStorageAsync(ReportPeriod period) =>
        GetCachedAsync($"mailbox_storage_{period}", () => FetchMailboxStorageAsync(period));

    public Task<MailboxCountViewModel> GetMailboxCountAsync(ReportPeriod period) =>
        GetCachedAsync($"mailbox_count_{period}", () => FetchMailboxCountAsync(period));

    public Task<QuotaStatusViewModel> GetQuotaStatusAsync(ReportPeriod period) =>
        GetCachedAsync($"quota_status_{period}", () => FetchQuotaStatusAsync(period));

    public Task<ClientUsageViewModel> GetClientUsageAsync(ReportPeriod period) =>
        GetCachedAsync($"client_usage_{period}", () => FetchClientUsageAsync(period));

    public Task<OutlookVersionsViewModel> GetOutlookVersionsAsync(ReportPeriod period) =>
        GetCachedAsync($"outlook_versions_{period}", () => FetchOutlookVersionsAsync(period));

    public Task<(List<TopUserRow> TopSenders, List<TopUserRow> TopReceivers)> GetTopUsersAsync(ReportPeriod period) =>
        GetCachedAsync($"top_users_{period}", () => FetchTopUsersAsync(period));

    public Task<DashboardViewModel> GetDashboardAsync(ReportPeriod period) =>
        GetCachedAsync($"dashboard_{period}", () => FetchDashboardAsync(period));

    // ─── Fetch implementations ───────────────────────────────────────────────

    private async Task<EmailActivityViewModel> FetchEmailActivityAsync(ReportPeriod period)
    {
        var vm = new EmailActivityViewModel { Period = period };
        var apiPeriod = period.ToApiPeriod();

        var stream = await Graph.Reports
            .GetEmailActivityCountsWithPeriod(apiPeriod)
            .GetAsync();

        var rows = await ReadCsvAsync(stream);
        foreach (var cols in rows.Skip(1))
        {
            if (cols.Length < 7) continue;
            vm.Rows.Add(new EmailActivityRow
            {
                Date    = cols[6].Trim(),
                Send    = long.TryParse(cols[1].Trim(), out var s)  ? s  : 0,
                Receive = long.TryParse(cols[2].Trim(), out var r)  ? r  : 0,
                Read    = long.TryParse(cols[3].Trim(), out var rd) ? rd : 0,
            });
        }

        if (period == ReportPeriod.Daily && vm.Rows.Count > 0)
            vm.Rows = vm.Rows.TakeLast(1).ToList();

        vm.Rows = vm.Rows.OrderBy(r => r.Date).ToList();
        return vm;
    }

    private async Task<ActiveUsersViewModel> FetchActiveUsersAsync(ReportPeriod period)
    {
        var vm = new ActiveUsersViewModel { Period = period };
        var apiPeriod = period.ToApiPeriod();

        var stream = await Graph.Reports
            .GetEmailActivityUserCountsWithPeriod(apiPeriod)
            .GetAsync();

        var rows = await ReadCsvAsync(stream);
        foreach (var cols in rows.Skip(1))
        {
            if (cols.Length < 7) continue;
            vm.Rows.Add(new ActiveUsersRow
            {
                Date    = cols[6].Trim(),
                Send    = int.TryParse(cols[1].Trim(), out var s)  ? s  : 0,
                Receive = int.TryParse(cols[2].Trim(), out var r)  ? r  : 0,
                Read    = int.TryParse(cols[3].Trim(), out var rd) ? rd : 0,
            });
        }

        if (period == ReportPeriod.Daily && vm.Rows.Count > 0)
            vm.Rows = vm.Rows.TakeLast(1).ToList();

        vm.Rows = vm.Rows.OrderBy(r => r.Date).ToList();
        return vm;
    }

    private async Task<MailboxStorageViewModel> FetchMailboxStorageAsync(ReportPeriod period)
    {
        var vm = new MailboxStorageViewModel { Period = period };
        var apiPeriod = period.ToApiPeriod();

        var stream = await Graph.Reports
            .GetMailboxUsageStorageWithPeriod(apiPeriod)
            .GetAsync();

        var rows = await ReadCsvAsync(stream);
        foreach (var cols in rows.Skip(1))
        {
            if (cols.Length < 3) continue;
            var bytes = long.TryParse(cols[1].Trim(), out var b) ? b : 0;
            vm.Rows.Add(new MailboxStorageRow
            {
                Date          = cols[2].Trim(),
                StorageUsedGB = Math.Round(bytes / 1_073_741_824.0, 2)
            });
        }

        if (period == ReportPeriod.Daily && vm.Rows.Count > 0)
            vm.Rows = vm.Rows.TakeLast(1).ToList();

        vm.Rows = vm.Rows.OrderBy(r => r.Date).ToList();
        return vm;
    }

    private async Task<MailboxCountViewModel> FetchMailboxCountAsync(ReportPeriod period)
    {
        var vm = new MailboxCountViewModel { Period = period };
        var apiPeriod = period.ToApiPeriod();

        var stream = await Graph.Reports
            .GetMailboxUsageMailboxCountsWithPeriod(apiPeriod)
            .GetAsync();

        var rows = await ReadCsvAsync(stream);
        foreach (var cols in rows.Skip(1))
        {
            if (cols.Length < 4) continue;
            vm.Rows.Add(new MailboxCountRow
            {
                Date   = cols[3].Trim(),
                Total  = int.TryParse(cols[1].Trim(), out var t) ? t : 0,
                Active = int.TryParse(cols[2].Trim(), out var a) ? a : 0,
            });
        }

        if (period == ReportPeriod.Daily && vm.Rows.Count > 0)
            vm.Rows = vm.Rows.TakeLast(1).ToList();

        vm.Rows = vm.Rows.OrderBy(r => r.Date).ToList();
        return vm;
    }

    private async Task<(int underLimit, int warningIssued, int sendProhibited, int srProhibited)>
        FetchQuotaSummaryOnlyAsync(ReportPeriod period)
    {
        var stream = await Graph.Reports
            .GetMailboxUsageQuotaStatusMailboxCountsWithPeriod(period.ToApiPeriod())
            .GetAsync();
        var rows = await ReadCsvAsync(stream);
        var row  = rows.Skip(1).LastOrDefault();
        if (row is null || row.Length < 5) return (0, 0, 0, 0);
        return (
            int.TryParse(row[1].Trim(), out var u)   ? u   : 0,
            int.TryParse(row[2].Trim(), out var w)   ? w   : 0,
            int.TryParse(row[3].Trim(), out var sp)  ? sp  : 0,
            int.TryParse(row[4].Trim(), out var srp) ? srp : 0
        );
    }

    private async Task<QuotaStatusViewModel> FetchQuotaStatusAsync(ReportPeriod period)
    {
        var vm = new QuotaStatusViewModel { Period = period };
        var apiPeriod = period.ToApiPeriod();

        var stream = await Graph.Reports
            .GetMailboxUsageDetailWithPeriod(apiPeriod)
            .GetAsync();

        // Tüm sayımlar detail verisinden türetilir — summary API ile tutarsızlık olmaz
        // CSV: 0=RefreshDate, 1=UPN, 2=DisplayName, 3=IsDeleted, 4=DeletedDate,
        //      5=CreatedDate, 6=LastActivityDate, 7=ItemCount,
        //      8=StorageUsed(Byte), 9=IssueWarning(Byte), 10=ProhibitSend(Byte),
        //      11=ProhibitSendReceive(Byte)
        int underLimit = 0;
        var rows = await ReadCsvAsync(stream);
        foreach (var cols in rows.Skip(1))
        {
            if (cols.Length < 12) continue;
            if (cols[3].Trim().Equals("True", StringComparison.OrdinalIgnoreCase)) continue;

            var storageBytes = long.TryParse(cols[8].Trim(),  out var sb)  ? sb  : 0L;
            var warnBytes    = long.TryParse(cols[9].Trim(),  out var wb)  ? wb  : 0L;
            var sendBytes    = long.TryParse(cols[10].Trim(), out var spb) ? spb : 0L;
            var srBytes      = long.TryParse(cols[11].Trim(), out var srb) ? srb : 0L;

            if (warnBytes <= 0 || storageBytes < warnBytes)
            {
                underLimit++;
                continue;
            }

            string status, statusCss;
            if (srBytes > 0 && storageBytes >= srBytes)
                { status = "Gönderme/Alma Engeli"; statusCss = "er-badge--red"; }
            else if (sendBytes > 0 && storageBytes >= sendBytes)
                { status = "Gönderme Engeli"; statusCss = "er-badge--orange"; }
            else
                { status = "Uyarı Verildi"; statusCss = "er-badge--yellow"; }

            vm.AtRiskMailboxes.Add(new MailboxAtRiskRow
            {
                DisplayName               = cols[2].Trim(),
                UserPrincipalName         = cols[1].Trim(),
                StorageUsedGB             = Math.Round(storageBytes / 1_073_741_824.0, 2),
                IssueWarningQuotaGB       = Math.Round(warnBytes    / 1_073_741_824.0, 2),
                ProhibitSendQuotaGB       = Math.Round(sendBytes    / 1_073_741_824.0, 2),
                ProhibitSendReceiveQuotaGB = Math.Round(srBytes     / 1_073_741_824.0, 2),
                Status    = status,
                StatusCss = statusCss,
            });
        }

        vm.UnderLimit            = underLimit;
        vm.WarningIssued         = vm.AtRiskMailboxes.Count(m => m.StatusCss == "er-badge--yellow");
        vm.SendProhibited        = vm.AtRiskMailboxes.Count(m => m.StatusCss == "er-badge--orange");
        vm.SendReceiveProhibited = vm.AtRiskMailboxes.Count(m => m.StatusCss == "er-badge--red");

        vm.AtRiskMailboxes = vm.AtRiskMailboxes
            .OrderByDescending(m => m.StorageUsedGB)
            .ToList();

        return vm;
    }

    private async Task<(List<TopUserRow> TopSenders, List<TopUserRow> TopReceivers)> FetchTopUsersAsync(ReportPeriod period)
    {
        var stream = await Graph.Reports
            .GetEmailActivityUserDetailWithPeriod(period.ToApiPeriod())
            .GetAsync();
        var rows = await ReadCsvAsync(stream);
        return ParseTopUsers(rows);
    }

    public static (List<TopUserRow> TopSenders, List<TopUserRow> TopReceivers) ParseTopUsers(
        List<string[]> rows, int topN = 8)
    {
        var parsed = rows.Skip(1)
            .Where(c => c.Length >= 8 &&
                        !c[3].Trim().Equals("True", StringComparison.OrdinalIgnoreCase))
            .Select(c => new TopUserRow(
                DisplayName: TruncateName(c[2].Trim()),
                Upn:         c[1].Trim(),
                SendCount:    long.TryParse(c[6].Trim(), out var s) ? s : 0,
                ReceiveCount: long.TryParse(c[7].Trim(), out var r) ? r : 0))
            .ToList();

        return (
            parsed.OrderByDescending(u => u.SendCount).Take(topN).ToList(),
            parsed.OrderByDescending(u => u.ReceiveCount).Take(topN).ToList()
        );
    }

    private static string TruncateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return name;
        return name.Length <= 18 ? name : name[..17] + "…";
    }

    private async Task<ClientUsageViewModel> FetchClientUsageAsync(ReportPeriod period)
    {
        var vm = new ClientUsageViewModel { Period = period };
        var apiPeriod = period.ToApiPeriod();

        var stream = await Graph.Reports
            .GetEmailAppUsageAppsUserCountsWithPeriod(apiPeriod)
            .GetAsync();

        var rows = await ReadCsvAsync(stream);
        var lastRow = rows.Skip(1).LastOrDefault();
        if (lastRow != null && lastRow.Length >= 10)
        {
            var clients = new[]
            {
                ("Mail for Mac",        lastRow[1]),
                ("Outlook for Mac",     lastRow[2]),
                ("Outlook for Windows", lastRow[3]),
                ("Outlook for Mobile",  lastRow[4]),
                ("Other Mobile",        lastRow[5]),
                ("Outlook Web (OWA)",   lastRow[6]),
                ("POP3",                lastRow[7]),
                ("IMAP4",               lastRow[8]),
                ("SMTP",                lastRow[9]),
            };

            vm.Rows = clients
                .Select(c => new ClientUsageRow
                {
                    ClientName = c.Item1,
                    UserCount  = int.TryParse(c.Item2.Trim(), out var n) ? n : 0
                })
                .Where(r => r.UserCount > 0)
                .OrderByDescending(r => r.UserCount)
                .ToList();
        }
        return vm;
    }

    private async Task<OutlookVersionsViewModel> FetchOutlookVersionsAsync(ReportPeriod period)
    {
        var vm = new OutlookVersionsViewModel { Period = period };
        var apiPeriod = period.ToApiPeriod();

        var stream = await Graph.Reports
            .GetEmailAppUsageVersionsUserCountsWithPeriod(apiPeriod)
            .GetAsync();

        var rows = await ReadCsvAsync(stream);
        foreach (var cols in rows.Skip(1))
        {
            if (cols.Length < 3) continue;
            var count = int.TryParse(cols[2].Trim(), out var n) ? n : 0;
            if (count == 0) continue;
            vm.Rows.Add(new OutlookVersionRow
            {
                Version   = cols[1].Trim(),
                UserCount = count
            });
        }

        vm.Rows = vm.Rows.OrderByDescending(r => r.UserCount).ToList();
        return vm;
    }

    private async Task<DashboardViewModel> FetchDashboardAsync(ReportPeriod period)
    {
        var activityTask    = FetchEmailActivityAsync(period);
        var usersTask       = FetchActiveUsersAsync(period);
        var storageTask     = FetchMailboxStorageAsync(period);
        var quotaTask       = FetchQuotaStatusAsync(period);
        var topUsersTask    = FetchTopUsersAsync(period);
        var clientUsageTask = FetchClientUsageAsync(period);

        await Task.WhenAll(activityTask, usersTask, storageTask,
                           quotaTask, topUsersTask, clientUsageTask);

        var activity    = await activityTask;
        var users       = await usersTask;
        var storage     = await storageTask;
        var quotaVm     = await quotaTask;
        var underLimit      = quotaVm.UnderLimit;
        var warningIssued   = quotaVm.WarningIssued;
        var sendProhibited  = quotaVm.SendProhibited;
        var srProhibited    = quotaVm.SendReceiveProhibited;
        var (topSenders, topReceivers) = await topUsersTask;
        var clientUsage = await clientUsageTask;

        var vm = new DashboardViewModel { Period = period };

        if (activity.Rows.Count > 0)
        {
            vm.TotalSent     = activity.Rows.Sum(r => r.Send);
            vm.TotalReceived = activity.Rows.Sum(r => r.Receive);
        }

        if (users.Rows.Count > 0)
            vm.ActiveUsers = users.Rows.Max(r => Math.Max(r.Send, r.Receive));

        vm.StorageUsedGB      = storage.CurrentStorageGB;
        vm.StorageUsedPercent = 0;

        vm.TotalMailboxes       = underLimit + warningIssued + sendProhibited + srProhibited;
        vm.CriticalMailboxCount = sendProhibited + srProhibited;
        vm.WarningMailboxCount  = warningIssued;

        vm.ActivityRows = activity.Rows;
        vm.StorageRows  = storage.Rows;
        vm.QuotaUnderLimit            = underLimit;
        vm.QuotaWarningIssued         = warningIssued;
        vm.QuotaSendProhibited        = sendProhibited;
        vm.QuotaSendReceiveProhibited = srProhibited;

        vm.TopSenders   = topSenders;
        vm.TopReceivers = topReceivers;
        vm.ClientUsage  = clientUsage;

        return vm;
    }
}
