using Shouldly;

namespace Refit;

public static class ApiResponseExtensions
{
    /// <summary>
    /// Returns the <see cref="ApiResponse{T}.Content"/> with the assertion that it must not be <see langword="null"/>.
    /// </summary>
    public static T GetContent<T>(this ApiResponse<T> response)
        where T : class =>
        response.Content.ShouldNotBeNull();
}
