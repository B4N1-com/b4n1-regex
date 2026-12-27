<p align="center">
  <img src="../b4n1regex_presentation.png" alt="b4n1-regex — A regular-expression engine that cannot hang." width="100%" />
</p>

<div align="center">

# ⚡ b4n1-regex

[English](../README.md) · [Español](README.es.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Italiano](README.it.md) · [Português (BR)](README.pt-BR.md) · [Русский](README.ru.md) · [العربية](README.ar.md) · [हिन्दी](README.hi.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [中文](README.zh-CN.md)

**无法挂起的正则表达式引擎。一个预编译引擎，七个精简引擎 SDK 包装纸。没有回溯，没有观察者，没有在你的机器上构建。**

[![License](https://img.shields.io/badge/license-BUSL--1.1-blue.svg)](../LICENSE)
[![PyPI](https://img.shields.io/pypi/v/b4n1-regex.svg)](https://pypi.org/project/b4n1-regex/)
[![PyPI downloads](https://img.shields.io/pypi/dm/b4n1-regex.svg)](https://pypi.org/project/b4n1-regex/)
[![Pepy downloads](https://img.shields.io/pepy/dt/b4n1-regex.svg)](https://pepy.tech/project/b4n1-regex)
[![NuGet](https://img.shields.io/nuget/v/b4n1-regex.svg)](https://www.nuget.org/packages/b4n1-regex)
[![NuGet downloads](https://img.shields.io/nuget/dt/b4n1-regex.svg)](https://www.nuget.org/packages/b4n1-regex)
[![RubyGems](https://img.shields.io/gem/v/b4n1-regex.svg)](https://rubygems.org/gems/b4n1-regex)
[![Go Reference](https://pkg.go.dev/badge/github.com/B4N1-com/b4n1-regex/sdks/go.svg)](https://pkg.go.dev/github.com/B4N1-com/b4n1-regex/sdks/go)

> **📖 完整手册 — [docs/manual.md](../docs/manual.md)**

</div>

---

## 📦 安装 — 7 种语言，1 个引擎

| 登记处 | 语言 | 包裹 | 命令 |
|----------|----------|---------|---------|
| **PyPI** | Python 3.8+ | `b4n1-regex` | `pip install b4n1-regex` |
| **NuGet** | .NET / C# | `b4n1-regex` | `dotnet add package b4n1-regex` |
| **RubyGems** | Ruby | `b4n1-regex` | `gem install b4n1-regex` |
| **Go** | Go 1.21+ | `b4n1-regex/sdks/go` | `go get github.com/B4N1-com/b4n1-regex/sdks/go` |

每个包都使用**相同的引擎**（预编译，无需编译器）。 SDK 是薄包装，为您的平台生成引擎。它是从下载的 GitHub 首次使用时发布并根据其进行验证 `SHA256SUMS`。

尚未发布： npm （`b4n1-regex`), Packagist （`b4n1/b4n1-regex`） 和 Maven 中环（`com.b4n1:b4n1-regex`）。这 Go 模块还没有版本标签，所以 `go get` 解析为最新的提交。

---

## 🚀 快速入门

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

无效模式通过代码退出 `2` 和一个打字的 `urn:b4n1:error:regex-*` 代码;超过其步骤预算的搜索停止于 `regex-step-budget` 而不是悬挂。

---

## 🛡️ 它有什么作用

- **无回溯**：Thompson NFA 一起推进每个替代方案；成本是状态×文本长度，而不是指数。
- **步骤预算**：病态模式会因键入错误而快速失败，而不是烧毁 CPU。
- **字符偏移**： `año` 计算字符而不是字节，因此按偏移量切片在 unicode 文本上是安全的。
- **小型且独立**：一个预编译引擎，七个瘦包装器，零运行时依赖性。
- **离线手册**： `b4n1-regex docs` 从发动机内部提供完整的手册。

---

## 🖥 平台支持

| 平台 | 架构 |
|----------|---------------|
| **Linux** | x86_64、arm64、x86 |
| **macOS** | x86_64、arm64 |
| **Windows** | x86_64, x86 |

---

## 📚 文档

- [手动的](../docs/manual.md) — 快速启动、模式子集、 CLI 参考、输入错误和限制。
- [例子](../examples/README.md) — 每种语言的可运行示例。

---

## 📄 许可证

商业源许可证 1.1 — 请参阅 [许可证](../LICENSE) 和 [EULA。TXT](../EULA.txt)。 [THIRD-PARTY-NOTICES.txt 中的第三方通知](../THIRD-PARTY-NOTICES.txt)。
