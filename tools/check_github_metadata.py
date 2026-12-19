#!/usr/bin/env python3
"""Validate GitHub pull-request metadata available to a GitHub Actions job."""

from __future__ import annotations

import json
import os
import re
import sys
from pathlib import Path
from typing import Any

PR_TITLE = re.compile(
    r"^(feat|fix|docs|test|refactor|chore|build|ci)(\([a-z0-9._/-]+\))?: .+$"
)


def validate_pull_request_title(title: Any) -> list[str]:
    if isinstance(title, str) and PR_TITLE.fullmatch(title):
        return []
    return [
        "Pull request title must follow Conventional Commits, "
        f"for example 'feat: ...' or 'docs(scope): ...'; received {title!r}."
    ]


def validate_pull_request_event(event_name: str, event_path: str | None) -> list[str]:
    if event_name != "pull_request":
        return []

    if not event_path:
        return ["GITHUB_EVENT_PATH is required for pull_request metadata validation."]

    try:
        event = json.loads(Path(event_path).read_text(encoding="utf-8"))
    except (OSError, UnicodeError, json.JSONDecodeError) as error:
        return [f"Could not read GitHub pull_request event metadata: {error}"]

    if not isinstance(event, dict):
        return ["GitHub pull_request event payload must be a JSON object."]

    pull_request = event.get("pull_request")
    if not isinstance(pull_request, dict):
        return ["GitHub event payload has no pull_request object."]

    return validate_pull_request_title(pull_request.get("title"))


def main() -> int:
    event_name = os.environ.get("GITHUB_EVENT_NAME", "")
    event_path = os.environ.get("GITHUB_EVENT_PATH")
    errors = validate_pull_request_event(event_name, event_path)

    if errors:
        print("GitHub metadata validation failed:")
        for error in errors:
            print(f"- {error}")
        return 1

    if event_name == "pull_request":
        print("GitHub pull request metadata validation passed.")
    else:
        print("GitHub pull request title validation skipped: not a pull_request event.")
    return 0


if __name__ == "__main__":
    sys.exit(main())
