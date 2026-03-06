namespace Yacd.AspNetCore;

/// <summary>
/// Provides access to the parsed user agent result for the current request.
/// Stored in HttpContext.Features and lazily populated by the middleware.
/// </summary>
public sealed class UserAgentFeature
{
    public required UserAgentResult Result { get; init; }
}
