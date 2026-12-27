<p align="center">
  <img src="../b4n1regex_presentation.png" alt="b4n1-regex — A regular-expression engine that cannot hang." width="100%" />
</p>

<div align="center">

# ⚡ b4n1-regex

[English](../README.md) · [Español](README.es.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Italiano](README.it.md) · [Português (BR)](README.pt-BR.md) · [Русский](README.ru.md) · [العربية](README.ar.md) · [हिन्दी](README.hi.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [中文](README.zh-CN.md)

**Um mecanismo de expressão regular que não pode travar. Um mecanismo pré-compilado, sete thin SDK invólucros. Sem retrocesso, sem observador, sem construções em sua máquina.**

[![License](https://img.shields.io/badge/license-BUSL--1.1-blue.svg)](../LICENSE)
[![PyPI](https://img.shields.io/pypi/v/b4n1-regex.svg)](https://pypi.org/project/b4n1-regex/)
[![PyPI downloads](https://img.shields.io/pypi/dm/b4n1-regex.svg)](https://pypi.org/project/b4n1-regex/)
[![Pepy downloads](https://img.shields.io/pepy/dt/b4n1-regex.svg)](https://pepy.tech/project/b4n1-regex)
[![NuGet](https://img.shields.io/nuget/v/b4n1-regex.svg)](https://www.nuget.org/packages/b4n1-regex)
[![NuGet downloads](https://img.shields.io/nuget/dt/b4n1-regex.svg)](https://www.nuget.org/packages/b4n1-regex)
[![RubyGems](https://img.shields.io/gem/v/b4n1-regex.svg)](https://rubygems.org/gems/b4n1-regex)
[![Go Reference](https://pkg.go.dev/badge/github.com/B4N1-com/b4n1-regex/sdks/go.svg)](https://pkg.go.dev/github.com/B4N1-com/b4n1-regex/sdks/go)

> **📖 Manual completo — [docs/manual.md](../docs/manual.md)**

</div>

---

## 📦 Instalação — 7 idiomas, 1 mecanismo

| Registro | Linguagem | Pacote | Comando |
|----------|----------|---------|---------|
| **PyPI** | Python 3.8+ | `b4n1-regex` | `pip install b4n1-regex` |
| **NuGet** | .NET / C# | `b4n1-regex` | `dotnet add package b4n1-regex` |
| **RubyGems** | Ruby | `b4n1-regex` | `gem install b4n1-regex` |
| **Go** | Go 1.21+ | `b4n1-regex/sdks/go` | `go get github.com/B4N1-com/b4n1-regex/sdks/go` |

Cada pacote usa o **mesmo mecanismo** (pré-compilado, sem necessidade de compilador). Os SDKs são wrappers finos que geram o mecanismo para sua plataforma. Ele é baixado do GitHub liberação no primeiro uso e verificado em relação ao seu `SHA256SUMS`.

Ainda não publicado: npm (`b4n1-regex`), Packagist (`b4n1/b4n1-regex`) e Maven Central (`com.b4n1:b4n1-regex`). O Go módulo ainda não tem tag de versão, então `go get` resolve para o commit mais recente.

---

## 🚀 Início rápido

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

Padrões inválidos saem com código `2` e um digitado `urn:b4n1:error:regex-*` código; uma pesquisa além da etapa do orçamento termina com `regex-step-budget` em vez de pendurar.

---

## 🛡️ O que faz

- **Sem retrocesso**: um Thompson NFA avança todas as alternativas juntos; o custo é estados × comprimento do texto, nunca exponencial.
- **Orçamento de etapas**: um padrão patológico falha rapidamente com um erro de digitação em vez de queimar CPU.
- **Deslocamentos de caracteres**: `año` conta caracteres, não bytes, portanto, dividir por deslocamento é seguro em texto unicode.
- **Pequeno e independente**: um mecanismo pré-compilado, sete wrappers finos, zero dependências de tempo de execução.
- **Manual off-line**: `b4n1-regex docs` serve o manual completo de dentro do motor.

---

## 🖥 Suporte de plataforma

| Plataforma | Arquiteturas |
|----------|---------------|
| **Linux** | x86_64, arm64, x86 |
| **macOS** | x86_64, arm64 |
| **Windows** | x86_64, x86 |

---

## 📚 Documentação

- [Manual](../docs/manual.md) — início rápido, o subconjunto de padrões, o CLI referência, erros de digitação e limites.
- [Exemplos](../examples/README.md) — um exemplo executável por idioma.

---

## 📄 Licença

Licença de fonte comercial 1.1 — consulte [LICENÇA](../LICENSE) e [EULA.TXT](../EULA.txt). Avisos de terceiros em [THIRD-PARTY-NOTICES.txt](../THIRD-PARTY-NOTICES.txt).
