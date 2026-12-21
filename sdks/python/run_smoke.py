"""Smoke probe used by `sdk publish --deep` for the Python SDK."""

import unittest

loader = unittest.TestLoader()
suite = loader.discover("b4n1regex/tests", pattern="test_*.py")
result = unittest.TextTestRunner(verbosity=1).run(suite)
raise SystemExit(0 if result.wasSuccessful() else 1)
