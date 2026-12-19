# Working Workflow

This is the canonical end-to-end workflow for this repository. It applies to the owner and coding agents. `AGENTS.md` is the mandatory entry point; `CONTRIBUTING.md` is the contributor summary. Both point here instead of duplicating this playbook.

The workflow is deliberately proportional: trivial, reversible edits use the short path; meaningful gameplay, design, architecture or behavior changes use every relevant phase, including preview and approval gates.

## Operating principles

- **Evidence before assumptions.** Issues and design documents describe intent; the default-branch implementation, serialized Godot data, tests and observed runtime establish what exists.
- **Player journey first.** Prioritize the smallest change that improves or validates a meaningful player journey.
- **Gameplay before infrastructure.** Prefer a complete vertical slice over speculative systems, broad frameworks or premature polish.
- **Small, reviewable changes.** One coherent objective per Issue/PR where practical. Avoid unrelated cleanup and scope expansion.
- **Owner controls product decisions and merge.** The agent owns technical investigation and execution but never silently decides product intent or merges.
- **Honest verification.** A check proves only what it actually exercised, on the exact commit it ran against.

## 0. Choose the appropriate depth

For a trivial, local, reversible change (for example, correcting a typo), use a short path: inspect the target and nearby conventions → make the edit → run the proportionate check → review the diff.

For a meaningful task, use the complete sequence:

**Context Check → Objective → Predict & Plan → Concept Walk → Preview → Approval Gate → Implement → Verify → Reflect → Integrate / Document / Handoff**

Do not skip a phase merely to start coding sooner. A phase may be recorded as not applicable with a reason.

## 1. Context Check — repo first

Before editing, establish the actual state of the repository.

### Inspect

1. Read `README.md`, `AGENTS.md`, `CONTRIBUTING.md`, this workflow, `docs/PROJECT-STATUS.md` and `docs/SESSION-LOG.md`.
2. Read the active Issue, related Issues/PRs, and only the relevant product, feature, technical, testing and asset documents.
3. Inspect the current branch, worktree status, default-branch SHA, relevant remote refs, open PRs and dependencies.
4. Inspect project configuration, affected scripts, scenes, resources, input mappings, signal connections, tests and all relevant references.
5. Trace the real execution path: input/event → owner/composition → state/data change → notification or handoff → presentation/consumer.
6. Check current implementation and test evidence. Classify the behavior as implemented, partial, absent, broken or unverified.
7. Review unresolved failures, previous repair attempts, owner decisions and next handoff in `docs/SESSION-LOG.md` before investigating. Do not repeat a failed attempt without new evidence or a changed hypothesis.

### Rules

- An Issue, PR description, plan, feature catalogue entry or unmerged branch is not proof that behavior exists.
- Do not infer runtime behavior from a class name or a design diagram. Inspect callers and serialized scene/resource data.
- If documentation conflicts with implementation, record the discrepancy and establish which source is authoritative for the question.
- Preserve unrelated local changes. Never reset, clean, overwrite or stage unrelated user work.
- If the local worktree cannot be inspected, say so. Do not claim it is clean.
- Do not start from a stale base. For stacked work, identify the exact dependency PR head and verify its status/checks before branching.
- If required context is inaccessible, report the blocker and ask only for the missing information needed to proceed.

### Expected output

A concise **Context Report**: repository/branch/base SHA; worktree status or limitation; relevant Issues/PRs; files and execution path inspected; current behavior with evidence; discrepancies, dependencies and unknowns.

## 2. Objective — define the outcome

Before implementation, make the task answer these questions:

- **Problem:** What player/user problem or project risk are we addressing?
- **Outcome:** What should become possible, clearer, safer or more reliable?
- **Scope:** What is included?
- **Non-goals:** What must not change or be built?
- **Constraints:** Which existing behavior, contracts, platform/tool versions, assets or data must be preserved?
- **Acceptance criteria:** What observable evidence will prove the objective is met?
- **Dependencies:** Which work or decisions must happen first?

