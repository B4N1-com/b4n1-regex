'use strict';

/** b4n1-regex SDK — a regular-expression engine that cannot hang (Node wrapper). */

const { spawnSync } = require('child_process');
const { VERSION, resolve } = require('./lib/resolver');

const SDK_VERSION = VERSION;

class RegexError extends Error {
  constructor(message) {
    super(message);
    this.name = 'RegexError';
  }
}

class RegexClient {
  constructor(binaryPath) {
    this.binary = binaryPath || resolve();
  }

  _run(args) {
    const result = spawnSync(this.binary, args, { encoding: 'utf8', timeout: 60000 });
    if (result.error) throw result.error;
    return {
      status: result.status,
      stdout: (result.stdout || '').trim(),
      stderr: (result.stderr || '').trim(),
    };
  }

  _text(args) {
    const result = this._run(args);
    return result.stdout || result.stderr;
  }

  _match(pattern, text, opts = {}, extra) {
    const args = [String(pattern), '--text', String(text)];
    if (opts.multiline) args.push('--multiline');
    if (opts.steps !== undefined && opts.steps !== null) args.push('--steps', String(opts.steps));
    if (extra) args.push(extra);
    const result = this._run(args);
    if (result.status === 2) {
      throw new RegexError(result.stderr || result.stdout || 'invalid pattern or usage');
    }
    return result;
  }

  version() { return this._text(['--version']); }
  help() { return this._text(['--help']); }
  licenses() { return this._text(['licenses']); }
  demo() { return this._text(['demo']); }

  docs(section, listSections) {
    if (listSections) return this._text(['docs', '--list']);
    if (section) return this._text(['docs', '--section', String(section)]);
    return this._text(['docs']);
  }

  isMatch(pattern, text, opts) {
    return this._match(pattern, text, opts).status === 0;
  }

  find(pattern, text, opts) {
    const result = this._match(pattern, text, opts, '--find');
    if (result.status === 1) return null;
    const [start, end] = result.stdout.split('-').map(Number);
    return [start, end];
  }

  findAll(pattern, text, opts) {
    const result = this._match(pattern, text, opts, '--all');
    if (result.status === 1) return [];
    return result.stdout.split(/\r?\n/).filter(Boolean).map((line) => {
      const [start, end] = line.trim().split('-').map(Number);
      return [start, end];
    });
  }
}

module.exports = { SDK_VERSION, RegexClient, RegexError, getBinary: resolve };
