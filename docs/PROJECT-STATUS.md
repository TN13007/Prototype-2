# Project Status and Handoff

**Project:** Text-based fantasy life simulation / RPG  
**Status:** First runtime foundation implemented; first player-facing scenario is under review  
**Last reviewed:** 2026-12-17  
**Default branch:** main

## Implemented baseline

- Godot 4.7.2 .NET starter project and C# project targeting .NET 10.
- Deterministic `WorldClock` with elapsed minutes, one-based day number, hour/minute queries and explicit minute advancement.
- `WorldClock` rejects invalid initial time, negative advancement and arithmetic overflow; emits one time-change notification after a successful non-zero advance.
- Deterministic checks for clock initialization, advancement, day rollover, notifications and invalid inputs.
- Generic workflow, AI instructions, project management and QA/QC guidance.
- Godot-specific development, testing, asset and release guides.
- GitHub Issue/PR templates and baseline CI.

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

- **Milestone:** Connect the first authored player journey to the existing time foundation.
- **MUST:** Verify the linear first-day scenario in [PR #6](https://github.com/TN13007/Prototype-2/pull/6), including action order, time changes and completion after sleep.
- **SHOULD:** Use that scenario to learn what reusable action/time progression behavior is actually needed.
- **COULD:** Refine additional player journeys and the Vision-level feature catalogue.
- **WON'T:** Build a full map, needs/economy simulation, combat system or general-purpose quest framework as part of this narrow slice.

## Canonical product and feature documents

- [Game Vision (GDD)](GDD.md) — product direction, player experience, world rules and illustrative journeys.
- [Feature Catalogue](features/FEATURE-CATALOG.md) — candidate capability index; not approved scope.
- [Feature Status Register](features/FEATURE-STATUS.md) — authoritative current status for every catalogue feature.
- [System Dependencies](SYSTEM-DEPENDENCIES.md) — candidate dependency hypotheses, not an implementation roadmap.

## Next handoff

- **Next action:** Review [PR #6](https://github.com/TN13007/Prototype-2/pull/6), run the scenario in Godot and verify the displayed text, action order and time changes.
- **Reason:** Automated checks can cover deterministic scenario progression, but only a manual playtest can confirm the UI is readable and behaves correctly in the editor/runtime.
- **Acceptance:** WorldClock and scenario checks pass; Godot import/build/headless checks pass; manual UI playtest is recorded by the owner.
- **Not included yet:** Branching dialogue, reusable quest authoring, NPC simulation, inventory, map, combat and save/load.

## Verification baseline

| Check | Result on `main` |
|---|---|
| Deterministic WorldClock checks | Passed in [CI run for main commit `a22aa17`](https://github.com/TN13007/Prototype-2/actions/runs/50043136176) |
| First-day scenario checks | Pending PR #6; not part of the main baseline |
| Godot import/build/headless checks | Passed in [CI run for main commit `a22aa17`](https://github.com/TN13007/Prototype-2/actions/runs/50043136176) |
| Manual scenario playtest | Pending owner review of PR #6 |
