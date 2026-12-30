'use strict';
const { execFileSync } = require('child_process');
const BIN = process.env.B4N1REGEX_BIN || '/home/b4n1/B4N1-Frameworks/private-repos/b4n1-regex/target/release/b4n1-regex';
let out = '';
try { out = execFileSync(BIN, ['--help'], { encoding: 'utf8' }); } catch (e) { out = (e.stdout || e.stderr || '').trim(); }
console.log('help lines:', out.trim().split('\n').length);
console.log('OK');
