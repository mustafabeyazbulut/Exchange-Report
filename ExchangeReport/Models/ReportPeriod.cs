namespace ExchangeReport.Models;

public enum ReportPeriod
{
    Daily,
    D7,
    D30,
    D90,
    D180
}

public static class ReportPeriodExtensions
{
    public static string ToApiPeriod(this ReportPeriod period) => period switch
    {
        // Daily: Graph API minimum period D7'dir. "Günlük" modda D7 sorgusu yapılır,
        // yalnızca son gün gösterilir (filtreleme view'da yapılır).
        ReportPeriod.Daily => "D7",
        ReportPeriod.D7    => "D7",
        ReportPeriod.D30   => "D30",
        ReportPeriod.D90   => "D90",
        ReportPeriod.D180  => "D180",
        _                  => "D7"
    };

    public static string ToDisplayName(this ReportPeriod period) => period switch
    {
        ReportPeriod.Daily => "Bugün",
        ReportPeriod.D7    => "7 Gün",
        ReportPeriod.D30   => "30 Gün",
        ReportPeriod.D90   => "90 Gün",
        ReportPeriod.D180  => "180 Gün",
        _                  => "7 Gün"
    };

    public static ReportPeriod Parse(string? value) => value?.ToLower() switch
    {
        "daily" => ReportPeriod.Daily,
        "d7"    => ReportPeriod.D7,
        "d30"   => ReportPeriod.D30,
        "d90"   => ReportPeriod.D90,
        "d180"  => ReportPeriod.D180,
        _       => ReportPeriod.D7
    };
}
