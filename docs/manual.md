# b4n1-regex manual

`b4n1-regex` is a small regular-expression engine that cannot be made to hang.
It uses a Thompson NFA with no backtracking: cost is states × text length, and
a step budget stops a pathological pattern with a typed error.

## quickstart

```bash
# Is there a match? exit 0 = yes, exit 1 = no
b4n1-regex '[0-9]+' --text 'abc123'

# Character offsets (unicode code points, not bytes)
b4n1-regex '[0-9]+' --text 'abc123def45' --find
# -> 3-6

# Every non-overlapping match, one START-END per line
b4n1-regex '[0-9]+' --text 'abc123def45' --all
# -> 3-6
# -> 9-11

# Anchors per line
b4n1-regex '^b$' --text $'a\nb' --multiline

# Cap the search: a bomb fails with urn:b4n1:error:regex-step-budget
b4n1-regex '(a+)+$' --text 'aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa b'
```

Invalid patterns and usage errors exit `2` and print a typed
`urn:b4n1:error:regex-*` code on stderr.

## pattern subset

| Form | Meaning |
|---|---|
| `abc` | literal characters |
| `.` | any character except newline |
| `[abc]`, `[a-z]`, `[^abc]` | character classes and ranges |
| `*` `+` `?` | zero-or-more, one-or-more, zero-or-one |
| `{n}` `{n,}` `{n,m}` | counted repetition |
| `a|b` | alternatives |
| `( )` | grouping |
| `^` `$` | start and end of text (or line with `--multiline`) |
| `\d` `\w` `\s` | digit, word, whitespace shorthands |
| `\n` `\t` `\\` `\.` | newline, tab and escaped metacharacters |

Anything outside this subset is refused with a typed error; nothing is
silently accepted.

## cli reference

```text
b4n1-regex <pattern> --text TEXT [--find] [--all] [--multiline] [--steps N]
b4n1-regex --version
b4n1-regex licenses
b4n1-regex docs [--list | --section NAME]
b4n1-regex demo
```

- `--text TEXT` is the text to search (default: empty).
- `--find` prints `START-END` for the first match.
- `--all` prints every non-overlapping match.
- `--multiline` makes `^` and `$` match at line boundaries.
- `--steps N` overrides the default budget of 1,000,000 transitions.
- `--version` prints `b4n1 regex v0.1.0`.
- `licenses` prints the legal notices.
- `docs` serves this manual from inside the binary.
- `demo` runs an offline demo, including the ReDoS bomb.

Exit codes: `0` match or command ok, `1` no match, `2` usage error, invalid
pattern or step budget exceeded.

## errors

| Code | When |
|---|---|
| `urn:b4n1:error:regex-unbalanced-group` | unbalanced `(` or `)` |
| `urn:b4n1:error:regex-unclosed-class` | `[` never closed |
| `urn:b4n1:error:regex-bad-repeat` | bad `{...}` or bad usage |
| `urn:b4n1:error:regex-nothing-to-repeat` | quantifier with nothing before it |
| `urn:b4n1:error:regex-bad-escape` | unknown escape sequence |
| `urn:b4n1:error:regex-too-big` | compiled program past the size ceiling |
| `urn:b4n1:error:regex-step-budget` | search exceeded its step budget |

## limits

This is a matcher, not a full PCRE implementation: there are no lookarounds,
no backreferences and no capture groups. Unicode is handled by character
offsets and character ranges; case-insensitive matching is done by the caller
with an explicit class or by normalizing the text.
