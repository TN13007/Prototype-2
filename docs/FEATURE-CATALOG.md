> **Exploratory draft — not accepted scope.** This catalogue was written before the player-journey foundation was established. Its system groups, feature entries and estimates are provisional. Do not use them as implementation commitments or create work items from them yet. Revisit after several concrete player journeys have been documented.

Implementation status below records only behavior verified in the current project. `Implemented` means the feature's stated completion intent is met; `Partial` means only a narrow slice exists; `Not started` means no implementation is present; `Deferred` means it is intentionally outside the current scope. These labels track implementation, not approval of the exploratory catalogue as a roadmap.

# Feature Catalogue

**Status:** Proposed baseline — estimates require validation during implementation  
**Total:** 18 systems / 79 feature entries

Depth describes rule complexity. Size estimates implementation scope. Content volume estimates authored data, not code. S/M/L are relative estimates, not time commitments.

## WS — World Time

| ID | Feature | Depth | Size | Content | Completion intent | Implementation status |
|---|---|---:|---:|---:|---|---|
| WS-01 | Clock | D1 | S | Low | Current in-world time advances and can be queried. | **Implemented** — explicit initial time, elapsed minutes, day/hour/minute queries, non-negative minute advancement and one `TimeChanged(previous, current)` notification per successful non-zero advance. |
| WS-02 | Calendar | D1 | S | Low | Time maps to day, date, month and year. | **Not started** — `DayNumber` is only a day counter; date, month and year are not represented. |
| WS-03 | Time progression | D2 | M | Low | Actions and waiting advance time by defined amounts. | **Partial** — the first-day scenario advances time using fixed durations attached to its authored steps. There is no reusable action/wait progression system yet. |
| WS-04 | World tick | D3 | L | Low | Time advancement triggers registered world updates in a deterministic order. | **Deferred / needs design review** — `WorldClock` does not orchestrate other systems. Consumers receive `TimeChanged` and decide what to process; do not add a central tick scheduler unless a concrete cross-system ordering requirement appears. |

### World Time implementation notes

The current `WorldClock` is deliberately a small source of in-game time, not a general time-management framework:

- **Already available:** `TotalMinutes`, `DayNumber`, `Hour`, `Minute`, `AdvanceMinutes(long)` and `TimeChanged(previousTotalMinutes, currentTotalMinutes)`.
- **Not part of the current clock scope:** pause, time scale and real-time/frame-based advancement. If the game later needs automatic time flow, introduce a separate driver that advances the clock.
- **Not currently needed:** `SetTime` and rewind. Add either only when a concrete feature such as save restoration, a debug workflow or an undo mechanic requires it.
- **Deferred with persistence:** a dedicated snapshot/serialization contract should be designed with Save & Load rather than added speculatively to the clock.
- **Boundary rule:** the clock reports that time changed; NPC, schedule, event and other systems own their reactions. A consumer may process several elapsed hours/days from the old and new values without the clock firing one event per crossed interval.

## WM — World Map & Locations

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| WM-01 | World areas | D1 | S | Low | Areas group related locations. |
| WM-02 | Locations | D2 | M | Medium | Authored places have identity, description and supported interactions. |
| WM-03 | Travel | D2 | M | Medium | Player can move between reachable locations and pay any defined time cost. |
| WM-04 | Access conditions | D2 | M | Medium | Location access can depend on time, permissions or state. |

## PC — Player Character

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| PC-01 | Identity | D1 | S | Low | Player identity fields can be created and inspected. |
| PC-02 | Attributes | D2 | M | Low | Defined attributes are stored and queried consistently. |
| PC-03 | Condition | D2 | M | Low | Current physical and mental conditions can change. |
| PC-04 | Needs | D2 | M | Low | Player needs have values, thresholds and update rules. |
| PC-05 | Personal actions | D2 | M | Medium | Player can perform supported self-directed activities. |

