<p align="center">
  <img src="../b4n1regex_presentation.png" alt="b4n1-regex — Un motore di espressioni regolari che non può bloccarsi." width="100%" />
</p>

<div align="center">

# ⚡ b4n1-regex

[English](../README.md) · [Español](README.es.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Italiano](README.it.md) · [Português (BR)](README.pt-BR.md) · [Русский](README.ru.md) · [العربية](README.ar.md) · [हिन्दी](README.hi.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [中文](README.zh-CN.md)

**Un motore di espressioni regolari che non può bloccarsi. Un motore precompilato, sette sottili wrapper SDK. Nessun backtracking, nessun guardiano, nessuna compilazione sulla tua macchina.**

[![License](https://img.shields.io/badge/license-BUSL--1.1-blue.svg)](../LICENSE)
[![PyPI](https://img.shields.io/pypi/v/b4n1-regex.svg)](https://pypi.org/project/b4n1-regex/)
[![PyPI downloads](https://img.shields.io/pypi/dm/b4n1-regex.svg)](https://pypi.org/project/b4n1-regex/)
[![Pepy downloads](https://img.shields.io/pepy/dt/b4n1-regex.svg)](https://pepy.tech/project/b4n1-regex)
[![npm](https://img.shields.io/npm/v/b4n1-regex.svg)](https://www.npmjs.com/package/b4n1-regex)
[![npm downloads](https://img.shields.io/npm/dm/b4n1-regex.svg)](https://www.npmjs.com/package/b4n1-regex)
[![NuGet](https://img.shields.io/nuget/v/b4n1-regex.svg)](https://www.nuget.org/packages/b4n1-regex)
[![NuGet downloads](https://img.shields.io/nuget/dt/b4n1-regex.svg)](https://www.nuget.org/packages/b4n1-regex)
[![RubyGems](https://img.shields.io/gem/v/b4n1-regex.svg)](https://rubygems.org/gems/b4n1-regex)
[![Packagist](https://img.shields.io/packagist/v/b4n1/b4n1-regex.svg)](https://packagist.org/packages/b4n1/b4n1-regex)
[![Go Reference](https://pkg.go.dev/badge/github.com/B4N1-com/b4n1-regex/sdks/go.svg)](https://pkg.go.dev/github.com/B4N1-com/b4n1-regex/sdks/go)

> **📖 Manuale completo — [docs/manual.md](../docs/manual.md)**

</div>

---

## 📦 Installazione

Tutti e sette i pacchetti usano lo stesso motore e scaricano il binario per la tua piattaforma al primo uso, verificato con SHA-256.

| Registry | Language | Package | Command |
|----------|----------|---------|---------|
| **PyPI** | Python 3.10+ | `b4n1-regex` | `pip install b4n1-regex` |
| **npm** | Node.js 18+ | `b4n1-regex` | `npm install b4n1-regex` |
| **NuGet** | .NET / C# | `b4n1-regex` | `dotnet add package b4n1-regex` |
| **RubyGems** | Ruby | `b4n1-regex` | `gem install b4n1-regex` |
| **Packagist** | PHP 8.1+ | `b4n1/b4n1-regex` | `composer require b4n1/b4n1-regex` |
| **Maven Central** | Java 11+ | `com.b4n1:b4n1-regex` | add the Maven dependency |
| **Go** | Go 1.21+ | `b4n1-regex/sdks/go` | `go get github.com/B4N1-com/b4n1-regex/sdks/go` |

---

## 🚀 Avvio rapido

```bash
b4n1-regex '[0-9]+' --text 'abc123'
b4n1-regex '[0-9]+' --text 'abc123def45' --find
b4n1-regex '[0-9]+' --text 'abc123def45' --all
```

```python
from b4n1regex import RegexClient
client = RegexClient()
print(client.is_match("[0-9]+", "abc123"))
print(client.find("[0-9]+", "abc123def45"))
```

---

## 🛡️ Cosa fa

- Un NFA di Thompson fa avanzare tutte le alternative insieme: il costo è stati × lunghezza, mai esponenziale. Un limite di passi ferma un pattern patologico con un errore tipizzato.

---

## 🖥 Piattaforme supportate

| Platform | Architectures |
|----------|---------------|
| **Linux** | x86_64, arm64, x86 |
| **macOS** | x86_64, arm64 |
| **Windows** | x86_64, x86 |

---

## 📚 Documentazione

- [docs/manual.md](../docs/manual.md)

---

## 📄 Licenza

Business Source License 1.1 — [LICENSE](../LICENSE) · [EULA.txt](../EULA.txt) · [THIRD-PARTY-NOTICES.txt](../THIRD-PARTY-NOTICES.txt)
