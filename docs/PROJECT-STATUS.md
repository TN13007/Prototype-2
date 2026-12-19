# Project Status and Handoff

**Project:** Text-based fantasy life simulation / RPG  
**Status:** Runtime foundation and repository workflow baseline implemented; reusable player-action slice is in progress in stacked PR #39  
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

The workflow and validation baseline was integrated by [PR #9](https://github.com/TN13007/Prototype-2/pull/9), merged into `main` at commit `0837112149a0990b9f683a69a1ecf83beacaaa4e`.

No player-facing gameplay scenario is merged into `main` yet. PR #14 contains the earlier linear first-day scenario; [PR #39](https://github.com/TN13007/Prototype-2/pull/39) stacks an approved reusable player-action loop on that branch and replaces the fixed sequence. Both remain outside `main` until merged.

## Current product direction

The project is exploring a text-first fantasy life simulation RPG. The intended experience is a world that continues independently of the player, with time, NPC goals, relationships, memories and consequential choices.

The canonical product direction is [Game Vision](GDD.md). It is a living vision, not a frozen specification or a promise to implement every idea currently listed.

## Implemented feature status

- **WS-01 — Clock:** Implemented on `main`. See [feature specification](features/world-time/WS-01-clock.md).
- **WS-03 — Time Progression:** Partial on `main`; reusable player actions are in progress in [PR #39](https://github.com/TN13007/Prototype-2/pull/39). See [feature status](features/FEATURE-STATUS.md#ws-03-time-progression).
- **PC-02 / PC-03 / PC-05:** Player training progress, fatigue and the first reusable actions are in progress in [PR #39](https://github.com/TN13007/Prototype-2/pull/39).
- **WS-04 — World Tick:** Deferred. Time consumers own their reactions; no central tick scheduler exists.
- All other catalogue entries remain Vision until scope is selected and implementation begins.

The [Feature Status Register](features/FEATURE-STATUS.md) is the single source of truth for every feature's current status.

## Current milestone

- **Milestone:** Deliver a reusable player-action loop with player-owned outcomes.
- **MUST:** Player can choose Train or Rest; availability is recalculated from fatigue; accepted actions update PlayerState and WorldClock exactly once; rejected actions change neither.
- **SHOULD:** Keep the UI temporary and test the action pipeline without introducing NPC/social systems yet.
- **COULD:** Refine activity copy and initial balance after owner playtest.
- **WON'T:** Add NPC reactions, relationship/memory, schedules, world tick, map, inventory, combat or save/load in this increment.

## Canonical product and feature documents

- [Game Vision (GDD)](GDD.md) — product direction, player experience, world rules and illustrative journeys.
- [Feature Catalogue](features/FEATURE-CATALOG.md) — candidate capability index; not approved scope.
- [Feature Status Register](features/FEATURE-STATUS.md) — authoritative current status for every catalogue feature.
- [System Dependencies](SYSTEM-DEPENDENCIES.md) — candidate dependency hypotheses, not an implementation roadmap.

## Next handoff

- **Next action:** Complete full CI for [PR #39](https://github.com/TN13007/Prototype-2/pull/39), then owner-playtest Train/Rest availability, state changes and clock progression.
- **Starting point:** PR #39 is stacked on PR #14 head `3b9c83c7b478e7636d1a7b5e14c6f13e21d48ef3`; it replaces the fixed nine-step sequence with a small repeatable action list.
- **Important:** PR #14 remains open and unmerged. PR #39 must be reviewed against its stacked base; neither PR is merged into `main` without explicit owner authorization.
- **Acceptance:** Automated checks cover available/unavailable actions, player state changes, time costs and clock overflow. Godot import/build/headless smoke test must pass; manual UI playtest remains separate.
- **Not included yet:** Branching dialogue, reusable quest authoring, NPC simulation, inventory, map, combat and save/load.

## Verification baseline

| Check | Result on `main` |
|---|---|
| Unified repository validation and validator tests | Passed in [CI run #39](https://github.com/TN13007/Prototype-2/actions/runs/50061691830) for commit `0837112149a0990b9f683a69a1ecf83beacaaa4e` |
| Godot import and .NET Release build | Passed in [CI run #39](https://github.com/TN13007/Prototype-2/actions/runs/50061691830) |
| Deterministic WorldClock checks | Passed in [CI run #39](https://github.com/TN13007/Prototype-2/actions/runs/50061691830) |
| Main-scene root instantiation and ready-lifecycle smoke test | Passed in [CI run #39](https://github.com/TN13007/Prototype-2/actions/runs/50061691830) |
| First-day scenario checks | Not part of the current `main` baseline; included in PR #14 and pending CI |
| Manual first-day scenario playtest | Not run; required before PR #14 is ready for owner acceptance |

## Workflow completion and tracking

- [PR #9](https://github.com/TN13007/Prototype-2/pull/9) is merged. Its technical quality gates and CI baseline are now part of `main`.
- [Issue #8](https://github.com/TN13007/Prototype-2/issues/8) is complete and closed; workflow enforcement was delivered by PR #9.
- [Issue #11](https://github.com/TN13007/Prototype-2/issues/11) is complete and closed; its playbook and templates were delivered through PR #12, integrated into PR #9 before merge.
- Post-merge project-status synchronization was completed in [PR #13](https://github.com/TN13007/Prototype-2/pull/13), merged at `0837112149a0990b9f683a69a1ecf83beacaaa4e`; CI #38 and main push CI #39 passed.
