# Product and Gameplay Planning Reference

Canonical sources are [GDD.md](../GDD.md), the [Feature Catalogue](../features/FEATURE-CATALOG.md), the [Feature Status Register](../features/FEATURE-STATUS.md) and [PROJECT-MANAGEMENT.md](../PROJECT-MANAGEMENT.md).

## Prioritize the player journey

Describe what the player does, what feedback or consequence follows, and what decision becomes possible next. Prefer the smallest complete vertical slice that tests a meaningful journey.

Use MoSCoW when scope needs explicit trade-offs:

- **MUST:** required for the current increment to meet its objective.
- **SHOULD:** important but not necessary for this increment to succeed.
- **COULD:** useful if cost and risk remain low.
- **WON'T (this increment):** deliberately excluded from the current scope.

Do not use MoSCoW as a substitute for observable acceptance criteria.

## Keep product documents distinct

- GDD describes intended experience and product direction; it is not proof of implementation.
- Feature Catalogue indexes candidate capabilities and their relationships.
- Feature Status Register is the single source of truth for lifecycle status.
- Issues/PRs track selected work and its evidence.

An open PR is in progress, not implemented. Mark a feature Implemented only when its agreed scope is on the default branch. “Verified” describes supporting evidence, not a separate feature state.

## Scope discipline

- Preserve gameplay-first priorities; do not build infrastructure before the player-facing need is clear.
- Record assumptions and uncertainty. Use a Spike to investigate an important unknown rather than coding around a guess.
- Keep out-of-scope ideas visible without silently adding them to the current increment.
- Request owner approval for changes to product intent, player-facing behavior or material scope.
