<p align="center">
  <img src="../b4n1regex_presentation.png" alt="b4n1-regex — A regular-expression engine that cannot hang." width="100%" />
</p>

<div align="center">

# ⚡ b4n1-regex

[English](../README.md) · [Español](README.es.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Italiano](README.it.md) · [Português (BR)](README.pt-BR.md) · [Русский](README.ru.md) · [العربية](README.ar.md) · [हिन्दी](README.hi.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [中文](README.zh-CN.md)

**एक रेगुलर-एक्सप्रेशन इंजन जो रुक नहीं सकता। एक पूर्व संकलित इंजन, सात पतले SDK रैपर. आपकी मशीन पर कोई पीछे हटने वाला, कोई देखने वाला, कोई निर्माण नहीं।**

[![License](https://img.shields.io/badge/license-BUSL--1.1-blue.svg)](../LICENSE)
[![PyPI](https://img.shields.io/pypi/v/b4n1-regex.svg)](https://pypi.org/project/b4n1-regex/)
[![PyPI downloads](https://img.shields.io/pypi/dm/b4n1-regex.svg)](https://pypi.org/project/b4n1-regex/)
[![Pepy downloads](https://img.shields.io/pepy/dt/b4n1-regex.svg)](https://pepy.tech/project/b4n1-regex)
[![NuGet](https://img.shields.io/nuget/v/b4n1-regex.svg)](https://www.nuget.org/packages/b4n1-regex)
[![NuGet downloads](https://img.shields.io/nuget/dt/b4n1-regex.svg)](https://www.nuget.org/packages/b4n1-regex)
[![RubyGems](https://img.shields.io/gem/v/b4n1-regex.svg)](https://rubygems.org/gems/b4n1-regex)
[![Go Reference](https://pkg.go.dev/badge/github.com/B4N1-com/b4n1-regex/sdks/go.svg)](https://pkg.go.dev/github.com/B4N1-com/b4n1-regex/sdks/go)

> **📖 पूर्ण मैनुअल - [docs/manual.md](../docs/manual.md)**

</div>

---

## 📦 इंस्टालेशन - 7 भाषाएँ, 1 इंजन

| रजिस्ट्री | भाषा | पैकेट | आज्ञा |
|----------|----------|---------|---------|
| **PyPI** | Python 3.8+ | `b4n1-regex` | `pip install b4n1-regex` |
| **NuGet** | .NET / C# | `b4n1-regex` | `dotnet add package b4n1-regex` |
| **RubyGems** | Ruby | `b4n1-regex` | `gem install b4n1-regex` |
| **Go** | Go 1.21+ | `b4n1-regex/sdks/go` | `go get github.com/B4N1-com/b4n1-regex/sdks/go` |

प्रत्येक पैकेज **समान इंजन** का उपयोग करता है (पूर्व संकलित, किसी कंपाइलर की आवश्यकता नहीं)। एसडीके पतले रैपर होते हैं जो आपके प्लेटफ़ॉर्म के लिए इंजन तैयार करते हैं। इसे से डाउनलोड किया गया है GitHub पहले उपयोग पर जारी करें और इसके विरुद्ध सत्यापित करें `SHA256SUMS`.

अभी तक प्रकाशित नहीं हुआ: npm (`b4n1-regex`), Packagist (`b4n1/b4n1-regex`) और Maven सेंट्रल (`com.b4n1:b4n1-regex`). Go मॉड्यूल में अभी तक कोई संस्करण टैग नहीं है, इसलिए `go get` नवीनतम प्रतिबद्धता का समाधान करता है।

---

## 🚀 त्वरित शुरुआत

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

अमान्य पैटर्न कोड के साथ बाहर निकलते हैं `2` और एक टाइप किया हुआ `urn:b4n1:error:regex-*` कोड; इसके चरणबद्ध बजट से परे एक खोज रुक जाती है `regex-step-budget` फाँसी देने के बजाय.

---

## 🛡️ यह क्या करता है

- **कोई पीछे नहीं हटना**: थॉम्पसन एनएफए हर विकल्प को एक साथ आगे बढ़ाता है; लागत राज्य × पाठ की लंबाई है, कभी भी घातीय नहीं।
- **स्टेप बजट**: पैथोलॉजिकल पैटर्न सीपीयू को जलाने के बजाय टाइप की गई त्रुटि के साथ तेजी से विफल हो जाता है।
- **चरित्र ऑफसेट**: `año` वर्णों की गिनती करता है, बाइट्स की नहीं, इसलिए ऑफसेट द्वारा स्लाइस करना यूनिकोड टेक्स्ट पर सुरक्षित है।
- **छोटा और स्व-निहित**: एक पूर्व संकलित इंजन, सात पतले रैपर, शून्य रनटाइम निर्भरता।
- **ऑफ़लाइन मैनुअल**: `b4n1-regex docs` इंजन के अंदर से पूरा मैनुअल परोसता है।

---

## 🖥 प्लेटफार्म समर्थन

| प्लैटफ़ॉर्म | वास्तुकला |
|----------|---------------|
| **Linux** | x86_64, आर्म64, x86 |
| **macOS** | x86_64, आर्म64 |
| **Windows** | x86_64, x86 |

---

## 📚 दस्तावेज़ीकरण

- [नियमावली](../docs/manual.md) - त्वरित शुरुआत, पैटर्न सबसेट, CLI संदर्भ, टाइप की गई त्रुटियाँ और सीमाएँ।
- [उदाहरण](../examples/README.md) - प्रति भाषा एक चलने योग्य उदाहरण।

---

## 📄लाइसेंस

बिजनेस सोर्स लाइसेंस 1.1 - देखें [लाइसेंस](../LICENSE) और [EULA।TXT](../EULA.txt). [THIRD-PARTY-NOTICES.txt में तृतीय-पक्ष नोटिस](../THIRD-PARTY-NOTICES.txt).
