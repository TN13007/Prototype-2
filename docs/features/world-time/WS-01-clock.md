# WS-01 — Clock

**Status:** Implemented on `main`  
**Feature group:** WS — World Time  
**Owner:** `WorldClock`

## Purpose

Provide a deterministic source of elapsed in-game time. The clock is independent of real-world time and the Godot scene tree.

## Current behavior

- Constructed with an explicit initial hour and minute.
- Exposes `TotalMinutes`, `DayNumber`, `Hour` and `Minute`.
- Advances by a non-negative number of minutes through `AdvanceMinutes(long)`.
- A zero-minute advance does not change state or emit an event.
- A successful non-zero advance emits one `TimeChanged(previousTotalMinutes, currentTotalMinutes)` event, even when the advance crosses multiple hours or days.
- Rejects invalid initial hour/minute values and negative advances.
- Uses checked arithmetic; overflow throws without changing the clock or emitting an event.

## Deliberate boundaries

The clock reports time; it does not decide what other systems should do because time changed.

Not included:
- Calendar date, month or year.
- Automatic frame-based or real-time advancement.
- Pause or time scale.
- A central world tick or ordered system scheduler.
- Rewind, arbitrary time-setting or persistence snapshots.

If automatic time flow is later needed, it should be a separate driver that calls the clock. Save/restore behavior should be designed with the Save & Load feature rather than added pre-emptively.

## Public API

| Member | Behavior |
|---|---|
| `WorldClock(int initialHour, int initialMinute)` | Creates the clock at a valid time within a day. |
| `TotalMinutes` | Total elapsed in-game minutes since the start of Day 1. |
| `DayNumber` | One-based day count derived from total elapsed minutes. |
| `Hour` / `Minute` | Current time within the day. |
| `AdvanceMinutes(long minutes)` | Advances time; negative values are rejected and zero is a no-op. |
| `TimeChanged(previous, current)` | Notifies listeners once after a successful non-zero advance. |

## Verification

Deterministic checks cover:
- Initial time conversion.
- Minute/hour advancement.
- Midnight rollover and multiple-day advancement.
- Zero advancement and notification behavior.
- Invalid initial values and negative advancement.
- Overflow behavior and state preservation.

Sources:
- [Implementation](../../../scripts/world_clock.cs)
- [Deterministic checks](../../../tests/world_clock_checks/Program.cs)
- [Merged PR #4](https://github.com/TN13007/Prototype-2/pull/4)
- [CI run on the merged main commit](https://github.com/TN13007/Prototype-2/actions/runs/50043136176) — passed

## Completion boundary

WS-01 is complete. Calendar representation, player-action integration and reactions from other world systems belong to separate features and must not be silently added to the clock.
