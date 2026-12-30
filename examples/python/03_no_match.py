"""b4n1-regex example 3: no match returns exit 1."""
import subprocess
BIN = "/home/b4n1/B4N1-Frameworks/private-repos/b4n1-regex/target/release/b4n1-regex"
r = subprocess.run([BIN, r"[0-9]+", "--text", "abcdef"], capture_output=True, text=True)
print("exit (expect 1):", r.returncode)
assert r.returncode == 1
print("OK")
