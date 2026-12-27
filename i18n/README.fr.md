<p align="center">
  <img src="../b4n1regex_presentation.png" alt="b4n1-regex — A regular-expression engine that cannot hang." width="100%" />
</p>

<div align="center">

# ⚡ b4n1-regex

[English](../README.md) · [Español](README.es.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Italiano](README.it.md) · [Português (BR)](README.pt-BR.md) · [Русский](README.ru.md) · [العربية](README.ar.md) · [हिन्दी](README.hi.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [中文](README.zh-CN.md)

**Un moteur d'expression régulière qui ne peut pas se bloquer. Un moteur précompilé, sept minces SDK emballages. Pas de retour en arrière, pas de surveillance, pas de build sur votre machine.**

[![License](https://img.shields.io/badge/license-BUSL--1.1-blue.svg)](../LICENSE)
[![PyPI](https://img.shields.io/pypi/v/b4n1-regex.svg)](https://pypi.org/project/b4n1-regex/)
[![PyPI downloads](https://img.shields.io/pypi/dm/b4n1-regex.svg)](https://pypi.org/project/b4n1-regex/)
[![Pepy downloads](https://img.shields.io/pepy/dt/b4n1-regex.svg)](https://pepy.tech/project/b4n1-regex)
[![NuGet](https://img.shields.io/nuget/v/b4n1-regex.svg)](https://www.nuget.org/packages/b4n1-regex)
[![NuGet downloads](https://img.shields.io/nuget/dt/b4n1-regex.svg)](https://www.nuget.org/packages/b4n1-regex)
[![RubyGems](https://img.shields.io/gem/v/b4n1-regex.svg)](https://rubygems.org/gems/b4n1-regex)
[![Go Reference](https://pkg.go.dev/badge/github.com/B4N1-com/b4n1-regex/sdks/go.svg)](https://pkg.go.dev/github.com/B4N1-com/b4n1-regex/sdks/go)

> **📖 Manuel complet — [docs/manual.md](../docs/manual.md)**

</div>

---

## 📦 Installation — 7 langues, 1 moteur

| Enregistrement | Langue | Emballer | Commande |
|----------|----------|---------|---------|
| **PyPI** | Python 3.8+ | `b4n1-regex` | `pip install b4n1-regex` |
| **NuGet** | .NET / C# | `b4n1-regex` | `dotnet add package b4n1-regex` |
| **RubyGems** | Ruby | `b4n1-regex` | `gem install b4n1-regex` |
| **Go** | Go 1.21+ | `b4n1-regex/sdks/go` | `go get github.com/B4N1-com/b4n1-regex/sdks/go` |

Chaque package utilise le **même moteur** (précompilé, aucun compilateur requis). Les SDK sont des wrappers minces qui génèrent le moteur de votre plate-forme. Il est téléchargé à partir du GitHub libération lors de la première utilisation et vérifié par rapport à son `SHA256SUMS`.

Pas encore publié : npm (`b4n1-regex`), Packagist (`b4n1/b4n1-regex`) et Maven Centrale (`com.b4n1:b4n1-regex`). Le Go le module n'a pas encore de balise de version, donc `go get` se résout au dernier commit.

---

## 🚀 Démarrage rapide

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

Les modèles non valides se terminent avec le code `2` et un tapé `urn:b4n1:error:regex-*` code; une recherche au-delà de son budget de pas s'arrête avec `regex-step-budget` au lieu de pendre.

---

## 🛡️ Ce que ça fait

- **Pas de retour en arrière** : une NFA Thompson fait progresser toutes les alternatives ensemble ; le coût est égal aux états × longueur du texte, jamais exponentiel.
- **Budget d'étape** : un modèle pathologique échoue rapidement avec une erreur de frappe au lieu de brûler le CPU.
- **Décalages de caractères** : `año` compte les caractères, pas les octets, donc le découpage par décalage est sûr sur le texte Unicode.
- **Petit et autonome** : un moteur précompilé, sept wrappers fins, aucune dépendance d'exécution.
- **Manuel hors ligne** : `b4n1-regex docs` sert le manuel complet depuis l’intérieur du moteur.

---

## 🖥 Prise en charge de la plateforme

| Plate-forme | Architectures |
|----------|---------------|
| **Linux** | x86_64, bras64, x86 |
| **macOS** | x86_64, bras64 |
| **Windows** | x86_64, x86 |

---

## 📚Documentations

- [Manuel](../docs/manual.md) — démarrage rapide, le sous-ensemble de motifs, le CLI référence, erreurs de frappe et limites.
- [Exemples](../examples/README.md) — un exemple exécutable par langue.

---

## 📄 Licence

Licence Business Source 1.1 — voir [LICENCE](../LICENSE) et [EULA.SMS](../EULA.txt). Avis de tiers dans [THIRD-PARTY-NOTICES.txt](../THIRD-PARTY-NOTICES.txt).
