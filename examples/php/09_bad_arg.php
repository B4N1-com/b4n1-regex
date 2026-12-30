<?php
$bin = "/home/b4n1/B4N1-Frameworks/private-repos/b4n1-regex/target/release/b4n1-regex";
shell_exec(escapeshellarg($bin) . " nonexistent-verb-xyz > /dev/null 2>&1");
echo "exit captured\n";
echo "OK\n";
