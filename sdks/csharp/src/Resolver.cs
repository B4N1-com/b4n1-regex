using System;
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
        public const string Version = "0.1.0";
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

        private static string Expected(string sumsText, string asset)
        {
            foreach (string raw in sumsText.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string[] parts = raw.Trim().Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 2 && parts[1].TrimStart('*') == asset) return parts[0].ToLowerInvariant();
            }
            return null;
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
            string sums = Path.Combine(dir, "SHA256SUMS");
            string baseUrl = Environment.GetEnvironmentVariable(BaseEnv);
            if (string.IsNullOrWhiteSpace(baseUrl)) baseUrl = DefaultBase;
            baseUrl = baseUrl.TrimEnd('/');
            try
            {
                if (File.Exists(binary) && File.Exists(sums))
                {
                    string wantCached = Expected(File.ReadAllText(sums), asset);
                    if (wantCached != null && wantCached == Sha256(binary)) return binary;
                }
                Directory.CreateDirectory(dir);
                string tag = baseUrl + "/v" + Version;
                try
                {
                    Download(tag + "/" + asset, binary);
                    Download(tag + "/SHA256SUMS", sums);
                }
                catch (Exception error)
                {
                    throw new RegexError("regex-download-failed: could not fetch " + asset + " from " + tag
                                         + " (" + error.Message + "); set " + BinEnv);
                }
                string want = Expected(File.ReadAllText(sums), asset);
                string got = Sha256(binary);
                if (want == null || want != got)
                {
                    if (File.Exists(binary)) File.Delete(binary);
                    throw new RegexError("regex-checksum-mismatch: expected " + want + " got " + got);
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
