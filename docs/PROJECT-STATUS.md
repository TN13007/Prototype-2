# Project Status and Handoff

**Project:** Text-based fantasy life simulation / RPG  
**Status:** Runtime foundation and repository workflow baseline implemented; first player-facing scenario is not yet integrated into `main`  
**Last reviewed:** 2026-12-17  
**Default branch:** main

## Implemented baseline

- Godot 4.7.2 .NET starter project and C# project targeting .NET 10.
- Deterministic `WorldClock` with elapsed minutes, one-based day number, hour/minute queries and explicit minute advancement.
- `WorldClock` rejects invalid initial time, negative advancement and arithmetic overflow; emits one time-change notification after a successful non-zero advance.
- Deterministic checks for clock initialization, advancement, day rollover, notifications and invalid inputs.
- Canonical development workflow in [`docs/WORKFLOW.md`](WORKFLOW.md), with `AGENTS.md` as the mandatory agent entry point and `CONTRIBUTING.md` as the contributor-facing summary.
- Repository quality gates: unified validator, validator unit tests, Godot scene/resource and C# naming checks, Markdown link/anchor checks, and main-scene runtime smoke test.
- GitHub Actions CI runs the repository validation pipeline on pull requests, including stacked pull requests.
- Godot-specific development, testing, asset and release guides.
- GitHub Issue/PR templates and project-planning documentation.

The workflow and validation baseline was integrated by [PR #9](https://github.com/TN13007/Prototype-2/pull/9), merged into `main` at commit `f1cda7ae1b207072190fe22053967bd2cddccf39`.

No player-facing gameplay scenario is merged into `main` yet.

## Current product direction

The project is exploring a text-first fantasy life simulation RPG. The intended experience is a world that continues independently of the player, with time, NPC goals, relationships, memories and consequential choices.

The canonical product direction is [Game Vision](GDD.md). It is a living vision, not a frozen specification or a promise to implement every idea currently listed.

## Implemented feature status

- **WS-01 — Clock:** Implemented on `main`. See [feature specification](features/world-time/WS-01-clock.md).
- **WS-03 — Time Progression:** Partial on `main`; the clock can be advanced explicitly, but reusable player actions and waiting are not implemented. See [feature status](features/FEATURE-STATUS.md#ws-03-time-progression).
- **WS-04 — World Tick:** Deferred. Time consumers own their reactions; no central tick scheduler exists.
- All other catalogue entries remain Vision until scope is selected and implementation begins.

The [Feature Status Register](features/FEATURE-STATUS.md) is the single source of truth for every feature's current status.

## Current milestone

- **Milestone:** Integrate and verify the first authored player journey against the merged runtime/workflow baseline.
- **MUST:** Reconcile the first-day scenario work from [PR #6](https://github.com/TN13007/Prototype-2/pull/6) with current `main`; verify action order, time changes and completion after sleep.
- **SHOULD:** Use the scenario to identify the smallest reusable action/time-progression behavior actually needed.
- **COULD:** Refine additional player journeys and the Vision-level feature catalogue.
- **WON'T:** Build a full map, needs/economy simulation, combat system or general-purpose quest framework as part of this narrow slice.

## Canonical product and feature documents

- [Game Vision (GDD)](GDD.md) — product direction, player experience, world rules and illustrative journeys.
- [Feature Catalogue](features/FEATURE-CATALOG.md) — candidate capability index; not approved scope.
- [Feature Status Register](features/FEATURE-STATUS.md) — authoritative current status for every catalogue feature.
- [System Dependencies](SYSTEM-DEPENDENCIES.md) — candidate dependency hypotheses, not an implementation roadmap.

## Next handoff

- **Next action:** Perform Context Check and preview for [Issue #10](https://github.com/TN13007/Prototype-2/issues/10) before implementation.
- **Starting point:** Use the latest `main` baseline. Inspect the current `Main`, `WorldClock`, scenes, deterministic checks and project configuration; compare them with the first-day scenario work in PR #6.
- **Important:** PR #6 is an older, diverged draft and must not be merged as-is. Treat it as reference material; reconcile its intended scenario behavior with current `main` on a fresh issue branch.
- **Acceptance:** Preserve the agreed first-day action order, displayed text, labels, durations and completion behavior unless the owner approves a behavior change. Automated checks must cover intermediate transitions and final time; Godot import/build/headless checks must pass; manual UI playtest must be recorded by the owner.
- **Not included yet:** Branching dialogue, reusable quest authoring, NPC simulation, inventory, map, combat and save/load.

## Verification baseline

| Check | Result on `main` |
|---|---|
| Unified repository validation and validator tests | Passed in [CI run #37](https://github.com/TN13007/Prototype-2/actions/runs/50059163593) for commit `f1cda7ae1b207072190fe22053967bd2cddccf39` |
| Godot import and .NET Release build | Passed in [CI run #37](https://github.com/TN13007/Prototype-2/actions/runs/50059163593) |
| Deterministic WorldClock checks | Passed in [CI run #37](https://github.com/TN13007/Prototype-2/actions/runs/50059163593) |
| Main-scene root instantiation and ready-lifecycle smoke test | Passed in [CI run #37](https://github.com/TN13007/Prototype-2/actions/runs/50059163593) |
| First-day scenario checks | Not part of the current `main` baseline; pending Issue #10 |
| Manual first-day scenario playtest | Not run; pending scenario/UI integration |

## Workflow completion and tracking

- [PR #9](https://github.com/TN13007/Prototype-2/pull/9) is merged. Its technical quality gates and CI baseline are now part of `main`.
- [Issue #8](https://github.com/TN13007/Prototype-2/issues/8) tracks the workflow enforcement work delivered by PR #9.
- [Issue #11](https://github.com/TN13007/Prototype-2/issues/11) tracks the operational workflow playbook and its templates. Its documentation work was delivered through PR #12, which was integrated into PR #9 before the merge.
- This status update records the required post-merge synchronization. Close the tracking issues only after this update is merged and their acceptance criteria are confirmed complete.
