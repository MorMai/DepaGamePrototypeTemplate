---
id: T-013
title: Room 9 · Build Your Game + Prepare My Game for Submission
status: review
type: feature
lesson: all
priority: high
tags: [assignment, onboarding, build, scenes]
created: 2026-11-30
---

## Goal
The last hub door teaches learners how to build their own game and hand in the assignment with a build.

## Acceptance (done when)
- [x] `99_BuildYourGame` replaces `99_Sandbox`: one station per step (concept, beats, first level, Teach → Test blockout,
      switch puzzle, same prefab with two data assets, playtest + Pain Point, build & hand in) + an empty practice pad
- [x] Hub door 9 is titled *Build Your Game*; the assignment sign points to it
- [x] *Design Kit ▸ Prepare My Game for Submission…* checks the game, sets the build list (MyGame_Title first, kit scenes
      unticked), builds for the active platform, writes `SUBMISSION.txt` and zips `Builds/<name>_<title>.zip`
- [x] Old `99_Sandbox` scene and `Level_Sandbox` data are removed by Build Everything and kept out of the build list
- [x] BUILD_YOUR_GAME.md step 11 *Hand in your assignment*
- [ ] A learner runs it end to end on a fresh project (New Level → Prepare → zip runs on another PC)

## Notes
`Editor/DKSceneBuilder.BuildYourGame.cs`, `Editor/DKSubmitWindow.cs`. `Builds/` is in `.gitignore`.
