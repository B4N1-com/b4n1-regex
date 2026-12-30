# b4n1-regex — PHP SDK

Thin PHP wrapper around the `b4n1-regex` engine: a Thompson-NFA matcher that
cannot backtrack, so a user-supplied pattern cannot hang the process.

```bash
composer require b4n1/b4n1-regex
```

```php
<?php
require __DIR__ . '/vendor/autoload.php';

$client = new B4n1Regex\Client();
echo $client->version(), PHP_EOL;                        // b4n1 regex v0.1.2
var_dump($client->isMatch('[0-9]+', 'abc123'));           // true
print_r($client->find('[0-9]+', 'abc123def45'));          // [3, 6]
print_r($client->findAll('[0-9]+', 'abc123def45'));       // [[3, 6], [9, 11]]
echo $client->docs('quickstart');
```

Set `B4N1_REGEX_BIN` to use a local engine binary. Otherwise the package
downloads the matching release asset, verifies it against the SHA-256 map
embedded in the SDK, and caches it under `~/.cache/b4n1/b4n1-regex/0.1.2/`.

Invalid patterns throw `B4n1Regex\RegexError` with the engine's typed
`urn:b4n1:error:regex-*` code.
