"""b4n1-regex example 9: alternation."""
import subprocess
BIN = "/home/b4n1/B4N1-Frameworks/private-repos/b4n1-regex/target/release/b4n1-regex"
r = subprocess.run([BIN, r"cat|dog", "--text", "I have a dog", "--find"], capture_output=True, text=True)
print("alternation:", r.stdout.strip())
assert r.stdout.strip()
print("OK")
