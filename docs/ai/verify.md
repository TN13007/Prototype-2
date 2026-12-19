# Verification Reference

Use three canonical sources:

- [VALIDATION.md](../VALIDATION.md) owns the unified automated command, prerequisites, CI steps and limitations.
- [GODOT-TESTING.md](../GODOT-TESTING.md) owns test selection, manual playtesting and export testing.
- [QUALITY-GATES.md](../QUALITY-GATES.md) owns Definition of Ready/Done and evidence standards.

## Select checks by risk

| Check | What it can establish |
|---|---|
| Static validation | Repository conventions and detectable structural/reference problems |
| Unit | Deterministic rules and state transitions |
| Integration | Real scene, Node, Resource, signal or lifecycle boundaries |
| End-to-end | An accepted player journey from entry condition to visible outcome |
| Smoke | The exact startup path exercised by the test |
| Manual | Input, readability, timing, UI behavior and game feel |
| Export | The exported build launches and behaves on the target platform |

Not every change needs every layer. Do not create placeholder tests or large test infrastructure without a demonstrated need.

## Evidence discipline

Record exact branch and commit SHA, tool versions, commands/scenarios, result and limitations. Use only Passed, Failed, Blocked, Skipped or Not run. CI must be checked on the latest PR head SHA; an earlier green run is not evidence for newer code.

A build does not prove gameplay correctness. A headless smoke test does not prove UI quality, usability or game feel. Manual acceptance remains outstanding until actually performed and recorded.
