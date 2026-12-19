# Feature Status Register

**Authority:** This file is the single source of truth for the current implementation status of every feature in the catalogue.

Statuses describe the latest state on the default branch (`main`), unless an entry explicitly links to an open PR. An open PR is not part of the implemented baseline.

## Status definitions

- **Vision:** A candidate capability in the product vision. It is not approved scope and has no implementation commitment.
- **Planned:** Selected for implementation with an agreed outcome and acceptance criteria, but work has not started.
- **In progress:** Implementation is underway on a tracked branch or PR.
- **Partial:** Some behavior exists on `main`, but the feature's completion intent is not met.
- **Implemented:** The defined behavior exists on `main` and has relevant verification evidence.
- **Deferred:** Deliberately postponed; do not implement until the reason is revisited.
- **Removed:** No longer part of the current vision.

A feature moves to **Implemented** only after its behavior is merged into `main` and the relevant verification is recorded. Code on an unmerged PR does not qualify.

## WS — World Time

### WS-01 Clock

**Status:** Implemented

WorldClock is on main. It exposes elapsed minutes, day number, hour and minute; accepts non-negative minute advances; rejects invalid initial time and overflow; and emits one time-change event for a successful non-zero advance.

**Feature document:** [WS-01 — Clock](world-time/WS-01-clock.md)

