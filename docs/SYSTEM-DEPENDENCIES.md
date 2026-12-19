> **Vision hypothesis — not an approved architecture or roadmap.** This model records possible relationships between candidate capabilities. Its system boundaries, prerequisite edges and development layers are provisional and may be discarded or reshaped as player journeys reveal what the game actually needs.

# Candidate System Dependencies

**Status:** Vision hypothesis — validate against concrete player journeys before relying on it  
**Systems:** 18  
**Feature entries:** 79

This document answers: **what must exist before a system can work?** It deliberately separates hard prerequisites from optional integrations and authoring/tooling relationships.

## 1. Dependency vocabulary

- **Required runtime dependency:** The dependent system cannot deliver its defined behavior without the prerequisite capability or contract.
- **Optional integration:** The system can function without it; integration adds behavior or richer outcomes.
- **Content dependency:** A tool or content pipeline needs the data contract of another system to author/validate that content.
- **Presentation/persistence dependency:** UI or Save & Load must understand the state owned by other systems, but those systems do not require UI or persistence to simulate their rules.

An arrow `A → B` means **B depends on A**. It does not mean A depends on B.

Do not interpret an interaction edge as a build blocker. Two systems can exchange events through a narrow contract without requiring each other's full feature set.

## 2. Required runtime dependencies

| System being built | Required prerequisites | Why |
|---|---|---|
| WS — World Time | None | Owns the in-game clock and calendar. |
| WM — World Map & Locations | None | Owns area/location identity and connectivity. Opening hours can be integrated later. |
| PC — Player Character | WS, WM | Player actions need a world-time context and a current location. |
| NPC — NPC Simulation | WS, WM | Basic NPC state and autonomous activity need time and a place in the world. |
| NP — Needs & Personality | PC, NPC, WS | Needs and traits extend character state and change over time. |
| SC — Schedule | WS, WM, NPC | A schedule assigns time-based activities and destinations to NPCs. |
| SR — Social Relations | PC, NPC | Relationship records connect character identities. |
| IS — Interaction System | PC, NPC, WM, WS | Actions need an actor, a target/context, a location and time resolution. |
| DL — Dialogue System | IS, SR, PC, NPC | Conversations are character interactions whose options can depend on relationship state. |
| EQ — Event & Quest System | WS, WM, NPC, IS | Events evaluate world/time conditions and resolve through world actors and actions. |
| NC — Narrative & Choices | DL, EQ, SR | Branching narrative consumes dialogue, event outcomes and relationship context. |
| IV — Inventory & Items | PC, NPC, IS | Items belong to characters and are changed through validated actions. |
| SP — Skills & Progression | PC, NPC, IS | Skills extend character capabilities and can grow from activities. |
| EC — Economy | WS, WM, PC, NPC, IV, IS | Trading/income needs actors, location/time context, item ownership and action resolution. |
| CB — Conflict & Combat | PC, NPC, IS, SP, IV | Conflict resolves actions using actor capabilities and available items. |
| UI — UI & Presentation | PC, WM, IS, DL, EQ, NC, IV, SP, EC, CB, SR | The complete player-facing interface presents state and actions owned by gameplay systems. A mock UI can be built earlier. |
| SL — Save & Load | WS, WM, PC, NPC, NP, SC, SR, EQ, NC, IV, SP, EC, CB | Persistence must serialize and restore the state owned by each included stateful system. Add systems to the save schema when they become persistent. |
| CA — Content Authoring | NPC, WM, DL, EQ, IV, SP, EC, CB | Authoring/validation needs stable content schemas and references for the content types it edits. It is a production tool, not a runtime prerequisite. |

### Count

- **44 required gameplay/runtime dependency edges** across WS through CB and NC, excluding UI, SL and CA integration edges.
- **32 integration/tooling edges**: 11 UI presentation links, 13 persistence links and 8 content-authoring schema links.
- **76 documented dependency links in total**.

The counts describe the table above. They are not a measure of code size or implementation hours.

## 3. Dependency-first development layers

Use these layers to understand conceptual prerequisites, not as a mandatory implementation queue. A system can be built and verified before its real dependencies exist when the required information is represented by a small contract and deterministic fake/fixture. Choose work by the player-visible behavior it validates and the smallest useful slice; connect real systems as soon as their minimum contracts are available.

### Layer 0 — World foundations
1. WS — World Time
2. WM — World Map & Locations

**Exit condition:** The game can report current in-game time and resolve valid locations/travel connections.

### Layer 1 — Character foundations
3. PC — Player Character
4. NPC — NPC Simulation

