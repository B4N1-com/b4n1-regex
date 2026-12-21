<?php
declare(strict_types=1);

require_once __DIR__ . '/src/Resolver.php';
require_once __DIR__ . '/src/Client.php';

use B4n1Regex\Client;
use B4n1Regex\RegexError;

function check(string $label, bool $condition): void
{
    if (!$condition) {
        fwrite(STDERR, "FAIL: $label\n");
        exit(1);
    }
}

$client = new Client();
check('version', str_contains($client->version(), '0.1.0'));
check('manual', str_contains(strtolower($client->docs()), 'quickstart'));
check('manual section', $client->docs('quickstart') !== '');
check('manual list', str_contains($client->docs(null, true), 'quickstart'));
check('match', $client->isMatch('[0-9]+', 'abc123') === true);
check('no match', $client->isMatch('[0-9]+', 'abc') === false);
check('find', $client->find('[0-9]+', 'abc123def45') === [3, 6]);
check('find none', $client->find('[0-9]+', 'abc') === null);
check('find all', $client->findAll('[0-9]+', 'abc123def45') === [[3, 6], [9, 11]]);
check('unicode', $client->find('a.o', 'x año y') === [2, 5]);
check('multiline', $client->isMatch('^b$', "a\nb", true) === true);
$threw = false;
try {
    $client->isMatch('(', 'x');
} catch (RegexError $error) {
    $threw = str_contains($error->getMessage(), 'regex-unbalanced-group');
}
check('typed error', $threw);
check('demo', str_contains($client->demo(), 'demo ok'));
check('licenses', $client->licenses() !== '');

echo "php SDK: all checks passed\n";