For meaningful work, keep the objective in the GitHub Issue or a linked Product/Implementation Brief. Do not turn an exploratory idea into an approved feature merely by writing it down.

Acceptance criteria describe observable results, not implementation activity. “Add a manager” is not an outcome; “the player can complete the interaction once and see its result” is.

## 3. Predict & Plan — reason before changing

Map the current behavior and proposed change before editing.

Consider:

- Logic breaks: invalid transitions, incorrect ordering, stale state, duplicate execution, missed notifications.
- Feature breakage: callers, scenes, resources, input actions, UI, save data or other consumers that may stop working.
- Regression risks: shared state, lifecycle, timing, ordering, resource ownership, error paths and nearby player journeys.
- Edge cases: null/missing data, invalid values, boundaries, repeated input, interrupted flow, unavailable resources and completion states.
- Dependencies: required contracts versus optional integrations.
- Uncertainty: what is known, assumed, or must be tested before a safe decision can be made.

Separate the work into:
1. **Required:** necessary to meet acceptance criteria.
2. **Conditional risks:** relevant only if a stated condition is true; define how to check.
3. **Optional improvements:** useful but not required; do not silently include them.

Choose the smallest implementation plan that satisfies the objective. List likely files/scenes/resources, responsibilities, data flow, failure behavior, verification and documentation impact.

### System lifecycle design when applicable

When work introduces or changes a long-lived Node/object, system ownership, shared Resources, signal/callback subscriptions, asynchronous work, scene transitions or other start/stop boundaries, design its lifecycle before implementation. Follow [System Lifecycle Design](SYSTEM-LIFECYCLE.md) and use [the lifecycle template](templates/system-lifecycle.md) for non-trivial changes. Identify runtime owner, owned versus borrowed resources, dependencies, startup/readiness/active/shutdown/cleanup behavior, late or duplicate events, partial failure, recovery and focused verification. Do not create a lifecycle document for a stateless helper or add a generic lifecycle framework just to satisfy the document.

### Prioritization

Use player journey, risk reduction, dependencies and learning value to order work. Use MoSCoW when scope needs explicit trade-offs:

- **MUST:** required for this increment to meet its objective.
- **SHOULD:** important, but the increment can still deliver without it.
- **COULD:** useful if cost and risk remain low.
- **WON'T (this increment):** explicitly excluded now; not necessarily rejected forever.

MoSCoW is a scope tool, not a substitute for acceptance criteria or evidence. Do not label every task MUST.

### Expected output

A short plan and risk list. For substantial work, record them in the Issue using the [Predict & Plan template](PREDICT-PLAN-TEMPLATE.md).

## 4. Concept Walk — understand before implementation

Use this phase when the owner is learning the relevant system or when the change crosses meaningful concepts.

Explain in this order:

1. **Problem:** what behavior or limitation are we solving?
2. **Concepts:** what existing Godot/C# concepts are involved, and why?
3. **Ownership:** which script/scene/resource owns each responsibility?
4. **Execution flow:** what happens first, next and last?
5. **Data flow:** what values enter, change and leave each step?
6. **Outcome:** what should the player or another system observe?

Use a small diagram, timeline, state table or concrete execution example when it makes the flow easier to reason about. Explain unfamiliar code through **problem → responsibility → data flow → outcome**. Do not bury the decision in a large code dump.

Concept Walk teaches the relevant mechanism; it does not authorize a product or architecture change.

## 5. Preview — before significant implementation

For significant work, do not start implementation until a preview has been presented.

The preview must include:

1. Current behavior, grounded in inspected code/scenes/resources.
2. Definite bugs or logic gaps.
3. Conditional risks and the conditions that make them relevant.
4. Optional improvements, clearly separated from required work.
5. The smallest viable implementation plan.
6. Proposed code/scene/resource/contract changes, including affected callers and data flow.
7. Verification and documentation plan.
8. Decisions that require owner approval.

