---
id: T-002
title: Run Build Everything and playtest all learner scenes
status: todo
type: chore
lesson: core
priority: high
tags: [playtest, scenes]
created: 2026-11-29
---

## Goal
Run Design Kit ▸ Build Everything, then play every scene from 00_Title to check the layouts and puzzles work as designed.

## Acceptance (done when)
- [ ] Build Everything finishes and opens 00_Title
- [ ] Every hub door loads its scene and Quit to Hub returns
- [ ] L1: every gap is jumpable with default Player Data; falling into the pit respawns at the checkpoint
- [ ] L3: the 8 m bridge gap and 6 m door cannot be skipped by double jump
- [ ] L3 AND gate opens only with both plates pressed (boxes)
- [ ] L4: the drawbridge lowers after the lever and the player can cross it
- [ ] L5: wrong answers drop and return, correct answers build the bridge, Tab shows the Teacher View
- [ ] Clearing a lesson lights its star in the hub

## Notes
Positions are in Editor/DKSceneBuilder.cs. The path runs along +X. Default double jump reaches about 5.7 m.
