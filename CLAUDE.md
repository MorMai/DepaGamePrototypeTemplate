# CLAUDE.md

Guidance for Claude Code working in this repository.

## What this project is

A Unity **6000.3 LTS** (URP, Input System, TextMesh Pro) 3D platformer prototype template for a **Game Designer Course**.
It is a kit, not a finished game: the scenes (the **Component Gallery**) show how each component works, and learners build
their own game in `Assets/MyGame`. Don't add lecture theory or game progression (stars, story) to the gallery.
The course lectures are in `docs/DepaGameDesign1–5.pdf`. The **Design Kit** (`Assets/DesignKit`) turns each lesson into
designer-friendly components. Read `README.md` for the overview, `docs/DESIGN_KIT_GUIDE.md` for usage and
`docs/LECTURE_ALIGNMENT.md` for the lecture → code map. **Keep all three in sync with any change.**

Audience: game-design learners and teachers, not programmers. Everything must be usable from the Inspector.

## Architecture (do not break these rules)

1. **Sensor → Switch/Variable → Reactor.**
   - `DKSwitch` (ON/OFF) and `DKVariable` (int) are ScriptableObject *state assets* (`Runtime/Core`).
   - Sensors derive from `DKSensor` (`requires` condition + `onActivate` action list, `TryFire()`).
   - Reactors derive from `DKReactor` (`when` condition + `mode`; implement `OnActivate(bool instant)` / `OnDeactivate`).
   - Logic gates are `DKEvent` (When → Do). New puzzle behaviour = a new sensor or reactor, never a hard link between two scripts.
