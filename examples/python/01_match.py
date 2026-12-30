"""b4n1-regex example 1: simple match."""
import subprocess
BIN = "/home/b4n1/B4N1-Frameworks/private-repos/b4n1-regex/target/release/b4n1-regex"
r = subprocess.run([BIN, r"[0-9]+", "--text", "abc123def"], capture_output=True, text=True)
print("exit (0=match):", r.returncode)
assert r.returncode == 0
print("OK")
