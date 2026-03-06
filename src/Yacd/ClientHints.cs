namespace Yacd;

/// <summary>
/// Holds raw Sec-CH-UA-* header values for zero-allocation parsing.
/// Pass header values as-is from the request — quotes and structured field syntax are handled internally.
/// </summary>
public readonly ref struct ClientHints
{
    /// <summary>Sec-CH-UA — brand list with major versions, e.g. "Not A(Brand";v="99", "Google Chrome";v="131"</summary>
    public ReadOnlySpan<char> Ua { get; init; }

    /// <summary>Sec-CH-UA-Full-Version-List — brand list with full versions</summary>
    public ReadOnlySpan<char> FullVersionList { get; init; }

    /// <summary>Sec-CH-UA-Mobile — "?0" or "?1"</summary>
    public ReadOnlySpan<char> Mobile { get; init; }

    /// <summary>Sec-CH-UA-Platform — quoted string, e.g. "Windows"</summary>
    public ReadOnlySpan<char> Platform { get; init; }

    /// <summary>Sec-CH-UA-Platform-Version — quoted string, e.g. "15.0.0"</summary>
    public ReadOnlySpan<char> PlatformVersion { get; init; }

    /// <summary>Sec-CH-UA-Model — quoted string, e.g. "Pixel 8 Pro"</summary>
    public ReadOnlySpan<char> Model { get; init; }

    /// <summary>Returns true if any Client Hints header was provided.</summary>
    public bool HasAny => Ua.Length > 0 || Platform.Length > 0 || Mobile.Length > 0 || Model.Length > 0;
}
