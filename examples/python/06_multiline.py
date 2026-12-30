"""b4n1-regex example 6: multiline mode."""
import subprocess
BIN = "/home/b4n1/B4N1-Frameworks/private-repos/b4n1-regex/target/release/b4n1-regex"
r = subprocess.run([BIN, r"^line", "--text", "line1\nline2", "--multiline", "--all"], capture_output=True, text=True)
print("multiline:", r.stdout.strip())
print("OK")
