---
id: T-003
title: Check the kit character clips map to Idle/Run/Jump/Fall/Land
status: todo
type: chore
lesson: L4.4
priority: medium
tags: [animation]
created: 2026-11-29
---

## Goal
DK_PlatformerAnimator picks clips from character.glb by name (idle, sprint/run/walk, jump, fall, land). Confirm the right clip is in each state.

## Acceptance (done when)
- [ ] Each of the 5 states plays a sensible clip
- [ ] Run plays when moving, Jump on jump, Fall when VelocityY < 0, Land on touchdown

## Notes
Clip matching is in Editor/DKAnimatorFactory.cs (FindClip). Delete the controller asset and rebuild to regenerate.