2. **Numbers live in data assets (Lecture 3.4).** Any number or sound a designer might tune goes in a `DKDataAsset`
   subclass (`Runtime/Data`), never as a field on a MonoBehaviour and never as a literal in code.
   - Components keep only **wiring/placement/content**: which switch, which targets, path points, label text.
   - Project-wide consistency values go in `DKGameFeelData`.
   - Data getters fall back to `XData.Default` (the class's field defaults). No duplicated fallback literals.
   - Pure engineering constants are allowed as `private const` with a comment (e.g. ground-stick speed).
3. **Every component explains itself.** Subclass `DKBehaviour`, add `[DKInfo("L3.3", "one-sentence summary")]`,
   `[AddComponentMenu("Design Kit/<Group>/<Name>")]`, and override:
   - `Explain()`: a plain-English sentence of what it will do *with the current settings*
   - `Validate(List<string>)`: setup warnings that cite the lesson (e.g. "Every event needs a sound (L1.3)")
   - `CollectWiring(reads, writes)`: the switches/variables it reads/writes (for wiring lines and "Used by")
   Data assets do the same via `DKDataAsset.Explain/Validate`.
4. **One MonoBehaviour / ScriptableObject per file, file name = class name** (Unity requirement for assets and components).
5. **Feedback is data.** Play feedback with `DKFeedbackData.Play(position, punchTarget, valueText)`; never play
   raw sounds/particles from gameplay code.
6. **Input** comes from `DKInput` (code-defined actions); designers never wire input.
7. **Colours** come from `DKPalette` (the course slide colours). The game UI look comes from the `DKUISkin` asset (Kenney UI Pack).
8. **Signifiers are consistent.** Interactables outline themselves while focused (`DKOutline.Set`, Game Feel Data ▸ Outline Focused).
   Outlines draw rendering layer 1 ("DK Outline") through Linework Lite's *Free Outline* feature, set up by `DKOutlineSetup`
   (found by reflection: the kit must compile and run without the package).

### Code style
- Namespace `DepaGame.DesignKit` (runtime) / `DepaGame.DesignKit.Editor` (editor). Class prefix `DK`.
- Keep C# compatible with **C# 9 / Unity 6** and avoid newer syntax. The repo has been compile-checked with C# 7.3 (`mcs`), so prefer it.
- Private fields `m_Name`, statics `s_Name`, constants `k_Name`; braces on new lines; 4-space indent.
- Tooltips on every serialized field, written for designers (cite the lesson where useful).
- Runtime assembly: `Assets/DesignKit/Runtime/DepaGame.DesignKit.asmdef`. Editor assembly: `.../Editor/DepaGame.DesignKit.Editor.asmdef`.

### Adding a component (checklist)
1. Decide its role: sensor, reactor, level piece, data asset, UI.
2. Put tuning numbers in a new or existing `DKDataAsset`; give it `[DKInfo]`, `[CreateAssetMenu(menuName = "Design Kit/...")]`, `Default`, `Explain()`.
3. Write the component (`DKInfo`, `AddComponentMenu`, `Explain`, `Validate`, `CollectWiring`).
4. Prefab: add a builder in `Editor/DKPrefabFactory.cs` (Kenney-model pieces in `DKPrefabFactory.Kenney.cs`) and a menu entry
   in `Editor/DKMenu.cs`. Use `KModel(pack, model, …)` for Kenney models (`Assets/_StarterKit/3rdParty/KenneyNL`) and
   `KSound(...)` for Kenney sounds. To change an existing prefab, raise its version in `GetOrBuild(name, build, version)`:
   Build Everything rebuilds it in place (GUID kept) once.
5. Sample data: add it in `Editor/DKAssetFactory.cs` (`GetOrCreate`, never overwrite existing assets).
6. Give it a station in the matching Component Gallery room (`Editor/DKSceneBuilder.Gallery.cs`, `.Gallery2.cs`): demo + sign with
   *Does · Add (menu path) · Tune (data asset)* and the lecture tag. Signs explain the component, not lecture theory.
7. Update `docs/DESIGN_KIT_GUIDE.md` and `docs/LECTURE_ALIGNMENT.md`.

### Do not
- Touch `Assets/MyGame/` from builders or scripts: it is the learner's own game (course outcome). `SetBuildScenes`
  must keep MyGame scenes in the build list.
- Edit anything in `Assets/_StarterKit` (reference copy of the Kenney kit; its scripts are not used by the Design Kit).
- Hand-edit `.unity` / `.prefab` / `.asset` YAML. Change the builders and re-run **Design Kit ▸ Build Everything**.
- Move `Assets/TextMesh Pro`, `Assets/Settings` or `Assets/InputSystem_Actions.inputactions` (GUID references).
- Put Thai text in world-space TMP until a Thai font asset exists (ticket T-004).
- Commit `Packages/dev.ameye.linework-lite` without checking its licence: it is an Asset Store package (standard EULA).
- Remove the Kenney credits (title screen *Credits*, start-room sign, `CREDITS.md`).

### Scenes
`00_Title` → `00_StartHere` (one see-through door per room, built last) → `G1`–`G8` gallery rooms → `99_BuildYourGame`
(Room 9: the assignment as stations + a practice pad, `Editor/DKSceneBuilder.BuildYourGame.cs`). Renamed or removed
kit assets go in `DKSceneBuilder.LegacyAssets`; Build Everything deletes them and keeps them out of the build list.
The hand-in tool is `Editor/DKSubmitWindow.cs` (*Design Kit ▸ Prepare My Game for Submission…*).

## Verifying changes
Claude Code cannot run the Unity Editor. Before handing back:
1. Re-read changed files for Unity API correctness (Unity 6000.3 APIs; `FindFirstObjectByType`, `linearVelocity`, `TextWrappingModes`).
2. Optional syntax/type check with Mono if available: compile `Assets/DesignKit/Runtime/**/*.cs` against Unity stubs.
3. Tell the user exactly what to test in the Editor: which menu to run, which scene to play, what to look for.
4. Prefabs are rebuilt only when their builder version is raised (asset label `DKv<n>`). If you changed
   `DKScreens.BuildDefaultLayout` (HUD/screens), raise the Game Manager version or tell the user to run
   **Design Kit ▸ Rebuild HUD & Screens**, then **Build Everything**.
5. When the Editor is available, the release check is: Build Everything → Console has no errors → play `00_Title` and every
   room → no errors in Play mode → **Design Kit ▸ Tools ▸ Test Build (ticked scenes)** succeeds (writes `Builds/KitTest`).

## Git
- Commit with the repository's configured user. **Do not add `Co-Authored-By` or other AI attribution lines.**
- Small, focused commits; message: imperative summary line + bullet body. Reference ticket IDs (`T-012`).
- Never commit `Library/`, `Temp/`, `Logs/`, `UserSettings/` (already in `.gitignore`).
- Don't push unless the user asks.

## Tickets & kanban board

Tickets are markdown files in `docs/tickets/`, one per ticket: `T-###-short-slug.md`.
`docs/BOARD.md` is **generated**. Never edit it by hand; run `python tools/board.py` after any ticket change.

### Ticket format
```markdown
---
id: T-012
title: Add a rotating hazard (saw)
status: todo            # backlog | todo | doing | review | done
type: feature           # feature | bug | chore | docs | design | content
lesson: L1.2            # L1.1 … L5.4, or "core"
priority: medium        # low | medium | high
tags: [hazard, reactor]
created: 2026-11-29
---

## Goal
What and why, in one or two sentences (cite the lecture slide if relevant).

## Acceptance (done when)
- [ ] Testable checks, with numbers (Lecture 1.4: "if you can't test it, it isn't a requirement")

## Notes
Design decisions, links, files touched.
```

### Workflow when the user asks
- **"Open a ticket for X"**: create the next free `T-###` file with `status: todo` (or `backlog` for ideas), then regenerate the board.
- **"Work on T-###"**: set `status: doing`, implement, tick the acceptance boxes, set `status: review`, regenerate the board, summarise what to test.
- **User confirms it works**: set `status: done`, regenerate the board, commit (`T-###: summary`).
- **"Show the board" / "what's next"**: run `python tools/board.py`, then read `docs/BOARD.md`. Suggest the highest-priority `todo`.
- Filter by tag: `python tools/board.py --tag puzzle` prints matching tickets.
