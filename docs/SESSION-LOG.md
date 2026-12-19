# Work Session and Error Log

This file preserves engineering findings and handoff context across work sessions. Read it during every Context Check when it exists; do not use it as a transcript of ordinary chat.

## Recording rules

- Add a dated entry for a meaningful repository work session when it produces a new failure, repair attempt, test/playtest finding, owner decision or unresolved follow-up.
- Record the branch and exact commit SHA/build when known, plus concise reproduction steps, expected versus actual behavior and checks performed.
- Preserve exact error text where available. If no log was captured, say so rather than inventing one.
- Separate **Observation** (what happened) from **Hypothesis** (a possible explanation). Do not promote a hypothesis to a confirmed cause without evidence.
- Record each repair attempt and its outcome. If the same defect remains after two focused attempts, follow the stop rule in `docs/WORKFLOW.md` instead of stacking guesses.
- Keep unresolved items visible across sessions. When resolved, append the resolution commit and verification evidence; do not erase the original failure.
- Record owner decisions that materially constrain product, architecture or implementation. Do not store credentials, secrets or unrelated personal information.
- Keep entries concise. `docs/PROJECT-STATUS.md` owns the current project-wide state; this file owns historical engineering observations and handoff details.

## Open findings

_None recorded in this log yet._

## Session entries

### 2026-12-20 — Repository workflow toolkit parity review (Issue #27 / PR #26)

- **Repository:** `TN13007/Prototype-2`.
- **Branch before this update:** `chore/23-transfer-validation-tools`, head `64d279d20312716f6a6c1eda203d287d33c689a4`, stacked on PR #14 head `d9ca90b92e03750a63a1dfe87fbb6e14b3d73c74`.
- **Observed repository state:** PR #14 and PR #26 were open and unmerged. PR #26's prior CI run #48 passed on its then-current head SHA; that result does not cover the additional files in this update.
- **Gap review:** the repo had no durable session/error log, no general system lifecycle guide/template, no topic reference map under `docs/ai/`, and no PR-title validator. Existing workflow, product, feature, testing, asset, release and project-management documents were retained as canonical sources.
- **Scope decision:** add only reusable RPG-relevant guidance and metadata validation. Do not copy OnlineGame multiplayer implementation notes or add agent-vendor-specific adapters/prompts/roles/skills.
- **Verification at the time of this entry:** the new changes had not yet received their own CI result. Verify the exact latest PR head before treating this work as complete.

### 2026-12-20 — CI repair: test project filename (Issue #27 / PR #14)

