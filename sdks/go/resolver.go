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
	Version   = "0.1.1"
	assetBase = "b4n1regex"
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

func expectedSum(text, asset string) string {
	for _, line := range strings.Split(text, "\n") {
		parts := strings.Fields(line)
		if len(parts) == 2 && strings.TrimPrefix(parts[1], "*") == asset {
			return strings.ToLower(parts[0])
		}
	}
	return ""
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
	sums := filepath.Join(dir, "SHA256SUMS")
	base := strings.TrimRight(os.Getenv("B4N1_REGEX_RELEASE_BASE_URL"), "/")
	if base == "" {
		base = defaultURL
	}
	if sumData, err := os.ReadFile(sums); err == nil {
		if want := expectedSum(string(sumData), asset); want != "" {
			if got, err := sha256Of(binary); err == nil && got == want {
				return binary, nil
			}
		}
	}
	if err := os.MkdirAll(dir, 0o755); err != nil {
		return "", &ResolveError{"regex-download-failed", err.Error()}
	}
	tag := base + "/v" + Version
	if err := fetch(tag+"/"+asset, binary); err != nil {
		return "", &ResolveError{"regex-download-failed", err.Error() + "; set B4N1_REGEX_BIN"}
	}
	if err := fetch(tag+"/SHA256SUMS", sums); err != nil {
		return "", &ResolveError{"regex-download-failed", err.Error() + "; set B4N1_REGEX_BIN"}
	}
	sumData, err := os.ReadFile(sums)
	if err != nil {
		return "", &ResolveError{"regex-download-failed", err.Error()}
	}
	want := expectedSum(string(sumData), asset)
	got, err := sha256Of(binary)
	if err != nil || want == "" || want != got {
		os.Remove(binary)
		return "", &ResolveError{"regex-checksum-mismatch", fmt.Sprintf("expected %q got %q", want, got)}
	}
	_ = os.Chmod(binary, 0o755)
	return binary, nil
}
