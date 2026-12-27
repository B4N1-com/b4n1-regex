<p align="center">
  <img src="../b4n1regex_presentation.png" alt="b4n1-regex — A regular-expression engine that cannot hang." width="100%" />
</p>

<div align="center">

# ⚡ b4n1-regex

[English](../README.md) · [Español](README.es.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Italiano](README.it.md) · [Português (BR)](README.pt-BR.md) · [Русский](README.ru.md) · [العربية](README.ar.md) · [हिन्दी](README.hi.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [中文](README.zh-CN.md)

**محرك تعبير عادي لا يمكن أن يتعطل. محرك واحد مُجمَّع مسبقًا، سبعة محركات رفيعة SDK مغلفة. لا يوجد تراجع أو مراقب أو بناء على جهازك.**

[![License](https://img.shields.io/badge/license-BUSL--1.1-blue.svg)](../LICENSE)
[![PyPI](https://img.shields.io/pypi/v/b4n1-regex.svg)](https://pypi.org/project/b4n1-regex/)
[![PyPI downloads](https://img.shields.io/pypi/dm/b4n1-regex.svg)](https://pypi.org/project/b4n1-regex/)
[![Pepy downloads](https://img.shields.io/pepy/dt/b4n1-regex.svg)](https://pepy.tech/project/b4n1-regex)
[![NuGet](https://img.shields.io/nuget/v/b4n1-regex.svg)](https://www.nuget.org/packages/b4n1-regex)
[![NuGet downloads](https://img.shields.io/nuget/dt/b4n1-regex.svg)](https://www.nuget.org/packages/b4n1-regex)
[![RubyGems](https://img.shields.io/gem/v/b4n1-regex.svg)](https://rubygems.org/gems/b4n1-regex)
[![Go Reference](https://pkg.go.dev/badge/github.com/B4N1-com/b4n1-regex/sdks/go.svg)](https://pkg.go.dev/github.com/B4N1-com/b4n1-regex/sdks/go)

> **📖 الدليل الكامل — [docs/manual.md](../docs/manual.md)**

</div>

---

## 📦 التثبيت — 7 لغات، محرك واحد

| التسجيل | لغة | طَرد | يأمر |
|----------|----------|---------|---------|
| **PyPI** | Python 3.8+ | `b4n1-regex` | `pip install b4n1-regex` |
| **NuGet** | .NET / C# | `b4n1-regex` | `dotnet add package b4n1-regex` |
| **RubyGems** | Ruby | `b4n1-regex` | `gem install b4n1-regex` |
| **Go** | Go 1.21+ | `b4n1-regex/sdks/go` | `go get github.com/B4N1-com/b4n1-regex/sdks/go` |

تستخدم كل حزمة **نفس المحرك** (مترجم مسبقًا، لا حاجة إلى مترجم). إن مجموعات SDK عبارة عن أغلفة رفيعة تعمل على إنتاج المحرك لنظامك الأساسي. يتم تنزيله من GitHub الإصدار عند الاستخدام الأول والتحقق منه `SHA256SUMS`.

لم تنشر بعد: npm (`b4n1-regex`)، Packagist (`b4n1/b4n1-regex`) و Maven المركزية (`com.b4n1:b4n1-regex`). ال Go الوحدة لا تحتوي على علامة إصدار حتى الآن، لذلك `go get` يقرر الالتزام الأخير.

---

## 🚀 بداية سريعة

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

الخروج من الأنماط غير الصالحة بالكود `2` ومكتوب `urn:b4n1:error:regex-*` شفرة؛ يتوقف البحث بعد ميزانية الخطوة الخاصة به بـ `regex-step-budget` بدلا من شنقا.

---

## 🛡️ ماذا يفعل

- **عدم التراجع**: يعمل Thompson NFA على تطوير كل البدائل معًا؛ التكلفة هي الحالات × طول النص، ولا تكون أسية أبدًا.
- **ميزانية الخطوة**: يفشل النمط المرضي بسرعة بسبب خطأ كتابي بدلاً من حرق وحدة المعالجة المركزية.
- **إزاحات الأحرف**: `año` يحسب الأحرف، وليس البايتات، لذا فإن التقطيع عن طريق الإزاحة يعد آمنًا على نص Unicode.
- **صغير الحجم ومكتفي بذاته**: محرك واحد مُجمَّع مسبقًا، وسبعة أغلفة رفيعة، ولا توجد أي تبعيات لوقت التشغيل.
- **دليل غير متصل**: `b4n1-regex docs` يخدم الدليل الكامل من داخل المحرك.

---

## 🖥 دعم المنصة

| منصة | أبنية |
|----------|---------------|
| **Linux** | x86_64, الذراع64, x86 |
| **macOS** | x86_64, الذراع64 |
| **Windows** | x86_64, x86 |

---

## 📚 التوثيق

- [يدوي](../docs/manual.md) — بداية سريعة، المجموعة الفرعية للنمط، CLI المرجع والأخطاء المكتوبة والحدود.
- [أمثلة](../examples/README.md) - مثال قابل للتشغيل لكل لغة.

---

## 📄 الترخيص

ترخيص مصدر الأعمال 1.1 - راجع [الترخيص](../LICENSE) و [EULA.رسالة قصيرة](../EULA.txt). إشعارات الطرف الثالث في [THIRD-PARTY-NOTICES.txt](../THIRD-PARTY-NOTICES.txt).
