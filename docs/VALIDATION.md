# Repository Validation

Run the complete check from the repository root on a feature branch:

```powershell
python tools/validate.py --base origin/main --head HEAD --branch (git branch --show-current) --check-branch
```

GitHub Actions uses the same entry point. It runs:

1. Unit tests for repository validators, scene checks, naming and Markdown checks.
2. Changed-path and branch checks.
3. C# filename and primary-type compatibility checks.
4. Standalone TSCN structure, resource ID and parent-node checks (`tools/check_scenes.py`), plus the integrated exact-case resource-path check.
5. Standalone Markdown relative-link and heading-anchor checks (`tools/check_markdown.py`).
6. Standalone project naming, authored JSON and Input Action checks (`tools/check_project_naming.py`).
7. Godot headless editor import.
8. .NET Release build, C# style/whitespace verification and deterministic WorldClock, player-action, NPC-interaction and social-state checks.
9. Godot C# solution generation.
10. Main-scene root instantiation and ready-lifecycle smoke test.
11. GitHub PR title validation against the Pull Request event payload (skipped for non-PR local/push runs).

Requirements: Python 3.12+, Git history containing the base ref, Godot 4.7.2 .NET and the .NET SDK pinned by global.json.

## Naming rules

- Authored scenes, resources, assets and their directories use lowercase snake_case.
- C# source filenames and their primary class/record/struct use matching PascalCase. This avoids Godot C# script-discovery mismatches.
- C# project file stems use PascalCase segments.
- Python tool filenames and test directories use lowercase snake_case.
- Godot node names and C# types use PascalCase.
- Existing documentation filenames and established documentation folders are preserved.
- Branches use `<type>/<issue-number>-<kebab-case-description>`, with type feat, fix, docs, test, refactor or chore.

## Scope and limitations

The scene validator checks common serialized structure errors, resource declarations/references, exact resource path casing, root-node count and parent paths. It is an early error detector, not a replacement for Godot's parser/importer.

The Markdown validator checks ordinary inline relative links and GitHub-style heading anchors. It does not parse every Markdown extension or reference-link syntax.

The main-scene smoke test loads `res://scenes/main.tscn`, verifies that its root instantiates as `Main`, adds it to the test scene tree, and asserts that the root is inside the tree and has completed its ready lifecycle. The gameplay-slice smoke test also checks the required time/player-state labels, two initial player actions, the selected NPC identity/state/test control and the three interactions initially available while that NPC is Free. It does not prove UI quality, gameplay feel or the complete player journey.

The main scene smoke test asserts the temporary player-action and contextual NPC-interaction UI contract introduced by the current stacked feature branches. Update these assertions with any feature that intentionally changes the main UI. Manual acceptance remains necessary for UI behavior and the complete player journey.

Markdown relative links may target any existing repository file; heading-anchor validation applies only when the target is a Markdown file.

The TSCN checker also accepts scene-instance nodes using instance=ExtResource(...), while still verifying that the referenced resource ID exists.

The Python validators use only the standard library; no extra Python packages are required. The unified validator runs `dotnet format style` for IDE1006, IDE0011 and IDE0040, plus `dotnet format whitespace`, in verify-only mode on C# files changed by the current branch. The full C# project is still built and all C# filenames/primary types are checked; unrelated legacy style findings do not block an otherwise unrelated PR.

## GitHub metadata validation

The unified validator runs `tools/check_github_metadata.py`. During a GitHub `pull_request` event it requires a readable event payload and validates the PR title against the repository's Conventional Commits format (for example `feat: ...`, `fix: ...`, `docs(scope): ...`). Push and local runs without a PR event skip title validation; branch naming remains covered by `tools/check_project_naming.py`. Unit tests cover valid, invalid and missing PR metadata.
