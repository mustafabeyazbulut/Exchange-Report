using ExchangeReport.Models;

namespace ExchangeReport.Models.ViewModels;

public class MailboxCountRow
{
    public string Date { get; set; } = string.Empty;
    public int Total { get; set; }
    public int Active { get; set; }
}

public class MailboxCountViewModel
{
    public ReportPeriod Period { get; set; } = ReportPeriod.D7;
    public List<MailboxCountRow> Rows { get; set; } = new();
    public bool HasData => Rows.Count > 0;
}
