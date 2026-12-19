# Instructions for Coding Agents

These instructions apply to coding agents working in this repository.

## Mandatory entry point

Before any repository task, read:
1. `README.md`
2. `AGENTS.md`
3. `CONTRIBUTING.md`
4. `docs/WORKFLOW.md` — the canonical end-to-end workflow
5. `docs/PROJECT-STATUS.md`
6. `docs/VALIDATION.md`

Then inspect the active Issue, related PRs, relevant product/technical/testing/asset documents and the actual code/scenes/resources/tests/configuration affected by the task.

Follow every applicable phase in `docs/WORKFLOW.md`: Context Check → Objective → Predict & Plan → Concept Walk → Preview → Approval Gate → Implement → Verify → Reflect → Integrate / Document / Handoff. Use the short path only for trivial, reversible edits. Significant work requires a preview before implementation.

## Repository agent assets

Read [Agent Tooling](docs/AGENT-TOOLING.md) when setting up or using a coding agent in this repository.

Use the repo-local skills when their triggers apply:
- `repo-planning`: before meaningful feature, bug, architecture, or cross-file work; complete discovery, plan, preview and approval gate before implementation.
- `godot-verification`: when changing C#, scenes, resources, project configuration, tests or build/validation behavior.
- `pr-handoff`: before presenting substantial work for review; synchronize documentation and verify CI on the exact latest PR head.

The skills augment this file and `docs/WORKFLOW.md`; they do not override them. If a tool cannot discover `.agents/skills/`, use the corresponding workflow section and templates directly.

## Repository evidence

- The default-branch implementation is the current baseline. Issues, plans, feature catalogue entries and unmerged PRs are proposals until merged.
- Inspect serialized Godot scenes/resources, scripts, project configuration, callers and tests. Trace the actual execution/data flow; do not infer behavior from names or documentation alone.
- Before Godot edits, inspect the owning scene/resource, node hierarchy, exported properties, signals, input mappings, resource UIDs and all relevant references.
- Preserve stable resource references and serialized identifiers. Do not edit generated `.godot/`, `bin/` or `obj/` content. Do not delete `.uid` or `.import` metadata as generic cleanup.
- Preserve unrelated local changes. Never reset, clean, overwrite or stage unrelated user work. If local state is inaccessible, state that limitation.

## Implementation guardrails

- Prioritize player journey and gameplay value; prefer a small complete vertical slice.
- Keep responsibilities cohesive and close to the behavior owner.
- Avoid speculative managers, interfaces, factories, repositories, service locators, event buses, architecture layers and dependencies without a concrete requirement.
- Preserve public contracts, scene paths, resource references, input actions and serialized IDs unless an approved change/migration requires otherwise.
- Avoid unrelated refactoring and generated-file churn.
- Test deterministic rules and meaningful integration boundaries.
- Separate definite bugs, conditional risks and optional improvements in reviews.
- After two unsuccessful repairs of the same failure, stop patching and follow the diagnostic stop rule in the canonical workflow.

## Ownership and approval

The agent owns repository exploration, technical investigation, implementation, tests, debugging, diff review, documentation synchronization, branch/PR maintenance and CI repair.

Ask the owner before changing product/gameplay intent, public or cross-system contracts, persisted formats/migrations, hard-to-reverse architecture/dependencies, or established user-visible behavior. Do not interrupt for small reversible implementation details; state the assumption and proceed. Never merge without explicit owner authorization.

## Verification and reporting

Use `docs/VALIDATION.md` for the authoritative automated validation command and scope. Keep static checks, unit tests, Godot import/build, integration/smoke checks, end-to-end checks and manual playtesting distinct. Report exact branch and commit SHA, environment, commands/scenarios and Passed / Failed / Blocked / Skipped / Not run states. CI must pass on the exact latest PR head.

A successful compile is not proof of gameplay correctness, UI quality, input behavior or game feel. Never claim a check passed without evidence for that exact result.
