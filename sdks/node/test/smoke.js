'use strict';

const assert = require('assert');
const { RegexClient, RegexError, SDK_VERSION } = require('../index');

const client = new RegexClient();

assert.ok(client.version().includes(SDK_VERSION), 'version');
assert.ok(client.docs().toLowerCase().includes('quickstart'), 'manual');
assert.ok(client.docs('quickstart').length > 0, 'manual section');
assert.ok(client.docs(null, true).includes('quickstart'), 'manual list');
assert.strictEqual(client.isMatch('[0-9]+', 'abc123'), true);
assert.strictEqual(client.isMatch('[0-9]+', 'abc'), false);
assert.deepStrictEqual(client.find('[0-9]+', 'abc123def45'), [3, 6]);
assert.strictEqual(client.find('[0-9]+', 'abc'), null);
assert.deepStrictEqual(client.findAll('[0-9]+', 'abc123def45'), [[3, 6], [9, 11]]);
assert.deepStrictEqual(client.find('a.o', 'x año y'), [2, 5]);
assert.strictEqual(client.isMatch('^b$', 'a\nb', { multiline: true }), true);
assert.throws(() => client.find('[0-9]+', '123456', { steps: 2 }), /regex-step-budget/);
assert.throws(() => client.isMatch('(', 'x'), (error) => {
  assert.ok(error instanceof RegexError);
  return error.message.includes('regex-unbalanced-group');
});
assert.ok(client.demo().includes('demo ok'), 'demo');
assert.ok(client.licenses().length > 0, 'licenses');

console.log('node SDK: all checks passed');
