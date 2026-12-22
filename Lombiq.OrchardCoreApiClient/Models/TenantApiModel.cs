using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Lombiq.OrchardCoreApiClient.Models;

public class TenantApiModel : RequestUrlHolderBase
{
    public string? Description { get; set; }

    [Required]
    public required string Name { get; set; } = string.Empty;
    public string? DatabaseProvider { get; set; }
    public string? ConnectionString { get; set; }
    public string? TablePrefix { get; set; }
    public string? RecipeName { get; set; }
    public IEnumerable<string>? FeatureProfiles { get; set; }
    public string? Category { get; set; }
}
