import os
import sys
import unittest

sys.path.insert(0, os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))))

from b4n1regex import RegexClient, RegexError, SDK_VERSION


class RegexClientTest(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.client = RegexClient()

    def test_version_and_docs(self):
        self.assertIn(SDK_VERSION, self.client.version())
        self.assertIn("quickstart", self.client.docs().lower())
        self.assertTrue(self.client.docs("quickstart"))
        self.assertIn("quickstart", self.client.docs(list_sections=True))

    def test_match_find_all(self):
        self.assertTrue(self.client.is_match("[0-9]+", "abc123"))
        self.assertFalse(self.client.is_match("[0-9]+", "abc"))
        self.assertEqual(self.client.find("[0-9]+", "abc123def45"), (3, 6))
        self.assertIsNone(self.client.find("[0-9]+", "abc"))
        self.assertEqual(self.client.find_all("[0-9]+", "abc123def45"), [(3, 6), (9, 11)])

    def test_unicode_offsets(self):
        self.assertEqual(self.client.find("a.o", "x año y"), (2, 5))

    def test_multiline_and_budget(self):
        self.assertTrue(self.client.is_match("^b$", "a\nb", multiline=True))
        with self.assertRaises(RegexError) as caught:
            self.client.find("[0-9]+", "123456", steps=2)
        self.assertIn("regex-step-budget", str(caught.exception))

    def test_invalid_pattern_is_typed(self):
        with self.assertRaises(RegexError) as caught:
            self.client.is_match("(", "x")
        self.assertIn("regex-unbalanced-group", str(caught.exception))

    def test_demo_and_licenses(self):
        self.assertIn("demo ok", self.client.demo())
        self.assertIn("LICENSE", self.client.licenses())


if __name__ == "__main__":
    unittest.main()
