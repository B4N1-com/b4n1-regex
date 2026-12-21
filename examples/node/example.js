'use strict';

const { RegexClient } = require('../../sdks/node');

const client = new RegexClient();
console.log(client.version());
console.log('match:', client.isMatch('[0-9]+', 'abc123'));
console.log('find:', client.find('[0-9]+', 'abc123def45'));
console.log(client.demo().split(/\r?\n/)[0]);
console.log('node example ok');
