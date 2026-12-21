<?php
/**
 * Resolver — where the engine comes from when the package does not embed it.
 *
 * B4N1_REGEX_BIN always wins (offline gate). Otherwise the release asset of
 * tag v0.1.0 is downloaded, verified against its SHA256SUMS, and cached.
 */
declare(strict_types=1);

namespace B4n1Regex;

final class ResolverError extends \RuntimeException
{
}

final class Resolver
{
    public const CRATE = 'b4n1-regex';
    public const VERSION = '0.1.0';
    public const BIN_ENV = 'B4N1_REGEX_BIN';
    public const LEGACY_ENV = 'B4N1REGEX_BIN_PATH';
    public const CACHE_ENV = 'B4N1_REGEX_CACHE_DIR';
    public const BASE_ENV = 'B4N1_REGEX_RELEASE_BASE_URL';
    public const DEFAULT_BASE = 'https://github.com/B4N1-com/b4n1-regex/releases/download';
    public const ASSET = 'b4n1regex';
    public const PUBLISHED = ['linux-amd64', 'linux-arm64', 'linux-ia32',
                              'macos-x64', 'macos-arm64', 'windows-amd64', 'windows-ia32'];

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
        $sums = "$dir/SHA256SUMS";
        $base = rtrim((string) (getenv(self::BASE_ENV) ?: self::DEFAULT_BASE), '/');
        if (is_file($file) && is_file($sums)) {
            $want = self::readSums((string) file_get_contents($sums), $asset);
            if ($want !== null && hash_equals($want, (string) hash_file('sha256', $file))) {
                return $file;
            }
        }
        if (!is_dir($dir) && !mkdir($dir, 0775, true) && !is_dir($dir)) {
            throw new ResolverError('regex-download-failed', "cannot create $dir");
        }
        $tag = $base . '/v' . self::VERSION;
        try {
            self::download("$tag/$asset", $file);
            self::download("$tag/SHA256SUMS", $sums);
        } catch (\Throwable $e) {
            throw new ResolverError(
                'regex-download-failed',
                "cannot download $asset from $tag ({$e->getMessage()}); set " . self::BIN_ENV
            );
        }
        $want = self::readSums((string) file_get_contents($sums), $asset);
        $got = (string) hash_file('sha256', $file);
        if ($want === null || !hash_equals($want, $got)) {
            @unlink($file);
            throw new ResolverError(
                'regex-checksum-mismatch',
                "$asset expected " . ($want ?? '<missing>') . " got $got; not executing"
            );
        }
        @chmod($file, 0755);

        return $file;
    }

    private static function readSums(string $text, string $asset): ?string
    {
        foreach (preg_split('/\r?\n/', $text) ?: [] as $line) {
            $parts = preg_split('/\s+/', trim($line)) ?: [];
            if (count($parts) === 2 && ltrim($parts[1], '*') === $asset) {
                return strtolower($parts[0]);
            }
        }

        return null;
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
