using Microsoft.AspNetCore.Mvc;

namespace ExchangeReport.Controllers;

public abstract class ReportControllerBase : Controller
{
    protected async Task<IActionResult> TryGetReport<T>(Func<Task<T>> call)
    {
        try
        {
            return View(await call());
        }
        catch (ArgumentException ex) when (
            ex.ParamName is "tenantId" or "clientId" or "clientSecret" ||
            ex.Message.Contains("tenant") || ex.Message.Contains("client"))
        {
            return ConfigError("appsettings.json dosyasındaki TenantId, ClientId ve ClientSecret değerleri geçersiz veya eksik.");
        }
        catch (Exception ex) when (IsAuthError(ex))
        {
            return ConfigError($"Azure AD kimlik doğrulama hatası. Kimlik bilgilerinizi kontrol edin.\n\nDetay: {ex.Message}");
        }
        catch (Exception ex)
        {
            return ConfigError($"Graph API ile bağlantı kurulamadı.\n\nDetay: {ex.Message}");
        }
    }

    private IActionResult ConfigError(string detail) =>
        View("~/Views/Shared/ConfigError.cshtml", detail);

    private static bool IsAuthError(Exception ex)
    {
        var name = ex.GetType().FullName ?? string.Empty;
        return name.Contains("Authentication") || name.Contains("Credential") || name.Contains("Identity");
    }
}
