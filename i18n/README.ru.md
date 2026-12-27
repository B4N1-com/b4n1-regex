<p align="center">
  <img src="../b4n1regex_presentation.png" alt="b4n1-regex — A regular-expression engine that cannot hang." width="100%" />
</p>

<div align="center">

# ⚡ b4n1-regex

[English](../README.md) · [Español](README.es.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Italiano](README.it.md) · [Português (BR)](README.pt-BR.md) · [Русский](README.ru.md) · [العربية](README.ar.md) · [हिन्दी](README.hi.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [中文](README.zh-CN.md)

**Обработчик регулярных выражений, который не может зависать. Один предварительно скомпилированный движок, семь тонких SDK обертки. Никаких возвратов, никаких наблюдателей и никаких сборок на вашей машине.**

[![License](https://img.shields.io/badge/license-BUSL--1.1-blue.svg)](../LICENSE)
[![PyPI](https://img.shields.io/pypi/v/b4n1-regex.svg)](https://pypi.org/project/b4n1-regex/)
[![PyPI downloads](https://img.shields.io/pypi/dm/b4n1-regex.svg)](https://pypi.org/project/b4n1-regex/)
[![Pepy downloads](https://img.shields.io/pepy/dt/b4n1-regex.svg)](https://pepy.tech/project/b4n1-regex)
[![NuGet](https://img.shields.io/nuget/v/b4n1-regex.svg)](https://www.nuget.org/packages/b4n1-regex)
[![NuGet downloads](https://img.shields.io/nuget/dt/b4n1-regex.svg)](https://www.nuget.org/packages/b4n1-regex)
[![RubyGems](https://img.shields.io/gem/v/b4n1-regex.svg)](https://rubygems.org/gems/b4n1-regex)
[![Go Reference](https://pkg.go.dev/badge/github.com/B4N1-com/b4n1-regex/sdks/go.svg)](https://pkg.go.dev/github.com/B4N1-com/b4n1-regex/sdks/go)

> **📖 Полное руководство — [docs/manual.md](../docs/manual.md)**

</div>

---

## 📦 Установка — 7 языков, 1 движок

| Реестр | Язык | Упаковка | Команда |
|----------|----------|---------|---------|
| **PyPI** | Python 3.8+ | `b4n1-regex` | `pip install b4n1-regex` |
| **NuGet** | .NET / C# | `b4n1-regex` | `dotnet add package b4n1-regex` |
| **RubyGems** | Ruby | `b4n1-regex` | `gem install b4n1-regex` |
| **Go** | Go 1.21+ | `b4n1-regex/sdks/go` | `go get github.com/B4N1-com/b4n1-regex/sdks/go` |

Каждый пакет использует **один и тот же движок** (предварительно скомпилированный, компилятор не требуется). SDK — это тонкие оболочки, которые создают движок для вашей платформы. Он загружается с GitHub выпущен при первом использовании и проверен на соответствие `SHA256SUMS`.

Еще не опубликовано: npm (`b4n1-regex`), Packagist (`b4n1/b4n1-regex`) и Maven Центральный (`com.b4n1:b4n1-regex`). Go у модуля еще нет тега версии, поэтому `go get` разрешается до последнего коммита.

---

## 🚀 Быстрый старт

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

Неверные шаблоны выходят с кодом `2` и напечатанный `urn:b4n1:error:regex-*` код; бюджет поиска, превышающий его шаг, останавливается на `regex-step-budget` вместо того, чтобы висеть.

---

## 🛡️ Что он делает

- **Никакого отступления**: NFA Thompson одновременно продвигает все альтернативы; Стоимость равна количеству состояний × длина текста, а не экспоненциальной.
- **Шаговый бюджет**: патологический шаблон быстро выходит из строя с типизированной ошибкой вместо сжигания ЦП.
- **Смещение символов**: `año` подсчитывает символы, а не байты, поэтому нарезка по смещению безопасна для текста в Юникоде.
- **Маленький и автономный**: один предварительно скомпилированный движок, семь тонких оболочек, отсутствие зависимостей во время выполнения.
- **Офлайн-руководство**: `b4n1-regex docs` обслуживает полное руководство изнутри двигателя.

---

## 🖥 Поддержка платформы

| Платформа | Архитектуры |
|----------|---------------|
| **Linux** | x86_64, arm64, x86 |
| **macOS** | x86_64, arm64 |
| **Windows** | х86_64, х86 |

---

## 📚 Документация

- [Руководство](../docs/manual.md) — быстрый старт, подмножество шаблонов, CLI ссылки, типизированные ошибки и ограничения.
- [Примеры](../examples/README.md) — работоспособный пример для каждого языка.

---

## 📄 Лицензия

Лицензия Business Source 1.1 — см. [ЛИЦЕНЗИЯ](../LICENSE) и [EULA.текст](../EULA.txt). Уведомления третьих сторон в [THIRD-PARTY-NOTICES.txt]](../THIRD-PARTY-NOTICES.txt).
