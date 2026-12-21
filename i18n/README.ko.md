<p align="center">
  <img src="../b4n1regex_presentation.png" alt="b4n1-regex — 멈추게 할 수 없는 정규식 엔진." width="100%" />
</p>

<div align="center">

# ⚡ b4n1-regex

[English](../README.md) · [Español](README.es.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Italiano](README.it.md) · [Português (BR)](README.pt-BR.md) · [Русский](README.ru.md) · [العربية](README.ar.md) · [हिन्दी](README.hi.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [中文](README.zh-CN.md)

**멈추게 할 수 없는 정규식 엔진. 미리 빌드된 엔진 하나와 얇은 SDK 래퍼 일곱 개. 백트래킹 없음, 감시 프로세스 없음, 사용자 기기에서의 빌드 없음.**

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

> **📖 전체 매뉴얼 — [docs/manual.md](../docs/manual.md)**

</div>

---

## 📦 설치

일곱 패키지는 같은 엔진을 사용하며 첫 사용 시 SHA-256 검증과 함께 해당 플랫폼의 실행 파일을 내려받습니다.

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

## 🚀 빠른 시작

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

## 🛡️ 기능

- Thompson NFA는 모든 대안을 함께 진행하므로 비용은 상태 수 × 텍스트 길이이며 지수적이지 않습니다. 단계 예산은 병리적 패턴을 타입 오류로 중단합니다.

---

## 🖥 지원 플랫폼

| Platform | Architectures |
|----------|---------------|
| **Linux** | x86_64, arm64, x86 |
| **macOS** | x86_64, arm64 |
| **Windows** | x86_64, x86 |

---

## 📚 문서

- [docs/manual.md](../docs/manual.md)

---

## 📄 라이선스

Business Source License 1.1 — [LICENSE](../LICENSE) · [EULA.txt](../EULA.txt) · [THIRD-PARTY-NOTICES.txt](../THIRD-PARTY-NOTICES.txt)
