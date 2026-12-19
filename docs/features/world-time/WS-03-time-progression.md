# WS-03 — Time Progression

**Status:** Partial on `main`; reusable action flow in progress in [PR #39](https://github.com/TN13007/Prototype-2/pull/39)  
**Feature group:** WS — World Time

## Intended capability

Player actions and waiting advance in-game time by defined durations.

## Current implementation

`WorldClock` owns elapsed minutes and exposes `AdvanceMinutes(long)`. It does not define action availability, validation or player outcomes.

The first reusable player-action slice is being implemented in PR #39, stacked on PR #14. Train and Rest each have a defined duration; the action service validates availability before advancing time. The PR is not part of `main` until merged.

## Not implemented on main

- Reusable player action definitions and availability.
- A player-facing action execution flow that applies time costs.
- Waiting as a separate action.
- A policy for how other systems process elapsed time.

## Related features

- [WS-01 — Clock](WS-01-clock.md)
- [WS-04 — World Tick](../FEATURE-STATUS.md#ws-04-world-tick)
- [PC-05 — Personal actions](../FEATURE-STATUS.md#pc-05-personal-actions)

## Evidence

- [WorldClock implementation](../../../scripts/WorldClock.cs)
- [Deterministic checks](../../../tests/world_clock_checks/Program.cs)
- [Player action implementation PR #39](https://github.com/TN13007/Prototype-2/pull/39)

## Completion boundary

WS-03 should not be marked Implemented merely because the clock can advance. Completion requires a reusable player-facing action flow with defined time costs, validation and deterministic tests. A general scheduler or world tick is not part of this feature.
