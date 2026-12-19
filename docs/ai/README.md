# Shared Workflow Reference — Prototype-2

This directory is a topic-based reference kit for contributors and coding agents. It does not define a second workflow, replace the project documents or contain vendor-specific agent adapters.

## Authority

1. Direct owner instructions and explicitly approved decisions.
2. The canonical Prototype-2 documents listed below.
3. The topic references in this directory, which summarize how to find and apply those documents.

[AGENTS.md](../../AGENTS.md) is the repository entry point. [WORKFLOW.md](../WORKFLOW.md) is the single end-to-end development process. When a topic reference conflicts with a canonical project document, follow the canonical document and correct the reference.

## Topic map

| Topic | Reference in this directory | Canonical Prototype-2 source |
|---|---|---|
| End-to-end work and approval | [AGENTS.md](../../AGENTS.md) | [WORKFLOW.md](../WORKFLOW.md) |
| Git, branch, commit and PR | [git.md](git.md) | [CONTRIBUTING.md](../../CONTRIBUTING.md); [PROJECT-MANAGEMENT.md](../PROJECT-MANAGEMENT.md); [WORKFLOW.md](../WORKFLOW.md) |
| Product intent and player journey | [planning.md](planning.md) | [GDD.md](../GDD.md); [Feature Catalogue](../features/FEATURE-CATALOG.md); [Feature Status Register](../features/FEATURE-STATUS.md) |
| Godot/C# ownership and project conventions | [godot.md](godot.md) | [GODOT-DEVELOPMENT.md](../GODOT-DEVELOPMENT.md); [SYSTEM-LIFECYCLE.md](../SYSTEM-LIFECYCLE.md) |
| Documentation and decisions | [docs.md](docs.md) | [WORKFLOW.md](../WORKFLOW.md); [Decision Records](../decisions/README.md) |
| Tests, CI and evidence | [verify.md](verify.md) | [VALIDATION.md](../VALIDATION.md); [GODOT-TESTING.md](../GODOT-TESTING.md); [QUALITY-GATES.md](../QUALITY-GATES.md) |
| Assets and release | [release.md](release.md) | [ASSET-PIPELINE.md](../ASSET-PIPELINE.md); [RELEASE.md](../RELEASE.md) |
| Cross-session engineering findings | — | [SESSION-LOG.md](../SESSION-LOG.md) |

## Use

- Read only the topic reference relevant to the current task.
- Keep exact commands, project-specific schemas and acceptance criteria in their canonical documents.
- Do not copy large workflow checklists into Issues, prompts or multiple documentation files; link to the canonical source.
- These files do not prove that a tool, GitHub ruleset or CI check is configured. Verify repository settings and workflow runs directly.
