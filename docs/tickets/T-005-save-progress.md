---
id: T-005
title: Save cleared-lesson stars and settings between sessions
status: backlog
type: feature
lesson: L5.2
priority: medium
tags: [progression, save]
created: 2026-11-29
---

## Goal
Progress switches (Progress_Lx_Cleared) persist only while the game runs. Save them so progression 'shows the long journey' across sessions.

## Acceptance (done when)
- [ ] Clearing L1, quitting and relaunching still shows the L1 star
- [ ] A 'Reset progress' button exists in Settings

## Notes
Could save switches with resetOnSceneLoad = false to PlayerPrefs or JSON in persistentDataPath.
