using ExchangeReport.Models;

namespace ExchangeReport.Models.ViewModels;

public class EmailActivityRow
{
    public string Date { get; set; } = string.Empty;
    public long Send { get; set; }
    public long Receive { get; set; }
    public long Read { get; set; }
}

public class EmailActivityViewModel
{
    public ReportPeriod Period { get; set; } = ReportPeriod.D7;
    public List<EmailActivityRow> Rows { get; set; } = new();
    public bool HasData => Rows.Count > 0;
}
