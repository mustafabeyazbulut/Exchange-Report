using ExchangeReport.Models.ViewModels;

namespace ExchangeReport.Tests;

public class TopUsersParserTests
{
    [Fact]
    public void TopUserRow_Constructor_SetsAllProperties()
    {
        var row = new TopUserRow("Ali Veli", "ali@example.com", 120, 80);

        Assert.Equal("Ali Veli",       row.DisplayName);
        Assert.Equal("ali@example.com", row.Upn);
        Assert.Equal(120,              row.SendCount);
        Assert.Equal(80,               row.ReceiveCount);
    }

    [Fact]
    public void ParseTopUsers_SkipsDeletedUsers()
    {
        var rows = new List<string[]>
        {
            new[] { "Report Refresh Date","UPN","DisplayName","IsDeleted","DeletedDate","LastActivityDate","Send Count","Receive Count","Read Count","Meeting Created","Meeting Interacted","Report Period" },
            new[] { "2026-06-30", "ali@x.com",   "Ali Veli",   "False", "", "2026-06-29", "50",  "30", "10", "0", "0", "7" },
            new[] { "2026-06-30", "bot@x.com",   "Bot Account","True",  "", "2026-06-28", "999", "1",  "0",  "0", "0", "7" },
            new[] { "2026-06-30", "fatma@x.com", "Fatma G.",   "False", "", "2026-06-29", "80",  "60", "20", "0", "0", "7" },
        };

        var (senders, receivers) = ExchangeReport.Services.GraphReportService.ParseTopUsers(rows, topN: 8);

        Assert.Equal(2, senders.Count);
        Assert.Equal("fatma@x.com", senders[0].Upn);
        Assert.Equal("ali@x.com",   senders[1].Upn);
        Assert.Equal("fatma@x.com", receivers[0].Upn);
    }

    [Fact]
    public void ParseTopUsers_TruncatesLongDisplayName()
    {
        var rows = new List<string[]>
        {
            new[] { "header","UPN","DisplayName","IsDeleted","DeletedDate","LastActivity","Send","Receive","Read","MC","MI","RP" },
            new[] { "2026-06-30", "u@x.com", "Çok Uzun Bir İsim Buraya", "False", "", "2026-06-29", "10", "5", "0", "0", "0", "7" },
        };

        var (senders, _) = ExchangeReport.Services.GraphReportService.ParseTopUsers(rows, topN: 8);

        Assert.True(senders[0].DisplayName.Length <= 18);
        Assert.EndsWith("…", senders[0].DisplayName);
    }

    [Fact]
    public void ParseTopUsers_RespectsTopN()
    {
        var rows = new List<string[]>
        {
            new[] { "h","UPN","DN","Del","DD","LA","Send","Recv","R","MC","MI","RP" },
        };
        for (int i = 1; i <= 12; i++)
            rows.Add(new[] { "d", $"u{i}@x.com", $"User{i}", "False", "", "d", $"{i}", $"{i}", "0", "0", "0", "7" });

        var (senders, receivers) = ExchangeReport.Services.GraphReportService.ParseTopUsers(rows, topN: 8);

        Assert.Equal(8, senders.Count);
        Assert.Equal(8, receivers.Count);
    }
}
