using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace B4n1Regex
{
    /// <summary>Locates the engine: explicit path, then verified release asset.</summary>
    internal static class Resolver
    {
        public const string Version = "0.1.3";
        public const string Crate = "b4n1-regex";
        public const string Asset = "b4n1regex";
        public const string BinEnv = "B4N1_REGEX_BIN";
        public const string LegacyEnv = "B4N1REGEX_BIN_PATH";
        public const string CacheEnv = "B4N1_REGEX_CACHE_DIR";
        public const string BaseEnv = "B4N1_REGEX_RELEASE_BASE_URL";
        public const string DefaultBase = "https://github.com/B4N1-com/b4n1-regex/releases/download";
        public static readonly string[] Published =
        {
            "linux-amd64", "linux-arm64", "linux-ia32",
            "macos-x64", "macos-arm64", "windows-amd64", "windows-ia32",
        };

        private static readonly Dictionary<string, string> Checksums = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["linux-amd64"] = "4c570d46b065b9e06def2d3a6840ca57d6f6b4a8ef5faf09dae7d1c8ec3192ba",
            ["linux-arm64"] = "6fe1cab7e19538bebd18f69eb9bbaf73168137cf69049b09024d172c9a81ad07",
            ["linux-ia32"] = "d2356f480dd199e110110144d660c0019ebb85ce6fe54ead541ea493dcef25fd",
            ["macos-x64"] = "58143cc48060f600e23aa9deb18152429d51fceeaa97590cf6137eb134287e34",
            ["macos-arm64"] = "5c2b1a7ab3535627564a24942b0c5a55d31f9f76598cbf1475d68b2a6e24a9a1",
            ["windows-amd64"] = "96c83b5eb5a64eee37405efecaddc1068ffe85b83efd2f5f58b5dc300b9e32d9",
            ["windows-ia32"] = "1e7fef5975b1ce54e93e662154ce88bbffd4ff194409570d3eff9092f1b21990",
        };

        public static string PlatformKey()
        {
            string arch;
            switch (RuntimeInformation.ProcessArchitecture)
            {
                case Architecture.X64: arch = "amd64"; break;
                case Architecture.Arm64: arch = "arm64"; break;
                case Architecture.X86: arch = "ia32"; break;
                default: return null;
            }
            string key;
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux)) key = "linux-" + arch;
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX)) key = "macos-" + arch;
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows)) key = "windows-" + arch;
            else return null;
            return Array.IndexOf(Published, key) >= 0 ? key : null;
        }

        public static string AssetName(string platform)
        {
            return Asset + "-" + platform + (platform.StartsWith("windows-", StringComparison.Ordinal) ? ".exe" : "");
        }

        public static string CacheDir()
        {
            string overrideDir = Environment.GetEnvironmentVariable(CacheEnv);
            if (!string.IsNullOrWhiteSpace(overrideDir)) return overrideDir.Trim();
            string baseDir = Environment.GetEnvironmentVariable("XDG_CACHE_HOME");
            if (string.IsNullOrWhiteSpace(baseDir))
                baseDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".cache");
            return Path.Combine(baseDir, "b4n1", Crate, Version);
        }

        private static string Sha256(string path)
        {
            using (SHA256 sha = SHA256.Create())
            using (FileStream stream = File.OpenRead(path))
            {
                byte[] hash = sha.ComputeHash(stream);
                StringBuilder builder = new StringBuilder(hash.Length * 2);
                foreach (byte value in hash) builder.Append(value.ToString("x2"));
                return builder.ToString();
            }
        }

        private static void Download(string url, string target)
        {
            using (HttpClient client = new HttpClient { Timeout = TimeSpan.FromSeconds(60) })
            {
                byte[] data = client.GetByteArrayAsync(url).GetAwaiter().GetResult();
                File.WriteAllBytes(target, data);
            }
        }

        public static string Resolve()
        {
            foreach (string name in new[] { BinEnv, LegacyEnv })
            {
                string explicitPath = Environment.GetEnvironmentVariable(name);
                if (!string.IsNullOrWhiteSpace(explicitPath))
                {
                    string trimmed = explicitPath.Trim();
                    if (!File.Exists(trimmed))
                        throw new RegexError("regex-binary-not-found: " + name + "=" + trimmed + " does not exist");
                    return trimmed;
                }
            }
            string platform = PlatformKey();
            if (platform == null)
                throw new RegexError("regex-unsupported-platform: " + RuntimeInformation.OSDescription
                                     + "/" + RuntimeInformation.ProcessArchitecture);
            string asset = AssetName(platform);
            string dir = Path.Combine(CacheDir(), platform);
            string binary = Path.Combine(dir, asset);
            if (!Checksums.TryGetValue(platform, out string want))
                throw new RegexError("regex-checksum-missing: no embedded SHA-256 for " + asset
                                     + " (v" + Version + ", " + platform + ")");
            string baseUrl = Environment.GetEnvironmentVariable(BaseEnv);
            if (string.IsNullOrWhiteSpace(baseUrl)) baseUrl = DefaultBase;
            baseUrl = baseUrl.TrimEnd('/');
            try
            {
                if (File.Exists(binary) && want == Sha256(binary)) { if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows)) { try { var _c = Process.Start(new ProcessStartInfo { FileName = "/bin/chmod", Arguments = "755 \"" + binary + "\"", UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true }); _c?.WaitForExit(5000); } catch { } } return binary; }
                Directory.CreateDirectory(dir);
                string tag = baseUrl + "/v" + Version;
                try
                {
                    Download(tag + "/" + asset, binary);
                }
                catch (Exception error)
                {
                    throw new RegexError("regex-download-failed: could not fetch " + asset + " from " + tag
                                         + " (" + error.Message + "); set " + BinEnv);
                }
                string got = Sha256(binary);
                if (want != got)
                {
                    if (File.Exists(binary)) File.Delete(binary);
                    throw new RegexError("regex-checksum-mismatch: expected " + want + " got " + got);
                }
                // netstandard2.0 has no File.SetUnixFileMode: without the exec bit
                // the cached binary cannot run. Use chmod when it is available.
                if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    try
                    {
                        var chmod = Process.Start(new ProcessStartInfo
                        {
                            FileName = "/bin/chmod",
                            Arguments = "755 \"" + binary + "\"",
                            UseShellExecute = false,
                            CreateNoWindow = true,
                            RedirectStandardOutput = true,
                            RedirectStandardError = true
                        });
                        chmod?.WaitForExit(5000);
                    }
                    catch
                    {
                        // if chmod is missing the engine start error names the cause
                    }
                }
                return binary;
            }
            catch (RegexError)
            {
                throw;
            }
            catch (Exception error)
            {
                throw new RegexError("regex-resolve-failed: " + error.Message);
            }
        }
    }
}
