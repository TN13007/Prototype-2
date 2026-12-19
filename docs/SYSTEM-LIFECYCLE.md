# System Lifecycle Design

This document defines how to reason about the lifetime and ownership of systems in this Godot project. It complements the end-to-end process in [WORKFLOW.md](WORKFLOW.md); it does not create another development workflow or require a lifecycle framework in code.

## When to use this design

Create or update a lifecycle design before implementing a meaningful change that introduces or changes:

- A long-lived Node, scene-level coordinator or runtime service.
- Ownership of shared state, Resources, nodes, timers, subscriptions or asynchronous work.
- Signal connections, callbacks or tasks that can outlive the caller or current scene.
- Scene transitions, pause/resume, restart, save/load or another start/stop boundary.
- A system that depends on another system becoming ready or being shut down.

A stateless helper, pure calculation or short-lived local object does not need a lifecycle document. Keep the design proportional to the risk.

## 1. Define responsibilities and ownership

For each affected system, record:

- **Purpose:** the behavior it owns and the boundary of that responsibility.
- **Runtime owner:** which scene/object creates, starts, coordinates and disposes it.
- **Owned resources:** Nodes, subscriptions, timers, tasks, collections or other resources it must release.
- **Borrowed resources:** dependencies it may use but must not dispose.
- **Dependencies:** what it needs and when each dependency becomes valid or unavailable.
- **Public interactions:** methods, signals, callbacks or data contracts crossing the boundary.
- **Authority:** which component is allowed to create or mutate the relevant state.

Give each disposable resource one clear owner. Do not let a coordinator reach into another system's private state just to make cleanup convenient. Composition and runtime ownership are related, but they are not automatically the same as gameplay responsibility.

For authored data, distinguish reusable definitions from per-run mutable state. A shared Resource should not accidentally become the storage location for one interaction's progress or one actor's changing state. Document intentional stateful Resources and their lifetime explicitly.

## 2. Describe lifecycle phases and invariants

For each relevant system, describe only the phases that apply:

| Phase | Questions |
|---|---|
| Construct / Initialize | What is allocated or connected? What can fail partway through? |
| Ready | Which dependencies and invariants must hold before use? |
| Active | Which operations and events are accepted? |
| Stop / Shutdown | How is new work rejected? What happens to work already in progress? |
| Cleanup / Disposed | Which resources are released, and who releases them? |

State the allowed transitions and invariants. Specify whether Start, Stop and cleanup may be called more than once and whether cleanup is safe to repeat. These are design questions, not a requirement to implement a generic enum or state machine.

## 3. Map dependencies and execution order

Draw or list the dependency graph between the affected systems.

- Initialize a dependency before a system that requires it.
- During shutdown, normally stop dependents before disposing the dependencies they use.
- Do not reverse the order mechanically; inspect the actual Godot scene-tree lifecycle, signal delivery, queued deletion and callbacks involved.
- For each dependency edge, state what is required and when it becomes valid or invalid.
- If two systems need each other during construction or cleanup, resolve the ownership/coordination issue explicitly instead of relying on incidental node order.

The Main scene or another composition root may wire systems together, but it should not become the owner of every rule or internal state.

## 4. Specify events, interruption and failure behavior

For events crossing a lifecycle boundary, define who emits and handles them, whether they may arrive before readiness or during shutdown, whether they can be duplicated or arrive late, and how stale callbacks are rejected safely.

Consider only the applicable failure paths:

- Initialization fails partway through.
- A required Resource or dependency is missing.
- A scene exits while a signal, timer or asynchronous operation is active.
- A user repeats or cancels an action while work is pending.
- A dependent disappears or becomes unavailable unexpectedly.
- A system is restarted after a failed or completed run.

For each case, record the expected state, cleanup owner and recovery behavior. Keep observed failures separate from conditional risks and hypotheses.

## 5. Plan implementation in dependency order

A useful default order is:

1. Stable data contracts and lowest-level deterministic rules.
2. Systems that own those rules or resources.
3. Coordinators that compose the systems.
4. Scene/UI entry points and player feedback.
5. Failure handling and focused integration/regression coverage.

This is a planning aid, not a mandate to split work into separate branches or classes. Prefer the smallest coherent change that preserves clear ownership.

## 6. Verify the lifecycle boundaries

Choose tests for the actual boundaries changed. Consider:

- Successful initialization and readiness.
- Missing dependency or partial initialization failure.
- Events received before Ready or during shutdown.
- Normal stop and scene exit.
- Repeated stop/cleanup.
- Late or duplicate callback after state has changed.
- Interrupted, canceled or restarted interaction.
- No stale subscription, timer, task, node or mutable state leaking into the next run.

Use deterministic tests for pure state rules, Godot integration tests for collaborating Nodes/Resources/signals and manual playtests for behavior that depends on the actual UI or player experience. Record exact commands, commit SHA, expected/observed results and untested cases in [GODOT-TESTING.md](GODOT-TESTING.md) and [SESSION-LOG.md](SESSION-LOG.md) when appropriate.

## 7. Keep the design current

Update lifecycle documentation when implementation changes ownership, dependencies, transitions or failure behavior. It must describe verified implementation rather than an intended architecture that code does not follow.

Use [the lifecycle template](templates/system-lifecycle.md) for non-trivial work. The completed design may be recorded in an Issue/PR brief or a focused technical document when it needs to persist beyond the task.
