# Repository instructions for GitHub Copilot

This is a Godot 4.7.2 .NET project using C# and .NET 10. Keep changes small, preserve Godot resource references and serialized identifiers, and do not invent architecture layers.

Before repository work, read `AGENTS.md`, `CONTRIBUTING.md`, `docs/WORKFLOW.md`, `docs/PROJECT-STATUS.md` and `docs/VALIDATION.md`. For meaningful work, follow the complete workflow and wait for owner approval after the preview before implementation. Issues and unmerged PRs are not proof of current behavior; inspect the default-branch baseline, affected scenes/resources, callers and tests.

Use the canonical workflow in `docs/WORKFLOW.md`; do not duplicate or override it here. The tool-specific entry points, prompts, custom agents and skills are mapped in `docs/AGENT-TOOLING.md`.

## Project facts

- Godot: 4.7.2 .NET.
- .NET SDK: 10.0.403, pinned by `global.json`.
- C# project: `Game.csproj`, targeting net10.0.
- Authored scenes/resources/assets use lowercase snake_case paths.
- C# filenames match their primary PascalCase type.
- Main project areas: `scripts/`, `scenes/`, `resources/`, `assets/`, `tests/`, `tools/`, `docs/`.

## Validation

The authoritative validation entry point is:

```powershell
python tools/validate.py --base origin/main --head HEAD --branch (git branch --show-current) --check-branch
```

Use the actual target base for stacked PRs instead of assuming `origin/main`. GitHub Actions runs the same validator. Check CI on the exact latest PR head SHA. Manual UI/gameplay acceptance is separate from headless checks.

Never claim a test passed unless it ran on the stated commit. Never merge without explicit owner authorization.
