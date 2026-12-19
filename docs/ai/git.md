# Git and GitHub Reference

The exact project conventions are owned by [CONTRIBUTING.md](../../CONTRIBUTING.md), [PROJECT-MANAGEMENT.md](../PROJECT-MANAGEMENT.md) and [WORKFLOW.md](../WORKFLOW.md). This file is a checklist, not an alternate policy.

## Before editing

1. Confirm repository, current branch, base SHA and worktree status.
2. Preserve unrelated user changes; never reset, clean or stage blindly.
3. Inspect the active Issue, related PRs, reviews and the latest CI for relevant SHAs.
4. Confirm whether work depends on an open PR. For stacked work, branch from the exact dependency PR head and configure/verify CI for that target.

## Branch and commits

- Work on an issue-scoped branch, not directly on the default branch.
- Use `<type>/<issue-number>-<kebab-case-description>` with the types defined in CONTRIBUTING.md.
- Use Conventional Commits and keep each commit focused.
- Inspect the staged diff before committing. Exclude cache, generated files and unrelated cleanup.

## Issues and PRs

- Use Issue types and backlog conventions in PROJECT-MANAGEMENT.md.
- Acceptance criteria should describe observable behavior or evidence, not implementation activity.
- A PR should state objective, scope, non-goals, related Issues, implementation, risks, verification and documentation impact.
- Confirm the exact latest PR head SHA has green CI before handoff.
- Treat manual acceptance as a separate gate when it requires the owner's machine or judgment.
- Never merge without explicit owner authorization.

## After merge

When authorized, verify the merge commit and default branch, synchronize the project status/feature register from evidence, close only completed Issues and remove obsolete branches when appropriate.
