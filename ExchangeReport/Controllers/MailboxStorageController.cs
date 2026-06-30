using ExchangeReport.Models;
using ExchangeReport.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExchangeReport.Controllers;

public class MailboxStorageController : ReportControllerBase
{
    private readonly IGraphReportService _service;
    public MailboxStorageController(IGraphReportService service) => _service = service;

    public Task<IActionResult> Index(string? period = null)
    {
        var p = ReportPeriodExtensions.Parse(period ?? "daily");
        return TryGetReport(() => _service.GetMailboxStorageAsync(p));
    }
}

