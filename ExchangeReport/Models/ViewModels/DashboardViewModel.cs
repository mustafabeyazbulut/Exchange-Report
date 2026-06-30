using ExchangeReport.Models;

namespace ExchangeReport.Models.ViewModels;

public class DashboardViewModel
{
    public ReportPeriod Period { get; set; } = ReportPeriod.D7;

    public long TotalSent { get; set; }
    public long TotalReceived { get; set; }
    public int ActiveUsers { get; set; }
    public int TotalMailboxes { get; set; }
    public double StorageUsedGB { get; set; }
    public double StorageUsedPercent { get; set; }

    public double? SentChangePercent { get; set; }
    public double? ReceivedChangePercent { get; set; }

    public int CriticalMailboxCount { get; set; }
    public int WarningMailboxCount { get; set; }
    public bool HasQuotaWarning => CriticalMailboxCount > 0 || WarningMailboxCount > 0;

    // Chart data
    public List<EmailActivityRow>  ActivityRows { get; set; } = new();
    public List<MailboxStorageRow> StorageRows  { get; set; } = new();
    public int QuotaUnderLimit            { get; set; }
    public int QuotaWarningIssued         { get; set; }
    public int QuotaSendProhibited        { get; set; }
    public int QuotaSendReceiveProhibited { get; set; }

    // Top users (from getEmailActivityUserDetail)
    public List<TopUserRow> TopSenders   { get; set; } = new();
    public List<TopUserRow> TopReceivers { get; set; } = new();
    public ClientUsageViewModel? ClientUsage { get; set; }

    public bool HasChartData => ActivityRows.Count > 1;
}
