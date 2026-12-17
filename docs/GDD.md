# Game Design Document

**Status:** Proposed baseline — requires product-owner review  
**Product:** Simulation + Narrative text game  
**Reference:** Degrees of Lewdity (DOL), for structural/gameplay study only  
**Engine baseline:** Godot 4.7.2 .NET / C#  
**Scope:** Initial product definition, not a final content specification

## 1. Product direction

Build a text-first game in which the player inhabits a persistent simulated world. NPCs have their own states and activities; time advances; locations and social relationships matter; events emerge from both authored scenarios and world conditions. The player experiences the world primarily through descriptions, dialogue, choices and consequences.

The intended combination is:
- **Simulation:** world time, locations, NPC activity, needs, schedules and relationships continue to evolve.
- **Narrative:** the player observes and influences that world through interactions, dialogue, events and consequential choices.

DOL is a reference for the relationship between world simulation, player state, NPCs, events and text presentation. It is not a requirement to reproduce its setting, tone, content or every mechanic.

## 2. Player experience

The player should be able to:
1. Understand where they are, what time it is and what is happening nearby.
2. Choose an action, destination or person to interact with.
3. See relevant requirements before committing to an action.
4. Spend time and/or resources when the action resolves.
5. Observe changes to the player, NPCs, relationships and world.
6. Encounter authored or emergent events resulting from those changes.
7. Make choices whose consequences can persist beyond the current scene.
8. Save and resume a coherent world state.

## 3. Core gameplay loop

```text
Observe world state
    ↓
Choose destination / person / action
    ↓
Check prerequisites and available options
    ↓
Show requirements and expected costs
    ↓
Player confirms an action
    ↓
Resolve time, resource costs and outcome
    ↓
Update player, NPC and world state
    ↓
Evaluate schedules, reactions and event conditions
    ↓
Present narrative feedback and new choices
    ↺
```

An action should expose its requirements before commitment whenever those requirements are knowable. Do not silently consume resources or advance time before the player confirms, unless a later product decision explicitly defines an automatic action.

## 4. Design principles

### 4.1 Simulation before scripted presentation
Narrative output should reflect authoritative world state. A description must not claim that an NPC is at a location if the simulation says otherwise.

### 4.2 Data-driven content
NPC profiles, locations, dialogue, events, items and action definitions should be authored as data where practical. Avoid hard-coding individual story cases into general simulation logic.

### 4.3 Explicit action requirements
Actions declare prerequisites, costs, time impact and outcomes. The UI can explain why an action is unavailable before the player selects it.

### 4.4 Small vertical slices
Implement the smallest complete player journey that proves a meaningful interaction between systems. Do not build all 18 systems as isolated frameworks before playtesting.

### 4.5 Separate simulation from narrative
An event is something that happens in the world. Narrative is how that event is presented and interpreted. Dialogue is one interaction format, not the entire event system.

### 4.6 Dependency-first development
Build the minimum prerequisite capability first. Dependent systems may start with a narrow contract and expand later. Optional integrations must not become hard prerequisites without a demonstrated gameplay need.

## 5. System catalogue

The proposed scope contains **18 systems and 79 feature entries**. See:
- [Feature Catalogue](FEATURE-CATALOG.md) for feature-level scope, depth and size.
- [System Dependencies](SYSTEM-DEPENDENCIES.md) for required prerequisites, optional integrations, dependency counts and implementation order.

System IDs are stable references for future Issues and design changes:

