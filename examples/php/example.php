<?php
declare(strict_types=1);

require_once __DIR__ . '/../../sdks/php/src/Resolver.php';
require_once __DIR__ . '/../../sdks/php/src/Client.php';

use B4n1Regex\Client;

$client = new Client();
echo $client->version(), PHP_EOL;
echo 'match: ', $client->isMatch('[0-9]+', 'abc123') ? 'true' : 'false', PHP_EOL;
print_r($client->find('[0-9]+', 'abc123def45'));
echo explode("\n", $client->demo())[0], PHP_EOL;
echo "php example ok\n";
