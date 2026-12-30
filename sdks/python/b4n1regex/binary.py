"""Byte resolution for the b4n1-regex engine (release asset or explicit path)."""

import hashlib
import os
import platform
import shutil
import sys
import urllib.request
from pathlib import Path

VERSION = "0.1.3"
CRATE = "b4n1-regex"
ASSET = "b4n1regex"
PUBLISHED = ("linux-amd64", "linux-arm64", "linux-ia32",
             "macos-x64", "macos-arm64", "windows-amd64", "windows-ia32")
DEFAULT_BASE = "https://github.com/B4N1-com/b4n1-regex/releases/download"
CHECKSUMS = {
    "0.1.3": {
        "linux-amd64": "4c570d46b065b9e06def2d3a6840ca57d6f6b4a8ef5faf09dae7d1c8ec3192ba",
        "linux-arm64": "6fe1cab7e19538bebd18f69eb9bbaf73168137cf69049b09024d172c9a81ad07",
        "linux-ia32": "d2356f480dd199e110110144d660c0019ebb85ce6fe54ead541ea493dcef25fd",
        "macos-x64": "58143cc48060f600e23aa9deb18152429d51fceeaa97590cf6137eb134287e34",
        "macos-arm64": "5c2b1a7ab3535627564a24942b0c5a55d31f9f76598cbf1475d68b2a6e24a9a1",
        "windows-amd64": "96c83b5eb5a64eee37405efecaddc1068ffe85b83efd2f5f58b5dc300b9e32d9",
        "windows-ia32": "1e7fef5975b1ce54e93e662154ce88bbffd4ff194409570d3eff9092f1b21990",
    },
}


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


def resolve():
    """Return the engine binary path; raise RuntimeError when it cannot."""
    for var in ("B4N1_REGEX_BIN", "B4N1REGEX_BIN_PATH"):
        explicit = os.environ.get(var, "").strip()
        if explicit:
            if not (os.path.isfile(explicit) and os.access(explicit, os.X_OK)):
                raise RuntimeError(f"regex-binary-not-found: {var}={explicit} is not an executable file")
            return explicit
    plat = platform_key()
    if plat is None:
        raise RuntimeError(f"platform {sys.platform}/{platform.machine()} is outside {PUBLISHED}")
    asset = asset_name(plat)
    directory = _cache_dir() / plat
    binary = directory / asset
    base = os.environ.get("B4N1_REGEX_RELEASE_BASE_URL", DEFAULT_BASE).rstrip("/")
    want = CHECKSUMS.get(VERSION, {}).get(plat)
    if want is None:
        raise RuntimeError(f"regex-checksum-missing: no embedded SHA-256 for {asset} "
                           f"(v{VERSION}, {plat})")
    if binary.is_file():
        if want == _sha256(binary):
            return str(binary)
    directory.mkdir(parents=True, exist_ok=True)
    tag = f"{base}/v{VERSION}"
    try:
        with urllib.request.urlopen(f"{tag}/{asset}", timeout=60) as response:
            binary.write_bytes(response.read())
    except Exception as error:
        raise RuntimeError(f"regex-download-failed: could not download {asset} from {tag}: {error}; "
                           f"set B4N1_REGEX_BIN") from error
    got = _sha256(binary)
    if want != got:
        binary.unlink(missing_ok=True)
        raise RuntimeError(f"regex-checksum-mismatch: {asset} expected {want} and got {got}")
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
