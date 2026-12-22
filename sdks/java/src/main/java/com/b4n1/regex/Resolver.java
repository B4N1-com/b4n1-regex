package com.b4n1.regex;

import java.io.InputStream;
import java.net.URI;
import java.net.http.HttpClient;
import java.net.http.HttpRequest;
import java.net.http.HttpResponse;
import java.nio.file.Files;
import java.nio.file.Path;
import java.nio.file.Paths;
import java.security.MessageDigest;
import java.util.List;
import java.util.Map;

/** Locates the b4n1-regex engine: explicit path, then verified release asset. */
final class Resolver {
    static final String VERSION = "0.1.1";
    static final String CRATE = "b4n1-regex";
    static final String ASSET = "b4n1regex";
    static final String BIN_ENV = "B4N1_REGEX_BIN";
    static final String LEGACY_ENV = "B4N1REGEX_BIN_PATH";
    static final String CACHE_ENV = "B4N1_REGEX_CACHE_DIR";
    static final String BASE_ENV = "B4N1_REGEX_RELEASE_BASE_URL";
    static final String DEFAULT_BASE = "https://github.com/B4N1-com/b4n1-regex/releases/download";
    static final List<String> PUBLISHED = List.of("linux-amd64", "linux-arm64", "linux-ia32",
            "macos-x64", "macos-arm64", "windows-amd64", "windows-ia32");

    private static final Map<String, String> ARCH = Map.of(
            "amd64", "amd64", "x86_64", "amd64",
            "aarch64", "arm64", "arm64", "arm64",
            "x86", "ia32", "i386", "ia32", "i686", "ia32");

    private Resolver() {}

    static String platformKey() {
        String os = System.getProperty("os.name", "").toLowerCase();
        String arch = ARCH.get(System.getProperty("os.arch", "").toLowerCase());
        if (arch == null) return null;
        String key;
        if (os.contains("linux")) key = "linux-" + arch;
        else if (os.contains("mac") || os.contains("darwin")) key = "macos-" + arch;
        else if (os.contains("win")) key = "windows-" + arch;
        else return null;
        return PUBLISHED.contains(key) ? key : null;
    }

    static String assetName(String plat) {
        return ASSET + "-" + plat + (plat.startsWith("windows-") ? ".exe" : "");
    }

    static Path cacheRoot() {
        String override = System.getenv(CACHE_ENV);
        if (override != null && !override.trim().isEmpty()) return Paths.get(override.trim());
        String base = System.getenv("XDG_CACHE_HOME");
        if (base == null || base.isEmpty()) base = System.getProperty("user.home") + "/.cache";
        return Paths.get(base, "b4n1", CRATE, VERSION);
    }

    static String sha256(Path file) throws Exception {
        MessageDigest digest = MessageDigest.getInstance("SHA-256");
        try (InputStream in = Files.newInputStream(file)) {
            byte[] buffer = new byte[65536];
            int count;
            while ((count = in.read(buffer)) > 0) digest.update(buffer, 0, count);
        }
        StringBuilder hex = new StringBuilder();
        for (byte value : digest.digest()) hex.append(String.format("%02x", value));
        return hex.toString();
    }

    static String expected(String sumsText, String asset) {
        for (String line : sumsText.split("\\r?\\n")) {
            String[] parts = line.trim().split("\\s+");
            if (parts.length == 2 && parts[1].replaceFirst("^\\*", "").equals(asset)) {
                return parts[0].toLowerCase();
            }
        }
        return null;
    }

    static void download(String url, Path target) throws Exception {
        HttpClient client = HttpClient.newBuilder()
                .followRedirects(HttpClient.Redirect.NORMAL).build();
        HttpRequest request = HttpRequest.newBuilder(URI.create(url)).GET().build();
        HttpResponse<Path> response = client.send(request, HttpResponse.BodyHandlers.ofFile(target));
        if (response.statusCode() != 200) {
            throw new IllegalStateException("HTTP " + response.statusCode() + " for " + url);
        }
    }

    static String resolve() {
        for (String name : new String[]{BIN_ENV, LEGACY_ENV}) {
            String explicit = System.getenv(name);
            if (explicit != null && !explicit.trim().isEmpty()) {
                Path path = Paths.get(explicit.trim());
                if (!Files.isRegularFile(path)) {
                    throw new IllegalStateException("regex-binary-not-found: " + name + "=" + explicit);
                }
                return path.toString();
            }
        }
        String plat = platformKey();
        if (plat == null) {
            throw new IllegalStateException("regex-unsupported-platform: "
                    + System.getProperty("os.name") + "/" + System.getProperty("os.arch"));
        }
        String asset = assetName(plat);
        Path dir = cacheRoot().resolve(plat);
        Path binary = dir.resolve(asset);
        Path sums = dir.resolve("SHA256SUMS");
        String base = System.getenv(BASE_ENV);
        if (base == null || base.trim().isEmpty()) base = DEFAULT_BASE;
        base = base.replaceAll("/+$", "");
        try {
            if (Files.isRegularFile(binary) && Files.isRegularFile(sums)) {
                String want = expected(Files.readString(sums), asset);
                if (want != null && want.equals(sha256(binary))) return binary.toString();
            }
            Files.createDirectories(dir);
            String tag = base + "/v" + VERSION;
            try {
                download(tag + "/" + asset, binary);
                download(tag + "/SHA256SUMS", sums);
            } catch (Exception error) {
                throw new IllegalStateException("regex-download-failed: could not fetch " + asset
                        + " from " + tag + " (" + error.getMessage() + "); set " + BIN_ENV);
            }
            String want = expected(Files.readString(sums), asset);
            String got = sha256(binary);
            if (want == null || !want.equals(got)) {
                Files.deleteIfExists(binary);
                throw new IllegalStateException("regex-checksum-mismatch: expected " + want + " got " + got);
            }
            binary.toFile().setExecutable(true);
            return binary.toString();
        } catch (IllegalStateException error) {
            throw error;
        } catch (Exception error) {
            throw new IllegalStateException("regex-resolve-failed: " + error.getMessage(), error);
        }
    }
}
