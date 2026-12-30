# b4n1-regex — Python SDK

Thin Python wrapper around the `b4n1-regex` engine: a Thompson-NFA matcher
that cannot backtrack, so a user-supplied pattern cannot hang the process.

```bash
pip install b4n1-regex
```

```python
from b4n1regex import RegexClient

client = RegexClient()
print(client.version())                       # b4n1 regex v0.1.2
print(client.is_match("[0-9]+", "abc123"))    # True
print(client.find("[0-9]+", "abc123def45"))   # (3, 6)
print(client.find_all("[0-9]+", "abc123def45"))  # [(3, 6), (9, 11)]
print(client.docs("quickstart"))
```

Set `B4N1_REGEX_BIN` to use a local engine binary. Otherwise the package
downloads the matching release asset, verifies it against the SHA-256 map
embedded in the SDK, and caches it under `~/.cache/b4n1/b4n1-regex/0.1.2/`.

Invalid patterns raise `RegexError` with the engine's typed
`urn:b4n1:error:regex-*` code.
