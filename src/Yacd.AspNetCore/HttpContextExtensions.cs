using Microsoft.AspNetCore.Http;

namespace Yacd.AspNetCore;

public static class HttpContextExtensions
{
    /// <summary>
    /// Gets the parsed user agent result for the current request.
    /// Returns null if the UaParser middleware has not been added to the pipeline.
    /// </summary>
    public static UserAgentResult? GetUserAgent(this HttpContext context)
    {
        return context.Features.Get<UserAgentFeature>()?.Result;
    }
}
