package b4n1regex

import (
	"crypto/sha256"
	"encoding/hex"
	"fmt"
	"io"
	"net/http"
	"os"
	"path/filepath"
	"runtime"
	"strings"
)

const (
	Version    = "0.1.3"
	assetBase  = "b4n1regex"
	defaultURL = "https://github.com/B4N1-com/b4n1-regex/releases/download"
)

// ResolveError is a typed SDK failure.
type ResolveError struct {
	Code string
	Msg  string
}

func (e *ResolveError) Error() string { return e.Code + ": " + e.Msg }

var published = map[string]string{
	"linux/amd64":   "linux-amd64",
	"linux/arm64":   "linux-arm64",
	"linux/386":     "linux-ia32",
	"darwin/amd64":  "macos-x64",
	"darwin/arm64":  "macos-arm64",
	"windows/amd64": "windows-amd64",
	"windows/386":   "windows-ia32",
}

var regexChecksums = map[string]map[string]string{
	"0.1.3": {
		"linux-amd64":   "4c570d46b065b9e06def2d3a6840ca57d6f6b4a8ef5faf09dae7d1c8ec3192ba",
		"linux-arm64":   "6fe1cab7e19538bebd18f69eb9bbaf73168137cf69049b09024d172c9a81ad07",
		"linux-ia32":    "d2356f480dd199e110110144d660c0019ebb85ce6fe54ead541ea493dcef25fd",
		"macos-x64":     "58143cc48060f600e23aa9deb18152429d51fceeaa97590cf6137eb134287e34",
		"macos-arm64":   "5c2b1a7ab3535627564a24942b0c5a55d31f9f76598cbf1475d68b2a6e24a9a1",
		"windows-amd64": "96c83b5eb5a64eee37405efecaddc1068ffe85b83efd2f5f58b5dc300b9e32d9",
		"windows-ia32":  "1e7fef5975b1ce54e93e662154ce88bbffd4ff194409570d3eff9092f1b21990",
	},
}

func platformKey() (string, bool) {
	key, ok := published[runtime.GOOS+"/"+runtime.GOARCH]
	return key, ok
}

func assetName(plat string) string {
	if strings.HasPrefix(plat, "windows-") {
		return assetBase + "-" + plat + ".exe"
	}
	return assetBase + "-" + plat
}

func cacheDir() string {
	if override := strings.TrimSpace(os.Getenv("B4N1_REGEX_CACHE_DIR")); override != "" {
		return override
	}
	base := os.Getenv("XDG_CACHE_HOME")
	if base == "" {
		home, _ := os.UserHomeDir()
		base = filepath.Join(home, ".cache")
	}
	return filepath.Join(base, "b4n1", "b4n1-regex", Version)
}

func sha256Of(path string) (string, error) {
	file, err := os.Open(path)
	if err != nil {
		return "", err
	}
	defer file.Close()
	hash := sha256.New()
	if _, err := io.Copy(hash, file); err != nil {
		return "", err
	}
	return hex.EncodeToString(hash.Sum(nil)), nil
}

func fetch(url, target string) error {
	client := &http.Client{}
	response, err := client.Get(url)
	if err != nil {
		return err
	}
	defer response.Body.Close()
	if response.StatusCode != http.StatusOK {
		return fmt.Errorf("HTTP %d", response.StatusCode)
	}
	file, err := os.Create(target)
	if err != nil {
		return err
	}
	defer file.Close()
	_, err = io.Copy(file, response.Body)
	return err
}

// Resolve is the standard contract name shared by the other SDKs.
func Resolve() (string, error) { return Binary() }

// Binary resolves the engine path: the override wins, then the release asset.
func Binary() (string, error) {
	for _, name := range []string{"B4N1_REGEX_BIN", "B4N1REGEX_BIN_PATH"} {
		explicit := strings.TrimSpace(os.Getenv(name))
		if explicit == "" {
			continue
		}
		info, err := os.Stat(explicit)
		if err != nil || info.IsDir() {
			return "", &ResolveError{"regex-binary-not-found", name + "=" + explicit + " is not a file"}
		}
		return explicit, nil
	}
	plat, ok := platformKey()
	if !ok {
		return "", &ResolveError{"regex-unsupported-platform", runtime.GOOS + "/" + runtime.GOARCH}
	}
	asset := assetName(plat)
	dir := filepath.Join(cacheDir(), plat)
	binary := filepath.Join(dir, asset)
	base := strings.TrimRight(os.Getenv("B4N1_REGEX_RELEASE_BASE_URL"), "/")
	if base == "" {
		base = defaultURL
	}
	want := regexChecksums[Version][plat]
	if want == "" {
		return "", &ResolveError{"regex-checksum-missing", "no embedded SHA-256 for " + asset + " (v" + Version + ", " + plat + ")"}
	}
	if got, err := sha256Of(binary); err == nil && got == want {
		_ = os.Chmod(binary, 0o755)
		return binary, nil
	}
	if err := os.MkdirAll(dir, 0o755); err != nil {
		return "", &ResolveError{"regex-download-failed", err.Error()}
	}
	tag := base + "/v" + Version
	if err := fetch(tag+"/"+asset, binary); err != nil {
		return "", &ResolveError{"regex-download-failed", err.Error() + "; set B4N1_REGEX_BIN"}
	}
	got, err := sha256Of(binary)
	if err != nil || got != want {
		os.Remove(binary)
		return "", &ResolveError{"regex-checksum-mismatch", fmt.Sprintf("expected %q got %q", want, got)}
	}
	_ = os.Chmod(binary, 0o755)
	return binary, nil
}
