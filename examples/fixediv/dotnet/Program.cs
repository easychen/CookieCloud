using System.Security.Cryptography;
using System.Text.Json;

// Public test parameters from ../test_all.sh
const string uuid = "jNp1T2qZ6shwVW9VmjLvp1";
const string password = "iZ4PCqzfJcHyiwAQcCuupD";
var dataFile = Path.Combine("..", $"{uuid}_{password}.json");

Console.WriteLine("=== CookieCloud Fixed IV Decryption - C# (.NET 10) ===");

try
{
    using var file = File.OpenRead(dataFile);
    var response = JsonSerializer.Deserialize(file, CookieCloudJson.Default.EncryptedResponse)
        ?? throw new JsonException("Missing response.");
    if (response.CryptoType is not (null or "aes-128-cbc-fixed"))
        throw new NotSupportedException("Expected aes-128-cbc-fixed.");

    CookieCloudData data = CookieCloud.Decrypt(uuid, response.Encrypted, password);

    Console.WriteLine("✅ Decryption successful!");
    Console.WriteLine($"- Cookie domains: {data.CookieData.Count}");
    Console.WriteLine($"- Local storage domains: {data.LocalStorageData.Count}");
    Console.WriteLine($"- Update time: {data.UpdateTime:O}");
    return 0;
}
catch (FileNotFoundException)
{
    Console.Error.WriteLine($"❌ Data file not found: {dataFile}");
    return 1;
}
catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException
                           or NotSupportedException or CryptographicException)
{
    Console.Error.WriteLine("❌ Could not read or decrypt the fixed IV test data.");
    return 1;
}
