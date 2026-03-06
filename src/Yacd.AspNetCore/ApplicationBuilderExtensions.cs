using Microsoft.AspNetCore.Builder;

namespace Yacd.AspNetCore;

public static class ApplicationBuilderExtensions
{
    /// <summary>
    /// Adds Yacd middleware to the pipeline. This middleware:
    /// <list type="bullet">
    ///   <item>Sets the Accept-CH response header so browsers send Client Hints on subsequent requests</item>
    ///   <item>Parses the User-Agent string and any Sec-CH-UA-* headers into a <see cref="UserAgentResult"/></item>
    ///   <item>Makes the result available via <c>HttpContext.GetUserAgent()</c></item>
    /// </list>
    /// </summary>
    public static IApplicationBuilder UseYacd(this IApplicationBuilder app)
    {
        return app.UseMiddleware<YacdMiddleware>();
    }
}
