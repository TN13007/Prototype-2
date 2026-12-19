# Documentation and Decision Records

This is reference guidance. The canonical work sequence is [WORKFLOW.md](../WORKFLOW.md); decision-record rules are in [Decision Records](../decisions/README.md).

## Separate four kinds of truth

- **Product intent:** what the game is intended to become ([GDD.md](../GDD.md)).
- **Tracked scope:** what an Issue or approved feature asks to deliver.
- **Implementation:** what is actually present on the default branch.
- **Evidence:** what tests, CI and manual playtests have exercised.

A draft, Issue or open PR does not prove implementation. Keep the [Feature Catalogue](../features/FEATURE-CATALOG.md) as a candidate capability index and the [Feature Status Register](../features/FEATURE-STATUS.md) as the authority for feature status.

## Create documents only when they have a job

| Document | Use when |
|---|---|
| README | Setup, run instructions and project orientation |
| Project Status | Current verified baseline, blockers and next handoff |
| Feature spec | A selected feature needs clear behavior and acceptance |
| Technical design | Ownership, data flow, contract or lifecycle needs to persist |
| Decision record | A consequential, hard-to-reverse choice needs a rationale |
| Spike | A time-boxed investigation must answer a specific uncertainty |
| Session Log | A failure, repair history, test/playtest result or decision must survive between work sessions |

Do not create duplicate Vision, catalogue, status or workflow files under alternate names. Use the existing document and update it in the same PR when appropriate.

## Document maturity versus feature status

Document maturity describes the document (draft, accepted or superseded). Feature implementation status uses only the values in [FEATURE-STATUS.md](../features/FEATURE-STATUS.md). “Verified” describes evidence; it is not an extra feature status.

## Decision records

Use an ADR when a choice materially constrains product direction, architecture, data ownership, persistence, compatibility, security, deployment or significant trade-offs. Do not record routine implementation details. When a decision changes, create a new record that supersedes the old one rather than silently rewriting history.

## Maintenance

- Update canonical documentation with the implementation when practical.
- Keep each fact in one authoritative location and link to it elsewhere.
- Record unresolved engineering findings in [SESSION-LOG.md](../SESSION-LOG.md).
- After merge, compare documentation against the actual default-branch tree; do not mark unmerged work as implemented.
