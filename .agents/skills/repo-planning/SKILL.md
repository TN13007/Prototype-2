---
name: repo-planning
description: Use before meaningful feature, bug, architecture, or cross-file work in this Godot C# repository. Performs evidence-based Context Check, Objective, Predict & Plan, Concept Walk, Code Preview and owner Approval Gate without starting implementation.
---

# Repository planning workflow

## When to use

Use for any task that changes gameplay behavior, architecture, public contracts, multiple files, scenes/resources, tests or project tooling. Skip only for trivial, reversible edits.

## Required procedure

1. Read `AGENTS.md`, `README.md`, `CONTRIBUTING.md`, `docs/WORKFLOW.md`, `docs/PROJECT-STATUS.md` and `docs/VALIDATION.md`.
2. Inspect the active Issue, dependencies, related PRs, current base SHA and actual implementation.
3. Inspect affected scripts, scenes, resources, project settings, callers, signals and tests. Trace the real execution/data flow.
4. Write a Context Report using `docs/CONTEXT-CHECK-TEMPLATE.md`.
5. Define problem, outcome, scope, non-goals, constraints, observable acceptance criteria and dependencies.
6. Predict logic breaks, feature breakage, regressions, edge cases and uncertainty. Separate required work, conditional risks and optional improvements.
7. Explain unfamiliar concepts in problem → concepts → ownership → execution/data flow → outcome order when a Concept Walk is useful.
8. Produce a file-level preview using `docs/CODE-PREVIEW-TEMPLATE.md`, including compatibility, failure behavior, verification and documentation impact.
9. Stop at the Approval Gate. Do not implement until the owner explicitly approves the preview and any decisions reserved for them.

## Boundaries

- Issues and unmerged PRs are not proof of implementation.
- Do not guess unseen file contents or runtime behavior.
- Do not silently change product intent, public/cross-system contracts, persisted formats or hard-to-reverse architecture.
- Approval to implement is not approval to merge.
