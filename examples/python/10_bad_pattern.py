"""b4n1-regex example 10: bad pattern returns exit 2."""
import subprocess
BIN = "/home/b4n1/B4N1-Frameworks/private-repos/b4n1-regex/target/release/b4n1-regex"
r = subprocess.run([BIN, r"[", "--text", "abc"], capture_output=True, text=True)
print("exit (expect 2):", r.returncode)
assert r.returncode == 2
print("OK")