**Exit condition:** Player and NPC identities/states exist, have a current location and can be updated against world time. NPC behavior can initially be simple and deterministic.

### Layer 2 — Character state and social structure
5. NP — Needs & Personality
6. SC — Schedule
7. SR — Social Relations

**Exit condition:** Needs/traits can influence behavior, NPCs can follow a basic schedule, and character pairs can hold relationship state.

### Layer 3 — Actions and world interaction
8. IS — Interaction System

**Exit condition:** An action can expose requirements/costs, be confirmed, resolve once and apply a state change.

### Layer 4 — Narrative and world events
9. DL — Dialogue System
10. EQ — Event & Quest System
11. NC — Narrative & Choices

**Exit condition:** The player can converse, trigger an event, make a consequential choice and observe the result later.

### Layer 5 — Extended gameplay
12. IV — Inventory & Items
13. SP — Skills & Progression
14. EC — Economy
15. CB — Conflict & Combat

**Exit condition:** Items, capabilities, currency and conflict are usable through the same action/requirement/outcome model.

### Layer 6 — Cross-system production support
16. UI — UI & Presentation
17. SL — Save & Load
18. CA — Content Authoring

These systems should be started earlier in thin slices:
- Build a temporary UI as soon as the first player action exists.
- Add a minimal save/load proof once meaningful state exists; complete coverage as stateful systems are added.
- Author a few definitions by hand first; build stronger authoring tools after schemas stabilize.

The layer order is a dependency order, not a rule that all work in one layer must finish before any work in the next begins.

## 4. Optional integrations

These connections enrich systems but should not be treated as hard prerequisites for their first working version.

| Source capability | Optional integration | Added behavior |
|---|---|---|
| NP | NPC | Needs/personality influence autonomous activity selection. |
| SC | NPC | Scheduled plans become the NPC's preferred activities. NPC base simulation can use a simple fallback before schedules exist. |
| SR | NPC | Relationships influence social priorities and reactions. |
| SR | DL | Dialogue options and responses reflect trust/affinity/attitude. |
| EQ | DL | Events can start, interrupt or alter conversations. |
| DL | EQ | Conversation outcomes can trigger or advance events. |
| IV | IS | Item use/transfer becomes an available interaction. |
| SP | IS | Skills can gate or modify actions. |
| EC | IS | Purchases and sales become validated actions. |
| CB | IS | Conflict can be initiated and resolved as an action flow. |
| CB | SR | Conflict changes relationships and attitudes. |
| CB | EQ | Conflict outcomes can trigger world events or objectives. |
| NC | UI | Choice consequences and narrative context are presented to the player. |
| SC | WM | Location timetables and opening hours constrain schedules. |
| NP | UI | Needs and personality-relevant state can be displayed. |
| SR | UI | Relationship state can be inspected. |
| SL | CA | Save fixtures can be used to validate authored content against restored states. |

Optional integrations are deliberately not included in the 76 dependency-link count above.

## 5. Dependency graph

The graph shows the required development direction. UI, persistence and authoring are shown as integration layers rather than gameplay foundations.

```mermaid
flowchart TD
  WS[WS: World Time]
  WM[WM: World Map]
  PC[PC: Player Character]
  NPC[NPC: NPC Simulation]
  NP[NP: Needs & Personality]
  SC[SC: Schedule]
  SR[SR: Social Relations]
  IS[IS: Interaction]
  DL[DL: Dialogue]
  EQ[EQ: Events & Quests]
  NC[NC: Narrative & Choices]
  IV[IV: Inventory]
  SP[SP: Skills]
  EC[EC: Economy]
  CB[CB: Conflict & Combat]

  WS --> PC
  WM --> PC
  WS --> NPC
  WM --> NPC
  PC --> NP
  NPC --> NP
  WS --> NP
  WS --> SC
  WM --> SC
  NPC --> SC
  PC --> SR
  NPC --> SR
  PC --> IS
  NPC --> IS
  WM --> IS
  WS --> IS
  IS --> DL
  SR --> DL
  PC --> DL
  NPC --> DL
  WS --> EQ
  WM --> EQ
  NPC --> EQ
  IS --> EQ
  DL --> NC
  EQ --> NC
  SR --> NC
  PC --> IV
  NPC --> IV
  IS --> IV
  PC --> SP
  NPC --> SP
  IS --> SP
  WS --> EC
  WM --> EC
  PC --> EC
  NPC --> EC
  IV --> EC
  IS --> EC
  PC --> CB
  NPC --> CB
  IS --> CB
  SP --> CB
  IV --> CB
```

