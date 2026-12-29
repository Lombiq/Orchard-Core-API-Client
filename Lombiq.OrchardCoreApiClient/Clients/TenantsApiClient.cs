using Lombiq.OrchardCoreApiClient.Constants;
using Lombiq.OrchardCoreApiClient.Exceptions;
using Lombiq.OrchardCoreApiClient.Interfaces;
using Lombiq.OrchardCoreApiClient.Models;
using Refit;
using System.Threading.Tasks;

namespace Lombiq.OrchardCoreApiClient.Clients;

public class TenantsApiClient : ApiClient<IOrchardCoreTenantsApi>
{
    public TenantsApiClient(ApiClientSettings apiClientSettings)
        : base(apiClientSettings)
    {
    }

    public async Task CreateAndSetupTenantAsync(
        TenantApiModel createApiViewModel,
        TenantSetupApiModel setupApiViewModel)
    {
        if (setupApiViewModel.SiteTimeZone is null || !Timezones.TimezoneIds.Contains(setupApiViewModel.SiteTimeZone))
        {
            throw new ApiClientException(
                $"Invalid timezone ID \"{setupApiViewModel.SiteTimeZone ?? "null"}\". See this list for all valid " +
                "timezone IDs: https://gist.github.com/jrolstad/5ca7d78dbfe182d7c1be");
        }

        try
        {
            using var response = await OrchardCoreApi.CreateAsync(createApiViewModel).ConfigureAwait(false);
            await response.EnsureSuccessStatusCodeAsync();
        }
        catch (ApiExceptionBase ex)
        {
            throw new ApiClientException("Tenant creation failed.", ex);
        }

        try
        {
            using var response = await OrchardCoreApi.SetupAsync(setupApiViewModel).ConfigureAwait(false);
            await response.EnsureSuccessStatusCodeAsync();
        }
        catch (ApiExceptionBase ex)
        {
            throw new ApiClientException("Tenant setup failed.", ex);
        }
    }
}
