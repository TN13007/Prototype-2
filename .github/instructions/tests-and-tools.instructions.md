---
applyTo: "tests/**/*,tools/**/*.py,.github/workflows/**/*.yml"
---

# Tests and validation tooling rules

- Read `docs/VALIDATION.md` and `docs/GODOT-TESTING.md` before changing validation or test infrastructure.
- Prefer deterministic, meaningful assertions over placeholder tests.
- Keep the unified validator as the single documented entry point; avoid adding overlapping check scripts.
- Use Python standard library only unless a dependency is explicitly justified and approved.
- Make CI and local validation exercise the same canonical command where practical.
- Report commands, exact commit SHA, environment and result states honestly.
