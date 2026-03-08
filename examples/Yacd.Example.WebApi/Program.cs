using System.Text.Json.Serialization;
using Yacd;
using Yacd.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

var app = builder.Build();

app.UseYacd();
app.UseStaticFiles();

app.MapGet("/", () => Results.Redirect("/index.html"));

//Note: Safari and Firefox do not support client hints. Client hints will only be supplied in secure contexts (https)
app.MapGet("/api/detect", (HttpContext context, string? ua = null) =>
{
    var headers = context.Request.Headers;
    var isManualUa = !string.IsNullOrEmpty(ua);

    if (!isManualUa)
        ua = headers.UserAgent.ToString();

    // Read Client Hints headers (not applicable for manual UA)
    var secChUa = isManualUa ? string.Empty : GetHeader(headers, "Sec-CH-UA");
    var secChUaFullVersionList = isManualUa ? string.Empty : GetHeader(headers, "Sec-CH-UA-Full-Version-List");
    var secChUaMobile = isManualUa ? string.Empty : GetHeader(headers, "Sec-CH-UA-Mobile");
    var secChUaPlatform = isManualUa ? string.Empty : GetHeader(headers, "Sec-CH-UA-Platform");
    var secChUaPlatformVersion = isManualUa ? string.Empty : GetHeader(headers, "Sec-CH-UA-Platform-Version");
    var secChUaModel = isManualUa ? string.Empty : GetHeader(headers, "Sec-CH-UA-Model");

    // Parse UA only (no client hints)
    var uaOnlyInfo = UserAgentParser.Instance.Parse(ua!);
    var uaOnly = UserAgentResult.Create(uaOnlyInfo);

    // Parse with Client Hints
    var hints = new ClientHints
    {
        Ua = secChUa,
        FullVersionList = secChUaFullVersionList,
        Mobile = secChUaMobile,
        Platform = secChUaPlatform,
        PlatformVersion = secChUaPlatformVersion,
        Model = secChUaModel,
    };

    var withHintsInfo = UserAgentParser.Instance.Parse(ua!, hints);
    var withClientHints = UserAgentResult.Create(withHintsInfo);

    return Results.Json(new
    {
        userAgent = ua,
        clientHints = new
        {
            secChUa,
            secChUaFullVersionList,
            secChUaMobile,
            secChUaPlatform,
            secChUaPlatformVersion,
            secChUaModel,
        },
        uaOnly,
        withClientHints,
    });
});

app.Run();

static string GetHeader(IHeaderDictionary headers, string name)
{
    return headers.TryGetValue(name, out var values) ? values.ToString() : string.Empty;
}
