using ExchangeReport.Models;

namespace ExchangeReport.Models.ViewModels;

public class ClientUsageRow
{
    public string ClientName { get; set; } = string.Empty;
    public int UserCount { get; set; }
}

public class ClientUsageViewModel
{
    public ReportPeriod Period { get; set; } = ReportPeriod.D7;
    public List<ClientUsageRow> Rows { get; set; } = new();
    public bool HasData => Rows.Count > 0;
}
