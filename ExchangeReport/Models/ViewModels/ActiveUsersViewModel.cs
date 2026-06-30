using ExchangeReport.Models;

namespace ExchangeReport.Models.ViewModels;

public class ActiveUsersRow
{
    public string Date { get; set; } = string.Empty;
    public int Send { get; set; }
    public int Receive { get; set; }
    public int Read { get; set; }
}

public class ActiveUsersViewModel
{
    public ReportPeriod Period { get; set; } = ReportPeriod.D7;
    public List<ActiveUsersRow> Rows { get; set; } = new();
    public bool HasData => Rows.Count > 0;
}
