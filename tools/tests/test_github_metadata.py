from __future__ import annotations

import importlib.util
import json
import tempfile
import unittest
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
MODULE_PATH = ROOT / "tools" / "check_github_metadata.py"
SPEC = importlib.util.spec_from_file_location("github_metadata", MODULE_PATH)
if SPEC is None or SPEC.loader is None:
    raise RuntimeError(f"Cannot load {MODULE_PATH}")
github_metadata = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(github_metadata)


class PullRequestTitleTests(unittest.TestCase):
    def test_accepts_conventional_commit_titles(self) -> None:
        self.assertEqual([], github_metadata.validate_pull_request_title("feat: add dialogue"))
        self.assertEqual([], github_metadata.validate_pull_request_title("docs(workflow): clarify preview gate"))

    def test_rejects_non_conventional_title(self) -> None:
        errors = github_metadata.validate_pull_request_title("Add dialogue system")
        self.assertEqual(1, len(errors))
        self.assertIn("Conventional Commits", errors[0])

    def test_rejects_empty_or_missing_title(self) -> None:
        self.assertTrue(github_metadata.validate_pull_request_title(""))
        self.assertTrue(github_metadata.validate_pull_request_title(None))


class PullRequestEventTests(unittest.TestCase):
    def test_skips_non_pull_request_events(self) -> None:
        self.assertEqual([], github_metadata.validate_pull_request_event("push", None))

    def test_rejects_missing_event_path(self) -> None:
        errors = github_metadata.validate_pull_request_event("pull_request", None)
        self.assertTrue(any("GITHUB_EVENT_PATH" in error for error in errors))

    def test_reads_and_validates_pull_request_title(self) -> None:
        with tempfile.TemporaryDirectory() as temporary_directory:
            event_path = Path(temporary_directory) / "event.json"
            event_path.write_text(
                json.dumps({"pull_request": {"title": "fix: prevent invalid choice"}}),
                encoding="utf-8",
            )
            errors = github_metadata.validate_pull_request_event("pull_request", str(event_path))
        self.assertEqual([], errors)

    def test_rejects_payload_without_pull_request(self) -> None:
        with tempfile.TemporaryDirectory() as temporary_directory:
            event_path = Path(temporary_directory) / "event.json"
            event_path.write_text(json.dumps({"workflow": {}}), encoding="utf-8")
            errors = github_metadata.validate_pull_request_event("pull_request", str(event_path))
        self.assertTrue(any("pull_request object" in error for error in errors))


if __name__ == "__main__":
    unittest.main()
