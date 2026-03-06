using Microsoft.AspNetCore.Http;

namespace Yacd.AspNetCore;

internal sealed class YacdMiddleware(RequestDelegate next)
{
    // Headers to request from the browser via Accept-CH
    private const string AcceptChValue =
        "Sec-CH-UA, Sec-CH-UA-Full-Version-List, Sec-CH-UA-Mobile, Sec-CH-UA-Platform, Sec-CH-UA-Platform-Version, Sec-CH-UA-Model";

    private static readonly UserAgentParser Parser = UserAgentParser.Instance;

    public Task Invoke(HttpContext context)
    {
        // Ask the browser to send Client Hints on subsequent requests
        context.Response.Headers["Accept-CH"] = AcceptChValue;

        // Parse UA + Client Hints
        var headers = context.Request.Headers;
        var ua = headers.UserAgent.ToString();

        var hints = new ClientHints
        {
            Ua = GetHeader(headers, "Sec-CH-UA"),
            FullVersionList = GetHeader(headers, "Sec-CH-UA-Full-Version-List"),
            Mobile = GetHeader(headers, "Sec-CH-UA-Mobile"),
            Platform = GetHeader(headers, "Sec-CH-UA-Platform"),
            PlatformVersion = GetHeader(headers, "Sec-CH-UA-Platform-Version"),
            Model = GetHeader(headers, "Sec-CH-UA-Model"),
        };

        var info = Parser.Parse(ua, hints);
        var result = UserAgentResult.Create(info);

        context.Features.Set(new UserAgentFeature { Result = result });

        return next(context);
    }

    private static string GetHeader(IHeaderDictionary headers, string name)
    {
        return headers.TryGetValue(name, out var values) ? values.ToString() : string.Empty;
    }
}
