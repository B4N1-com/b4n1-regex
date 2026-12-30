# b4n1-regex — Go SDK

Thin Go wrapper around the `b4n1-regex` engine: a Thompson-NFA matcher that
cannot backtrack, so a user-supplied pattern cannot hang the process.

```bash
go get github.com/B4N1-com/b4n1-regex/sdks/go
```

```go
package main

import (
	"fmt"
	b4n1regex "github.com/B4N1-com/b4n1-regex/sdks/go"
)

func main() {
	client, _ := b4n1regex.New()
	version, _ := client.Version()
	fmt.Println(version) // b4n1 regex v0.1.2
	ok, _ := client.IsMatch("[0-9]+", "abc123", b4n1regex.Options{})
	fmt.Println(ok) // true
	hit, _ := client.Find("[0-9]+", "abc123def45", b4n1regex.Options{})
	fmt.Printf("%d-%d\n", hit.Start, hit.End) // 3-6
}
```

Set `B4N1_REGEX_BIN` to use a local engine binary. Otherwise the package
downloads the matching release asset, verifies it against the SHA-256 map
embedded in the SDK, and caches it under `~/.cache/b4n1/b4n1-regex/0.1.2/`.

Invalid patterns return a typed `ResolveError` with the engine's
`urn:b4n1:error:regex-*` code.
