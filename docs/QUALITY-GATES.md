# Quality Gates

Quality gates are evidence requirements, not a fixed list of tools. The end-to-end process that applies them is defined in [Working Workflow](WORKFLOW.md).

## QA and QC

- **QA (Quality Assurance):** prevent defects through clear requirements, acceptance criteria, design review, coding standards and risk-based test planning.
- **QC (Quality Control):** detect defects by running tests, importing scenes/resources, inspecting builds, reproducing bugs and performing acceptance checks.

QA starts before implementation; QC produces evidence about a specific change or build.

## Definition of Ready

A meaningful work item is ready when its outcome, scope, non-goals and observable acceptance criteria are clear; relevant context and important dependencies are understood; owner decisions are identified; and a proportionate verification plan exists.

## Definition of Done

A tracked change is done when accepted criteria are met; relevant checks have honest results; required manual acceptance is complete or explicitly outstanding; the diff is focused and reviewed; canonical documentation is synchronized; CI is green on the exact latest PR head; and the owner has authorized merge.

## Verification levels

| Level | Establishes | Examples |
|---|---|---|
| Static | Detectable structural/source/data consistency | Diff review, naming, references, serialized scene checks |
| Unit | Deterministic rules in isolation | Pure C# calculations, validators, state rules |
| Integration | Real collaborating components | Scene composition, signals, resource loading, persistence boundary |
| Contract | Compatibility with a defined interface/data format | Save schema, resource contract |
| End-to-end | A complete player journey | Enter area → interact → receive result |
| Smoke | A critical entry point starts | Import, main scene startup, exported build startup |
| Manual acceptance | Human judgment | Input feel, visual readability, timing, animation, audio |

Choose levels by risk. Do not add tests merely to increase test count.

## Risk-based test design

Consider normal behavior, invalid/missing/unavailable input, boundaries, state invariants, repeated or interrupted actions, regression cases and meaningful combinations of conditions. A test should fail when intended behavior breaks.

## Review classification

- **Definite bug:** concrete incorrect behavior supported by evidence.
- **Conditional risk:** failure is plausible only under a named condition; state how to check it.
- **Optional improvement:** useful but not required to meet the accepted objective.

Do not present preferences as bugs or hypothetical risks as certain failures.

## Bug triage

Severity describes impact; Priority describes urgency. A reproducible bug includes version/commit, platform, steps, expected and actual behavior, evidence and affected player journey. Track uncertain reproduction as an investigation rather than inventing a cause.

## Evidence and result states

Record exact branch and commit SHA, environment/tool versions, command or manual scenario, result, relevant logs/evidence and remaining limitations.

Use only these result states:

- **Passed:** executed on the stated commit and met the expected result.
- **Failed:** executed and did not meet the expected result.
- **Blocked:** could not execute because of a concrete blocker.
- **Skipped:** deliberately not run, with a reason.
- **Not run:** no execution was attempted.

A headless startup test does not prove interactive gameplay, visual quality or game feel. A successful compile is not proof of gameplay correctness.

## Automated validation

[Repository Validation](VALIDATION.md) is the single source of truth for the unified command, prerequisites, coverage and limitations. Do not duplicate its detailed command list here. CI must pass on the exact latest PR head SHA; manual acceptance remains separate.
