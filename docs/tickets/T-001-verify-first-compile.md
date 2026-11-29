---
id: T-001
title: Verify first compile and package resolve on Unity 6000.3
status: done
type: chore
lesson: core
priority: high
tags: [setup, unity-version]
created: 2026-11-29
---

## Goal
Open the project in Unity 6000.3 LTS for the first time after the Design Kit was added. The kit came from 6000.6, so packages and assets must resolve on 6.3.

## Acceptance (done when)
- [x] Package Manager resolves URP, Input System, glTFast, uGUI with no errors
- [x] Console shows 0 compile errors in DepaGame.DesignKit and DepaGame.DesignKit.Editor
- [x] Kit 'serialized with a newer version' warnings (if any) are listed in Notes

## Notes
If a package version is rejected, switch to the version Package Manager offers and note it here. Compile was checked with Mono + hand-written Unity stubs only.

### Result (2026-11-30, Unity 6000.3.11f1)
- Packages resolved; 0 compile errors in both Design Kit assemblies; Build Everything runs clean.
- No "newer version" warnings seen. One harmless engine warning remains on every load:
  *Missing types referenced from component UniversalRenderPipelineGlobalSettings … PathTracing* (URP settings asset from 6000.6).
  Gameplay and rendering are unaffected.
