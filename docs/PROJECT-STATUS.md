# Project Status and Handoff

**Project:** Text-based fantasy life simulation / RPG  
**Status:** Product foundation and player-journey discovery  
**Last reviewed:** 2026-12-17  
**Default branch:** main  
**Design branch:** docs/1-gdd-dependency-map

## Implemented baseline

- Godot 4.7.2 .NET starter project.
- C# project targeting .NET 10.
- Minimal main scene and script.
- Generic workflow, AI instructions, project management and QA/QC guidance.
- Godot-specific development, testing, asset and release guides.
- GitHub Issue/PR templates and baseline CI.

No game-specific gameplay system is implemented yet.

## Current design direction

The product is a text-first fantasy life simulation RPG. The player enters a world that continues to operate independently, with time represented in hours and minutes. NPCs can act away from the player, pursue their own goals, interact with one another and remember meaningful events. Relationships are grounded primarily in those memories.

The world follows consistent rules. The player is responsible for time, preparation, health and risk; the simulation does not automatically protect them from poor decisions.

See [Game Design Document](GDD.md) for the current product foundation and the first illustrative player journey.

## Current milestone

- **Milestone:** Establish the intended player experience through concrete journeys.
- **Tracking Issue:** #1 — Define the initial product foundation.
- **MUST:** Record the established world rules and collect several representative player journeys.
- **SHOULD:** Compare journeys to identify repeated rules, important variations and consequences.
- **COULD:** Explore setting details, NPC examples, locations and character builds.
- **WON'T:** Finalize a large feature catalogue, system architecture or dependency-first implementation roadmap before the player journeys clarify what the game needs.

## Canonical design documents

- [Game Design Document](GDD.md) — current product foundation and illustrative journey.
- [Feature Catalogue](FEATURE-CATALOG.md) — exploratory draft; not accepted scope.
- [System Dependencies and Development Order](SYSTEM-DEPENDENCIES.md) — exploratory draft; not an approved implementation roadmap.

## Next handoff

- **Next action:** Add more concrete player-journey examples.
- **Reason:** One example is not enough to distinguish the game's recurring rules from details unique to a single situation.
- **Acceptance:** Several journeys describe player actions, independent NPC activity, world-state changes and later consequences. Use them to derive the minimum required gameplay capabilities.
- **Owner decision required:** The project owner will provide or review additional journey examples before system decomposition.

## Verification baseline

| Check | Result |
|---|---|
| Documentation cross-reference review | Required before PR |
| Product decisions | Recorded in GDD; open questions remain explicit |
| Feature catalogue / dependency map | Exploratory only; not accepted |
| Godot import/build/headless checks | Not applicable to documentation-only changes |
| Manual gameplay playtest | Not applicable; no gameplay implemented |
