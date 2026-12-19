---
name: pr-handoff
description: Use before handing substantial work to the repository owner for review. Audits the diff, synchronizes canonical documentation, verifies CI on the exact latest PR head and prepares a clear no-merge handoff.
---

# Pull request and documentation handoff

## Required procedure

1. Read `AGENTS.md`, `docs/WORKFLOW.md`, `docs/QUALITY-GATES.md`, `docs/VALIDATION.md` and `docs/REFLECT-HANDOFF-TEMPLATE.md`.
2. Compare the complete branch diff against the actual PR base.
3. Confirm every acceptance criterion has evidence. Separate automated checks from manual acceptance.
4. Update the authoritative docs affected by the change:
   - Product intent → `docs/GDD.md` or Product Brief.
   - Feature index/status → Feature Catalogue / Feature Status Register.
   - Rules and technical ownership/contracts → relevant feature/technical docs.
   - Setup and commands → README or setup guide.
   - Verification rules → testing/quality docs.
   - Current verified baseline and next handoff → Project Status.
5. Do not mark unmerged work as implemented in the default-branch status. Describe the PR as pending until merged.
6. Verify the current PR head SHA, then check CI on that exact SHA. If the branch moves, re-check the new head.
7. Complete reflection and handoff using `docs/REFLECT-HANDOFF-TEMPLATE.md`.
8. Report PR URL, branch, exact head SHA, CI result, manual acceptance status, known risks and next owner action.

## Boundaries

- Never merge, enable auto-merge or authorize a merge.
- Do not claim success based on an older commit's CI.
- Do not claim manual playtesting unless the owner reports it or it was actually performed.
