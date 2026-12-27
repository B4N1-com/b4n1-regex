<p align="center">
  <img src="../b4n1regex_presentation.png" alt="b4n1-regex — A regular-expression engine that cannot hang." width="100%" />
</p>

<div align="center">

# ⚡ b4n1-regex

[English](../README.md) · [Español](README.es.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Italiano](README.it.md) · [Português (BR)](README.pt-BR.md) · [Русский](README.ru.md) · [العربية](README.ar.md) · [हिन्दी](README.hi.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [中文](README.zh-CN.md)

**Un motor de expresiones regulares que no se puede bloquear. Un motor precompilado, siete delgados SDK envoltorios. Sin retroceso, sin observador, sin compilaciones en tu máquina.**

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

## 📦 Instalación: 7 idiomas, 1 motor

| Registro | Idioma | Paquete | Dominio |
|----------|----------|---------|---------|
| **PyPI** | Python 3.8+ | `b4n1-regex` | `pip install b4n1-regex` |
| **NuGet** | .NET / C# | `b4n1-regex` | `dotnet add package b4n1-regex` |
| **RubyGems** | Ruby | `b4n1-regex` | `gem install b4n1-regex` |
| **Go** | Go 1.21+ | `b4n1-regex/sdks/go` | `go get github.com/B4N1-com/b4n1-regex/sdks/go` |

Cada paquete utiliza el **mismo motor** (precompilado, no se necesita compilador). Los SDK son envoltorios finos que generan el motor de su plataforma. Se descarga del GitHub lanzamiento en el primer uso y verificado contra su `SHA256SUMS`.

Aún no publicado: npm (`b4n1-regex`), Packagist (`b4n1/b4n1-regex`) y Maven Centro (`com.b4n1:b4n1-regex`). El Go El módulo aún no tiene etiqueta de versión, por lo que `go get` se resuelve en la última confirmación.

---

## 🚀 Inicio rápido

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

Los patrones no válidos salen con código `2` y un mecanografiado `urn:b4n1:error:regex-*` código; una búsqueda más allá de su presupuesto de pasos se detiene con `regex-step-budget` en lugar de colgar.

---

## 🛡️ Qué hace

- **Sin retroceso**: una NFA de Thompson avanza todas las alternativas juntas; El costo es estados × longitud del texto, nunca exponencial.
- **Presupuesto de pasos**: un patrón patológico falla rápidamente con un error escrito en lugar de quemar la CPU.
- **Compensaciones de caracteres**: `año` cuenta caracteres, no bytes, por lo que cortar por desplazamiento es seguro en texto Unicode.
- **Pequeño y autónomo**: un motor precompilado, siete contenedores delgados, cero dependencias de tiempo de ejecución.
- **Manual sin conexión**: `b4n1-regex docs` Sirve el manual completo desde el interior del motor.

---

## 🖥 Soporte de plataforma

| Plataforma | Arquitecturas |
|----------|---------------|
| **Linux** | x86_64, arm64, x86 |
| **macOS** | x86_64, arm64 |
| **Windows** | x86_64, x86 |

---

## 📚 Documentación

- [Manual](../docs/manual.md) — inicio rápido, el subconjunto de patrones, el CLI referencia, errores tipográficos y límites.
- [Ejemplos](../examples/README.md) - un ejemplo ejecutable por idioma.

---

## 📄 Licencia

Licencia de origen empresarial 1.1: consulte [LICENCIA](../LICENSE) y [EULA.TXT](../EULA.txt). Avisos de terceros en [NOTICIAS-TERCEROS.txt](../THIRD-PARTY-NOTICES.txt).
