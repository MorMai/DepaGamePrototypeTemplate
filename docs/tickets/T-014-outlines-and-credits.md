---
id: T-014
title: Outlines on interactables (Linework Lite) + Kenney credits
status: review
type: feature
lesson: L2.2
priority: medium
tags: [signifier, outline, credits]
created: 2026-11-30
---

## Goal
L2.2 signifier: the lever (or anything E will use) gets an outline. Credit Kenney where players and learners see it.

## Acceptance (done when)
- [x] The focused Interactable (lever, chest, brick, rope end, number block, brick pile) gets a yellow outline; it goes away when out of range or carried
- [x] `Outline` component (Always / Player is near) for anything else; the blaster uses it until picked up
- [x] Build Everything creates `Rendering/DK_OutlineSettings` and adds *Free Outline* to PC and Mobile renderers; names rendering layer 1 "DK Outline"
- [x] The kit compiles and runs without Linework Lite (reflection; no asmdef reference)
- [x] Title screen *Credits* button and screen (also on learners' `MyGame_Title`), start-room credits sign, `CREDITS.md`
- [ ] Decide whether `Packages/dev.ameye.linework-lite` may be committed (Asset Store EULA); until then it is not in git

## Notes
`Runtime/Feedback/DKOutline.cs`, `Editor/DKOutlineSetup.cs`, `DKInteractable.SetFocusOutline`, `DKMainMenu` credits.
