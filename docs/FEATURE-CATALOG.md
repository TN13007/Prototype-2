> **Exploratory draft — not accepted scope.** This catalogue was written before the player-journey foundation was established. Its system groups, feature entries and estimates are provisional. Do not use them as implementation commitments or create work items from them yet. Revisit after several concrete player journeys have been documented.

# Feature Catalogue

**Status:** Proposed baseline — estimates require validation during implementation  
**Total:** 18 systems / 79 feature entries

Depth describes rule complexity. Size estimates implementation scope. Content volume estimates authored data, not code. S/M/L are relative estimates, not time commitments.

## WS — World Time

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| WS-01 | Clock | D1 | S | Low | Current in-world time advances and can be queried. |
| WS-02 | Calendar | D1 | S | Low | Time maps to day, date, month and year. |
| WS-03 | Time progression | D2 | M | Low | Actions and waiting advance time by defined amounts. |
| WS-04 | World tick | D3 | L | Low | Time advancement triggers registered world updates in a deterministic order. |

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
| NPC-03 | NPC schedules | D2 | M | Medium | NPCs can follow time-based activity plans. |
| NPC-04 | NPC reactions | D2 | M | Medium | NPCs can react to relevant world and player state. |
| NPC-05 | NPC memory | D3 | L | High | NPCs can retain selected events for later behavior. |

## NP — Needs & Personality

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| NP-01 | Needs | D2 | M | Medium | Character needs can change over time. |
| NP-02 | Personality traits | D2 | M | Medium | Traits influence supported decisions and reactions. |
| NP-03 | Motivation | D3 | L | Medium | Characters can pursue authored or emergent goals. |
| NP-04 | Condition effects | D2 | M | Medium | Character condition can affect available actions. |

## SC — Schedule

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| SC-01 | Schedule definitions | D1 | S | Medium | Time-based activities can be authored. |
| SC-02 | Schedule execution | D2 | M | Medium | NPCs can select activities according to time and conditions. |
| SC-03 | Schedule exceptions | D2 | M | Medium | Events can interrupt or replace planned activities. |
| SC-04 | Schedule conflicts | D2 | M | Medium | Conflicting activities can be resolved by defined rules. |

## SR — Social Relations

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| SR-01 | Relationship records | D2 | M | Medium | Character pairs can have a persistent relationship record. |
| SR-02 | Attitudes | D2 | M | Medium | Characters can hold attitudes toward others. |
| SR-03 | Relationship history | D3 | L | High | Significant interactions can be retained as history. |
| SR-04 | NPC-to-NPC relations | D2 | M | Medium | Relationships can exist between non-player characters. |
| SR-05 | Social reactions | D3 | L | High | History and character context can influence later reactions. |

## IS — Interaction System

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| IS-01 | Action definitions | D2 | M | Medium | Supported actions have data definitions. |
| IS-02 | Requirements | D2 | M | Medium | Actions can define conditions for execution. |
| IS-03 | Costs | D2 | M | Medium | Actions can consume time or resources. |
| IS-04 | Outcomes | D2 | M | Medium | Actions can apply defined results. |
| IS-05 | Interaction context | D2 | M | Medium | Actions can resolve against a target and world context. |

## DL — Dialogue System

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| DL-01 | Dialogue content | D2 | M | High | Conversations can be authored as data. |
| DL-02 | Conditional choices | D3 | L | High | Available choices can depend on current context. |
| DL-03 | Dialogue outcomes | D2 | M | Medium | Choices can change character or world state. |
| DL-04 | Conversation flow | D2 | M | Medium | Conversations can continue, end or branch. |

## EQ — Event & Quest System

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| EQ-01 | Event triggers | D2 | M | Medium | Events can become eligible from time or world conditions. |
| EQ-02 | Event execution | D3 | L | High | Eligible events can resolve their defined effects. |
| EQ-03 | Objectives | D2 | M | Medium | Tasks can track progress and completion. |
| EQ-04 | Event interruption | D2 | M | Medium | Events can interrupt or alter ongoing activities. |
| EQ-05 | Event history | D2 | M | Medium | Completed events can be retained for later reference. |

## NC — Narrative & Choices

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| NC-01 | Narrative context | D2 | M | High | Text can reflect current world and character state. |
| NC-02 | Player choices | D2 | M | Medium | Choices can resolve into distinct outcomes. |
| NC-03 | Persistent consequences | D3 | L | High | Outcomes can affect later situations. |
| NC-04 | Run summary | D2 | M | Medium | A completed run can be summarized. |

## IV — Inventory & Items

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| IV-01 | Item definitions | D1 | S | Medium | Items have stable definitions. |
| IV-02 | Item ownership | D2 | M | Medium | Characters can own and carry items. |
| IV-03 | Item use | D2 | M | Medium | Supported items can be used through actions. |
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
