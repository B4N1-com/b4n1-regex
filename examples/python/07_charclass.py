"""b4n1-regex example 7: character class."""
import subprocess
BIN = "/home/b4n1/B4N1-Frameworks/private-repos/b4n1-regex/target/release/b4n1-regex"
r = subprocess.run([BIN, r"[aeiou]+", "--text", "hello world", "--find"], capture_output=True, text=True)
print("charclass:", r.stdout.strip())
assert r.stdout.strip()
print("OK")
