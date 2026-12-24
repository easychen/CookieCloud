# CookieCloud Fixed IV Decryption - C# (.NET 10)

Decrypt an `aes-128-cbc-fixed` response locally with the .NET 10 SDK. The example uses
`System.Text.Json` source generation and has no third-party dependencies.

```csharp
CookieCloudData data = CookieCloud.Decrypt(uuid, encrypted, password);
```

Here, `encrypted` is the Base64 string in the response's `encrypted` field.
This example only supports fixed IV responses.

## Run the example

Use the [shared test file](../README.md#-test-data) in `examples/fixediv/`. Git ignores this file.

<details>
<summary>Sample JSON for a fresh checkout</summary>

Save this synthetic response as `examples/fixediv/jNp1T2qZ6shwVW9VmjLvp1_iZ4PCqzfJcHyiwAQcCuupD.json`.

```json
{
  "crypto_type": "aes-128-cbc-fixed",
  "encrypted": "4Z2Iab4HqvND8iT3iloKCzvOIRN59V5JXfwTaVyHX+eTp2vwdB5E54PH/o79vyaTu+1j7CNcLVigkVS/mH8lokkAnyevDeT0gvgAiE561Uwek5M/FJ/j/AtWI/XxBeE4AiQ+I4pyaNXoxY3PvIHTvBB5O+aW62sJXBSZNKqsqLtHCzuR7MIJaLRC9eOLt/m/dLiN9T/9ostLzxHRfN9qtA=="
}
```

</details>

Run these commands from the repository root.

```bash
cd examples/fixediv/dotnet
dotnet run
```

[Program.cs](Program.cs) reads the file from the parent directory and uses the public test
credentials shared by all languages. The sample JSON produces the following output.

```text
=== CookieCloud Fixed IV Decryption - C# (.NET 10) ===
✅ Decryption successful!
- Cookie domains: 1
- Local storage domains: 1
- Update time: 2026-01-02T03:04:05.0000000+00:00
```

## Use in an application

Copy [CookieCloud.cs](CookieCloud.cs), [CookieCloudJson.cs](CookieCloudJson.cs) and
the [Models](Models/) directory into your .NET 10 project. Keep sync credentials, cookies
and local storage values out of logs.

### Read an encrypted response

Set `httpClient.BaseAddress` to your trusted CookieCloud server's HTTPS URL ending in `/`.
Request `GET /get/{uuid}` without sending the password. The JSON reader decodes
`encrypted` directly into a byte array for the second `Decrypt` overload.

```csharp
using System.Text.Json;

using var stream = await httpClient.GetStreamAsync($"get/{Uri.EscapeDataString(uuid)}", cancellationToken);
var response = await JsonSerializer.DeserializeAsync(
    stream, CookieCloudJson.Default.EncryptedResponse, cancellationToken);

if (response?.CryptoType != "aes-128-cbc-fixed")
    throw new NotSupportedException("Expected a fixed IV response.");

CookieCloudData data = CookieCloud.Decrypt(uuid, response.Encrypted, password);
```

The HTTP example checks the format before decryption. The local test runner also accepts
untagged test files whose format is already known.

### Read the result

[CookieCloudData](Models/CookieCloudData.cs) preserves all cookie groups and local storage entries.

| JSON field | C# property | Value |
| --- | --- | --- |
| `cookie_data` | `CookieData` | Arrays of [BrowserCookie](Models/BrowserCookie.cs) indexed by group. Cookies with the same name remain separate. |
| `local_storage_data` | `LocalStorageData` | String values indexed by host and key. Missing storage yields an empty dictionary. |
| `update_time` | `UpdateTime` | A nullable `DateTimeOffset` representing the extension's upload time. |

```csharp
if (data.CookieData.TryGetValue("example.org", out var cookies))
{
    Console.WriteLine($"Cookie count: {cookies.Length}");
}
```

## Troubleshooting

- **Data file not found** — Check the filename and run `dotnet run` from `examples/fixediv/dotnet/`.
- **Skipped by [test_all.sh](../test_all.sh)** — Run `command -v dotnet` in the same shell. The script checks whether the command is on `PATH`.
- **Build or startup failed** — Use `dotnet --list-sdks` to check installed SDKs and `dotnet --version` to see which SDK the current directory selects. A runtime-only installation cannot build the example.
- **Decryption failed** — Verify the format, UUID and password used for the upload. The test runner expects the shared test credentials.
