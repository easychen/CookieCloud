using System.Text.Json.Serialization;

/// <summary>The encrypted JSON response from <c>GET /get/{uuid}</c>.</summary>
internal sealed class EncryptedResponse
{
    /// <summary>The ciphertext decoded from Base64 by System.Text.Json.</summary>
    public required byte[] Encrypted { get; init; }

    /// <summary>The encryption format, if specified by the server.</summary>
    [JsonPropertyName("crypto_type")]
    public string? CryptoType { get; init; }
}
