---
applyTo: "scenes/**/*.tscn,resources/**/*.tres,assets/**/*,project.godot"
---

# Godot serialized data rules

- Inspect the complete owning scene/resource and all references before editing.
- Preserve resource UIDs, resource IDs, node paths, signal connections and exported-property contracts.
- Check exact path casing and parent-node paths.
- Do not edit generated `.godot/`, `bin/` or `obj/` content.
- Do not delete `.uid` or `.import` metadata as generic cleanup.
- After serialized edits, run Godot import and inspect affected scenes in the editor when available.
- Use the Godot editor for complex scene/resource changes when practical; do not guess serialized IDs.