## NPC — NPC Simulation

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| NPC-01 | NPC profiles | D1 | M | High | NPC instances load stable identity and authored profile data. |
| NPC-02 | Autonomous behavior | D3 | L | Medium | NPC can select and resolve a basic activity without direct player control. |
| NPC-03 | Personal goals | D3 | L | High | NPC goals influence activity selection and can change over time. |
| NPC-04 | NPC condition | D2 | M | Medium | NPC condition is stored and updated by world actions. |
| NPC-05 | Reactions | D3 | L | High | NPC behavior can respond to relevant player/world changes. |

## NP — Needs & Personality

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| NP-01 | Survival needs | D2 | M | Medium | Needs such as hunger and rest change over time and influence choices. |
| NP-02 | Social needs | D2 | M | Medium | Social needs can influence interaction-seeking behavior. |
| NP-03 | Personality traits | D2 | M | High | Traits modify defined behavior preferences or reactions. |
| NP-04 | Motivation | D3 | L | High | Motivations rank or select goals based on character state. |

## SC — Schedule

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| SC-01 | Daily schedule | D2 | M | High | NPCs have planned activities associated with time ranges. |
| SC-02 | Location timetable | D1 | S | Medium | Locations can define opening/availability periods. |
| SC-03 | Schedule execution | D3 | L | Medium | NPCs attempt scheduled activities and handle unavailable destinations. |
| SC-04 | Schedule deviation | D3 | L | High | Interruptions and conditions can alter a planned activity. |

## SR — Social Relations

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| SR-01 | Relationship links | D1 | M | High | Two character IDs can have a persistent relationship record. |
| SR-02 | Affinity | D2 | M | Low | Positive/negative affinity changes through defined causes. |
| SR-03 | Trust | D2 | M | Low | Trust changes separately from affinity and can gate behavior. |
| SR-04 | Attitude | D2 | M | Medium | Current attitude can represent liking, dislike or hostility. |
| SR-05 | Relationship history | D3 | L | High | Significant interactions are recorded and can affect later responses. |

## IS — Interaction System

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| IS-01 | Location interactions | D2 | M | High | Player can inspect and invoke supported actions at a location. |
| IS-02 | Character interactions | D2 | M | High | Player can select an NPC and invoke available actions. |
| IS-03 | Item interactions | D2 | M | Medium | Supported items expose context-appropriate actions. |
| IS-04 | Requirements and costs | D3 | L | Medium | Actions expose prerequisites, time and resource costs before confirmation. |
| IS-05 | Action resolution | D3 | L | Medium | Confirmed actions validate, resolve and apply defined outcomes once. |

## DL — Dialogue System

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| DL-01 | Conversation flow | D1 | M | High | Dialogue content can be presented in ordered lines/turns. |
| DL-02 | Dialogue choices | D2 | M | High | Player can choose among available responses. |
| DL-03 | Conditional dialogue | D3 | L | High | Lines and choices can depend on world, character and relationship state. |
| DL-04 | Contextual dialogue | D3 | L | High | Dialogue selection reflects location, time and recent events. |

## EQ — Event & Quest System

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| EQ-01 | Emergent events | D3 | L | High | Events can be triggered by world-state conditions. |
| EQ-02 | Authored events | D2 | M | High | Authored event definitions can be evaluated and resolved. |
| EQ-03 | Objectives and quests | D2 | L | High | Objectives track progress and completion conditions. |
| EQ-04 | Event chains | D3 | L | High | One event outcome can enable or schedule later events. |
| EQ-05 | Trigger conditions | D3 | L | Medium | Event triggers support time, location, actor and state conditions. |

## NC — Narrative & Choices

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| NC-01 | Player decisions | D2 | M | High | Meaningful choices have explicit available options and outcomes. |
| NC-02 | Branching | D3 | L | High | Choices can lead to distinct later content or state. |
| NC-03 | Persistent consequences | D3 | L | High | Outcomes remain observable in later interactions or events. |
| NC-04 | Emergent narrative presentation | D3 | L | High | Narrative text can summarize or contextualize simulated events without changing their authoritative state. |

