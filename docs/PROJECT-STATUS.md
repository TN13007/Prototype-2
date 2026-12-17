# Project Status and Handoff

**Project:** Text-based fantasy life simulation / RPG  
**Status:** First linear scenario slice implemented on PR #5; pending owner review  
**Last reviewed:** 2026-12-17  
**Default branch:** main

## Implemented baseline

- Godot 4.7.2 .NET starter project and C# project targeting .NET 10.
- Minimal main scene replaced by a visible first-day scenario interface in PR #5.
- Deterministic WorldClock with elapsed minutes, day rollover and a generic time-change notification.
- Linear first-day scenario that advances the clock through authored actions and ends after sleep.
- Generic workflow, AI instructions, project management and QA/QC guidance.
- Godot-specific development, testing, asset and release guides.
- GitHub Issue/PR templates and baseline CI.

The scenario is a controlled vertical slice for testing the connection between narrative presentation, player actions and in-game time. Its linear sequence does not establish that all future player journeys must be linear.

## Current design direction

The product is a text-first fantasy life simulation RPG. The player enters a world that continues to operate independently, with time represented in hours and minutes. NPCs can act away from the player, pursue their own goals, interact with one another and remember meaningful events. Relationships are grounded primarily in those memories.

The world follows consistent rules. The player is responsible for time, preparation, health and risk; the simulation does not automatically protect them from poor decisions.

See [Game Design Document](GDD.md) for the current product foundation and illustrative player journeys.

## Current milestone

- **Milestone:** Build the first independently verifiable gameplay slice.
- **MUST:** Connect authored player actions to time advancement and present the resulting narrative state.
- **SHOULD:** Use the first slice to identify the smallest useful NPC/dialogue/event integration.
- **COULD:** Add further player journeys and refine the exploratory feature catalogue.
- **WON'T:** Build a full map, needs/economy simulation, combat system or general-purpose quest framework in this slice.

## Canonical design documents

- [Game Design Document](GDD.md) — current product foundation and illustrative journeys.
- [Feature Catalogue](FEATURE-CATALOG.md) — exploratory draft; not accepted scope.
- [System Dependencies and Development Order](SYSTEM-DEPENDENCIES.md) — exploratory draft; not an approved implementation roadmap.

## Next handoff

- **Next action:** Review [PR #5](https://github.com/TN13007/Prototype-2/pull/5), run the scenario in Godot and verify the displayed text, action order and time changes.
- **Reason:** Automated checks cover deterministic scenario progression, but only a manual playtest can confirm the UI is readable and behaves correctly in the editor/runtime.
- **Acceptance:** WorldClock and scenario checks pass; Godot import/build/headless checks pass; manual UI playtest is recorded by the owner.
- **Not included yet:** Branching dialogue, reusable quest authoring, NPC simulation, inventory, map, combat and save/load.

## Verification baseline

| Check | Result |
|---|---|
| Deterministic WorldClock checks | Included in CI |
| Deterministic first-day scenario checks | Included in PR #5 |
| Godot import/build/headless checks | Required on PR #5 |
| Manual scenario playtest | Pending owner review |
