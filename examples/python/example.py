"""Example: version, match and character offsets from Python."""

from b4n1regex import RegexClient

client = RegexClient()
print(client.version())
print("match:", client.is_match("[0-9]+", "abc123"))
print("find:", client.find("[0-9]+", "abc123def45"))
print(client.demo().splitlines()[0])
print("python example ok")