## IV — Inventory & Items

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| IV-01 | Inventory | D1 | M | Medium | Characters can own and inspect item collections. |
| IV-02 | Item definitions | D2 | M | High | Items have stable definitions, properties and stack rules where applicable. |
| IV-03 | Item use | D2 | M | High | Using an item applies validated effects. |
| IV-04 | Item transfer | D2 | M | Medium | Items can be given, received, bought or sold through supported actions. |

## SP — Skills & Progression

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| SP-01 | Skill definitions | D1 | S | Medium | Skills have stable IDs and defined value ranges. |
| SP-02 | Skill growth | D2 | M | Medium | Activities can change skill values through explicit rules. |
| SP-03 | Skill requirements | D2 | M | Medium | Skills can gate or modify supported actions. |
| SP-04 | Character progression | D3 | L | Medium | Long-term development can unlock or alter capabilities. |

## EC — Economy

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| EC-01 | Currency | D1 | S | Low | Character balances can be queried and changed safely. |
| EC-02 | Shops | D2 | M | High | A shop offers stock and validated purchase/sale actions. |
| EC-03 | Pricing | D2 | M | Medium | Prices can be defined and optionally modified by rules. |
| EC-04 | Income | D2 | M | High | Work or other defined sources can grant currency. |

## CB — Conflict & Combat

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| CB-01 | Conflict initiation | D2 | M | Medium | A supported conflict can start between eligible actors. |
| CB-02 | Combat resolution | D3 | L | Medium | Combat actions resolve using defined rules and actor state. |
| CB-03 | Injury outcomes | D2 | M | Medium | Conflict can apply persistent condition changes. |
| CB-04 | Social consequences | D3 | L | High | Conflict outcomes can affect relationships, reactions and later events. |

## UI — UI & Presentation

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| UI-01 | Main game view | D1 | M | Low | Player can see the current location, time and primary actions. |
| UI-02 | Text presentation | D2 | M | High | Descriptions and event text are readable and context-aware. |
| UI-03 | Dialogue interface | D2 | M | High | Dialogue and available choices can be navigated clearly. |
| UI-04 | Character status | D2 | M | Medium | Player can inspect relevant attributes, conditions and relationships. |
| UI-05 | World navigation UI | D2 | M | Medium | Player can inspect available destinations and travel options. |

## SL — Save & Load

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| SL-01 | Save state | D2 | L | Low | A coherent world snapshot can be written to a save slot. |
| SL-02 | Load state | D2 | L | Low | A saved snapshot restores the same supported world state. |
| SL-03 | Save slots | D1 | M | Low | Multiple named save slots can be listed and selected. |
| SL-04 | State consistency | D3 | L | Low | References and cross-system invariants remain valid after loading. |

## CA — Content Authoring

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| CA-01 | NPC authoring | D2 | M | High | NPC profiles can be authored without changing simulation code. |
| CA-02 | Location authoring | D2 | M | High | Locations and their available interactions can be defined as data. |
| CA-03 | Dialogue authoring | D3 | L | High | Dialogue nodes, conditions and outcomes can be authored and validated. |
| CA-04 | Event authoring | D3 | L | High | Event triggers, requirements and effects can be authored and validated. |
| CA-05 | Content validation | D3 | L | Medium | Missing IDs, invalid references and malformed definitions are detected before play. |

## Summary

| System | Features |
|---|---:|
| WS | 4 |
| WM | 4 |
| PC | 5 |
| NPC | 5 |
| NP | 4 |
| SC | 4 |
| SR | 5 |
| IS | 5 |
| DL | 4 |
| EQ | 5 |
| NC | 4 |
| IV | 4 |
| SP | 4 |
| EC | 4 |
| CB | 4 |
| UI | 5 |
| SL | 4 |
| CA | 5 |
| **Total** | **79** |

## Estimation caveats

- A D3 feature is not automatically a large content task; depth and content volume are separate.
- Dialogue, events, NPCs and locations can require much more authored content than their code suggests.
- Estimates are provisional until the first playable slice reveals actual authoring and integration costs.
- Do not create 79 Issues from this table. Split work only when a feature is ready, has acceptance criteria and can be reviewed independently.
