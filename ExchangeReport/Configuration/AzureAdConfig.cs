using System.Text.Json.Serialization;

namespace ExchangeReport.Configuration;

public class AzureAdConfig
{
    public string TenantId { get; set; } = string.Empty;
    public string ClientId { get; set; } = string.Empty;
    [JsonIgnore]
    public string ClientSecret { get; set; } = string.Empty;
}
