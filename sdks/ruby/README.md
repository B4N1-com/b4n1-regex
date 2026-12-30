# b4n1-regex — Ruby SDK

Thin Ruby wrapper around the `b4n1-regex` engine: a Thompson-NFA matcher that
cannot backtrack, so a user-supplied pattern cannot hang the process.

```bash
gem install b4n1-regex
```

```ruby
require "b4n1regex"

client = B4n1Regex::Client.new
puts client.version                              # b4n1 regex v0.1.2
puts client.is_match("[0-9]+", "abc123")         # true
p client.find("[0-9]+", "abc123def45")           # [3, 6]
p client.find_all("[0-9]+", "abc123def45")       # [[3, 6], [9, 11]]
puts client.docs(section: "quickstart")
```

Set `B4N1_REGEX_BIN` to use a local engine binary. Otherwise the package
downloads the matching release asset, verifies it against the SHA-256 map
embedded in the SDK, and caches it under `~/.cache/b4n1/b4n1-regex/0.1.2/`.

Invalid patterns raise `B4n1Regex::Error` with the engine's typed
`urn:b4n1:error:regex-*` code.
