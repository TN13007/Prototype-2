# AI Agent and Tooling Guide

This document maps coding-agent integrations to the repository's existing workflow. It does not define a second workflow.

## Sources of truth

- `AGENTS.md`: mandatory repository-wide instructions and skill triggers.
- `docs/WORKFLOW.md`: canonical end-to-end process and approval gates.
- `docs/VALIDATION.md`: authoritative automated validation command and scope.
- `docs/GODOT-DEVELOPMENT.md` and `docs/GODOT-TESTING.md`: Godot-specific implementation and test rules.
- `docs/PROJECT-STATUS.md`: verified default-branch baseline and next handoff.

Tool-specific files are adapters. If an adapter conflicts with a canonical document, follow the canonical document and fix the adapter.

## Supported repository entry points

| Tool | Repository files | Purpose |
|---|---|---|
| OpenAI Codex | `AGENTS.md`, `.agents/skills/*/SKILL.md` | Always-on repo guidance and repo-local skills. |
| Claude Code | `CLAUDE.md`, `.claude/skills/*/SKILL.md` | Imports AGENTS.md and exposes thin skill adapters to canonical skills. |
| Gemini CLI | `GEMINI.md` | Imports AGENTS.md as the project context entry point. |
| GitHub Copilot | `.github/copilot-instructions.md`, `.github/instructions/*.instructions.md`, `.github/agents/*.agent.md`, `.github/prompts/*.prompt.md`, `.agents/skills/*/SKILL.md` | Repository/path instructions, selectable specialist agents, reusable prompt files and skills. |
| Cursor | `.cursor/rules/*.mdc`, `AGENTS.md` | Project rules for general workflow and Godot-specific files. Verify rule loading in the installed Cursor version. |

The repo does not currently define Windsurf, Cline, Aider or other tool-specific files. Add an adapter only when that tool is actually used; do not create speculative copies.

## Reusable skills

The canonical skill content lives in `.agents/skills/`:

| Skill | Use when | Main result |
|---|---|---|
| `repo-planning` | Meaningful feature, bug, architecture or cross-file work | Evidence-based Context Report, plan, preview and approval gate. |
| `godot-verification` | C#, scene, resource, project config, tests or tooling changes | Risk-based checks and commit-specific verification evidence. |
| `pr-handoff` | Preparing substantial work for owner review | Diff review, documentation sync, exact-head CI check and handoff. |

Claude Code adapters under `.claude/skills/` point to these canonical files. Copilot and Codex use `.agents/skills/`. If another agent does not discover the skill directory automatically, open the corresponding `SKILL.md` directly and follow it.

Skills are deliberately narrow. Do not load every skill for every request. The mandatory entry instructions still apply.

## GitHub Copilot customizations

- `.github/copilot-instructions.md` gives short repository-wide context.
- `.github/instructions/` contains path-scoped instructions for C#, Godot serialized data, and tests/tooling.
- `.github/agents/` contains selectable read-only planning/review roles, an implementation role, and a verification role.
- `.github/prompts/` contains manually invoked Context Check, Code Preview, and verification/handoff prompts.
- `.agents/skills/` contains reusable task workflows.

Custom agents have distinct permissions by intent: planner and reviewer are read-only; QA can execute checks but not edit; implementer can edit/execute and must have an approved scope.

## Workflow usage

For meaningful work:

1. Start with `AGENTS.md` and the mandatory entry documents.
2. Use `repo-planning` or the matching planner prompt/agent.
3. Stop at the Approval Gate. Approval to implement is not approval to merge.
4. After approval, implement only the accepted scope.
5. Use `godot-verification` when the changed boundary requires it.
6. Use `pr-handoff` before presenting the PR for review.

For trivial, reversible edits, use the short path in `docs/WORKFLOW.md`.

## Validation

Run the canonical command from the repository root:

```powershell
python tools/validate.py --base origin/main --head HEAD --branch (git branch --show-current) --check-branch
```

For stacked PRs, replace `origin/main` with the actual target base. GitHub Actions runs the same validator. Confirm CI against the exact latest PR head SHA, not an earlier commit.

The validator checks repository structure, naming, serialized scenes/resources, Markdown links/anchors, Godot import, .NET Release build, deterministic checks, solution generation and main-scene smoke startup. It does not prove manual UI quality or game feel.

## Security and autonomy

- Do not add credentials, API tokens, private keys or personal data to agent configuration.
- Do not add repository MCP server definitions that assume secrets or user authorization.
- Do not add automatic hooks that commit, push, merge, deploy or delete data.
- Ask the owner before changing product intent, public/cross-system contracts, persisted formats or hard-to-reverse architecture.
- Never merge without explicit owner authorization.

## Tool support limitations

The repository files provide instructions; they do not install or enable the tools themselves. The user must have the relevant agent product/extension and feature enabled. Custom agent profiles, prompt files, path-scoped instructions and skills may have different support across product surfaces and versions. Confirm activation in the actual tool before relying on it.

This repository change does not configure GitHub Projects, external MCP servers, credentials, user-level settings or CI secrets.
