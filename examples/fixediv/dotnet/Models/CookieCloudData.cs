using System.Text.Json.Serialization;

/// <summary>The decrypted payload uploaded by the CookieCloud extension.</summary>
public sealed class CookieCloudData
{
    /// <summary>Cookies grouped by the extension's domain filters or cookie domains.</summary>
    [JsonPropertyName("cookie_data")]
    public required Dictionary<string, BrowserCookie[]> CookieData { get; init; }

    /// <summary>Local storage keys and unmodified string values grouped by host.</summary>
    [JsonPropertyName("local_storage_data")]
    public Dictionary<string, Dictionary<string, string>> LocalStorageData { get; set; } = [];

    /// <summary>When the extension prepared this upload, if supplied.</summary>
    [JsonPropertyName("update_time")]
    public DateTimeOffset? UpdateTime { get; init; }
}
