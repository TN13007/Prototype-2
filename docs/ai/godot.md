# Godot and C# Reference

Use [GODOT-DEVELOPMENT.md](../GODOT-DEVELOPMENT.md) as the canonical source for engine/tool versions, naming, project layout and C# conventions. Use [SYSTEM-LIFECYCLE.md](../SYSTEM-LIFECYCLE.md) when ownership or lifetime boundaries change.

## Scene and Resource ownership

- Treat scenes and Resources as authored Godot data; inspect the actual serialized files and references before editing.
- Preserve `.uid`, `.import`, resource paths and stable IDs. Do not remove them as generic cleanup.
- Keep scene composition and node wiring at the composition boundary; keep gameplay rules with the behavior owner.
- Separate reusable authored definitions from mutable per-run state. Avoid changing shared Resource state unless that lifetime/ownership is intentional.
- Pair signal subscriptions with reliable unsubscription. Account for late callbacks and scene exit when work can outlive the caller.
- Avoid dependencies on incidental node ordering or deep node paths when a stable reference or explicit dependency already exists.

## C# design

- Follow the repository's pinned Godot/.NET versions and existing style.
- Keep functions and scripts cohesive; do not add managers, interfaces, event buses or global autoloads without a concrete need.
- Validate data at system boundaries and make failure behavior explicit.
- Do not refactor unrelated code or perform repository-wide formatting as part of a narrow feature.

## Before and after a change

Inspect the owning scene/resource, hierarchy, exported properties, signals, input actions, UIDs and callers. After changes, run the relevant validator, Godot import/build and focused tests from [VALIDATION.md](../VALIDATION.md); open affected scenes in the editor when their visual composition matters.
