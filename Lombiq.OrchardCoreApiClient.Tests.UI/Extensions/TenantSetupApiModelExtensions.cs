using Lombiq.Tests.UI.Models;
using Shouldly;

namespace Lombiq.OrchardCoreApiClient.Models;

public static class TenantSetupApiModelExtensions
{
    public static UserLoginParameters ToLoginParameters(
        this TenantSetupApiModel model,
        string loginButtonText = UserLoginParameters.DefaultLoginButtonText) =>
        new(model.UserName.ShouldNotBeNull(), model.Password.ShouldNotBeNull(), loginButtonText);
}
