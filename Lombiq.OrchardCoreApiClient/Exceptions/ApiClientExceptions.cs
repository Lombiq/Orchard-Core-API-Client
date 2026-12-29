using System;

namespace Lombiq.OrchardCoreApiClient.Exceptions;

public class ApiClientException : Exception
{
    public ApiClientException()
    {
    }

    public ApiClientException(string? message)
        : base(message)
    {
    }

    public ApiClientException(string? message, Exception? exception)
        : base(message, exception)
    {
    }

    public ApiClientException(string error, string? content, Exception? exception)
        : this(
            $"API client setup failed. An error occurred while retrieving an access token: {error}\nContent: " +
                (content ?? "<no response content>"),
            exception)
    {
    }
}