**Evidence:** [Implementation](../../scripts/WorldClock.cs) · [Deterministic checks](../../tests/world_clock_checks/Program.cs) · [Merged PR #4](https://github.com/TN13007/Prototype-2/pull/4) · [CI on main](https://github.com/TN13007/Prototype-2/actions/runs/50043136176) — passed

### WS-02 Calendar

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### WS-03 Time progression

**Status:** Partial on `main`; implemented on the unmerged [PR #14](https://github.com/TN13007/Prototype-2/pull/14) branch

The current `main` baseline supports explicit clock advancement but does not yet contain a reusable player-facing action flow. The PR #14 branch adds a repeatable Train/Rest slice; it remains outside the implemented baseline until PR #14 is merged.

**Feature document:** [WS-03 — Time Progression](world-time/WS-03-time-progression.md)

**Evidence:** [WorldClock API](../../scripts/WorldClock.cs) · [Player action implementation](../../scripts/PlayerActionService.cs) · [PR #39](https://github.com/TN13007/Prototype-2/pull/39) · [PR #14](https://github.com/TN13007/Prototype-2/pull/14)

### WS-04 World tick

**Status:** Deferred

WorldClock does not orchestrate NPCs, schedules or events. Consumers own their reactions to time changes. Revisit only when a concrete cross-system ordering requirement exists.

**Evidence:** No central world-tick implementation exists on main.

## WM — World Map & Locations

### WM-01 World areas

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### WM-02 Locations

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### WM-03 Travel

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### WM-04 Access conditions

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

## PC — Player Character

### PC-01 Identity

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### PC-02 Attributes

**Status:** In progress on the unmerged [PR #14](https://github.com/TN13007/Prototype-2/pull/14) branch

`PlayerState` currently tracks a small training-progress value for the first action slice. This is not the complete attribute model.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### PC-03 Condition

**Status:** In progress on the unmerged [PR #14](https://github.com/TN13007/Prototype-2/pull/14) branch

`PlayerState` currently tracks fatigue on a 0–100 scale for the first action slice. This is not a complete needs or condition simulation.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### PC-04 Needs

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### PC-05 Personal actions

**Status:** In progress on the unmerged [PR #14](https://github.com/TN13007/Prototype-2/pull/14) branch

The first reusable player action flow supports Train and Rest with availability, validation, time costs and player-owned outcomes.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

## NPC — NPC Simulation

### NPC-01 NPC profiles

**Status:** In progress in [PR #40](https://github.com/TN13007/Prototype-2/pull/40)

A minimal NPC profile provides stable identity data independently from runtime state and interaction rules. The current slice uses one generic sample NPC; it does not special-case a family member or other named character.

**Evidence:** [PR #40](https://github.com/TN13007/Prototype-2/pull/40) · [NpcProfile](../../scripts/NpcProfile.cs)

### NPC-02 Autonomous behavior

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### NPC-03 Personal goals

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### NPC-04 NPC condition

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### NPC-05 Reactions

**Status:** In progress in Issue [#35](https://github.com/TN13007/Prototype-2/issues/35)

A narrow interaction service filters actions against the selected NPC's Busy/Free state and revalidates execution. The first social consequence records an accepted help promise, the NPC's direct knowledge and selective memory; a later Greet can react to that memory. This is not full NPC autonomy or a general dialogue system.

**Evidence:** [Issue #35](https://github.com/TN13007/Prototype-2/issues/35) · [NpcInteractionService](../../scripts/NpcInteractionService.cs) · [NpcMemory](../../scripts/NpcMemory.cs)

## NP — Needs & Personality

### NP-01 Survival needs

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### NP-02 Social needs

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### NP-03 Personality traits

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### NP-04 Motivation

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

## SC — Schedule

### SC-01 Daily schedule

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### SC-02 Location timetable

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### SC-03 Schedule execution

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### SC-04 Schedule deviation

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

## SR — Social Relations

### SR-01 Relationship links

**Status:** In progress in Issue [#35](https://github.com/TN13007/Prototype-2/issues/35)

A minimal relationship state stores event-backed facts for one character pair. It does not calculate affinity, trust or a numeric relationship score.

**Evidence:** [Issue #35](https://github.com/TN13007/Prototype-2/issues/35) · [RelationshipState](../../scripts/RelationshipState.cs)

### SR-02 Affinity

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### SR-03 Trust

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### SR-04 Attitude

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### SR-05 Relationship history

**Status:** In progress in Issue [#35](https://github.com/TN13007/Prototype-2/issues/35)

The first recorded relationship fact is an NPC's accepted promise to help the player. The fact is tied to one immutable event ID and cannot be applied twice.

**Evidence:** [Issue #35](https://github.com/TN13007/Prototype-2/issues/35) · [SocialEvent](../../scripts/SocialEvent.cs) · [RelationshipState](../../scripts/RelationshipState.cs)

## IS — Interaction System

### IS-01 Location interactions

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### IS-02 Character interactions

**Status:** In progress in [PR #40](https://github.com/TN13007/Prototype-2/pull/40)

The current prototype presents only interactions available for the selected NPC's current context. This is a narrow first slice, not the complete character-interaction system.

**Evidence:** [PR #40](https://github.com/TN13007/Prototype-2/pull/40) · [NpcInteractionService](../../scripts/NpcInteractionService.cs)

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### IS-03 Item interactions

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### IS-04 Requirements and costs

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### IS-05 Action resolution

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

## DL — Dialogue System

### DL-01 Conversation flow

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### DL-02 Dialogue choices

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### DL-03 Conditional dialogue

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### DL-04 Contextual dialogue

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

## EQ — Event & Quest System

### EQ-01 Emergent events

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### EQ-02 Authored events

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### EQ-03 Objectives and quests

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### EQ-04 Event chains

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### EQ-05 Trigger conditions

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

## NC — Narrative & Choices

### NC-01 Player decisions

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### NC-02 Branching

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### NC-03 Persistent consequences

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### NC-04 Emergent narrative presentation

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

## IV — Inventory & Items

### IV-01 Inventory

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### IV-02 Item definitions

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### IV-03 Item use

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### IV-04 Item transfer

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

## SP — Skills & Progression

### SP-01 Skill definitions

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### SP-02 Skill growth

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### SP-03 Skill requirements

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### SP-04 Character progression

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

## EC — Economy

### EC-01 Currency

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### EC-02 Shops

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### EC-03 Pricing

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### EC-04 Income

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

## CB — Conflict & Combat

### CB-01 Conflict initiation

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### CB-02 Combat resolution

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### CB-03 Injury outcomes

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### CB-04 Social consequences

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

## UI — UI & Presentation

### UI-01 Main game view

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### UI-02 Text presentation

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### UI-03 Dialogue interface

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### UI-04 Character status

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### UI-05 World navigation UI

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

## SL — Save & Load

### SL-01 Save state

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### SL-02 Load state

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### SL-03 Save slots

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### SL-04 State consistency

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

## CA — Content Authoring

### CA-01 NPC authoring

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### CA-02 Location authoring

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### CA-03 Dialogue authoring

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### CA-04 Event authoring

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

### CA-05 Content validation

**Status:** Vision

Candidate capability only. No implementation scope or acceptance criteria have been approved.

**Evidence:** See [Game Vision](../GDD.md) and [Feature Catalogue](FEATURE-CATALOG.md).

