# Work Session and Error Log

This file preserves engineering findings and handoff context across work sessions. Read it during every Context Check when it exists; do not use it as a transcript of ordinary chat.

## Recording rules

- Add a dated entry for a meaningful repository work session when it produces a new failure, repair attempt, test/playtest finding, owner decision or unresolved follow-up.
- Record the branch and exact commit SHA/build when known, plus concise reproduction steps, expected versus actual behavior and checks performed.
- Preserve exact error text where available. If no log was captured, say so rather than inventing one.
- Separate **Observation** (what happened) from **Hypothesis** (a possible explanation). Do not promote a hypothesis to a confirmed cause without evidence.
- Record each repair attempt and its outcome. If the same defect remains after two focused attempts, follow the stop rule in `docs/WORKFLOW.md` instead of stacking guesses.
- Keep unresolved items visible across sessions. When resolved, append the resolution commit and verification evidence; do not erase the original failure.
- Record owner decisions that materially constrain product, architecture or implementation. Do not store credentials, secrets or unrelated personal information.
- Keep entries concise. `docs/PROJECT-STATUS.md` owns the current project-wide state; this file owns historical engineering observations and handoff details.

## Open findings

- PR #14 head `1205bd17ab06e8c36c84e11fa04c6d8ad1c800d9` fails CI run #51 because `tests/world_clock_checks/world_clock_checks.csproj` violates the PascalCase C# project-file naming rule. A focused follow-up is in progress on `fix/27-world-clock-checks-project-name`.

## Session entries

### 2026-12-20 — Repository workflow toolkit parity review (Issue #27 / PR #26)

- **Repository:** `TN13007/Prototype-2`.
- **Branch before this update:** `chore/23-transfer-validation-tools`, head `64d279d20312716f6a6c1eda203d287d33c689a4`, stacked on PR #14 head `d9ca90b92e03750a63a1dfe87fbb6e14b3d73c74`.
- **Observed repository state:** PR #14 and PR #26 were open and unmerged. PR #26's prior CI run #48 passed on its then-current head SHA; that result does not cover the additional files in this update.
- **Gap review:** the repo had no durable session/error log, no general system lifecycle guide/template, no topic reference map under `docs/ai/`, and no PR-title validator. Existing workflow, product, feature, testing, asset, release and project-management documents were retained as canonical sources.
- **Scope decision:** add only reusable RPG-relevant guidance and metadata validation. Do not copy OnlineGame multiplayer implementation notes or add agent-vendor-specific adapters/prompts/roles/skills.
- **Verification at the time of this entry:** the new changes had not yet received their own CI result. Verify the exact latest PR head before treating this work as complete.

### 2026-12-20 — CI repair: test project filename (Issue #27 / PR #14)

- **Observed:** CI run #51 on PR #14 head `1205bd17ab06e8c36c84e11fa04c6d8ad1c800d9` failed in `tools/check_project_naming.py` with: `tests/world_clock_checks/world_clock_checks.csproj: C# project file stem must use PascalCase segments.`
- **Verified cause:** the naming validator intentionally applies PascalCase to `.csproj` files under `tests/`; the existing test project filename was lowercase. The 39 Python tests, GitHub metadata, scene and Markdown checks passed before the naming failure.
- **Repair plan:** rename the test project to `WorldClockChecks.csproj`, update the unified validation command, add direct regression tests for the naming rule and clarify it in `docs/VALIDATION.md`.
- **Verification:** pending CI on the focused follow-up PR; do not treat PR #14 as green yet.
