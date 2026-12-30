"""b4n1-regex example 4: unicode character offsets."""
import subprocess
BIN = "/home/b4n1/B4N1-Frameworks/private-repos/b4n1-regex/target/release/b4n1-regex"
r = subprocess.run([BIN, r"a", "--text", "año", "--find"], capture_output=True, text=True)
print("unicode:", r.stdout.strip())
print("OK")
