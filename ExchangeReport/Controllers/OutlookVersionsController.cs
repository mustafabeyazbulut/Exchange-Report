using ExchangeReport.Models;
using ExchangeReport.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExchangeReport.Controllers;

public class OutlookVersionsController : ReportControllerBase
{
    private readonly IGraphReportService _service;
    public OutlookVersionsController(IGraphReportService service) => _service = service;

    public Task<IActionResult> Index(string? period = null)
    {
        var p = ReportPeriodExtensions.Parse(period ?? "daily");
        return TryGetReport(() => _service.GetOutlookVersionsAsync(p));
    }
}

