# WS-03 — Time Progression

**Status:** Partial on `main`; integration in progress in [PR #14](https://github.com/TN13007/Prototype-2/pull/14)  
**Feature group:** WS — World Time

## Intended capability

Player actions and waiting advance in-game time by defined durations.

This is a vision-level completion intent. The exact action model and its ownership should be derived from a concrete player journey rather than assumed here.

## Current implementation

The `WorldClock` exposes `AdvanceMinutes(long)`, allowing a caller to advance elapsed time explicitly. This is the low-level capability needed by progression, but it does not itself define player actions, waiting, costs or action resolution.

The first-day scenario from the older [PR #6](https://github.com/TN13007/Prototype-2/pull/6) has been reconciled onto the current baseline in [PR #14](https://github.com/TN13007/Prototype-2/pull/14). PR #14 remains open and outside the `main` baseline; it must not be treated as implemented until merged and verified.

## Not implemented on main

- A reusable representation of player actions and their durations.
- A wait action.
- A shared action-resolution flow that applies time costs.
- A policy for when other systems process elapsed time.

## Related features

- [WS-01 — Clock](WS-01-clock.md)
- [WS-04 — World Tick](../FEATURE-STATUS.md#ws-04-world-tick)

## Evidence

- [WorldClock implementation](../../../scripts/WorldClock.cs)
- [WorldClock deterministic checks](../../../tests/world_clock_checks/Program.cs)
- [Replacement first-day scenario PR #14](https://github.com/TN13007/Prototype-2/pull/14)

## Completion boundary

WS-03 should not be marked Implemented merely because the clock can advance. Completion requires at least one player-facing action flow that applies defined time costs and a reusable, agreed rule for how action durations are represented. Do not design a general action framework until a concrete second use case demonstrates the need.
