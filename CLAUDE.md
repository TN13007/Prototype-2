# Claude Code — repository entry point

@AGENTS.md

The imported `AGENTS.md` and linked `docs/WORKFLOW.md` are the canonical repository instructions. Do not create a separate process or override their approval, verification, or no-merge rules.

For reusable workflows, use the Claude skill adapters under `.claude/skills/`; each adapter delegates to the canonical skill under `.agents/skills/`.
