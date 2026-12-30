# b4n1-regex — .NET SDK

Thin .NET wrapper around the `b4n1-regex` engine: a Thompson-NFA matcher that
cannot backtrack, so a user-supplied pattern cannot hang the process.

```bash
dotnet add package b4n1-regex
```

```csharp
using B4n1Regex;

var client = new RegexClient();
Console.WriteLine(client.Version());                     // b4n1 regex v0.1.2
Console.WriteLine(client.IsMatch("[0-9]+", "abc123"));   // True
int[] hit = client.Find("[0-9]+", "abc123def45");
Console.WriteLine($"{hit[0]}-{hit[1]}");                 // 3-6
```

Set `B4N1_REGEX_BIN` to use a local engine binary. Otherwise the package
downloads the matching release asset, verifies it against the SHA-256 map
embedded in the SDK, and caches it under `~/.cache/b4n1/b4n1-regex/0.1.2/`.

Invalid patterns throw `RegexError` with the engine's typed
`urn:b4n1:error:regex-*` code.
