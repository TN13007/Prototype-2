# Contributing

Follow [docs/WORKFLOW.md](docs/WORKFLOW.md) for the complete end-to-end process. It is the canonical source for planning, preview/approval, implementation, verification, review, documentation and handoff. Use [docs/PROJECT-STATUS.md](docs/PROJECT-STATUS.md) for the current verified project handoff.

**Issue → Branch → Focused commits → Local verification → Pull Request / CI → Owner review → Owner-authorized merge**

## Before starting

Read the active Issue, project status, workflow and relevant product/technical documents. Inspect the actual branch, worktree, base commit, affected code/scenes/resources and tests. Do not assume an Issue or unmerged PR proves implementation.

## Branches

Use one focused branch per independently reviewable task:

- `feat/<issue>-<description>`
- `fix/<issue>-<description>`
- `docs/<issue>-<description>`
- `test/<issue>-<description>`
- `refactor/<issue>-<description>`
- `chore/<issue>-<description>`

## Commits

Use Conventional Commits and keep each commit coherent. Do not bundle unrelated formatting, generated files, dependency updates or cleanup into a feature.

## Godot project changes

- Follow [Godot Development](docs/GODOT-DEVELOPMENT.md).
- Preserve resource UIDs and references; validate scene/resource edits through Godot import and affected-scene inspection.
- Do not commit `.godot/`, `bin/`, `obj/` or machine-specific editor paths.
- Keep authored asset source files and provenance/licensing information.

## Verification

Use [Repository Validation](docs/VALIDATION.md) for the authoritative local command. Select additional tests and manual acceptance based on the changed player journey. A headless smoke test does not prove UI quality, gameplay feel or the complete journey.

Record exact commands, environment, commit and results. Distinguish automated checks from manual acceptance.

## Pull Requests

Use [.github/PULL_REQUEST_TEMPLATE.md](.github/PULL_REQUEST_TEMPLATE.md). Explain the problem, outcome, scope, non-goals, implementation, acceptance criteria, risk classification, verification evidence and documentation impact. Link Issues accurately. The repository owner reviews and explicitly authorizes merges.
