---
id: T-012
title: Kit v2 with the Kenney packs (sounds, models, traps, blaster, bricks, rope, portals, UI skin)
status: review
type: feature
lesson: all
priority: high
tags: [kenney, audio, art, puzzle, ui, portal]
created: 2026-11-30
---

## Goal
Replace the placeholders with Kenney assets and add the missing verbs (shoot, build, carry), so the gallery shows a
fuller kit: one sound per object, readable particles, see-through doors, puzzle answers beyond platforms, a skinned UI.

## Acceptance (done when)
- [x] Every feedback event has its own sound; coin, checkpoint and gem no longer share one; audio preloads (no silent first coin)
- [x] Dust particles use an opaque lit material
- [x] Hub doors show a stencil view of the room behind them with a ripple on the frame (Play mode)
- [x] Carry-and-plug rope (verlet) + Rope Socket; lever, number block + Answer Slot and rope answers in G6
- [x] Lever, enemy (orc), checkpoint, spikes, door, key, gem, push box use Kenney models; old slime prefab and data removed
- [x] G7 Traps & Tools: timed spike trap, saw, conveyor, ladder, breakable crate, chest + key
- [x] G8 Blaster & Bricks: blaster + darts, targets, brick pile + build grid, floor button + sliding door
- [x] HUD and dialogue use the Kenney UI Pack skin (`DK_UISkin`), not the lecture-slide look
- [x] Build Everything: no errors; every room plays without Console errors

## Notes
Builders: `DKPrefabFactory.Kenney.cs` (versioned `GetOrBuild`), `DKSceneBuilder.Gallery2.cs`, `DKSceneBuilder.Portal.cs`.
Release test (2026-11-30): Build Everything clean, all 11 scenes play without Console errors, Windows test build succeeded
(0 errors, 0 warnings) after setting `UniversalRenderPipelineGlobalSettings` `m_AssetVersion` 11 → 10 (the asset came from a
newer URP and blocked every player build, including learners' hand-in builds).
Shaders in `Assets/DesignKit/Shaders`. Kenney packs in `Assets/_StarterKit/3rdParty/KenneyNL` (CC0).