| ID | System | Purpose |
|---|---|---|
| WS | World Time | Time, calendar and world progression |
| WM | World Map & Locations | Areas, places, travel and access |
| PC | Player Character | Player identity, attributes and state |
| NPC | NPC Simulation | NPC profiles, autonomous behavior and reactions |
| NP | Needs & Personality | Needs, personality and motivation |
| SC | Schedule | Planned NPC activities over time |
| SR | Social Relations | Relationships, attitudes, trust and history |
| IS | Interaction System | Actions, requirements, costs and outcomes |
| DL | Dialogue System | Conversations and conditional choices |
| EQ | Event & Quest System | World events, authored events and objectives |
| NC | Narrative & Choices | Branching decisions and persistent consequences |
| IV | Inventory & Items | Item ownership, use and transfer |
| SP | Skills & Progression | Skills, growth and capability gates |
| EC | Economy | Currency, prices, trade and income |
| CB | Conflict & Combat | Conflict resolution, combat and injuries |
| UI | UI & Presentation | Text, status, dialogue and world presentation |
| SL | Save & Load | Persistent world-state serialization |
| CA | Content Authoring | Authoring and validation of game content |

## 6. First playable target

The first playable target is a small simulated day, not a complete world.

### Required experience
- One player character.
- A small map with a few distinct locations.
- A small cast of NPCs.
- World time can advance through player actions.
- NPCs can occupy locations and perform a basic autonomous activity.
- The player can inspect and interact with an NPC.
- At least one dialogue with a conditional choice.
- At least one world event can be triggered by time or state.
- The player sees a persistent consequence of a choice.
- The current world state can be saved and loaded.

### Explicitly out of scope for this first target
- Large open world.
- Hundreds of NPCs or authored scenes.
- Deep economy, extensive combat, crafting or complex skill trees.
- Procedural generation of unrestricted narrative text.
- Multiplayer.
- Final art/audio production.

The first target should prove the simulation-to-narrative loop before expanding content volume.

## 7. Feature sizing

Depth and implementation size are separate estimates.

### Depth
- **D1 — Basic:** one clear state change or behavior, few conditions.
- **D2 — Intermediate:** multiple states, conditions or data variants.
- **D3 — Deep:** long-lived state, multiple interacting rules or consequential outcomes.

### Implementation size
- **S — Small:** narrow behavior and limited integration.
- **M — Medium:** several behaviors or a few system boundaries.
- **L — Large:** broad rules, many edge cases or significant integration.

These are relative planning estimates, not hour estimates. They should be revised after a vertical slice.

### Content volume
- **Low:** a few definitions or examples.
- **Medium:** a reusable set of authored records/scenarios.
- **High:** potentially many NPCs, dialogue lines, events, branches or item definitions. Content volume is not the same as code complexity.

## 8. Scope and product decisions still open

The following decisions are intentionally not assumed:
- Setting, genre subgenre, tone and narrative themes.
- Player identity customization and character creation depth.
- Target audience and content rating.
- Whether the world is turn-based, action-by-action or uses a hybrid time model.
- World scale, number of locations and expected NPC population.
- How much NPC behavior is simulated off-screen.
- Whether combat is a major loop, an occasional system or excluded.
- Whether the player can control, recruit or manage other characters.
- Exact save-slot, autosave and rollback behavior.
- Final UI layout and visual presentation.

Resolve decisions when they materially affect the next vertical slice, not all at once.

## 9. Risks and design constraints

- **Simulation cost:** Updating every NPC in detail can become expensive. Start with coarse off-screen updates and only add fidelity when needed.
- **State contradictions:** Narrative, dialogue and UI must read the same authoritative state.
- **Dependency cycles:** Two systems may exchange information without each requiring the other's full implementation. Define narrow contracts and optional integrations.
- **Content explosion:** Branching dialogue and events can grow faster than code. Reuse conditions and outcomes, but keep authored content understandable.
- **Save compatibility:** Save data will eventually need a version and migration policy. Do not lock a public save format before the first meaningful state model exists.
- **Unclear player agency:** The UI must communicate requirements and costs before irreversible choices.

## 10. Acceptance of this GDD baseline

This document is ready for product review when:
- The player experience and core loop represent the intended game.
- The 18 system boundaries are understandable.
- The first playable target is small enough to build and test.
- Open decisions are visible rather than silently invented.
- Feature scope and dependency order are traceable to the linked documents.
