/// <summary>A browser cookie. Optional attributes depend on the browser and cookie type.</summary>
public sealed class BrowserCookie
{
    /// <summary>The cookie name.</summary>
    public required string Name { get; init; }

    /// <summary>The cookie value. Treat this as sensitive data.</summary>
    public required string Value { get; init; }

    /// <summary>The cookie's domain, which may differ from its group key.</summary>
    public string? Domain { get; init; }

    /// <summary>The request path scope.</summary>
    public string? Path { get; init; }

    /// <summary>Whether the cookie is restricted to the exact host.</summary>
    public bool? HostOnly { get; init; }

    /// <summary>Whether the cookie is inaccessible to page scripts.</summary>
    public bool? HttpOnly { get; init; }

    /// <summary>Whether the cookie requires a secure connection.</summary>
    public bool? Secure { get; init; }

    /// <summary>Whether the cookie expires with the browser session.</summary>
    public bool? Session { get; init; }

    /// <summary>The browser's cross-site cookie policy.</summary>
    public CookieSameSite? SameSite { get; init; }

    /// <summary>The browser cookie store identifier.</summary>
    public string? StoreId { get; init; }

    /// <summary>Unix time in seconds, including fractions. Absent for session cookies.</summary>
    public double? ExpirationDate { get; init; }

    /// <summary>The first-party domain used by Firefox for isolation.</summary>
    public string? FirstPartyDomain { get; init; }

    /// <summary>The storage partition for a partitioned cookie.</summary>
    public CookiePartitionKey? PartitionKey { get; init; }
}
