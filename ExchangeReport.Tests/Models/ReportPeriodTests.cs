using ExchangeReport.Models;

namespace ExchangeReport.Tests.Models;

public class ReportPeriodTests
{
    [Theory]
    [InlineData(ReportPeriod.Daily, "D7")]
    [InlineData(ReportPeriod.D7,    "D7")]
    [InlineData(ReportPeriod.D30,   "D30")]
    [InlineData(ReportPeriod.D90,   "D90")]
    [InlineData(ReportPeriod.D180,  "D180")]
    public void ToApiPeriod_ReturnsCorrectString(ReportPeriod period, string expected)
    {
        Assert.Equal(expected, period.ToApiPeriod());
    }

    [Theory]
    [InlineData("daily", ReportPeriod.Daily)]
    [InlineData("d7",    ReportPeriod.D7)]
    [InlineData("d30",   ReportPeriod.D30)]
    [InlineData("d90",   ReportPeriod.D90)]
    [InlineData("d180",  ReportPeriod.D180)]
    [InlineData(null,    ReportPeriod.D7)]
    [InlineData("xyz",   ReportPeriod.D7)]
    public void Parse_ReturnsCorrectPeriod(string? input, ReportPeriod expected)
    {
        Assert.Equal(expected, ReportPeriodExtensions.Parse(input));
    }

    [Theory]
    [InlineData(ReportPeriod.Daily, "Bugün")]
    [InlineData(ReportPeriod.D7,    "7 Gün")]
    [InlineData(ReportPeriod.D30,   "30 Gün")]
    [InlineData(ReportPeriod.D90,   "90 Gün")]
    [InlineData(ReportPeriod.D180,  "180 Gün")]
    public void ToDisplayName_ReturnsCorrectString(ReportPeriod period, string expected)
    {
        Assert.Equal(expected, period.ToDisplayName());
    }
}
