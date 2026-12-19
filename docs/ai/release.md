# Assets and Release Reference

The authoritative guides are [ASSET-PIPELINE.md](../ASSET-PIPELINE.md) and [RELEASE.md](../RELEASE.md).

## Assets

Before adding an asset, identify its source, creator/vendor, license, attribution requirements, original URL/package and any modifications. Do not infer permission from free availability. Keep source assets when licensing permits and let Godot manage generated import cache.

Inspect imported output in the engine, verify affected references and include before/after evidence for material changes.

## Release

A release is a verified build of a specific commit, not simply a merged PR or successful editor build.

Use the release checklist to confirm scope/version, target platform, CI, regression and manual acceptance, asset licensing, matching export templates and successful launch of the exported build on the target platform. Record artifact, commit and known limitations.
