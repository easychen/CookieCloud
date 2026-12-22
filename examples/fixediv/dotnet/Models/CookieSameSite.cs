using System.Text.Json.Serialization;

/// <summary>SameSite values reported by the browser cookies API.</summary>
public enum CookieSameSite
{
    /// <summary>The cookie did not specify a SameSite policy.</summary>
    [JsonStringEnumMemberName("unspecified")]
    Unspecified,

    /// <summary>SameSite=None.</summary>
    [JsonStringEnumMemberName("no_restriction")]
    NoRestriction,

    /// <summary>SameSite=Lax.</summary>
    [JsonStringEnumMemberName("lax")]
    Lax,

    /// <summary>SameSite=Strict.</summary>
    [JsonStringEnumMemberName("strict")]
    Strict
}
