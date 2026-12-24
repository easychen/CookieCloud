using System.Text.Json.Serialization;

/// <summary>Source-generated JSON metadata for the encrypted response and decrypted data.</summary>
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    GenerationMode = JsonSourceGenerationMode.Metadata,
    UseStringEnumConverter = true,
    RespectNullableAnnotations = true)]
[JsonSerializable(typeof(EncryptedResponse))]
[JsonSerializable(typeof(CookieCloudData))]
internal sealed partial class CookieCloudJson : JsonSerializerContext;
