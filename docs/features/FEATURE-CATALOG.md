> **Vision catalogue — candidate feature space, not approved scope.** Entries help us track capabilities worth exploring. System boundaries, estimates and completion intents may change as player journeys and implementation evidence develop.

# Feature Catalogue

This catalogue is a navigation index, not the authority for implementation status. Follow any feature ID or name to its entry in [Feature Status Register](FEATURE-STATUS.md).

**Status:** Proposed baseline — estimates require validation during implementation  
**Total:** 18 systems / 79 feature entries

Depth describes rule complexity. Size estimates implementation scope. Content volume estimates authored data, not code. S/M/L are relative estimates, not time commitments.

## WS — World Time

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| [WS-01](FEATURE-STATUS.md#ws-01-clock) | [Clock](FEATURE-STATUS.md#ws-01-clock) | D1 | S | Low | Current in-world time advances and can be queried. |
| [WS-02](FEATURE-STATUS.md#ws-02-calendar) | [Calendar](FEATURE-STATUS.md#ws-02-calendar) | D1 | S | Low | Time maps to day, date, month and year. |
| [WS-03](FEATURE-STATUS.md#ws-03-time-progression) | [Time progression](FEATURE-STATUS.md#ws-03-time-progression) | D2 | M | Low | Actions and waiting advance time by defined amounts. |
| [WS-04](FEATURE-STATUS.md#ws-04-world-tick) | [World tick](FEATURE-STATUS.md#ws-04-world-tick) | D3 | L | Low | Time advancement triggers registered world updates in a deterministic order. |

## WM — World Map & Locations

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| [WM-01](FEATURE-STATUS.md#wm-01-world-areas) | [World areas](FEATURE-STATUS.md#wm-01-world-areas) | D1 | S | Low | Areas group related locations. |
| [WM-02](FEATURE-STATUS.md#wm-02-locations) | [Locations](FEATURE-STATUS.md#wm-02-locations) | D2 | M | Medium | Authored places have identity, description and supported interactions. |
| [WM-03](FEATURE-STATUS.md#wm-03-travel) | [Travel](FEATURE-STATUS.md#wm-03-travel) | D2 | M | Medium | Player can move between reachable locations and pay any defined time cost. |
| [WM-04](FEATURE-STATUS.md#wm-04-access-conditions) | [Access conditions](FEATURE-STATUS.md#wm-04-access-conditions) | D2 | M | Medium | Location access can depend on time, permissions or state. |

## PC — Player Character

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| [PC-01](FEATURE-STATUS.md#pc-01-identity) | [Identity](FEATURE-STATUS.md#pc-01-identity) | D1 | S | Low | Player identity fields can be created and inspected. |
| [PC-02](FEATURE-STATUS.md#pc-02-attributes) | [Attributes](FEATURE-STATUS.md#pc-02-attributes) | D2 | M | Low | Defined attributes are stored and queried consistently. |
| [PC-03](FEATURE-STATUS.md#pc-03-condition) | [Condition](FEATURE-STATUS.md#pc-03-condition) | D2 | M | Low | Current physical and mental conditions can change. |
| [PC-04](FEATURE-STATUS.md#pc-04-needs) | [Needs](FEATURE-STATUS.md#pc-04-needs) | D2 | M | Low | Player needs have values, thresholds and update rules. |
| [PC-05](FEATURE-STATUS.md#pc-05-personal-actions) | [Personal actions](FEATURE-STATUS.md#pc-05-personal-actions) | D2 | M | Medium | Player can perform supported self-directed activities. |

## NPC — NPC Simulation

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| [NPC-01](FEATURE-STATUS.md#npc-01-npc-profiles) | [NPC profiles](FEATURE-STATUS.md#npc-01-npc-profiles) | D1 | M | High | NPC instances load stable identity and authored profile data. |
| [NPC-02](FEATURE-STATUS.md#npc-02-autonomous-behavior) | [Autonomous behavior](FEATURE-STATUS.md#npc-02-autonomous-behavior) | D3 | L | Medium | NPC can select and resolve a basic activity without direct player control. |
| [NPC-03](FEATURE-STATUS.md#npc-03-personal-goals) | [Personal goals](FEATURE-STATUS.md#npc-03-personal-goals) | D3 | L | High | NPC goals influence activity selection and can change over time. |
| [NPC-04](FEATURE-STATUS.md#npc-04-npc-condition) | [NPC condition](FEATURE-STATUS.md#npc-04-npc-condition) | D2 | M | Medium | NPC condition is stored and updated by world actions. |
| [NPC-05](FEATURE-STATUS.md#npc-05-reactions) | [Reactions](FEATURE-STATUS.md#npc-05-reactions) | D3 | L | High | NPC behavior can respond to relevant player/world changes. |

## NP — Needs & Personality

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| [NP-01](FEATURE-STATUS.md#np-01-survival-needs) | [Survival needs](FEATURE-STATUS.md#np-01-survival-needs) | D2 | M | Medium | Needs such as hunger and rest change over time and influence choices. |
| [NP-02](FEATURE-STATUS.md#np-02-social-needs) | [Social needs](FEATURE-STATUS.md#np-02-social-needs) | D2 | M | Medium | Social needs can influence interaction-seeking behavior. |
| [NP-03](FEATURE-STATUS.md#np-03-personality-traits) | [Personality traits](FEATURE-STATUS.md#np-03-personality-traits) | D2 | M | High | Traits modify defined behavior preferences or reactions. |
| [NP-04](FEATURE-STATUS.md#np-04-motivation) | [Motivation](FEATURE-STATUS.md#np-04-motivation) | D3 | L | High | Motivations rank or select goals based on character state. |

## SC — Schedule

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| [SC-01](FEATURE-STATUS.md#sc-01-daily-schedule) | [Daily schedule](FEATURE-STATUS.md#sc-01-daily-schedule) | D2 | M | High | NPCs have planned activities associated with time ranges. |
| [SC-02](FEATURE-STATUS.md#sc-02-location-timetable) | [Location timetable](FEATURE-STATUS.md#sc-02-location-timetable) | D1 | S | Medium | Locations can define opening/availability periods. |
| [SC-03](FEATURE-STATUS.md#sc-03-schedule-execution) | [Schedule execution](FEATURE-STATUS.md#sc-03-schedule-execution) | D3 | L | Medium | NPCs attempt scheduled activities and handle unavailable destinations. |
| [SC-04](FEATURE-STATUS.md#sc-04-schedule-deviation) | [Schedule deviation](FEATURE-STATUS.md#sc-04-schedule-deviation) | D3 | L | High | Interruptions and conditions can alter a planned activity. |

## SR — Social Relations

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| [SR-01](FEATURE-STATUS.md#sr-01-relationship-links) | [Relationship links](FEATURE-STATUS.md#sr-01-relationship-links) | D1 | M | High | Two character IDs can have a persistent relationship record. |
| [SR-02](FEATURE-STATUS.md#sr-02-affinity) | [Affinity](FEATURE-STATUS.md#sr-02-affinity) | D2 | M | Low | Positive/negative affinity changes through defined causes. |
| [SR-03](FEATURE-STATUS.md#sr-03-trust) | [Trust](FEATURE-STATUS.md#sr-03-trust) | D2 | M | Low | Trust changes separately from affinity and can gate behavior. |
| [SR-04](FEATURE-STATUS.md#sr-04-attitude) | [Attitude](FEATURE-STATUS.md#sr-04-attitude) | D2 | M | Medium | Current attitude can represent liking, dislike or hostility. |
| [SR-05](FEATURE-STATUS.md#sr-05-relationship-history) | [Relationship history](FEATURE-STATUS.md#sr-05-relationship-history) | D3 | L | High | Significant interactions are recorded and can affect later responses. |

## IS — Interaction System

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| [IS-01](FEATURE-STATUS.md#is-01-location-interactions) | [Location interactions](FEATURE-STATUS.md#is-01-location-interactions) | D2 | M | High | Player can inspect and invoke supported actions at a location. |
| [IS-02](FEATURE-STATUS.md#is-02-character-interactions) | [Character interactions](FEATURE-STATUS.md#is-02-character-interactions) | D2 | M | High | Player can select an NPC and invoke available actions. |
| [IS-03](FEATURE-STATUS.md#is-03-item-interactions) | [Item interactions](FEATURE-STATUS.md#is-03-item-interactions) | D2 | M | Medium | Supported items expose context-appropriate actions. |
| [IS-04](FEATURE-STATUS.md#is-04-requirements-and-costs) | [Requirements and costs](FEATURE-STATUS.md#is-04-requirements-and-costs) | D3 | L | Medium | Actions expose prerequisites, time and resource costs before confirmation. |
| [IS-05](FEATURE-STATUS.md#is-05-action-resolution) | [Action resolution](FEATURE-STATUS.md#is-05-action-resolution) | D3 | L | Medium | Confirmed actions validate, resolve and apply defined outcomes once. |

## DL — Dialogue System

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| [DL-01](FEATURE-STATUS.md#dl-01-conversation-flow) | [Conversation flow](FEATURE-STATUS.md#dl-01-conversation-flow) | D1 | M | High | Dialogue content can be presented in ordered lines/turns. |
| [DL-02](FEATURE-STATUS.md#dl-02-dialogue-choices) | [Dialogue choices](FEATURE-STATUS.md#dl-02-dialogue-choices) | D2 | M | High | Player can choose among available responses. |
| [DL-03](FEATURE-STATUS.md#dl-03-conditional-dialogue) | [Conditional dialogue](FEATURE-STATUS.md#dl-03-conditional-dialogue) | D3 | L | High | Lines and choices can depend on world, character and relationship state. |
| [DL-04](FEATURE-STATUS.md#dl-04-contextual-dialogue) | [Contextual dialogue](FEATURE-STATUS.md#dl-04-contextual-dialogue) | D3 | L | High | Dialogue selection reflects location, time and recent events. |

## EQ — Event & Quest System

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| [EQ-01](FEATURE-STATUS.md#eq-01-emergent-events) | [Emergent events](FEATURE-STATUS.md#eq-01-emergent-events) | D3 | L | High | Events can be triggered by world-state conditions. |
| [EQ-02](FEATURE-STATUS.md#eq-02-authored-events) | [Authored events](FEATURE-STATUS.md#eq-02-authored-events) | D2 | M | High | Authored event definitions can be evaluated and resolved. |
| [EQ-03](FEATURE-STATUS.md#eq-03-objectives-and-quests) | [Objectives and quests](FEATURE-STATUS.md#eq-03-objectives-and-quests) | D2 | L | High | Objectives track progress and completion conditions. |
| [EQ-04](FEATURE-STATUS.md#eq-04-event-chains) | [Event chains](FEATURE-STATUS.md#eq-04-event-chains) | D3 | L | High | One event outcome can enable or schedule later events. |
| [EQ-05](FEATURE-STATUS.md#eq-05-trigger-conditions) | [Trigger conditions](FEATURE-STATUS.md#eq-05-trigger-conditions) | D3 | L | Medium | Event triggers support time, location, actor and state conditions. |

## NC — Narrative & Choices

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| [NC-01](FEATURE-STATUS.md#nc-01-player-decisions) | [Player decisions](FEATURE-STATUS.md#nc-01-player-decisions) | D2 | M | High | Meaningful choices have explicit available options and outcomes. |
| [NC-02](FEATURE-STATUS.md#nc-02-branching) | [Branching](FEATURE-STATUS.md#nc-02-branching) | D3 | L | High | Choices can lead to distinct later content or state. |
| [NC-03](FEATURE-STATUS.md#nc-03-persistent-consequences) | [Persistent consequences](FEATURE-STATUS.md#nc-03-persistent-consequences) | D3 | L | High | Outcomes remain observable in later interactions or events. |
| [NC-04](FEATURE-STATUS.md#nc-04-emergent-narrative-presentation) | [Emergent narrative presentation](FEATURE-STATUS.md#nc-04-emergent-narrative-presentation) | D3 | L | High | Narrative text can summarize or contextualize simulated events without changing their authoritative state. |

## IV — Inventory & Items

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| [IV-01](FEATURE-STATUS.md#iv-01-inventory) | [Inventory](FEATURE-STATUS.md#iv-01-inventory) | D1 | M | Medium | Characters can own and inspect item collections. |
| [IV-02](FEATURE-STATUS.md#iv-02-item-definitions) | [Item definitions](FEATURE-STATUS.md#iv-02-item-definitions) | D2 | M | High | Items have stable definitions, properties and stack rules where applicable. |
| [IV-03](FEATURE-STATUS.md#iv-03-item-use) | [Item use](FEATURE-STATUS.md#iv-03-item-use) | D2 | M | High | Using an item applies validated effects. |
| [IV-04](FEATURE-STATUS.md#iv-04-item-transfer) | [Item transfer](FEATURE-STATUS.md#iv-04-item-transfer) | D2 | M | Medium | Items can be given, received, bought or sold through supported actions. |

## SP — Skills & Progression

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| [SP-01](FEATURE-STATUS.md#sp-01-skill-definitions) | [Skill definitions](FEATURE-STATUS.md#sp-01-skill-definitions) | D1 | S | Medium | Skills have stable IDs and defined value ranges. |
| [SP-02](FEATURE-STATUS.md#sp-02-skill-growth) | [Skill growth](FEATURE-STATUS.md#sp-02-skill-growth) | D2 | M | Medium | Activities can change skill values through explicit rules. |
| [SP-03](FEATURE-STATUS.md#sp-03-skill-requirements) | [Skill requirements](FEATURE-STATUS.md#sp-03-skill-requirements) | D2 | M | Medium | Skills can gate or modify supported actions. |
| [SP-04](FEATURE-STATUS.md#sp-04-character-progression) | [Character progression](FEATURE-STATUS.md#sp-04-character-progression) | D3 | L | Medium | Long-term development can unlock or alter capabilities. |

## EC — Economy

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| [EC-01](FEATURE-STATUS.md#ec-01-currency) | [Currency](FEATURE-STATUS.md#ec-01-currency) | D1 | S | Low | Character balances can be queried and changed safely. |
| [EC-02](FEATURE-STATUS.md#ec-02-shops) | [Shops](FEATURE-STATUS.md#ec-02-shops) | D2 | M | High | A shop offers stock and validated purchase/sale actions. |
| [EC-03](FEATURE-STATUS.md#ec-03-pricing) | [Pricing](FEATURE-STATUS.md#ec-03-pricing) | D2 | M | Medium | Prices can be defined and optionally modified by rules. |
| [EC-04](FEATURE-STATUS.md#ec-04-income) | [Income](FEATURE-STATUS.md#ec-04-income) | D2 | M | High | Work or other defined sources can grant currency. |

## CB — Conflict & Combat

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| [CB-01](FEATURE-STATUS.md#cb-01-conflict-initiation) | [Conflict initiation](FEATURE-STATUS.md#cb-01-conflict-initiation) | D2 | M | Medium | A supported conflict can start between eligible actors. |
| [CB-02](FEATURE-STATUS.md#cb-02-combat-resolution) | [Combat resolution](FEATURE-STATUS.md#cb-02-combat-resolution) | D3 | L | Medium | Combat actions resolve using defined rules and actor state. |
| [CB-03](FEATURE-STATUS.md#cb-03-injury-outcomes) | [Injury outcomes](FEATURE-STATUS.md#cb-03-injury-outcomes) | D2 | M | Medium | Conflict can apply persistent condition changes. |
| [CB-04](FEATURE-STATUS.md#cb-04-social-consequences) | [Social consequences](FEATURE-STATUS.md#cb-04-social-consequences) | D3 | L | High | Conflict outcomes can affect relationships, reactions and later events. |

## UI — UI & Presentation

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| [UI-01](FEATURE-STATUS.md#ui-01-main-game-view) | [Main game view](FEATURE-STATUS.md#ui-01-main-game-view) | D1 | M | Low | Player can see the current location, time and primary actions. |
| [UI-02](FEATURE-STATUS.md#ui-02-text-presentation) | [Text presentation](FEATURE-STATUS.md#ui-02-text-presentation) | D2 | M | High | Descriptions and event text are readable and context-aware. |
| [UI-03](FEATURE-STATUS.md#ui-03-dialogue-interface) | [Dialogue interface](FEATURE-STATUS.md#ui-03-dialogue-interface) | D2 | M | High | Dialogue and available choices can be navigated clearly. |
| [UI-04](FEATURE-STATUS.md#ui-04-character-status) | [Character status](FEATURE-STATUS.md#ui-04-character-status) | D2 | M | Medium | Player can inspect relevant attributes, conditions and relationships. |
| [UI-05](FEATURE-STATUS.md#ui-05-world-navigation-ui) | [World navigation UI](FEATURE-STATUS.md#ui-05-world-navigation-ui) | D2 | M | Medium | Player can inspect available destinations and travel options. |

## SL — Save & Load

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| [SL-01](FEATURE-STATUS.md#sl-01-save-state) | [Save state](FEATURE-STATUS.md#sl-01-save-state) | D2 | L | Low | A coherent world snapshot can be written to a save slot. |
| [SL-02](FEATURE-STATUS.md#sl-02-load-state) | [Load state](FEATURE-STATUS.md#sl-02-load-state) | D2 | L | Low | A saved snapshot restores the same supported world state. |
| [SL-03](FEATURE-STATUS.md#sl-03-save-slots) | [Save slots](FEATURE-STATUS.md#sl-03-save-slots) | D1 | M | Low | Multiple named save slots can be listed and selected. |
| [SL-04](FEATURE-STATUS.md#sl-04-state-consistency) | [State consistency](FEATURE-STATUS.md#sl-04-state-consistency) | D3 | L | Low | References and cross-system invariants remain valid after loading. |

## CA — Content Authoring

| ID | Feature | Depth | Size | Content | Completion intent |
|---|---|---:|---:|---:|---|
| [CA-01](FEATURE-STATUS.md#ca-01-npc-authoring) | [NPC authoring](FEATURE-STATUS.md#ca-01-npc-authoring) | D2 | M | High | NPC profiles can be authored without changing simulation code. |
| [CA-02](FEATURE-STATUS.md#ca-02-location-authoring) | [Location authoring](FEATURE-STATUS.md#ca-02-location-authoring) | D2 | M | High | Locations and their available interactions can be defined as data. |
| [CA-03](FEATURE-STATUS.md#ca-03-dialogue-authoring) | [Dialogue authoring](FEATURE-STATUS.md#ca-03-dialogue-authoring) | D3 | L | High | Dialogue nodes, conditions and outcomes can be authored and validated. |
| [CA-04](FEATURE-STATUS.md#ca-04-event-authoring) | [Event authoring](FEATURE-STATUS.md#ca-04-event-authoring) | D3 | L | High | Event triggers, requirements and effects can be authored and validated. |
| [CA-05](FEATURE-STATUS.md#ca-05-content-validation) | [Content validation](FEATURE-STATUS.md#ca-05-content-validation) | D3 | L | Medium | Missing IDs, invalid references and malformed definitions are detected before play. |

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
