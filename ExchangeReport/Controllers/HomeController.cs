using ExchangeReport.Models;
using ExchangeReport.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExchangeReport.Controllers;

public class HomeController : ReportControllerBase
{
    private readonly IGraphReportService _service;

    public HomeController(IGraphReportService service)
    {
        _service = service;
    }

    // Sayfa anında açılır — skeleton gösterir, Data() AJAX ile yüklenir
    public IActionResult Index(string? period = null)
    {
        ViewBag.Period = period ?? "daily";
        return View();
    }

    // AJAX endpoint — sadece dashboard içeriğini partial olarak döndürür
    public async Task<IActionResult> Data(string? period = null)
    {
        var p = ReportPeriodExtensions.Parse(period ?? "daily");
        try
        {
            var vm = await _service.GetDashboardAsync(p);
            return PartialView("_DashboardData", vm);
        }
        catch (Exception ex)
        {
            var detail = System.Net.WebUtility.HtmlEncode(ex.Message);
            return Content(
                $"<div class='er-card'><div class='er-empty'>" +
                $"<div class='er-empty-icon'><i class='bi bi-exclamation-triangle'></i></div>" +
                $"<p style='color:var(--er-yellow);font-weight:700;'>Veri Yüklenemedi</p>" +
                $"<p class='er-empty-hint'>{detail}</p></div></div>",
                "text/html");
        }
    }
}
