---
id: T-003
title: Check the kit character clips map to Idle/Run/Jump/Fall/Land
status: done
type: chore
lesson: L4.4
priority: medium
tags: [animation]
created: 2026-11-29
---

## Goal
DK_PlatformerAnimator picks clips from character.glb by name (idle, sprint/run/walk, jump, fall, land). Confirm the right clip is in each state.

## Acceptance (done when)
- [x] Each of the 5 states plays a sensible clip
- [x] Run plays when moving, Jump on jump, Fall when VelocityY < 0, Land on touchdown

## Notes
Clip matching is in Editor/DKAnimatorFactory.cs (FindClip). Delete the controller asset and rebuild to regenerate.

### Result (2026-11-30)
character.glb has idle, run/sprint and jump clips. Mapping: Idle → idle, Run → sprint/run, Jump → jump,
Fall → jump (no fall clip in the kit), Land → idle (no land clip). The character runs while moving and poses on jumps.
A learner's own character with fall/land clips is picked up automatically by name.
