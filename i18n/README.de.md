<p align="center">
  <img src="../b4n1regex_presentation.png" alt="b4n1-regex — A regular-expression engine that cannot hang." width="100%" />
</p>

<div align="center">

# ⚡ b4n1-regex

[English](../README.md) · [Español](README.es.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Italiano](README.it.md) · [Português (BR)](README.pt-BR.md) · [Русский](README.ru.md) · [العربية](README.ar.md) · [हिन्दी](README.hi.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [中文](README.zh-CN.md)

**Eine Engine für reguläre Ausdrücke, die nicht hängen bleiben kann. Eine vorkompilierte Engine, sieben Thin SDK Wrapper. Kein Zurückverfolgen, kein Beobachter, keine Builds auf Ihrem Computer.**

[![License](https://img.shields.io/badge/license-BUSL--1.1-blue.svg)](../LICENSE)
[![PyPI](https://img.shields.io/pypi/v/b4n1-regex.svg)](https://pypi.org/project/b4n1-regex/)
[![PyPI downloads](https://img.shields.io/pypi/dm/b4n1-regex.svg)](https://pypi.org/project/b4n1-regex/)
[![Pepy downloads](https://img.shields.io/pepy/dt/b4n1-regex.svg)](https://pepy.tech/project/b4n1-regex)
[![NuGet](https://img.shields.io/nuget/v/b4n1-regex.svg)](https://www.nuget.org/packages/b4n1-regex)
[![NuGet downloads](https://img.shields.io/nuget/dt/b4n1-regex.svg)](https://www.nuget.org/packages/b4n1-regex)
[![RubyGems](https://img.shields.io/gem/v/b4n1-regex.svg)](https://rubygems.org/gems/b4n1-regex)
[![Go Reference](https://pkg.go.dev/badge/github.com/B4N1-com/b4n1-regex/sdks/go.svg)](https://pkg.go.dev/github.com/B4N1-com/b4n1-regex/sdks/go)

> **📖 Vollständiges Handbuch – [docs/manual.md](../docs/manual.md)**

</div>

---

## 📦 Installation – 7 Sprachen, 1 Engine

| Registrierung | Sprache | Paket | Befehl |
|----------|----------|---------|---------|
| **PyPI** | Python 3.8+ | `b4n1-regex` | `pip install b4n1-regex` |
| **NuGet** | .NET / C# | `b4n1-regex` | `dotnet add package b4n1-regex` |
| **RubyGems** | Ruby | `b4n1-regex` | `gem install b4n1-regex` |
| **Go** | Go 1.21+ | `b4n1-regex/sdks/go` | `go get github.com/B4N1-com/b4n1-regex/sdks/go` |

Jedes Paket verwendet die **gleiche Engine** (vorkompiliert, kein Compiler erforderlich). Die SDKs sind dünne Wrapper, die die Engine für Ihre Plattform erzeugen. Es wird von heruntergeladen GitHub Freigabe bei der ersten Verwendung und überprüft gegen seine `SHA256SUMS`.

Noch nicht veröffentlicht: npm (`b4n1-regex`), Packagist (`b4n1/b4n1-regex`) Und Maven Zentral (`com.b4n1:b4n1-regex`). Der Go Modul hat noch kein Versions-Tag, also `go get` wird zum neuesten Commit aufgelöst.

---

## 🚀 Schnellstart

```bash
b4n1-regex '[0-9]+' --text 'abc123'               # match, exit 0
b4n1-regex '[0-9]+' --text 'abc123def45' --find   # 3-6
b4n1-regex '[0-9]+' --text 'abc123def45' --all    # 3-6 and 9-11
b4n1-regex '(a+)+$' --text 'aaaa...b'             # linear, never hangs
```

```python
# Python
from b4n1regex import RegexClient

client = RegexClient()
print(client.is_match("[0-9]+", "abc123"))       # True
print(client.find("[0-9]+", "abc123def45"))      # (3, 6)
print(client.find_all("[0-9]+", "abc123def45"))  # [(3, 6), (9, 11)]
```

```javascript
// Node.js
const { RegexClient } = require('b4n1-regex');
const client = new RegexClient();
console.log(client.find('[0-9]+', 'abc123def45')); // [3, 6]
```

Ungültige Muster werden mit Code beendet `2` und eine getippte `urn:b4n1:error:regex-*` Code; Eine Suche, die über ihr Budget hinausgeht, hört auf `regex-step-budget` statt zu hängen.

---

## 🛡️ Was es bewirkt

- **Kein Zurückverfolgen**: Ein Thompson NFA treibt alle Alternativen gemeinsam voran; Die Kosten sind Zustände × Textlänge, niemals exponentiell.
- **Schrittbudget**: Ein pathologisches Muster schlägt schnell mit einem Tippfehler fehl, anstatt die CPU zu belasten.
- **Zeichenversätze**: `año` zählt Zeichen, nicht Bytes, daher ist das Aufteilen nach Offset bei Unicode-Text sicher.
- **Klein und eigenständig**: eine vorkompilierte Engine, sieben Thin Wrapper, keine Laufzeitabhängigkeiten.
- **Offline-Handbuch**: `b4n1-regex docs` Bietet das vollständige Handbuch aus dem Inneren des Motors.

---

## 🖥 Plattformunterstützung

| Plattform | Architekturen |
|----------|---------------|
| **Linux** | x86_64, arm64, x86 |
| **macOS** | x86_64, arm64 |
| **Windows** | x86_64, x86 |

---

## 📚 Dokumentation

- [Handbuch](../docs/manual.md) – Schnellstart, die Musterteilmenge, die CLI Referenz, Tippfehler und Grenzen.
- [Beispiele](../examples/README.md) – ein ausführbares Beispiel pro Sprache.

---

## 📄 Lizenz

Business Source-Lizenz 1.1 – siehe [LIZENZ](../LICENSE) Und [EULA.txt](../EULA.txt). Hinweise Dritter in [THIRD-PARTY-NOTICES.txt](../THIRD-PARTY-NOTICES.txt).
