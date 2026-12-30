"""b4n1-regex example 8: quantifiers."""
import subprocess
BIN = "/home/b4n1/B4N1-Frameworks/private-repos/b4n1-regex/target/release/b4n1-regex"
r = subprocess.run([BIN, r"a{2,3}", "--text", "aaaa", "--find"], capture_output=True, text=True)
print("quantifier:", r.stdout.strip())
assert r.stdout.strip()
print("OK")
