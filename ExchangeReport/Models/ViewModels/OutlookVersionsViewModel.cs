using ExchangeReport.Models;

namespace ExchangeReport.Models.ViewModels;

public class OutlookVersionRow
{
    public string Version { get; set; } = string.Empty;
    public int UserCount { get; set; }
}

public class OutlookVersionsViewModel
{
    public ReportPeriod Period { get; set; } = ReportPeriod.D7;
    public List<OutlookVersionRow> Rows { get; set; } = new();
    public bool HasData => Rows.Count > 0;
}
