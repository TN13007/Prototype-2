# Godot Testing and Playtest Guide

A successful C# build is necessary but not sufficient. Choose checks based on the changed boundary and risk.

## Automated baseline

Use the unified repository command documented in [Repository Validation](VALIDATION.md). That document is authoritative for the command, prerequisites and automated steps.

The current main-scene smoke test verifies that the configured main scene can load and instantiate its C# root script. It does not establish that the UI is wired correctly, that player input works, or that a complete player journey behaves correctly.

Do not use the old generic `godot --headless --path . --quit-after 3` command as evidence of a feature-specific smoke test. A short process lifetime alone does not assert the intended scene, state or behavior.

## Unit tests

Add deterministic tests when rules can be tested without rendering or a live scene tree. Prefer testing observable behavior and domain rules. Do not create placeholder tests that assert nothing.

## Integration tests

Use real Godot nodes/resources when correctness depends on scene composition, signals, resource loading, node paths, lifecycle or persistence integration. Assert the relevant contract, not merely that the root node exists.

## End-to-end checks

When a change affects a player journey, verify the complete accepted path from its entry condition through player action to the expected visible result. Include interruption, repeat-input or failure paths when they are meaningful to the feature.

## Manual playtest

Manual acceptance is required when a change affects input/focus, movement/collision/physics/camera, animation/timing/visual readability, UI/dialogue, audio, scene transitions, pause/resume or player journey.

Record the exact build/commit, platform, preconditions, steps, expected result, observed result and evidence. State what was not tested. Do not claim manual acceptance based on headless checks.

## Regression selection

Re-test the changed journey and nearby systems that share its input, scene, resource, state or lifecycle boundaries. Avoid unrelated content unless a broad integration boundary changed.

## Export validation

For release candidates, install matching export templates, export the configured target platform and launch the exported build. Editor startup and headless smoke tests do not prove exported builds work.

## Related guidance

- [Working Workflow](WORKFLOW.md) defines planning, preview, approval and evidence reporting.
- [Quality Gates](QUALITY-GATES.md) defines verification levels and evidence rules.
- [Repository Validation](VALIDATION.md) defines the automated baseline.