A preview is a review checkpoint, not a promise that the proposed code is already implemented. If investigation disproves an assumption, update the preview before proceeding.

Use the [Code Preview template](CODE-PREVIEW-TEMPLATE.md) when a durable review record is useful.

## 6. Approval Gate — ask only for decisions the owner owns

The agent may make small, reversible technical choices when they follow repository conventions. State important assumptions and proceed.

**Owner approval is required before:**

- Changing product/gameplay intent, player experience or acceptance behavior.
- Changing a public API, event/notification contract, scene contract or cross-system data contract.
- Changing persisted data formats, save schemas or requiring a migration.
- Introducing a hard-to-reverse architecture, platform or dependency decision.
- Changing established user-visible behavior outside the accepted objective.
- Merging a PR.

Do not ask for approval for every variable name, private method, local refactor or reversible implementation detail. If a decision is genuinely ambiguous and materially affects behavior or future compatibility, stop at the gate and present the alternatives and consequences.

Approval to implement is not approval to merge. Merge authorization must be explicit.

## 7. Implement — smallest complete change

- Work on a dedicated issue-scoped branch; never do task work directly on the default branch.
- Use the latest verified base, or the explicitly required stacked PR head. CI must also run for PRs targeting that stacked branch; do not restrict the pull-request trigger to `main` only.
- Make the smallest complete change that satisfies the approved objective.
- Preserve existing behavior and contracts unless the change is explicitly approved.
- Keep each function cohesive and responsibilities close to their owner.
- Avoid speculative abstractions, unnecessary managers/interfaces/factories/event buses, unrelated refactors, dependency changes and generated-file churn.
- Do not hard-code scene references or couple code to incidental node-tree ordering when an existing stable ownership path is available.
- Validate input at system boundaries and define meaningful failure behavior.
- Add or update tests for deterministic rules and important integration boundaries.
- Keep serialized Godot data, resource UIDs, paths and references valid.
- Update the plan if evidence forces a scope or approach change. If that change crosses an approval gate, stop and ask first.

### Git conventions

Branch pattern:

`<type>/<issue-number>-<kebab-case-description>`

Allowed types: `feat`, `fix`, `docs`, `test`, `refactor`, `chore`.

Use Conventional Commits, for example:

- `feat: add first-day activity selection`
- `fix: prevent duplicate time advancement`
- `docs: clarify feature lifecycle`
- `test: cover day rollover boundaries`
- `refactor: simplify scenario state flow`
- `chore: update validation tooling`

Keep commits focused and meaningful. Do not bundle unrelated formatting, generated files, secrets, machine-specific paths or cleanup.

## 8. Verify — prove the accepted behavior

Choose checks based on the changed boundary and risk. The exact commands and automated coverage are maintained only in [Repository Validation](VALIDATION.md).

### Verification levels

| Level | What it can establish | Examples |
|---|---|---|
| Static review | Structural consistency and detectable source/data errors | Diff review, naming, references, serialized scene checks |
| Unit | Deterministic rules in isolation | Time calculations, state transitions, validation rules |
| Integration | Real components work together | Godot nodes, signals, resources, lifecycle, persistence boundary |
| Smoke | A critical entry point loads/starts | Main scene instantiation, startup |
| End-to-end | A complete accepted player journey | Start → act → observe consequence → complete |
| Manual acceptance | Human judgment | Game feel, visual readability, timing, audio, usability |
| Export | Target build actually runs | Exported platform build and launch |

A successful compile does not prove scene composition, UI behavior, input, gameplay correctness or game feel. A headless smoke test proves only the startup path it exercises.

### Result states

Every reported check must use one of these states:

- **Passed:** executed on the stated commit and met its expected result.
- **Failed:** executed and did not meet its expected result.
- **Blocked:** could not execute because of a concrete blocker.
- **Skipped:** deliberately not run, with a reason.
- **Not run:** no execution was attempted.

Never report an unrun check as passed. Do not describe code inspection as a test.

