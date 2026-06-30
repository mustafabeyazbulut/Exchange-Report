using ExchangeReport.Models;
using ExchangeReport.Models.ViewModels;

namespace ExchangeReport.Services;

public interface IGraphReportService
{
    Task<EmailActivityViewModel> GetEmailActivityAsync(ReportPeriod period);
    Task<ActiveUsersViewModel> GetActiveUsersAsync(ReportPeriod period);
    Task<MailboxStorageViewModel> GetMailboxStorageAsync(ReportPeriod period);
    Task<MailboxCountViewModel> GetMailboxCountAsync(ReportPeriod period);
    Task<QuotaStatusViewModel> GetQuotaStatusAsync(ReportPeriod period);
    Task<ClientUsageViewModel> GetClientUsageAsync(ReportPeriod period);
    Task<OutlookVersionsViewModel> GetOutlookVersionsAsync(ReportPeriod period);
    Task<(List<TopUserRow> TopSenders, List<TopUserRow> TopReceivers)> GetTopUsersAsync(ReportPeriod period);
    Task<DashboardViewModel> GetDashboardAsync(ReportPeriod period);
}
