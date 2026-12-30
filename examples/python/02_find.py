"""b4n1-regex example 2: find with offsets."""
import subprocess
BIN = "/home/b4n1/B4N1-Frameworks/private-repos/b4n1-regex/target/release/b4n1-regex"
r = subprocess.run([BIN, r"[0-9]+", "--text", "abc123def45", "--find"], capture_output=True, text=True)
print("offsets:", r.stdout.strip())
assert r.stdout.strip()
print("OK")
