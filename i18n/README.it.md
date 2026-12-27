<p align="center">
  <img src="../b4n1regex_presentation.png" alt="b4n1-regex — A regular-expression engine that cannot hang." width="100%" />
</p>

<div align="center">

# ⚡ b4n1-regex

[English](../README.md) · [Español](README.es.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Italiano](README.it.md) · [Português (BR)](README.pt-BR.md) · [Русский](README.ru.md) · [العربية](README.ar.md) · [हिन्दी](README.hi.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [中文](README.zh-CN.md)

**Un motore di espressioni regolari che non può bloccarsi. Un motore precompilato, sette sottili SDK involucri. Nessun backtracking, nessun osservatore, nessuna build sulla tua macchina.**

[![License](https://img.shields.io/badge/license-BUSL--1.1-blue.svg)](../LICENSE)
[![PyPI](https://img.shields.io/pypi/v/b4n1-regex.svg)](https://pypi.org/project/b4n1-regex/)
[![PyPI downloads](https://img.shields.io/pypi/dm/b4n1-regex.svg)](https://pypi.org/project/b4n1-regex/)
[![Pepy downloads](https://img.shields.io/pepy/dt/b4n1-regex.svg)](https://pepy.tech/project/b4n1-regex)
[![NuGet](https://img.shields.io/nuget/v/b4n1-regex.svg)](https://www.nuget.org/packages/b4n1-regex)
[![NuGet downloads](https://img.shields.io/nuget/dt/b4n1-regex.svg)](https://www.nuget.org/packages/b4n1-regex)
[![RubyGems](https://img.shields.io/gem/v/b4n1-regex.svg)](https://rubygems.org/gems/b4n1-regex)
[![Go Reference](https://pkg.go.dev/badge/github.com/B4N1-com/b4n1-regex/sdks/go.svg)](https://pkg.go.dev/github.com/B4N1-com/b4n1-regex/sdks/go)

> **📖 Manuale completo — [docs/manual.md](../docs/manual.md)**

</div>

---

## 📦 Installazione: 7 lingue, 1 motore

| Registro | Lingua | Pacchetto | Comando |
|----------|----------|---------|---------|
| **PyPI** | Python 3.8+ | `b4n1-regex` | `pip install b4n1-regex` |
| **NuGet** | .NET / C# | `b4n1-regex` | `dotnet add package b4n1-regex` |
| **RubyGems** | Ruby | `b4n1-regex` | `gem install b4n1-regex` |
| **Go** | Go 1.21+ | `b4n1-regex/sdks/go` | `go get github.com/B4N1-com/b4n1-regex/sdks/go` |

Ogni pacchetto utilizza lo **stesso motore** (precompilato, non è necessario alcun compilatore). Gli SDK sono wrapper sottili che generano il motore per la tua piattaforma. Viene scaricato da GitHub rilasciato al primo utilizzo e verificato rispetto al suo `SHA256SUMS`.

Non ancora pubblicato: npm (`b4n1-regex`), Packagist (`b4n1/b4n1-regex`) E Maven Centrale (`com.b4n1:b4n1-regex`). IL Go module non ha ancora il tag di versione, quindi `go get` si risolve nell'ultimo commit.

---

## 🚀Avvio rapido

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

I modelli non validi escono con il codice `2` e un digitato `urn:b4n1:error:regex-*` codice; una ricerca oltre il budget si ferma con `regex-step-budget` invece di impiccarsi.

---

## 🛡️ Cosa fa

- **No backtracking**: un Thompson NFA avanza tutte le alternative insieme; il costo è in stati × lunghezza del testo, mai esponenziale.
- **Step budget**: un modello patologico fallisce velocemente con un errore digitato invece di bruciare la CPU.
- **Offset caratteri**: `año` conta i caratteri, non i byte, quindi la suddivisione in base all'offset è sicura sul testo Unicode.
- **Piccolo e autonomo**: un motore precompilato, sette wrapper sottili, zero dipendenze di runtime.
- **Manuale offline**: `b4n1-regex docs` serve il manuale completo dall'interno del motore.

---

## 🖥 Supporto piattaforma

| Piattaforma | Architetture |
|----------|---------------|
| **Linux** | x86_64, arm64, x86 |
| **macOS** | x86_64, arm64 |
| **Windows** | x86_64, x86 |

---

## 📚 Documentazione

- [Manuale](../docs/manual.md) - avvio rapido, il sottoinsieme del modello, il CLI riferimento, errori di battitura e limiti.
- [Esempi](../examples/README.md) — un esempio eseguibile per lingua.

---

## 📄 Licenza

Licenza Business Source 1.1: vedere [LICENZA](../LICENSE) E [EULA.TXT](../EULA.txt). Avvisi di terze parti in [THIRD-PARTY-NOTICES.txt](../THIRD-PARTY-NOTICES.txt).
