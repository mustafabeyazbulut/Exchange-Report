using ExchangeReport.Models;

namespace ExchangeReport.Models.ViewModels;

public class MailboxAtRiskRow
{
    public string DisplayName                { get; set; } = "";
    public string UserPrincipalName          { get; set; } = "";
    public double StorageUsedGB              { get; set; }
    public double IssueWarningQuotaGB        { get; set; }
    public double ProhibitSendQuotaGB        { get; set; }
    public double ProhibitSendReceiveQuotaGB { get; set; }
    public string Status                     { get; set; } = "";
    public string StatusCss                  { get; set; } = "";
    public double UsagePercent => ProhibitSendReceiveQuotaGB > 0
        ? Math.Round(StorageUsedGB / ProhibitSendReceiveQuotaGB * 100, 1) : 0;
}

public class QuotaStatusViewModel
{
    public ReportPeriod Period                { get; set; } = ReportPeriod.Daily;
    public int UnderLimit                    { get; set; }
    public int WarningIssued                 { get; set; }
    public int SendProhibited                { get; set; }
    public int SendReceiveProhibited         { get; set; }
    public int Total => UnderLimit + WarningIssued + SendProhibited + SendReceiveProhibited;
    public bool HasData => Total > 0;
    public List<MailboxAtRiskRow> AtRiskMailboxes { get; set; } = new();
    public bool HasAtRiskMailboxes => AtRiskMailboxes.Count > 0;
}