- **Observed:** CI run #51 on PR #14 head `1205bd17ab06e8c36c84e11fa04c6d8ad1c800d9` failed in `tools/check_project_naming.py` with: `tests/world_clock_checks/world_clock_checks.csproj: C# project file stem must use PascalCase segments.`
- **Verified cause:** the naming validator intentionally applies PascalCase to `.csproj` files under `tests/`; the existing test project filename was lowercase. The 39 Python tests, GitHub metadata, scene and Markdown checks passed before the naming failure.
- **Repair plan:** rename the test project to `WorldClockChecks.csproj`, update the unified validation command, add direct regression tests for the naming rule and clarify it in `docs/VALIDATION.md`.
- **Repair commit:** `23b44602d1a8defc0dc164c8e1f0e538e11b98a6` on PR #29 renamed the test project, updated the unified command, added two naming regression tests and clarified the convention.
- **Verification:** CI run [#52](https://github.com/TN13007/Prototype-2/actions/runs/50517061722) passed on exact PR #29 head `23b44602d1a8defc0dc164c8e1f0e538e11b98a6`: all 41 Python tests; GitHub metadata, scene, Markdown and naming validators; Godot import; .NET Release build (0 warnings/errors); deterministic checks; Godot solution generation; and main-scene smoke test. PR #14 remains unverified until PR #29 is integrated and CI is rerun there.

### 2026-12-20 — CI repair: FirstDayScenario private-field naming (Issue #10 / PR #14)

- **Observed:** after PR #29 was merged into the PR #14 branch, CI run #54 on head `e0d64493b7c6bfd65de5f712c37e21d570ed8889` passed all 41 Python tests, metadata/scene/Markdown/project-naming validators, Godot import, .NET Release build, deterministic checks, solution generation and main-scene smoke test. It failed only in the changed-file C# style check.
- **Exact diagnostics:** `scripts/FirstDayScenario.cs(10,44)` and `(59,26)` — IDE1006, missing `_` prefix for private fields.
- **Verified cause:** `.editorconfig` requires private fields to use `_` + camelCase. `Steps` and `CompletionText` are private static fields and violate that rule; this is naming-only and does not require behavior changes.
- **Repair:** rename them to `_steps` and `_completionText`, updating their references only. No scenario behavior or public API changes.
- **Additional CI finding:** run #55 on PR #30 stopped at GitHub metadata validation because the PR title used unsupported type `style`; corrected the title to `fix: align FirstDayScenario private fields with C# naming rules`. The code fix was not reached by that run.
- **Verification:** pending CI on the corrected PR title and then a fresh CI run on PR #14's new head.

### 2026-12-20 — CI repair integrated and verified on PR #14 (PRs #29 and #30)

- **PR #29 integration:** merged the PascalCase test-project filename repair into `refactor/10-integrate-first-day-scenario` at `e0d64493b7c6bfd65de5f712c37e21d570ed8889`.
- **PR #30 integration:** renamed the private static fields in `scripts/FirstDayScenario.cs` to `_steps` and `_completionText`, preserving all scenario behavior. Merged at `fb3384a9a53ece48ba00ea8e2f7d43fb99958f01`.
- **Metadata attempt:** CI run #55 rejected PR #30's initial `style:` title because the repository's accepted Conventional Commit types do not include it. The title was corrected to `fix:` before the successful run; this did not require source changes.
- **PR #30 verification:** CI run [#56](https://github.com/TN13007/Prototype-2/actions/runs/50517811841) passed on exact head `1a488e26229065f12c4b5d7892c7e99afae9cf18`: 41 Python tests; GitHub metadata, scene, Markdown and naming validation; Godot import; .NET Release build (0 warnings/errors); deterministic checks; solution generation; main-scene smoke test; and C# style/whitespace checks (IDE1006, IDE0011, IDE0040).
- **Final PR #14 verification:** CI run [#57](https://github.com/TN13007/Prototype-2/actions/runs/50517969252) passed on the exact PR #14 head `fb3384a9a53ece48ba00ea8e2f7d43fb99958f01`. It passed all 41 Python tests, metadata/scene/Markdown/naming validators, Godot import, .NET Release build (0 warnings/errors), deterministic checks, solution generation, main-scene smoke test, C# style checks for IDE1006/IDE0011/IDE0040 across all four changed C# files, and whitespace verification.
- **Current result:** the CI failures recorded above are resolved on PR #14's verified head. PR #14 remains open for owner review; no merge to `main` was performed.


### 2026-12-20 — Player action slice implementation started (Issue #33 / PR #39)

- **Owner decision:** Approved a typed C# action model for the first slice, `WorldClock` as the sole time owner, player-owned state mutation, and replacing the fixed linear first-day flow with repeatable small actions.
- **Base:** PR #14 branch `refactor/10-integrate-first-day-scenario`, exact parent head `3b9c83c7b478e7636d1a7b5e14c6f13e21d48ef3`; PR #14 remains open and unmerged.
- **Implementation branch:** `feat/33-player-actions-and-state`, stacked on that exact PR #14 head.
- **Scope:** Add `PlayerState`, typed action definitions/catalogue/service, Train and Rest, dynamic action-list UI, and deterministic checks. NPC behavior, social state, scheduling, generic event bus and world tick remain out of scope.
- **Prototype balance assumptions:** Training starts at 0; fatigue starts at 20 on a 0–100 scale. Train costs 60 minutes, adds 1 training and 20 fatigue; Rest costs 60 minutes and removes 20 fatigue. Train is available through fatigue 80; Rest is available from fatigue 20. These are provisional tuning values, not long-term balance commitments.
- **Verification limitation:** The connected repository workflow is available, but this execution container has neither .NET SDK nor Godot installed. Do not claim local build/import/playtest; rely on CI for automated verification and request owner UI playtest after CI passes.


### 2026-12-20 — Context-sensitive NPC interaction slice (Issue #34)

- **Owner decision:** Use a generic NPC test sample; a family member or other named NPC is profile data, not a special-case rule. Keep player self-actions in `PlayerActionService` and NPC interactions in a separate `NpcInteractionService`; do not introduce a global action context/registry.
- **Research principles applied:** Filter available interactions against the selected NPC; keep irrelevant actions out of the visible list; distinguish availability from the NPC's context-dependent response; let state-owning systems resolve consequences.
- **Base:** PR #14 branch head `d139ab09df4dd619f1317016369bf24466db646b`. CI run [#70](https://github.com/TN13007/Prototype-2/actions/runs/50522201763) passed on this exact SHA before this work began.
- **Implementation branch / PR:** `feat/34-stateful-npc-interactions`, [PR #40](https://github.com/TN13007/Prototype-2/pull/40), created from that exact verified head. Initial implementation commit: `f54b27471a69d767347a98fcd5e641de4719bd72`; documentation/status commit: `b9b49dbf3391b4c83b0e28401c94d7eebc76372a`.
- **Scope:** Generic NPC profile; NPC-owned Busy/Free state; contextual interaction availability; Greet response differs by context; Talk is available only while Free; Ask for Help changes Free to Busy; a test-only control switches Busy/Free; deterministic tests and main-scene smoke assertions.
- **Explicit limits:** No relationships, memory, schedules, goals, autonomy, dialogue framework, global action registry or world tick. NPC interactions do not advance `WorldClock` in this prototype slice; interaction time costs need a later concrete design.
- **Automated verification:** CI run [#72](https://github.com/TN13007/Prototype-2/actions/runs/50523969833) passed on exact PR #40 head `7e0011cf9b8e719529d1d92af664d41380cef1f3`: 41 Python tests; scene, naming, Markdown and metadata validation; Godot import; .NET Release build (0 warnings/errors); deterministic WorldClock/player/NPC checks; solution generation; main-scene smoke test (`MAIN_SCENE_SMOKE_TEST_PASSED`); C# style (IDE1006, IDE0011, IDE0040) and whitespace checks.
- **Verification limitation:** The local Godot/.NET worktree is unavailable, so no local build or manual UI playtest was performed. Owner UI acceptance remains pending.


### 2026-12-20 — Relationship facts, NPC knowledge and selective memory (Issue #35)

- **Owner decision:** Approved the accepted Ask for Help interaction as the first social event. It creates a promise, not proof that help was completed.
- **Base:** PR #14 branch head `089e9a7f1203b95e319a463c3d15f997629cb681`; CI run [#74](https://github.com/TN13007/Prototype-2/actions/runs/50524771541) passed on that exact SHA.
- **Implementation branch:** `feat/35-npc-knowledge-and-memory`, created from the verified PR #14 head.
- **Scope:** Immutable `HelpPromiseMade` event; pair-owned relationship fact; per-NPC knowledge with DirectExperience, Witnessed and Told sources; selective promise memory; Greet reaction; deterministic tests.
- **Explicit limits:** Witnessed is an explicit caller assertion because no location/presence system exists. Told requires a teller identity but does not implement rumor propagation. No inferred knowledge, global event history, relationship meters, promise fulfillment, schedules, goals, autonomy, world tick or save/load.
- **CI repair history:** Run #75 failed because `KnowledgeRecord` and `RelationshipFact` were declared in files with different primary-type names. Run #76 confirmed the same validator errors. The records were moved to `KnowledgeRecord.cs` and `RelationshipFact.cs`, and the test project references were updated.
- **Automated verification:** CI run [#77](https://github.com/TN13007/Prototype-2/actions/runs/50526231178) passed on exact PR #41 head `02f188a16b023e79c23e3ed58fa0d716fc668313`: all 41 Python tests; GitHub metadata, scene, Markdown and C# naming validation; Godot 4.7.2 import; .NET Release build (0 warnings/errors); deterministic WorldClock/player/NPC/social-state checks (`All deterministic checks passed.`); Godot solution generation; main-scene smoke test (`MAIN_SCENE_SMOKE_TEST_PASSED`); IDE1006/IDE0011/IDE0040 and whitespace checks.
- **Manual acceptance:** Not run. CI does not replace the owner UI playtest of Ask for Help → Greet. The connected repository workflow has no local Godot/.NET worktree.
- **Current handoff:** PR #41 remains open and unmerged, stacked on PR #14. Owner UI acceptance and explicit merge authorization are still pending.
