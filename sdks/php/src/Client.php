<?php
/**
 * b4n1-regex SDK — thin PHP client over the b4n1-regex binary.
 */
declare(strict_types=1);

namespace B4n1Regex;

require_once __DIR__ . '/Resolver.php';

final class RegexError extends \RuntimeException
{
}

final class Client
{
    private string $binary;

    public function __construct(?string $binaryPath = null)
    {
        $this->binary = $binaryPath ?? Resolver::binaryPath();
    }

    public function version(): string { return $this->text('--version'); }
    public function help(): string { return $this->text('--help'); }
    public function licenses(): string { return $this->text('licenses'); }
    public function demo(): string { return $this->text('demo'); }

    public function docs(?string $section = null, bool $listSections = false): string
    {
        if ($listSections) {
            return $this->text('docs', '--list');
        }
        if ($section !== null) {
            return $this->text('docs', '--section', $section);
        }

        return $this->text('docs');
    }

    public function isMatch(string $pattern, string $text, bool $multiline = false, ?int $steps = null): bool
    {
        return $this->match($pattern, $text, $multiline, $steps)[1] === 0;
    }

    /** @return array{0:int,1:int}|null */
    public function find(string $pattern, string $text, bool $multiline = false, ?int $steps = null): ?array
    {
        [$out, $status] = $this->match($pattern, $text, $multiline, $steps, ['--find']);
        if ($status === 1) {
            return null;
        }
        $parts = explode('-', trim($out), 2);

        return [(int) $parts[0], (int) $parts[1]];
    }

    /** @return list<array{0:int,1:int}> */
    public function findAll(string $pattern, string $text, bool $multiline = false, ?int $steps = null): array
    {
        [$out, $status] = $this->match($pattern, $text, $multiline, $steps, ['--all']);
        if ($status === 1) {
            return [];
        }
        $pairs = [];
        foreach (preg_split('/\r?\n/', trim($out)) ?: [] as $line) {
            if ($line === '') {
                continue;
            }
            $parts = explode('-', trim($line), 2);
            $pairs[] = [(int) $parts[0], (int) $parts[1]];
        }

        return $pairs;
    }

    private function text(string ...$args): string
    {
        [$out, $err] = $this->exec($args);

        return trim($out !== '' ? $out : $err);
    }

    /** @param list<string> $extra
     *  @return array{0:string,1:int} */
    private function match(string $pattern, string $text, bool $multiline, ?int $steps, array $extra = []): array
    {
        $args = [$pattern, '--text', $text];
        if ($multiline) {
            $args[] = '--multiline';
        }
        if ($steps !== null) {
            array_push($args, '--steps', (string) $steps);
        }
        foreach ($extra as $item) {
            $args[] = $item;
        }
        [$out, $err, $status] = $this->exec($args, true);
        if ($status === 2) {
            throw new RegexError(trim($err !== '' ? $err : $out) ?: 'invalid pattern or usage');
        }

        return [trim($out), $status];
    }

    /** @param list<string> $args
     *  @return array{0:string,1:string,2:int} */
    private function exec(array $args, bool $withStatus = false): array
    {
        $command = array_merge([$this->binary], $args);
        $descriptors = [1 => ['pipe', 'w'], 2 => ['pipe', 'w']];
        $process = proc_open($command, $descriptors, $pipes);
        if (!is_resource($process)) {
            throw new RegexError('regex-binary-not-runnable: ' . $this->binary);
        }
        $out = stream_get_contents($pipes[1]);
        $err = stream_get_contents($pipes[2]);
        fclose($pipes[1]);
        fclose($pipes[2]);
        $status = proc_close($process);

        return $withStatus ? [$out, $err, $status] : [$out, $err];
    }
}