### Evidence record

Record the exact branch and commit SHA, environment/tool versions, command or manual scenario, result, relevant logs/evidence and limitations. CI must be checked on the exact latest PR head SHA, not an earlier commit.

For manual checks, record preconditions, steps, expected result, observed result and what was not tested.

Use the [Verification Report template](VERIFICATION-REPORT-TEMPLATE.md) for substantial work.

## 9. Review and repair discipline

Review the final diff against the original objective and classify findings:

- **Definite bug:** a concrete incorrect behavior or defect supported by code, reproduction or test evidence.
- **Conditional risk:** a plausible failure only if a stated condition or usage pattern occurs. Name the condition and how to verify it.
- **Optional improvement:** a maintainability, clarity or future-proofing suggestion that is not required to meet the objective.

Do not present preferences as bugs. Do not inflate hypothetical risks into certain failures. Fix acceptance-blocking defects before handoff; track unrelated improvements separately.

**Two-failed-repairs stop rule:** after two unsuccessful attempts to repair the same failure, stop patching. Do not keep stacking speculative changes. Report:
1. What was attempted and the observed result of each attempt.
2. Current assumptions and evidence.
3. The smallest diagnostic checks that can distinguish the likely causes (logs, isolated test, resource inspection, reproduction).
4. The exact missing data or access needed from the owner.

Then wait for that evidence before attempting another repair.

## 10. Reflect — compare result with intent

After verification, ask:

- Does the change solve the original player/user problem?
- Did it introduce complexity that the objective does not need?
- Which assumptions were confirmed or disproved?
- What did the tests prove, and what remains unverified?
- Did implementation reveal a product/design question?
- Is follow-up work genuinely necessary, or can it wait?

Record learning and follow-up only when useful. Do not invent extra scope or turn every observation into a new Issue. For each meaningful repository work session, append a concise dated entry to `docs/SESSION-LOG.md` when there are new failures, repair attempts, test/playtest findings, owner decisions or unresolved work. Preserve exact errors and SHAs where available; distinguish observed facts from hypotheses. Do not duplicate the entire Project Status or write a conversation transcript.

## 11. Integrate / Document / Handoff

Before opening or updating a PR:

- Review the complete diff, changed paths and commit history.
- Confirm the branch is correctly based/stacked and the Issue link is accurate.
- Ensure acceptance criteria and non-goals are reflected in the PR.
- Update affected canonical documents in the same PR where practical.
- Run the repository validation and relevant focused checks.
- Verify CI on the exact latest PR head SHA.
- Report limitations and outstanding manual acceptance clearly.

A PR must describe problem, outcome, implementation, scope/non-goals, important decisions, acceptance criteria, risk classification, verification evidence, documentation impact and remaining limitations.

After merge, when explicitly authorized:

1. Inspect the resulting default-branch tree and merge commit.
2. Confirm the merged files and behavior match the reviewed PR.
3. Synchronize project status and feature status with verified evidence.
4. Close completed Issues and update dependent work.
5. Remove obsolete branches when appropriate.
6. Provide a concise handoff: completed, verified, not verified, remaining risks and next action.

The owner reviews and explicitly authorizes every merge. Do not self-merge, even when CI is green.

## Project planning and documentation lifecycle

The project documents have distinct authority:

| Document | Authority |
|---|---|
| [Game Vision / GDD](GDD.md) | Current intended player experience and product direction; living and revisable |
| [Feature Catalogue](features/FEATURE-CATALOG.md) | Index of candidate capabilities; not an approval or implementation promise |
| [Feature Status Register](features/FEATURE-STATUS.md) | Single source of truth for implementation status and evidence |
| Feature specification | Scope, behavior, rules, examples and acceptance for one selected feature |
| [System Dependencies](SYSTEM-DEPENDENCIES.md) | Provisional dependency hypotheses; not a mandatory roadmap |
| Technical documentation | Actual responsibilities, execution/data flow, contracts, schemas and constraints |
| [Project Status](PROJECT-STATUS.md) | Verified current baseline, blockers, milestone and next handoff |
| [Project Management](PROJECT-MANAGEMENT.md) | Work-item, prioritization and feature lifecycle conventions |

