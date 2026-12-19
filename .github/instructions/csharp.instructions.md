---
applyTo: "scripts/**/*.cs,tests/**/*.cs"
---

# C# source rules

- Match each C# source filename to its primary PascalCase type name.
- Follow the existing nullable-reference and warning-as-error configuration.
- Keep scripts cohesive and place behavior with its actual owner.
- Inspect all callers before changing public methods, events, signals or data contracts.
- Avoid speculative interfaces, managers, factories, service locators and event buses.
- Add deterministic tests for meaningful rules and integration tests when correctness depends on Godot nodes/resources.
- Preserve the repository's explicit access modifiers and PascalCase/camelCase conventions.
