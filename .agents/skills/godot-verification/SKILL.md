---
name: godot-verification
description: Use whenever C# scripts, Godot scenes/resources, project settings, tests, build behavior, or validation tooling change. Runs the repository's actual validation path and produces commit-specific evidence.
---

# Godot change verification

## Required procedure

1. Read `AGENTS.md`, `docs/VALIDATION.md` and `docs/GODOT-TESTING.md`.
2. Identify the exact branch, PR target base, base SHA, head SHA and tool versions.
3. Inspect the diff and choose verification levels based on the changed boundary.
4. Run the unified validator from the repository root:
   ```powershell
   python tools/validate.py --base origin/main --head HEAD --branch (git branch --show-current) --check-branch
   ```
   For stacked work, replace `origin/main` with the actual target base ref. Do not validate against the wrong base.
5. Run focused deterministic or integration tests when the change affects rules, resource loading, scene composition, lifecycle, signals or a player journey.
6. Inspect logs and the complete diff. Do not patch unrelated files or generated output.
7. Check GitHub Actions on the exact latest PR head SHA. If the head changes, repeat the CI check.
8. Record commands, environment, SHA, result and limitations using `docs/VERIFICATION-REPORT-TEMPLATE.md`.

## Result states

Use only Passed, Failed, Blocked, Skipped or Not run. Passed requires actual execution on the stated commit. Manual UI/gameplay acceptance is separate and must not be inferred from headless checks.

## Stop rule

After two unsuccessful repairs of the same failure, stop patching. List the assumptions, propose a small diagnostic test/log for each, and request the missing evidence.