### Keep document maturity separate from implementation status

These are two different dimensions and must not be mixed.

**Document / decision maturity:**
- **Draft:** exploratory content, open questions or an unreviewed proposal. It may change freely.
- **Vision:** intended product direction or candidate capability, not selected implementation scope.
- **Proposed:** a concrete scope awaiting owner decision.
- **Approved:** the owner has accepted the product scope/behavior for implementation. This does not mean implementation has started.
- **Superseded:** replaced by a newer decision/specification; retain a link to the replacement.

**Feature implementation status:** use only the vocabulary defined in the [Feature Status Register](features/FEATURE-STATUS.md):
- **Vision:** candidate capability without an implementation commitment.
- **Planned:** selected with an agreed outcome and acceptance criteria; work has not started.
- **In progress:** implementation is underway on a tracked branch/PR.
- **Partial:** some behavior exists on the default branch, but completion intent is not met.
- **Implemented:** defined behavior is merged into the default branch and relevant verification evidence is recorded.
- **Deferred:** deliberately postponed.
- **Removed:** no longer part of the current vision.

“Verified” describes the evidence level for acceptance; it is not an additional Feature Status Register state. Do not mark a feature Implemented based on a draft, Issue or unmerged PR. Keep the register's definitions authoritative and link each status claim to evidence in the relevant merged baseline.

### Feature lifecycle

**Idea / discovery → Draft vision or feature entry → prioritization → owner-approved scope → feature specification and acceptance → Issue / branch → implementation → verification → status synchronization → completion or deferment.**

Keep the Feature Catalogue concise and link each selected feature to its detailed specification and implementation tracking. Do not write detailed specifications for every speculative idea. A draft document is normal during exploration; approval is needed only when committing to scope or changing product direction.

### Documentation synchronization

At planning time, identify which documents could be affected. During implementation, update only the authoritative documents that the change actually alters. Before handoff, ensure status claims match the verified baseline. After merge, synchronize project status and feature status before dependent work relies on them.

## Definition of Ready

A meaningful task is ready when the problem/outcome, scope/non-goals, observable acceptance criteria, relevant context, important risks/dependencies and proportionate verification plan are clear. Product/contract decisions that require the owner are identified.

## Definition of Done

A tracked task is done when accepted criteria are met; the diff is focused and reviewed; relevant checks have honest results; required manual acceptance is complete or explicitly outstanding; canonical docs/status are synchronized; CI is green on the exact latest PR head; and the owner has authorized merge. GitHub-tracked work is closed only after the agreed integration and handoff are complete.

## Templates

Use templates proportionally; do not force a large report for a trivial change.

- [Product Brief](PRODUCT-BRIEF-TEMPLATE.md)
- [Context Check Report](CONTEXT-CHECK-TEMPLATE.md)
- [Implementation Brief](IMPLEMENTATION-BRIEF-TEMPLATE.md)
- [Predict & Plan](PREDICT-PLAN-TEMPLATE.md)
- [Code Preview](CODE-PREVIEW-TEMPLATE.md)
- [Verification Report](VERIFICATION-REPORT-TEMPLATE.md)
- [Reflect & Handoff](REFLECT-HANDOFF-TEMPLATE.md)
- [System Lifecycle Design](SYSTEM-LIFECYCLE.md) and [lifecycle template](templates/system-lifecycle.md)
- [Session / Error Log](SESSION-LOG.md)
- Pull Request: [repository PR template](../.github/PULL_REQUEST_TEMPLATE.md)

## Automated validation

Use the single local command and rely on [Repository Validation](VALIDATION.md) for its exact scope, requirements and limitations. Do not duplicate its command list in this workflow or claim that automated checks replace manual acceptance.
