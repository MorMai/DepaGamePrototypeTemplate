---
id: T-002
title: Run Build Everything and playtest the Component Gallery
status: done
type: chore
lesson: core
priority: high
tags: [playtest, scenes]
created: 2026-11-29
---

## Goal
Run Design Kit ▸ Build Everything, then play every scene from 00_Title to check the layouts and puzzles work as designed.

## Acceptance (done when)
- [x] Build Everything finishes and opens 00_Title
- [x] Title → Main Menu → Play → start room; a start-room door loads its gallery room (G4 checked)
- [x] G3: plate turns green and the bridge appears; layouts of G1, G3, G5, G6 checked from above
- [x] G2: flag locked without the key, key shows in the HUD item slot, flag then opens the Result screen; Menu returns to the start room
- [x] G5: lever lowers the Animator Reactor drawbridge
- [x] G6: 3 + 7 answer builds the bridge with a First Try badge and score; Tab shows the Teacher View; a fall respawns at the path checkpoint
- [x] New Level for My Game: makes Level_1, MyGame_Title and MyGame_Concept; title → Play → Level_1; Pause → Quit returns to MyGame_Title

## Notes
Positions are in Editor/DKSceneBuilder.cs. The path runs along +X. Default double jump reaches about 5.7 m.

### Playtest 1 (2026-11-29, by Claude via computer use)
- Title → Main Menu → Settings (volume +/−, Back) → Play → hub: works.
- Hub door → L3 loads; Puzzle 1 plate turns green and the bridge appears.
- Fixed: Tab opened Pause instead of Teacher View (pause state change hid it).
- Fixed: objective text overflowed its banner (auto-size, wider box); HUD panels now opaque.
- Fixed: spawn signs crowded the HUD corners. Starts moved back 4 m, signs lowered 0.8 m.
- Note: the kit camera starts at 30° pitch and turns with any mouse movement (T-008).
- Not yet checked: L1, L2, L4, L5 run-throughs; Quit to Hub; stars.

### Playtest 2 (2026-11-30, by Claude via computer use) · Component Gallery
- Fixed: station signs sat high and were covered by the HUD. Signs are lower and tilt to face the camera.
- Fixed: the room intro sign stood in the camera's path (moved beside the walkway).
- Fixed: walkway checkpoints were off the walking line (now on the path centre).
- Fixed: Pause / Result / Game Over / Settings showed course text; now neutral for learners' own games.
- Note: the kit camera turns with any mouse movement (T-008); in a build the cursor is locked, so this is normal mouse look.
