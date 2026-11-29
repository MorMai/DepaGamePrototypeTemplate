---
id: T-011
title: Component Gallery replaces the lesson scenes
status: done
type: design
lesson: all
priority: high
tags: [scenes, scope, onboarding]
created: 2026-11-30
---

## Goal
The prototype teaches what each component does and how to use it, nothing more. The lectures teach the theory and the
learner builds the game. The L1–L5 scenes retold the lectures and played like a short game, so they are replaced.

## Acceptance (done when)
- [x] Gallery rooms G1–G6 grouped by component, one station per component, sign = Does · Add (menu path) · Tune (data asset) + lecture tag
- [x] Start room: kit-not-a-game welcome, Sensor → Switch → Reactor demo, one door per room + Sandbox, how to start My Game; no stars
- [x] `00_Title` labelled as an example screen; `DKMainMenu` header and menu label are fields
- [x] First *New Level for My Game* also makes `MyGame_Title` and a blank `MyGame_Concept`; MyGame levels return to `MyGame_Title`
- [x] Old L1–L5 scenes, Level Data and switch assets removed; docs, CLAUDE.md and LECTURE_ALIGNMENT updated
- [x] Signs sit lower and tilt to the camera so the HUD does not cover them; gap stations get a walkway checkpoint

## Notes
Builder: `Editor/DKSceneBuilder.Gallery.cs`. Station helper `Station()`, room helper `Room()`, exit `Exit()`.
