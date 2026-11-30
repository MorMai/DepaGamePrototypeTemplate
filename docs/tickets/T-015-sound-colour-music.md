---
id: T-015
title: Sound check, rope and state colours, unlit indicators, BGM (Music Data + Music Change)
status: review
type: feature
lesson: L1.3
priority: high
tags: [audio, music, feedback, colour]
created: 2026-11-30
---

## Goal
Before publishing: every event plays the right sound at a clear level, colours read the same in light and shadow,
and the kit has background music with a component to change it.

## Acceptance (done when)
- [x] Goal Flag plays a rising jingle (`jingles_NES03`); the old one (`NES00`, F-E-D#-D falling) read as Game Over
- [x] Every feedback clip imports normalised (Force To Mono + Normalize): the starter coin went from peak −11.5 dB to 0 dB
- [x] Kit mix: land 0.35, jump 0.5, trap warning 0.4 … coin 0.85, goal 1.0 (only where the volume was still the default 0.9)
- [x] Rope is a light warm brown with a little self-light
- [x] Checkpoint ring, socket light and build-grid cells are unlit and shadow-free
- [x] Plate, floor button and answer slot tops use a white "State colour" material: idle orange → pressed green, with a glow (Game Feel Data ▸ State Glow)
- [x] `Music Data` asset + `Music Change` reactor + one persistent music player (same track continues across scenes, new track cross-fades)
- [x] 昼下がり気分 on the title and start room, 日曜の午後 in every room; credits on the title screen, start-room sign, CREDITS.md
- [ ] Listen through once in the Editor (no playtest needed per the user; spot-check only)

## Notes
`Runtime/Audio/DKMusicPlayer.cs`, `DKMusicChange.cs`, `Runtime/Data/DKMusicData.cs`, `DKAssetFactory.FixFeedbackSounds/BuildMusic`,
`DKPrefabFactory.Kenney.StateTop/Indicator`. Prefab versions: Pressure Plate 3, Checkpoint 3, Floor Button 2, Answer Slot 2,
Rope Socket 2, Build Grid 2.
