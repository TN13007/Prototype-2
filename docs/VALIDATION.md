# Repository Validation

Run the complete check from the repository root on a feature branch:

```powershell
python tools/validate.py --base origin/main --head HEAD --branch (git branch --show-current) --check-branch
```

GitHub Actions uses the same entry point. It runs:

1. Unit tests for the repository validators.
2. Changed-path and branch checks.
3. C# filename and primary-type compatibility checks.
4. TSCN structure, resource ID, exact resource path and parent-node checks.
5. Markdown relative-link and heading-anchor checks.
6. Godot headless editor import.
7. .NET Release build and deterministic WorldClock checks.
8. Godot C# solution generation.
9. Main-scene root instantiation and ready-lifecycle smoke test.

Requirements: Python 3.12+, Git history containing the base ref, Godot 4.7.2 .NET and the .NET SDK pinned by global.json.

## Naming rules

- Authored scenes, resources, assets and their directories use lowercase snake_case.
- C# source filenames and their primary class/record/struct use matching PascalCase. This avoids Godot C# script-discovery mismatches.
- Python tool filenames and test directories use lowercase snake_case.
- Godot node names and C# types use PascalCase.
- Existing documentation filenames and established documentation folders are preserved.
- Branches use `<type>/<issue-number>-<kebab-case-description>`, with type feat, fix, docs, test, refactor or chore.

## Scope and limitations

The scene validator checks common serialized structure errors, resource declarations/references, exact resource path casing, root-node count and parent paths. It is an early error detector, not a replacement for Godot's parser/importer.

The Markdown validator checks ordinary inline relative links and GitHub-style heading anchors. It does not parse every Markdown extension or reference-link syntax.

The main-scene smoke test loads `res://scenes/main.tscn`, verifies that its root instantiates as `Main`, adds it to the test scene tree, and asserts that the root is inside the tree and has completed its ready lifecycle. This verifies the current minimal main-scene startup contract. It does not prove UI quality, gameplay feel or the complete player journey.

The current main scene contains no UI nodes. Assertions for required UI nodes must be added with the feature that introduces that UI; they must not be guessed or imported from an unrelated, unmerged gameplay branch. Manual acceptance remains necessary for UI behavior and the complete player journey.

Markdown relative links may target any existing repository file; heading-anchor validation applies only when the target is a Markdown file.

The TSCN checker also accepts scene-instance nodes using instance=ExtResource(...), while still verifying that the referenced resource ID exists.

The Python validators use only the standard library; no extra Python packages are required.
