<p align="center">
  <img src="../b4n1regex_presentation.png" alt="b4n1-regex — A regular-expression engine that cannot hang." width="100%" />
</p>

<div align="center">

# ⚡ b4n1-regex

[English](../README.md) · [Español](README.es.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Italiano](README.it.md) · [Português (BR)](README.pt-BR.md) · [Русский](README.ru.md) · [العربية](README.ar.md) · [हिन्दी](README.hi.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [中文](README.zh-CN.md)

** ハングできない正規表現エンジン。 1 つのプリコンパイル済みエンジン、7 つのシン SDK ラッパー。バックトラッキング、ウォッチャー、マシン上でのビルドはありません。**

[![License](https://img.shields.io/badge/license-BUSL--1.1-blue.svg)](../LICENSE)
[![PyPI](https://img.shields.io/pypi/v/b4n1-regex.svg)](https://pypi.org/project/b4n1-regex/)
[![PyPI downloads](https://img.shields.io/pypi/dm/b4n1-regex.svg)](https://pypi.org/project/b4n1-regex/)
[![Pepy downloads](https://img.shields.io/pepy/dt/b4n1-regex.svg)](https://pepy.tech/project/b4n1-regex)
[![NuGet](https://img.shields.io/nuget/v/b4n1-regex.svg)](https://www.nuget.org/packages/b4n1-regex)
[![NuGet downloads](https://img.shields.io/nuget/dt/b4n1-regex.svg)](https://www.nuget.org/packages/b4n1-regex)
[![RubyGems](https://img.shields.io/gem/v/b4n1-regex.svg)](https://rubygems.org/gems/b4n1-regex)
[![Go Reference](https://pkg.go.dev/badge/github.com/B4N1-com/b4n1-regex/sdks/go.svg)](https://pkg.go.dev/github.com/B4N1-com/b4n1-regex/sdks/go)

> **📖 完全なマニュアル — [docs/manual.md]](../docs/manual.md)**

</div>

---

## 📦 インストール — 7 言語、1 エンジン

| レジストリ | 言語 | パッケージ | 指示 |
|----------|----------|---------|---------|
| **PyPI** | Python 3.8+ | `b4n1-regex` | `pip install b4n1-regex` |
| **NuGet** | .NET / C# | `b4n1-regex` | `dotnet add package b4n1-regex` |
| **RubyGems** | Ruby | `b4n1-regex` | `gem install b4n1-regex` |
| **Go** | Go 1.21+ | `b4n1-regex/sdks/go` | `go get github.com/B4N1-com/b4n1-regex/sdks/go` |

すべてのパッケージは **同じエンジン** を使用します (プリコンパイル済み、コンパイラーは必要ありません)。 SDK は、プラットフォームのエンジンを生成する薄いラッパーです。からダウンロードされます。 GitHub 最初の使用時にリリースされ、その `SHA256SUMS`。

まだ公開されていません: npm (`b4n1-regex`）、 Packagist (`b4n1/b4n1-regex`） そして Maven 中央 (`com.b4n1:b4n1-regex`）。の Go モジュールにはまだバージョンタグがないため、 `go get` 最新のコミットに解決されます。

---

## 🚀 クイックスタート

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

無効なパターンはコードとともに終了します `2` そしてタイプされた `urn:b4n1:error:regex-*` コード;ステップバジェットを超えた検索は次で停止します `regex-step-budget` ぶら下げる代わりに。

---

## 🛡️ 何をするのか

- **後戻りなし**: トンプソン NFA はあらゆる選択肢を一緒に進めます。コストは状態 × テキストの長さであり、決して指数関数的ではありません。
- **ステップバジェット**: 異常なパターンは、CPU を消費する代わりに、入力エラーですぐに失敗します。
- **文字オフセット**: `año` バイトではなく文字をカウントするため、Unicode テキストではオフセットによるスライスが安全です。
- **小規模で自己完結型**: 1 つのプリコンパイル済みエンジン、7 つのシン ラッパー、ランタイム依存関係なし。
- **オフラインマニュアル**: `b4n1-regex docs` エンジン内部から完全なマニュアルを提供します。

---

## 🖥 プラットフォームのサポート

| プラットフォーム | アーキテクチャ |
|----------|---------------|
| **Linux** | x86_64、arm64、x86 |
| **macOS** | x86_64、arm64 |
| **Windows** | x86_64、x86 |

---

## 📚 ドキュメント

- [マニュアル]](../docs/manual.md) — クイック スタート、パターン サブセット、 CLI 参照、入力エラーおよび制限。
- [例](../examples/README.md) — 言語ごとに実行可能なサンプル。

---

## 📄ライセンス

ビジネス ソース ライセンス 1.1 — [ライセンス] を参照](../LICENSE) そして [EULA。TXT](../EULA.txt)。 [THIRD-PARTY-NOTICES.txt] のサードパーティ通知](../THIRD-PARTY-NOTICES.txt)。
