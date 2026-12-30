"""b4n1-regex example 5: all matches."""
import subprocess
BIN = "/home/b4n1/B4N1-Frameworks/private-repos/b4n1-regex/target/release/b4n1-regex"
r = subprocess.run([BIN, r"[0-9]+", "--text", "a1b2c3", "--all"], capture_output=True, text=True)
print("all:", r.stdout.strip())
print("OK")
