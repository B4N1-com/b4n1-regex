<?php
/**
 * Resolver — where the engine comes from when the package does not embed it.
 *
 * B4N1_REGEX_BIN always wins (offline gate). Otherwise the release asset of
 * tag v0.1.3 is downloaded, verified against the embedded SHA-256 map, and cached.
 */
declare(strict_types=1);

namespace B4n1Regex;

final class ResolverError extends \RuntimeException
{
    public string $errorCode;

    public function __construct(string $code, string $message)
    {
        parent::__construct("$code: $message");
        $this->errorCode = $code;
    }
}

final class Resolver
{
    public const CRATE = 'b4n1-regex';
    public const VERSION = '0.1.3';
    public const BIN_ENV = 'B4N1_REGEX_BIN';
    public const LEGACY_ENV = 'B4N1REGEX_BIN_PATH';
    public const CACHE_ENV = 'B4N1_REGEX_CACHE_DIR';
    public const BASE_ENV = 'B4N1_REGEX_RELEASE_BASE_URL';
    public const DEFAULT_BASE = 'https://github.com/B4N1-com/b4n1-regex/releases/download';
    public const ASSET = 'b4n1regex';
    public const PUBLISHED = ['linux-amd64', 'linux-arm64', 'linux-ia32',
                              'macos-x64', 'macos-arm64', 'windows-amd64', 'windows-ia32'];

    private const CHECKSUMS = [
        '0.1.3' => [
            'linux-amd64' => '4c570d46b065b9e06def2d3a6840ca57d6f6b4a8ef5faf09dae7d1c8ec3192ba',
            'linux-arm64' => '6fe1cab7e19538bebd18f69eb9bbaf73168137cf69049b09024d172c9a81ad07',
            'linux-ia32' => 'd2356f480dd199e110110144d660c0019ebb85ce6fe54ead541ea493dcef25fd',
            'macos-x64' => '58143cc48060f600e23aa9deb18152429d51fceeaa97590cf6137eb134287e34',
            'macos-arm64' => '5c2b1a7ab3535627564a24942b0c5a55d31f9f76598cbf1475d68b2a6e24a9a1',
            'windows-amd64' => '96c83b5eb5a64eee37405efecaddc1068ffe85b83efd2f5f58b5dc300b9e32d9',
            'windows-ia32' => '1e7fef5975b1ce54e93e662154ce88bbffd4ff194409570d3eff9092f1b21990',
        ],
    ];

    private static function embeddedSha256(string $version, string $plat): ?string
    {
        return self::CHECKSUMS[$version][$plat] ?? null;
    }

    public static function platformKey(): ?string
    {
        $arch = match (strtolower(php_uname('m'))) {
            'x86_64', 'amd64' => 'amd64',
            'aarch64', 'arm64' => 'arm64',
            'i386', 'i686', 'x86' => 'ia32',
            default => null,
        };
        if ($arch === null) {
            return null;
        }
        $plat = match (strtolower(PHP_OS_FAMILY)) {
            'linux' => "linux-$arch",
            'darwin' => "macos-$arch",
            'windows' => "windows-$arch",
            default => null,
        };

        return $plat !== null && in_array($plat, self::PUBLISHED, true) ? $plat : null;
    }

    public static function assetName(string $plat): string
    {
        return str_starts_with($plat, 'windows-') ? self::ASSET . "-$plat.exe" : self::ASSET . "-$plat";
    }

    public static function cacheRoot(): string
    {
        $override = trim((string) (getenv(self::CACHE_ENV) ?: ''));
        if ($override !== '') {
            return $override;
        }
        $base = getenv('XDG_CACHE_HOME') ?: (getenv('HOME') ?: sys_get_temp_dir()) . '/.cache';

        return $base . '/b4n1/' . self::CRATE . '/' . self::VERSION;
    }

    public static function binaryPath(): string
    {
        $explicit = trim((string) (getenv(self::BIN_ENV) ?: getenv(self::LEGACY_ENV) ?: ''));
        if ($explicit !== '') {
            if (!is_file($explicit)) {
                throw new ResolverError(
                    'regex-binary-not-found',
                    self::BIN_ENV . "=$explicit does not exist"
                );
            }

            return $explicit;
        }
        $plat = self::platformKey();
        if ($plat === null) {
            throw new ResolverError(
                'regex-unsupported-platform',
                PHP_OS_FAMILY . '/' . php_uname('m') . ' outside ' . implode(' ', self::PUBLISHED)
            );
        }
        $asset = self::assetName($plat);
        $dir = self::cacheRoot() . "/$plat";
        $file = "$dir/$asset";
        $base = rtrim((string) (getenv(self::BASE_ENV) ?: self::DEFAULT_BASE), '/');
        $want = self::embeddedSha256(self::VERSION, $plat);
        if ($want === null) {
            throw new ResolverError('regex-checksum-missing', "no embedded SHA-256 for $asset (v" . self::VERSION . ", $plat)");
        }
        if (is_file($file) && hash_equals($want, (string) hash_file('sha256', $file))) {
            @chmod($file, 0755);
            return $file;
        }
        if (!is_dir($dir) && !mkdir($dir, 0775, true) && !is_dir($dir)) {
            throw new ResolverError('regex-download-failed', "cannot create $dir");
        }
        $tag = $base . '/v' . self::VERSION;
        try {
            self::download("$tag/$asset", $file);
        } catch (\Throwable $e) {
            throw new ResolverError(
                'regex-download-failed',
                "cannot download $asset from $tag ({$e->getMessage()}); set " . self::BIN_ENV
            );
        }
        $got = (string) hash_file('sha256', $file);
        if (!hash_equals($want, $got)) {
            @unlink($file);
            throw new ResolverError(
                'regex-checksum-mismatch',
                "$asset expected $want got $got; not executing"
            );
        }
        @chmod($file, 0755);

        return $file;
    }

    private static function download(string $url, string $target): void
    {
        $context = stream_context_create(['http' => ['follow_location' => 1, 'timeout' => 60]]);
        $data = @file_get_contents($url, false, $context);
        if ($data === false) {
            throw new \RuntimeException("download failed: $url");
        }
        if (file_put_contents($target, $data) === false) {
            throw new \RuntimeException("cannot write $target");
        }
    }
}
