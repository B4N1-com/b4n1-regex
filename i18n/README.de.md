# b4n1-regex

[English](../README.md) · [العربية](README.ar.md) · [Deutsch](README.de.md) · [Español](README.es.md) · [Français](README.fr.md) · [हिन्दी](README.hi.md) · [Italiano](README.it.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Português (BR)](README.pt-BR.md) · [Русский](README.ru.md) · [中文](README.zh-CN.md)


[![License](https://img.shields.io/badge/license-BUSL--1.1-blue.svg)](../LICENSE)

A small regular-expression engine that cannot be made to hang. Thompson NFA with
no backtracking: cost is states × text length, and a step budget stops
pathological patterns with a typed error. Zero runtime dependencies and
character-based (unicode) offsets.

## Install

| Registry | Package | Command |
|---|---|---|
| PyPI | `b4n1-regex` | `pip install b4n1-regex` |
| npm | `b4n1-regex` | `npm install b4n1-regex` |
| NuGet | `b4n1-regex` | `dotnet add package b4n1-regex` |
| RubyGems | `b4n1-regex` | `gem install b4n1-regex` |
| Maven Central | `com.b4n1:b4n1-regex` | see Maven docs |

## Quick start

```bash
b4n1-regex '[0-9]+' --text 'abc123'               # match, exit 0
b4n1-regex '[0-9]+' --text 'abc123def45' --find   # 3-6
b4n1-regex '[0-9]+' --text 'abc123def45' --all    # 3-6 and 9-11
b4n1-regex '(a+)+$' --text 'aaaa...b'             # linear, never hangs
```

Exit codes: `0` match or command ok, `1` no match, `2` usage error, invalid
pattern or step budget exceeded. Errors carry a typed `urn:b4n1:error:regex-*` code.

## Manual

Full manual: `b4n1-regex docs --list` or see `docs/src/manual.md`.

## License

BUSL-1.1. See [LICENSE](../LICENSE) and [EULA.txt](../EULA.txt).
