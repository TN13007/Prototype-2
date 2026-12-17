# Project Management

Use GitHub Issues and Projects as the operational source of truth. Keep the process lightweight. The complete execution sequence is in [Working Workflow](WORKFLOW.md).

## Work item types

| Type | Purpose |
|---|---|
| Epic | A meaningful product/technical outcome spanning multiple deliverables |
| Feature | A coherent player-visible capability or behavior |
| Task | A bounded implementation, documentation or maintenance activity |
| Bug | Incorrect or unexpected behavior with reproduction evidence |
| Spike | Time-boxed investigation to reduce uncertainty |
| QA | A defined verification, regression or acceptance pass |
| Product Decision | A choice requiring explicit product-owner judgment |

An Epic describes the outcome, scope, success criteria, dependencies and child Issues. It is not a giant implementation checklist. Use GitHub sub-issues when available; otherwise link child Issues explicitly.

## GitHub Projects

Recommended views:
- Board by Status.
- Backlog table by Priority, Type, Area and Milestone.
- Roadmap by milestone/release when dates are meaningful.

Recommended fields:
- Status: Backlog, Ready, In Progress, In Review, Blocked, Done.
- Priority: Critical, High, Medium, Low.
- Type: Epic, Feature, Task, Bug, Spike, QA, Product Decision.
- Area: Gameplay, UI, Audio, Art, Tools, Build or project-specific areas.
- Milestone: target release or delivery increment.
- Assignee: directly responsible person.

Use native GitHub Issue types, parent/sub-issue relationships and milestones where available. Otherwise use consistent labels and links. Do not duplicate built-in fields.

## Backlog and triage

Prioritize by player journey, risk reduction, dependencies and learning value. Split oversized Issues. Add a time-boxed Spike when an important assumption is unknown. Close duplicates and obsolete requests. Reassess priority when evidence or scope changes.

Keep Severity separate from Priority:
- Severity: Blocker, Critical, Major, Minor, Trivial.
- Priority: Critical, High, Medium, Low.

### MoSCoW scope

Use MoSCoW when an increment needs explicit scope trade-offs:
- **MUST:** required to meet this increment's objective.
- **SHOULD:** important, but not essential for the increment to deliver.
- **COULD:** useful if time/risk remain acceptable.
- **WON'T (this increment):** deliberately excluded now, without implying permanent rejection.

Do not use MoSCoW as a substitute for priority, acceptance criteria or owner approval. Keep the list short and tied to one outcome.

## Product and feature lifecycle

Use this lifecycle:

**Idea / discovery → Draft vision or catalogue entry → prioritization → owner-approved scope → feature specification and acceptance → implementation Issue → branch / PR → verification → status synchronization → complete or deferred.**

Keep these states distinct:
- **Draft:** exploratory or unreviewed content.
- **Vision:** intended direction/candidate capability, not selected implementation scope.
- **Proposed:** concrete scope awaiting owner decision.
- **Approved:** owner accepts the scope/behavior; implementation may not have started.
- **In progress:** tracked implementation is underway.
- **Implemented:** present in the designated baseline, but verification may be incomplete.
- **Verified:** acceptance evidence exists on a specific baseline/commit, including required manual acceptance.
- **Deferred:** postponed with a reason or revisit trigger.
- **Superseded:** replaced by a newer decision/specification.

The [Game Vision](GDD.md) owns current product direction. The [Feature Catalogue](features/FEATURE-CATALOG.md) indexes candidate capabilities. The [Feature Status Register](features/FEATURE-STATUS.md) is authoritative for implementation status. Detailed feature documents define selected behavior and acceptance. [System Dependencies](SYSTEM-DEPENDENCIES.md) remains a provisional hypothesis, not a mandatory build order.

A draft is normal during exploration. Do not write full specifications for every idea. Create a detailed feature specification when the feature is selected for meaningful planning. Link catalogue entries to detailed specifications and implementation Issues/PRs where applicable.

## Documentation synchronization

During planning, identify likely documentation impact. Update the authoritative document in the same PR where practical:
- Product intent/player experience → Game Vision or Product Brief.
- Candidate capability index → Feature Catalogue.
- Actual implementation state/evidence → Feature Status Register.
- One feature's approved rules/acceptance → its feature specification.
- Responsibilities, execution/data flow, contracts and schemas → technical documentation.
- Setup and usage → README or setup guide.
- Verification rules → testing/quality documentation.
- Current baseline, blockers and next handoff → Project Status.

After merge, verify the docs against the merged tree and update status before dependent work relies on them. Do not mark unmerged work as implemented.

## Review cadence

Review active work and the next player journey regularly. Update [Project Status](PROJECT-STATUS.md) with verified progress, blockers and the next handoff. Do not add sprint ceremonies or velocity tracking unless coordination needs justify them.
