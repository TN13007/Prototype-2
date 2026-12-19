# Project Status and Handoff

**Project:** Text-based fantasy life simulation / RPG  
**Status:** Runtime/workflow foundation and reusable player-action slice implemented on the open PR #14 branch; context-sensitive NPC interaction slice is in progress in PR #40  
**Last reviewed:** 2026-12-20  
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

No player-facing gameplay slice is merged into `main` yet. PR #14 remains open and unmerged. [PR #39](https://github.com/TN13007/Prototype-2/pull/39) was merged into the PR #14 branch, replacing the fixed first-day sequence with reusable Train/Rest actions. Issue #34 adds a separate context-filtered NPC interaction service on a branch stacked on the verified PR #14 head.

## Current product direction

The project is exploring a text-first fantasy life simulation RPG. The intended experience is a world that continues independently of the player, with time, NPC goals, relationships, memories and consequential choices.

The canonical product direction is [Game Vision](GDD.md). It is a living vision, not a frozen specification or a promise to implement every idea currently listed.

## Implemented feature status

- **WS-01 — Clock:** Implemented on `main`. See [feature specification](features/world-time/WS-01-clock.md).
- **WS-03 — Time Progression:** Partial on `main`; reusable Train/Rest actions are implemented on the unmerged PR #14 branch. See [feature status](features/FEATURE-STATUS.md#ws-03-time-progression).
- **PC-02 / PC-03 / PC-05:** Player training progress, fatigue and the first reusable actions are implemented on the unmerged PR #14 branch.
- **NPC-01 / NPC-05 / IS-02:** Generic NPC identity, Busy/Free state and immediate context-sensitive interactions are in progress under Issue #34.
- **WS-04 — World Tick:** Deferred. Time consumers own their reactions; no central tick scheduler exists.
- All catalogue entries not listed above remain Vision until scope is selected and implementation begins.

The [Feature Status Register](features/FEATURE-STATUS.md) is the single source of truth for every feature's current status.

## Current milestone

- **Milestone:** Validate one contextual NPC interaction on top of the reusable player-action slice.
- **MUST:** NPC profile identity is data-driven; NPC state owns Busy/Free; available interactions are filtered by that state; execution revalidates availability; greeting produces different responses; accepted help changes the NPC to Busy.
- **SHOULD:** Keep the test UI small and make the contextual list visible without introducing a global action framework.
- **COULD:** Refine interaction copy after owner playtest.
- **WON'T:** Add relationship scores, memory, schedules, goals, autonomy, world tick, generic dialogue, generic action registry, map, inventory, combat or save/load. NPC interactions do not advance WorldClock in this prototype slice.

## Canonical product and feature documents

- [Game Vision (GDD)](GDD.md) — product direction, player experience, world rules and illustrative journeys.
- [Feature Catalogue](features/FEATURE-CATALOG.md) — candidate capability index; not approved scope.
- [Feature Status Register](features/FEATURE-STATUS.md) — authoritative current status for every catalogue feature.
- [System Dependencies](SYSTEM-DEPENDENCIES.md) — candidate dependency hypotheses, not an implementation roadmap.

## Next handoff

- **Next action:** Owner-playtest [PR #40](https://github.com/TN13007/Prototype-2/pull/40): Busy/Free filtering, greeting responses and the help interaction's state transition.
- **Starting point:** [PR #40](https://github.com/TN13007/Prototype-2/pull/40), branch `feat/34-stateful-npc-interactions`, is stacked on PR #14 head `d139ab09df4dd619f1317016369bf24466db646b` and currently verified through head `7e0011cf9b8e719529d1d92af664d41380cef1f3`; PR #14 remains open and unmerged.
- **Important:** PR #39 is already merged into PR #14's branch. Do not merge PR #14 or PR #40 without explicit owner authorization.
- **Acceptance:** Automated checks cover contextual interaction availability, context-sensitive greeting, state mutation, rejection of a repeated help request while Busy, and main-scene NPC UI smoke assertions; full CI passed in [run #72](https://github.com/TN13007/Prototype-2/actions/runs/50523969833) on exact head `7e0011cf9b8e719529d1d92af664d41380cef1f3`. Manual UI playtest remains separate and is still pending.
- **Not included yet:** NPC autonomy, relationships, memory, schedules, branching dialogue, reusable quest authoring, inventory, map, combat and save/load.

## Verification baseline

| Check | Result on `main` |
|---|---|
| Unified repository validation and validator tests | Passed in [CI run #39](https://github.com/TN13007/Prototype-2/actions/runs/50061691830) for commit `0837112149a0990b9f683a69a1ecf83beacaaa4e` |
| Godot import and .NET Release build | Passed in [CI run #39](https://github.com/TN13007/Prototype-2/actions/runs/50061691830) |
| Deterministic WorldClock checks | Passed in [CI run #39](https://github.com/TN13007/Prototype-2/actions/runs/50061691830) |
| Main-scene root instantiation and ready-lifecycle smoke test | Passed in [CI run #39](https://github.com/TN13007/Prototype-2/actions/runs/50061691830) |
| PR #14 player-action slice | Passed in [CI run #70](https://github.com/TN13007/Prototype-2/actions/runs/50522201763) on exact head `d139ab09df4dd619f1317016369bf24466db646b` |
| PR #40 NPC interaction slice | Passed in [CI run #72](https://github.com/TN13007/Prototype-2/actions/runs/50523969833) on exact head `7e0011cf9b8e719529d1d92af664d41380cef1f3` |
| Manual Train/Rest playtest | Owner previously reported successful test |
| Manual NPC interaction playtest | Pending owner acceptance |

## Workflow completion and tracking

- [PR #9](https://github.com/TN13007/Prototype-2/pull/9) is merged. Its technical quality gates and CI baseline are now part of `main`.
- [Issue #8](https://github.com/TN13007/Prototype-2/issues/8) is complete and closed; workflow enforcement was delivered by PR #9.
- [Issue #11](https://github.com/TN13007/Prototype-2/issues/11) is complete and closed; its playbook and templates were delivered through PR #12, integrated into PR #9 before merge.
- Post-merge project-status synchronization was completed in [PR #13](https://github.com/TN13007/Prototype-2/pull/13), merged at `0837112149a0990b9f683a69a1ecf83beacaaa4e`; CI #38 and main push CI #39 passed.
