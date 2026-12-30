# b4n1-regex — Node SDK

Thin Node wrapper around the `b4n1-regex` engine: a Thompson-NFA matcher that
cannot backtrack, so a user-supplied pattern cannot hang the process.

```bash
npm install b4n1-regex
```

```js
const { RegexClient } = require('b4n1-regex');
const client = new RegexClient();
console.log(client.version());                          // b4n1 regex v0.1.2
console.log(client.isMatch('[0-9]+', 'abc123'));        // true
console.log(client.find('[0-9]+', 'abc123def45'));      // [3, 6]
console.log(client.findAll('[0-9]+', 'abc123def45'));   // [[3, 6], [9, 11]]
console.log(client.docs('quickstart'));
```

Set `B4N1_REGEX_BIN` to use a local engine binary. Otherwise the package
downloads the matching release asset, verifies it against the SHA-256 map
embedded in the SDK, and caches it under `~/.cache/b4n1/b4n1-regex/0.1.2/`.

Invalid patterns throw `RegexError` with the engine's typed
`urn:b4n1:error:regex-*` code.
