# Release history — b4n1-regex

The current release is **0.1.3**. Every language package on every channel
carries the same version and downloads the prebuilt engine for its platform on
first use, so nothing is compiled on the client machine.

## 0.1.3 — 2026-12-30

- Patch bump (chmod cache-hit fix): SDK wrappers and engine version aligned to 0.1.3.

## 0.1.2 — 2026-12-26

- Engine rebuilt as a single b4n1lang binary (jewels linked) for all seven platforms.
- SDK wrappers bumped to 0.1.2.

## 0.1.1 — 2026-12-22

- Unified offline licensing: the engine accepts licences signed with Ed25519
  or ML-DSA (post-quantum) through the same key ring.
- Added `license` commands to inspect the status and verify a licence.
- Rebuilt engine binaries for all supported platforms.

## 0.1.0 — 2026-12-21

- First public release of the seven-language SDK family: Python, JavaScript,
  Ruby, PHP, Java, C# and Go.
- Thompson-NFA matcher with no backtracking: cost is states × text length,
  never exponential.
- A step budget stops a pathological pattern with a typed
  `urn:b4n1:error:regex-step-budget` error instead of hanging.
- Character offsets on unicode text, anchored multiline mode, and a documented
  pattern subset with typed errors for anything outside it.
- Offline manual and demo embedded in the engine (`docs`, `docs --list`,
  `docs --section NAME`, `demo`, `licenses`).
- Precompiled engine for Linux (x86_64, arm64, x86), macOS (x86_64, arm64) and
  Windows (x86_64, x86), fetched from the GitHub release and verified by
  SHA-256.
