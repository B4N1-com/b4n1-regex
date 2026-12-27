<p align="center">
  <img src="../b4n1regex_presentation.png" alt="b4n1-regex — A regular-expression engine that cannot hang." width="100%" />
</p>

<div align="center">

# ⚡ b4n1-regex

[English](../README.md) · [Español](README.es.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Italiano](README.it.md) · [Português (BR)](README.pt-BR.md) · [Русский](README.ru.md) · [العربية](README.ar.md) · [हिन्दी](README.hi.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [中文](README.zh-CN.md)

**정지할 수 없는 정규식 엔진입니다. 사전 컴파일된 엔진 1개, 씬 엔진 7개 SDK 래퍼. 역추적도, 감시자도, 머신에 빌드도 없습니다.**

[![License](https://img.shields.io/badge/license-BUSL--1.1-blue.svg)](../LICENSE)
[![PyPI](https://img.shields.io/pypi/v/b4n1-regex.svg)](https://pypi.org/project/b4n1-regex/)
[![PyPI downloads](https://img.shields.io/pypi/dm/b4n1-regex.svg)](https://pypi.org/project/b4n1-regex/)
[![Pepy downloads](https://img.shields.io/pepy/dt/b4n1-regex.svg)](https://pepy.tech/project/b4n1-regex)
[![NuGet](https://img.shields.io/nuget/v/b4n1-regex.svg)](https://www.nuget.org/packages/b4n1-regex)
[![NuGet downloads](https://img.shields.io/nuget/dt/b4n1-regex.svg)](https://www.nuget.org/packages/b4n1-regex)
[![RubyGems](https://img.shields.io/gem/v/b4n1-regex.svg)](https://rubygems.org/gems/b4n1-regex)
[![Go Reference](https://pkg.go.dev/badge/github.com/B4N1-com/b4n1-regex/sdks/go.svg)](https://pkg.go.dev/github.com/B4N1-com/b4n1-regex/sdks/go)

> **📖 전체 매뉴얼 — [docs/manual.md](../docs/manual.md)**

</div>

---

## 📦 설치 — 7개 언어, 1개 엔진

| 기재 | 언어 | 패키지 | 명령 |
|----------|----------|---------|---------|
| **PyPI** | Python 3.8+ | `b4n1-regex` | `pip install b4n1-regex` |
| **NuGet** | .NET / C# | `b4n1-regex` | `dotnet add package b4n1-regex` |
| **RubyGems** | Ruby | `b4n1-regex` | `gem install b4n1-regex` |
| **Go** | Go 1.21+ | `b4n1-regex/sdks/go` | `go get github.com/B4N1-com/b4n1-regex/sdks/go` |

모든 패키지는 **동일한 엔진**(미리 컴파일되어 있으며 컴파일러가 필요하지 않음)을 사용합니다. SDK는 플랫폼용 엔진을 생성하는 씬 래퍼입니다. 에서 다운로드됩니다. GitHub 처음 사용할 때 릴리스되고 그에 대해 검증되었습니다. `SHA256SUMS`.

아직 게시되지 않음: npm (`b4n1-regex`), Packagist (`b4n1/b4n1-regex`) 그리고 Maven 중앙(`com.b4n1:b4n1-regex`). 그만큼 Go 모듈에는 아직 버전 태그가 없으므로 `go get` 최신 커밋으로 확인됩니다.

---

## 🚀 빠른 시작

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

잘못된 패턴이 코드와 함께 종료됩니다. `2` 그리고 입력된 `urn:b4n1:error:regex-*` 암호; 단계 예산을 초과하는 검색은 다음과 같이 중지됩니다. `regex-step-budget` 교수형 대신.

---

## 🛡️ 기능

- **역추적 없음**: Thompson NFA는 모든 대안을 함께 발전시킵니다. 비용은 상태 × 텍스트 길이이며 결코 지수적이지 않습니다.
- **단계 예산**: CPU를 소모하는 대신 입력된 오류로 인해 병리학적 패턴이 빠르게 실패합니다.
- **문자 오프셋**: `año` 바이트가 아닌 문자를 계산하므로 유니코드 텍스트에서는 오프셋을 기준으로 슬라이싱하는 것이 안전합니다.
- **소형 ​​및 독립형**: 사전 컴파일된 엔진 1개, 씬 래퍼 7개, 런타임 종속성 없음.
- **오프라인 매뉴얼**: `b4n1-regex docs` 엔진 내부에서 전체 매뉴얼을 제공합니다.

---

## 🖥 플랫폼 지원

| 플랫폼 | 아키텍처 |
|----------|---------------|
| **Linux** | x86_64, arm64, x86 |
| **macOS** | x86_64, arm64 |
| **Windows** | x86_64, x86 |

---

## 📚 문서

- [수동](../docs/manual.md) — 빠른 시작, 패턴 하위 집합, CLI 참조, 입력된 오류 및 제한 사항.
- [예시](../examples/README.md) — 언어별로 실행 가능한 예제입니다.

---

## 📄 라이선스

비즈니스 소스 라이선스 1.1 - [LICENSE] 참조](../LICENSE) 그리고 [EULA.txt](../EULA.txt). [THIRD-PARTY-NOTICES.txt의 제3자 고지사항](../THIRD-PARTY-NOTICES.txt).
