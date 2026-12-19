# Verify and Prepare Handoff

Verify the current approved change and prepare an evidence-based handoff.

1. Read `docs/VALIDATION.md`, `docs/GODOT-TESTING.md` and `docs/REFLECT-HANDOFF-TEMPLATE.md`.
2. Identify the exact branch, base SHA and current head SHA.
3. Run the unified validator using the actual target base. Run focused tests justified by the diff.
4. Inspect the full diff and synchronize canonical docs with the actual implementation.
5. Check CI on the exact latest PR head SHA; repeat the check if the head changes.
6. Record manual acceptance separately. Do not infer it from headless tests.
7. Complete reflection and handoff with Passed / Failed / Blocked / Skipped / Not run states.

Do not merge. Do not say the task is complete if required checks or documentation remain unresolved.
