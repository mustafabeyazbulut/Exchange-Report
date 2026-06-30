using ExchangeReport.Models;

namespace ExchangeReport.Models.ViewModels;

public class MailboxStorageRow
{
    public string Date { get; set; } = string.Empty;
    public double StorageUsedGB { get; set; }
}

public class MailboxStorageViewModel
{
    public ReportPeriod Period { get; set; } = ReportPeriod.D7;
    public List<MailboxStorageRow> Rows { get; set; } = new();
    public double CurrentStorageGB => Rows.LastOrDefault()?.StorageUsedGB ?? 0;
    public bool HasData => Rows.Count > 0;
}
