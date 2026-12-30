# b4n1-regex — Java SDK

Thin Java wrapper around the `b4n1-regex` engine: a Thompson-NFA matcher that
cannot backtrack, so a user-supplied pattern cannot hang the process.

```xml
<dependency>
  <groupId>com.b4n1</groupId>
  <artifactId>b4n1-regex</artifactId>
  <version>0.1.2</version>
</dependency>
```

```java
import com.b4n1.regex.RegexClient;

RegexClient client = new RegexClient();
System.out.println(client.version());                    // b4n1 regex v0.1.2
System.out.println(client.isMatch("[0-9]+", "abc123"));  // true
int[] hit = client.find("[0-9]+", "abc123def45", false, null);
System.out.println(hit[0] + "-" + hit[1]);               // 3-6
```

Set `B4N1_REGEX_BIN` to use a local engine binary. Otherwise the package
downloads the matching release asset, verifies it against the SHA-256 map
embedded in the SDK, and caches it under `~/.cache/b4n1/b4n1-regex/0.1.2/`.

Invalid patterns throw `IllegalStateException` with the engine's typed
`urn:b4n1:error:regex-*` code.
