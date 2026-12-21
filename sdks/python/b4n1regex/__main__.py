"""CLI entry point: `python -m b4n1regex` passes arguments to the engine."""

import sys

from .binary import run


def main():
    result = run(*sys.argv[1:])
    raise SystemExit(result.returncode)


if __name__ == "__main__":
    main()
