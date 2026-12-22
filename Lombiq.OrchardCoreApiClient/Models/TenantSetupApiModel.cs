using System.ComponentModel.DataAnnotations;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Lombiq.OrchardCoreApiClient.Models;

public class TenantSetupApiModel
{
    [Required]
    public required string Name { get; set; } = string.Empty;

    [Required]
    public required string SiteName { get; set; } = string.Empty;
    public string? DatabaseProvider { get; set; }
    public string? ConnectionString { get; set; }
    public string? TablePrefix { get; set; }
    public string? Schema { get; set; }

    [Required]
    public required string UserName { get; set; } = string.Empty;

    [Required]
    public required string Email { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    public string? Password { get; set; }
    public string? RecipeName { get; set; }

    [JsonPropertyName("Recipe")]
    public JsonNode? RecipeJson { get; set; }

    public string? SiteTimeZone { get; set; }
}
