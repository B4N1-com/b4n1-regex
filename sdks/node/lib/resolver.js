'use strict';

/** Resolve the b4n1-regex engine: explicit path, then verified release asset. */

const fs = require('fs');
const os = require('os');
const path = require('path');
const crypto = require('crypto');
const { spawnSync } = require('child_process');

const VERSION = '0.1.0';
const CRATE = 'b4n1-regex';
const ASSET = 'b4n1regex';
const PUBLISHED = [
  'linux-amd64', 'linux-arm64', 'linux-ia32',
  'macos-x64', 'macos-arm64', 'windows-amd64', 'windows-ia32',
];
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

function expected(sumsText, asset) {
  for (const line of sumsText.split(/\r?\n/)) {
    const parts = line.trim().split(/\s+/);
    if (parts.length === 2 && parts[1].replace(/^\*/, '') === asset) return parts[0].toLowerCase();
  }
  return null;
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
  const sums = path.join(dir, 'SHA256SUMS');
  const base = (process.env.B4N1_REGEX_RELEASE_BASE_URL || DEFAULT_BASE).replace(/\/$/, '');
  if (fs.existsSync(binary) && fs.existsSync(sums)) {
    const want = expected(fs.readFileSync(sums, 'utf8'), asset);
    if (want && want === sha256(binary)) return binary;
  }
  fs.mkdirSync(dir, { recursive: true });
  const tag = `${base}/v${VERSION}`;
  try {
    download(`${tag}/${asset}`, binary);
    download(`${tag}/SHA256SUMS`, sums);
  } catch (error) {
    throw new Error(`could not fetch ${asset} from ${tag}: ${error.message}; set B4N1_REGEX_BIN`);
  }
  const want = expected(fs.readFileSync(sums, 'utf8'), asset);
  const got = sha256(binary);
  if (!want || want !== got) {
    try { fs.unlinkSync(binary); } catch (_) { /* ignore */ }
    throw new Error(`checksum mismatch for ${asset}: expected ${want}, got ${got}`);
  }
  if (process.platform !== 'win32') fs.chmodSync(binary, 0o755);
  return binary;
}

module.exports = { VERSION, resolve, platformKey, assetName };
