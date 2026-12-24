using System.Buffers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Unicode;

/// <summary>Decrypts CookieCloud responses in the <c>aes-128-cbc-fixed</c> format.</summary>
public static class CookieCloud
{
    private static readonly byte[] FixedIv = new byte[16];

    /// <summary>Decrypts the Base64 value of the <c>encrypted</c> field.</summary>
    /// <param name="uuid">The sync UUID configured in the extension.</param>
    /// <param name="encrypted">The Base64 ciphertext returned by CookieCloud.</param>
    /// <param name="password">The sync password used by the extension.</param>
    /// <returns>The cookies, local storage and update time.</returns>
    /// <exception cref="FormatException">The encrypted value is not valid Base64.</exception>
    /// <exception cref="CryptographicException">The ciphertext length or padding is invalid.</exception>
    /// <exception cref="JsonException">The plaintext is not a CookieCloud payload.</exception>
    public static CookieCloudData Decrypt(string uuid, string encrypted, string password) =>
        Decrypt(uuid, Convert.FromBase64String(encrypted), password);

    /// <summary>Decrypts ciphertext already decoded from Base64 by System.Text.Json.</summary>
    /// <param name="uuid">The sync UUID configured in the extension.</param>
    /// <param name="encrypted">The raw AES ciphertext.</param>
    /// <param name="password">The sync password used by the extension.</param>
    /// <returns>The cookies, local storage and update time.</returns>
    /// <exception cref="CryptographicException">The ciphertext length or padding is invalid.</exception>
    /// <exception cref="JsonException">The plaintext is not a CookieCloud payload.</exception>
    public static CookieCloudData Decrypt(string uuid, ReadOnlySpan<byte> encrypted, string password)
    {
        ArgumentException.ThrowIfNullOrEmpty(uuid);
        ArgumentException.ThrowIfNullOrEmpty(password);
        if (encrypted.IsEmpty || encrypted.Length % 16 != 0)
            throw new CryptographicException("Invalid AES ciphertext length.");

        int size = checked(Encoding.UTF8.GetByteCount(uuid) + 1 + Encoding.UTF8.GetByteCount(password));
        Span<byte> input = size <= 512 ? stackalloc byte[size] : new byte[size];
        Span<byte> digest = stackalloc byte[MD5.HashSizeInBytes];
        Span<byte> key = stackalloc byte[16];
        byte[] plaintext = ArrayPool<byte>.Shared.Rent(encrypted.Length);
        try
        {
            // CookieCloud uses the first 16 lowercase hex characters of MD5(uuid + "-" + password).
            if (!Utf8.TryWrite(input, $"{uuid}-{password}", out int written))
                throw new CryptographicException("Could not encode the sync credentials.");
            MD5.HashData(input[..written], digest);
            if (!Convert.TryToHexStringLower(digest[..8], key, out _))
                throw new CryptographicException("Could not encode the AES key.");

            using var aes = Aes.Create();
            aes.SetKey(key);
            int length = aes.DecryptCbc(encrypted, FixedIv, plaintext, PaddingMode.PKCS7);

            return JsonSerializer.Deserialize(plaintext.AsSpan(0, length), CookieCloudJson.Default.CookieCloudData)
                ?? throw new JsonException("Missing CookieCloud data.");
        }
        finally
        {
            CryptographicOperations.ZeroMemory(input);
            CryptographicOperations.ZeroMemory(digest);
            CryptographicOperations.ZeroMemory(key);
            CryptographicOperations.ZeroMemory(plaintext.AsSpan(0, encrypted.Length));
            ArrayPool<byte>.Shared.Return(plaintext);
        }
    }
}
