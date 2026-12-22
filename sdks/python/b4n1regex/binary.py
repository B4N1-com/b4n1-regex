"""Byte resolution for the b4n1-regex engine (release asset or explicit path)."""

import hashlib
import os
import platform
import shutil
import sys
import urllib.request
from pathlib import Path

VERSION = "0.1.1"
CRATE = "b4n1-regex"
ASSET = "b4n1regex"
PUBLISHED = ("linux-amd64", "linux-arm64", "linux-ia32",
             "macos-x64", "macos-arm64", "windows-amd64", "windows-ia32")
DEFAULT_BASE = "https://github.com/B4N1-com/b4n1-regex/releases/download"


def platform_key():
    machine = platform.machine().lower()
    arch = {"x86_64": "amd64", "amd64": "amd64", "aarch64": "arm64",
            "arm64": "arm64", "i386": "ia32", "i686": "ia32", "x86": "ia32"}.get(machine)
    if arch is None:
        return None
    system = sys.platform
    if system.startswith("linux"):
        key = "linux-" + arch
    elif system == "darwin":
        key = "macos-" + arch
    elif system in ("win32", "cygwin"):
        key = "windows-" + arch
    else:
        return None
    return key if key in PUBLISHED else None


def asset_name(plat):
    return ASSET + "-" + plat + (".exe" if plat.startswith("windows-") else "")


def _cache_dir():
    override = os.environ.get("B4N1_REGEX_CACHE_DIR", "").strip()
    if override:
        return Path(override)
    base = os.environ.get("XDG_CACHE_HOME") or str(Path.home() / ".cache")
    return Path(base) / "b4n1" / CRATE / VERSION


def _sha256(path):
    digest = hashlib.sha256()
    with open(path, "rb") as handle:
        for block in iter(lambda: handle.read(65536), b""):
            digest.update(block)
    return digest.hexdigest()


def _expected(sums_text, asset):
    for line in sums_text.splitlines():
        parts = line.split()
        if len(parts) == 2 and parts[1].lstrip("*") == asset:
            return parts[0].lower()
    return None


def resolve():
    """Return the engine binary path; raise RuntimeError when it cannot."""
    for var in ("B4N1_REGEX_BIN", "B4N1REGEX_BIN_PATH"):
        explicit = os.environ.get(var, "").strip()
        if explicit:
            if not (os.path.isfile(explicit) and os.access(explicit, os.X_OK)):
                raise RuntimeError(f"{var}={explicit} is not an executable file")
            return explicit
    plat = platform_key()
    if plat is None:
        raise RuntimeError(f"platform {sys.platform}/{platform.machine()} is outside {PUBLISHED}")
    asset = asset_name(plat)
    directory = _cache_dir() / plat
    binary = directory / asset
    sums = directory / "SHA256SUMS"
    base = os.environ.get("B4N1_REGEX_RELEASE_BASE_URL", DEFAULT_BASE).rstrip("/")
    if binary.is_file() and sums.is_file():
        want = _expected(sums.read_text(), asset)
        if want and want == _sha256(binary):
            return str(binary)
    directory.mkdir(parents=True, exist_ok=True)
    tag = f"{base}/v{VERSION}"
    try:
        for name, target in ((asset, binary), ("SHA256SUMS", sums)):
            with urllib.request.urlopen(f"{tag}/{name}", timeout=60) as response:
                target.write_bytes(response.read())
    except Exception as error:
        raise RuntimeError(f"could not download {asset} from {tag}: {error}; "
                           f"set B4N1_REGEX_BIN") from error
    want = _expected(sums.read_text(), asset)
    got = _sha256(binary)
    if want is None or want != got:
        binary.unlink(missing_ok=True)
        raise RuntimeError(f"checksum mismatch for {asset}: expected {want}, got {got}")
    os.chmod(binary, 0o755)
    return str(binary)


def get_b4n1regex_binary():
    try:
        return resolve()
    except Exception:
        return None


def get_b4n1regex_version():
    path = get_b4n1regex_binary()
    if not path:
        return None
    import subprocess
    result = subprocess.run([path, "--version"], capture_output=True, text=True, timeout=10)
    return (result.stdout or result.stderr).strip() or None


def run(*args, **kwargs):
    binary = get_b4n1regex_binary()
    if not binary:
        raise RuntimeError("b4n1-regex binary not found; set B4N1_REGEX_BIN")
    import subprocess
    return subprocess.run([binary] + list(args), **kwargs)
