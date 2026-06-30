namespace ExchangeReport.Models.ViewModels;

public record TopUserRow(
    string DisplayName,
    string Upn,
    long SendCount,
    long ReceiveCount);
