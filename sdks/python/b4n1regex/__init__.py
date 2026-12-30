"""b4n1-regex SDK — a regular-expression engine that cannot hang (Python wrapper).

Every call spawns the `b4n1-regex` binary: the engine is the single source of
truth. Set `B4N1_REGEX_BIN` to a built binary, or let the wrapper download the
release asset verified against the embedded SHA-256 map and cache it.
"""

import subprocess

from .binary import get_b4n1regex_binary, get_b4n1regex_version, resolve, run

SDK_VERSION = "0.1.3"
__version__ = SDK_VERSION
__author__ = "Bani Montoya"

__all__ = ["get_b4n1regex_binary", "get_b4n1regex_version", "run",
           "RegexClient", "RegexError", "SDK_VERSION"]


class RegexError(RuntimeError):
    """A pattern was invalid or cannot be compiled."""


class RegexClient:
    """Thin client around the b4n1-regex binary."""

    def __init__(self, binary_path=None):
        self._binary = binary_path or get_b4n1regex_binary()
        if not self._binary:
            raise RuntimeError("b4n1-regex binary not found; set B4N1_REGEX_BIN")

    def _run(self, args, timeout=60):
        return subprocess.run([self._binary] + list(args), capture_output=True,
                              text=True, timeout=timeout)

    def _text(self, args):
        result = self._run(args)
        return (result.stdout or result.stderr).strip()

    def version(self):
        return self._text(["--version"])

    def help(self):
        return self._text(["--help"])

    def licenses(self):
        return self._text(["licenses"])

    def demo(self):
        return self._text(["demo"])

    def docs(self, section=None, list_sections=False):
        if list_sections:
            return self._text(["docs", "--list"])
        if section:
            return self._text(["docs", "--section", str(section)])
        return self._text(["docs"])

    @staticmethod
    def _args(pattern, text, multiline=False, steps=None):
        args = [str(pattern), "--text", str(text)]
        if multiline:
            args.append("--multiline")
        if steps is not None:
            args += ["--steps", str(int(steps))]
        return args

    def _match(self, pattern, text, opts, flag=None):
        args = self._args(pattern, text, *opts)
        if flag:
            args.append(flag)
        result = self._run(args)
        if result.returncode == 2:
            raise RegexError((result.stderr or result.stdout).strip()
                             or "invalid pattern or usage")
        return result

    def is_match(self, pattern, text, multiline=False, steps=None):
        return self._match(pattern, text, (multiline, steps)).returncode == 0

    def find(self, pattern, text, multiline=False, steps=None):
        result = self._match(pattern, text, (multiline, steps), "--find")
        if result.returncode == 1:
            return None
        start, end = result.stdout.strip().split("-", 1)
        return (int(start), int(end))

    def find_all(self, pattern, text, multiline=False, steps=None):
        result = self._match(pattern, text, (multiline, steps), "--all")
        if result.returncode == 1:
            return []
        pairs = []
        for line in result.stdout.splitlines():
            if "-" in line:
                start, end = line.strip().split("-", 1)
                pairs.append((int(start), int(end)))
        return pairs
