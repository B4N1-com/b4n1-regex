'use strict';

/** Resolve the b4n1-regex engine: explicit path, then verified release asset. */

const fs = require('fs');
const os = require('os');
const path = require('path');
const crypto = require('crypto');
const { spawnSync } = require('child_process');

const VERSION = '0.1.3';
const CRATE = 'b4n1-regex';
const ASSET = 'b4n1regex';
const PUBLISHED = [
  'linux-amd64', 'linux-arm64', 'linux-ia32',
  'macos-x64', 'macos-arm64', 'windows-amd64', 'windows-ia32',
];

const CHECKSUMS = {
  '0.1.3': {
    'linux-amd64': '4c570d46b065b9e06def2d3a6840ca57d6f6b4a8ef5faf09dae7d1c8ec3192ba',
    'linux-arm64': '6fe1cab7e19538bebd18f69eb9bbaf73168137cf69049b09024d172c9a81ad07',
    'linux-ia32': 'd2356f480dd199e110110144d660c0019ebb85ce6fe54ead541ea493dcef25fd',
    'macos-x64': '58143cc48060f600e23aa9deb18152429d51fceeaa97590cf6137eb134287e34',
    'macos-arm64': '5c2b1a7ab3535627564a24942b0c5a55d31f9f76598cbf1475d68b2a6e24a9a1',
    'windows-amd64': '96c83b5eb5a64eee37405efecaddc1068ffe85b83efd2f5f58b5dc300b9e32d9',
    'windows-ia32': '1e7fef5975b1ce54e93e662154ce88bbffd4ff194409570d3eff9092f1b21990',
  },
};
const DEFAULT_BASE = 'https://github.com/B4N1-com/b4n1-regex/releases/download';

function platformKey() {
  const arch = { x64: 'amd64', arm64: 'arm64', ia32: 'ia32', x86: 'ia32' }[process.arch];
  if (!arch) return null;
  let key = null;
  if (process.platform === 'linux') key = `linux-${arch}`;
  else if (process.platform === 'darwin') key = `macos-${arch}`;
  else if (process.platform === 'win32') key = `windows-${arch}`;
  return key && PUBLISHED.includes(key) ? key : null;
}

function assetName(plat) {
  return ASSET + '-' + plat + (plat.startsWith('windows-') ? '.exe' : '');
}

function cacheDir() {
  const override = (process.env.B4N1_REGEX_CACHE_DIR || '').trim();
  if (override) return override;
  const base = process.env.XDG_CACHE_HOME || path.join(os.homedir(), '.cache');
  return path.join(base, 'b4n1', CRATE, VERSION);
}

function sha256(file) {
  return crypto.createHash('sha256').update(fs.readFileSync(file)).digest('hex');
}

function embeddedSha256(version, plat) {
  const table = CHECKSUMS[version];
  return table ? table[plat] || null : null;
}

function download(url, target) {
  const result = spawnSync('curl', ['-fsSL', '-o', target, url], { encoding: 'utf8' });
  if (result.status !== 0) {
    throw new Error(`could not download ${url}: ${(result.stderr || '').trim()}`);
  }
}

function resolve() {
  for (const name of ['B4N1_REGEX_BIN', 'B4N1REGEX_BIN_PATH']) {
    const explicit = (process.env[name] || '').trim();
    if (explicit) {
      if (!fs.existsSync(explicit)) throw new Error(`${name}=${explicit} does not exist`);
      return explicit;
    }
  }
  const plat = platformKey();
  if (!plat) {
    throw new Error(`platform ${process.platform}/${process.arch} is outside ${PUBLISHED.join(' ')}`);
  }
  const asset = assetName(plat);
  const dir = path.join(cacheDir(), plat);
  const binary = path.join(dir, asset);
  const base = (process.env.B4N1_REGEX_RELEASE_BASE_URL || DEFAULT_BASE).replace(/\/$/, '');
  const want = embeddedSha256(VERSION, plat);
  if (!want) {
    throw new Error(`regex-checksum-missing: no embedded SHA-256 for ${asset} (v${VERSION}, ${plat})`);
  }
  if (fs.existsSync(binary) && sha256(binary) === want) { if (process.platform !== "win32") fs.chmodSync(binary, 0o755); return binary; }
  fs.mkdirSync(dir, { recursive: true });
  const tag = `${base}/v${VERSION}`;
  try {
    download(`${tag}/${asset}`, binary);
  } catch (error) {
    throw new Error(`regex-download-failed: could not fetch ${asset} from ${tag}: ${error.message}; set B4N1_REGEX_BIN`);
  }
  const got = sha256(binary);
  if (want !== got) {
    try { fs.unlinkSync(binary); } catch (_) { /* ignore */ }
    throw new Error(`regex-checksum-mismatch: ${asset} expected ${want}, got ${got}`);
  }
  if (process.platform !== 'win32') fs.chmodSync(binary, 0o755);
  return binary;
}

module.exports = { VERSION, resolve, platformKey, assetName };
