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

app.MapGet("/api/detect", (HttpContext context) =>
{
    var headers = context.Request.Headers;
    var ua = headers.UserAgent.ToString();

    // Read Client Hints headers
    var secChUa = GetHeader(headers, "Sec-CH-UA");
    var secChUaFullVersionList = GetHeader(headers, "Sec-CH-UA-Full-Version-List");
    var secChUaMobile = GetHeader(headers, "Sec-CH-UA-Mobile");
    var secChUaPlatform = GetHeader(headers, "Sec-CH-UA-Platform");
    var secChUaPlatformVersion = GetHeader(headers, "Sec-CH-UA-Platform-Version");
    var secChUaModel = GetHeader(headers, "Sec-CH-UA-Model");

    // Parse UA only (no client hints)
    var uaOnlyInfo = UserAgentParser.Instance.Parse(ua);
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

    var withHintsInfo = UserAgentParser.Instance.Parse(ua, hints);
    var withClientHints = UserAgentResult.Create(withHintsInfo);

    // Set Accept-CH header to request Client Hints from the browser
    context.Response.Headers["Accept-CH"] =
        "Sec-CH-UA, Sec-CH-UA-Full-Version-List, Sec-CH-UA-Mobile, Sec-CH-UA-Platform, Sec-CH-UA-Platform-Version, Sec-CH-UA-Model";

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
