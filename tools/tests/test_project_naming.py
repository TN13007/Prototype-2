"""Tests for repository project naming rules."""
from __future__ import annotations

import sys
import unittest
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
import check_project_naming


class ProjectNamingTests(unittest.TestCase):
    def test_test_project_file_uses_pascal_case(self):
        self.assertEqual(
            [],
            check_project_naming.validate_path("tests/world_clock_checks/WorldClockChecks.csproj"),
        )

    def test_test_project_file_rejects_lowercase_stem(self):
        issues = check_project_naming.validate_path(
            "tests/world_clock_checks/world_clock_checks.csproj"
        )
        self.assertTrue(any("PascalCase segments" in issue for issue in issues))


if __name__ == "__main__":
    unittest.main()
