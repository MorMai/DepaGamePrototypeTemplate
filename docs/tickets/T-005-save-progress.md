---
id: T-005
title: Save settings (and a learner's own progress switches) between sessions
status: backlog
type: feature
lesson: L5.2
priority: low
tags: [progression, save]
created: 2026-11-29
---

## Goal
Settings (volume, fullscreen) and switches with *Reset On Scene Load* off last only while the game runs.
Save them so a learner's own game can keep progress between sessions. (The gallery has no progression of its own.)

## Acceptance (done when)
- [ ] Changing the volume, quitting and relaunching keeps the volume
- [ ] Switches with Reset On Scene Load off are saved and restored; Settings has a 'Reset progress' button

## Notes
Save to PlayerPrefs or JSON in persistentDataPath. Was "cleared-lesson stars"; the stars were removed with the Component Gallery (T-011).