## 6. Minimum contracts between systems

Prefer small, explicit information contracts. Do not make a dependent system reach into another system's scene tree or private implementation.

| Consumer | Minimum information it needs |
|---|---|
| PC / NPC | Character ID, current state, current location reference |
| NP | Character ID, need values, trait definitions, elapsed world time |
| SC | NPC ID, schedule entries, current time, destination reference |
| SR | Two character IDs, relationship values and history entries |
| IS | Actor, target/context, action definition, requirements, costs, outcomes |
| DL | Speaker/listener IDs, dialogue definition, available context and choices |
| EQ | Trigger definition, world context, actor/location references, event outcome |
| NC | Choice definition, current narrative flags/context, outcome references |
| IV | Owner ID, item definition ID, quantity/state |
| SP | Character ID, skill ID/value, activity/result |
| EC | Actor ID, balance, item/price data, transaction action |
| CB | Participants, action options, capabilities/items and outcome state |
| UI | Read-only view data and available player actions |
| SL | Stable IDs and serializable state snapshots from each participating system |
| CA | Valid schemas, stable IDs and reference validation rules |

These are conceptual contracts, not a prescribed class/interface architecture. A test harness may supply deterministic fake data through the same contract used by the real provider. Test the consumer with fake data first when useful, then verify the contract and integration against the real provider. Do not create interfaces or generic messaging frameworks solely to satisfy this document; derive the smallest boundary from a concrete player action.

## 7. First vertical slice dependency checklist

The first playable day should prove a narrow chain:

1. WS: advance time.
2. WM: player and two NPCs occupy valid locations.
3. PC/NPC: each character has a stable identity and basic state.
4. NPC: an NPC can perform a basic autonomous activity.
5. IS: player inspects and interacts with an NPC; requirements are visible before confirmation.
6. SR: a conversation outcome changes one relationship value.
7. DL: a small dialogue offers a conditional choice.
8. EQ: a time/state condition triggers one event.
9. NC: the player's choice has a persistent, observable consequence.
10. UI: the player can understand location, time, text and available choices.
11. SL: save and load preserve the tested state.

NP and SC can be added to the same slice only if the basic loop remains small. Inventory, skills, economy and combat are not required to prove the first simulation-to-narrative loop.

## 8. Change control

When adding or changing a system:
1. State the player-visible behavior it enables.
2. Identify hard prerequisites and the exact data each one provides.
3. Identify optional integrations separately.
4. Check whether the new edge creates a dependency cycle.
5. If a cycle appears, look for a smaller shared contract or make one integration optional.
6. Update the dependency table, graph and counts together.
7. Revisit implementation order only when the new prerequisite changes what can be built independently.
8. Record how the system can be tested alone: its test harness, required input fixtures and expected observable results.
9. For each dependency, state the minimum contract, whether a fake is useful, and when a real integration check is required.


## Relationship to the feature catalogue

This document is a hypothesis about possible dependencies, not a build order. The [Game Vision](GDD.md) describes the intended experience, the [Feature Catalogue](features/FEATURE-CATALOG.md) lists candidate capabilities, and the [Feature Status Register](features/FEATURE-STATUS.md) records what is actually implemented. A dependency written here does not make a feature approved or required for the next milestone.


## 8. Approved first vertical slice — player actions

The broad graph above remains a vision hypothesis. The following smaller dependency chain is approved for the current first vertical slice and is based on the Train/Rest player journey.

```mermaid
flowchart TD
  WC[WorldClock]
  PS[PlayerState]
  DEF[PlayerActionDefinition and Catalog]
  AV[Action Availability]
  EX[Action Validation and Execution]
  UI[Main action list]
  WC --> EX
  PS --> AV
  DEF --> AV
  AV --> EX
  DEF --> EX
  EX --> PS
  EX --> WC
  EX --> UI
```

- `WorldClock` remains the sole owner of elapsed in-game time.
- `PlayerState` owns training progress and fatigue; action code submits an outcome through its state mutation method rather than setting properties.
- The catalogue contains only concrete supported actions. It is data, not a global manager.
- Availability is queried from current player state and recalculated after every outcome.
- Execution revalidates the selected action before applying its time cost and state outcome.
- The current UI presents the available actions but does not own action rules.
- NPC State, social relationships, memory, NPC autonomy, world-event dispatch and a general world tick are not prerequisites for this slice.
- Add an additional abstraction only when a second real use case needs it; do not turn this small chain into a universal action/event framework.
