# DepaGame Prototype Template · Design Kit

A playable **3D platformer prototype for the Game Designer Course** (การดีไซน์เกม · UX/UI · Unity · 3D Animation · Educational Game Design).
It turns each lesson's ideas into **small, reusable Unity components** that a designer can combine without writing code. Puzzle logic is built from **switches and variables** you connect in the Inspector.

> Built on the unofficial Unity port of Kenney's *Starter Kit 3D Platformer* (see [Credits](#credits)).
> Unity **6000.3 LTS** · URP · Input System · TextMesh Pro

---

## Quick start

1. Open the project in **Unity 6000.3 (6.3 LTS)**. On first open, Unity resolves packages (URP, Input System, glTFast, uGUI).
2. Menu **Design Kit ▸ Build Everything (data, prefabs, scenes)**. One click creates:
   - the sample **data assets** in `Assets/DesignKit/Data`
   - the **prefabs** in `Assets/DesignKit/Prefabs`
   - the **Animator Controllers** in `Assets/DesignKit/Animation`
   - the **learner scenes** in `Assets/Scenes`, already added to the build list
3. Open `Assets/Scenes/00_Title` and press **Play**.
4. **Build your own game** (the course outcome): **Design Kit ▸ New Level for My Game…** creates a playable level in
   `Assets/MyGame`. Follow **[docs/BUILD_YOUR_GAME.md](docs/BUILD_YOUR_GAME.md)** step by step, lesson by lesson.

| Control | Keyboard | Gamepad |
|---|---|---|
| Move | WASD / arrows | Left stick |
| Jump (press twice = double jump) | Space | A / Cross |
| Use lever / sign | E | X / Square |
| Pause | Esc | Start |
| Teacher View | Tab | Select |
| Camera | Mouse / scroll | Right stick |

---

## Course outcome: learners build their own game

The lesson scenes teach the pieces. The goal is that every learner **ships their own game with this template**:

| Step | Where | Lesson |
|---|---|---|
| Plan the concept, core loop and level sketch | *Design Kit ▸ Select Game Concept* | L1 |
| Create your level (start, goal, player, camera, HUD ready) | *Design Kit ▸ New Level for My Game…* → `Assets/MyGame` | L3.1 |
| Blockout and drop in pieces | *GameObject ▸ Design Kit* | L3.1–3.2 |
| Puzzles with switches | Sensor → Switch → Reactor | L3.3 |
| Tune the numbers in your own data assets | `Assets/MyGame/Data` | L3.4 |
| Feedback, signifiers, forgiveness, HUD | Feedback Data, Signifier, Checkpoint | L2 |
| Art and animation | *Check Selected Asset*, 5-state Animator | L4 |
| Learning objective, challenge, Teacher View | Learning components | L5 |
| Playtest, fix, make it standalone | Title ▸ Play Scene, Build Profiles | all |

Full walkthrough and hand-in checklist: [docs/BUILD_YOUR_GAME.md](docs/BUILD_YOUR_GAME.md).
Learner guide slides (Canva, lecture deck style): [Learner Guide](https://www.canva.com/design/DAHcT8om9kg). It shows what learners should accomplish across the 5 lessons, ending with their own game.
`Build Everything` never touches `Assets/MyGame`, and it keeps your levels in the build list.

---

## The idea: a mental puzzle kit

Every interactive thing is one of three roles:

```
 SENSOR ─────────▶ SWITCH / VARIABLE ─────────▶ REACTOR
 notices something      a shared memory asset         does something when a
 (touch, stand, press E,  (ON/OFF, or a number)         condition is true
  timer, collect)                                       (door, bridge, mover, event)
```

* **Switches** (`ON/OFF`) and **Variables** (whole numbers) are **ScriptableObject assets** that many objects share. Create them with *Project ▸ Create ▸ Design Kit*.
* **Sensors** run **actions**: *Switch ▸ Turn ON*, *Variable ▸ Add 1*, *Show Message*, *Play Feedback*, *Load Scene*…
* **Reactors** read a **condition** written as a sentence: *"Switch `Gate` is ON AND `Gems` ≥ 3"*.
* The **Event (When → Do)** block is a logic gate: **AND** (Match: ALL), **OR** (ANY), **NOT** (*is OFF*), **counter** (*Variable ≥ N*).
* **Design Kit ▸ Show Wiring Lines** draws sensor → switch → reactor links in the Scene view.
* Every component shows **"What it does now"** in the Inspector, as a plain-English sentence, plus warnings for missing setup.

## Numbers live in data assets (Lesson 3.4)

Components hold only **scene wiring** (which switch, which objects, the path points). Every **number or sound** lives in a data asset that many objects share:

| Asset | Lesson | Holds |
|---|---|---|
| Player Data | L3.3/3.4 | speed, acceleration, air control, jump height 2.5 m / 0.4 s to peak, coyote time, jump buffer, health, feedback |
| Item Data | L3.4 | value, pickup feedback, spin/bob |
| Enemy Data | L3.4 | speed, damage, patrol range, stomp |
| Level Data | L3.4 | objective, time limit, coin target, lives, next level, music |
| Feedback Data | L2.3 | one row of the feedback template: event, +/−, visual, audio, haptic, hit-stop, *player learns* |
| Hazard / Mover / Falling Platform / Bounce Pad Data | L1.2–L3.2 | how each kind of object behaves |
| Challenge Data · Learning Objective · Badge | L5 | the learning chain, measures, points & badges |
| Game Feel Data | L2.2 | project-wide timing, shake, signifier look (consistency) |
| Game Concept | L1.1/1.4/5.1 | One-Page Concept, core loop, mechanics map, Mini GDD requirements, educational purpose |
| Asset Spec | L4.1 | polygon/texture budgets, scale, rig: used by *Design Kit ▸ Check Selected Asset* |

## Learner scenes

| Scene | Lesson | What it shows |
|---|---|---|
| `00_Title` | L2.4 | Title → Main Menu (Play · Settings · Quit) → Settings (Back) |
| `00_StartHere` | — | Hub: controls, a live *Sensor → Switch → Reactor* demo, one door per lesson, stars for cleared lessons |
| `L1_GameDesign` | L1 | 6 building blocks, core loop, Start → Challenge → Reward → Goal, Teach → Test → Twist, mechanics vs rules, level-sketch labels |
| `L2_UXUI` | L2 | positive vs negative feedback, forgiveness, affordance & signifier, HUD corners, item slot that shows only when it matters, Pause → Settings → Back |
| `L3_Unity` | L3 | blockout, colliders/triggers/Rigidbody, three switch puzzles (switch, AND gate, counter), data assets |
| `L4_Animation` | L4 | the 5-state Animator (Idle/Run/Jump/Fall/Land), the Animator Reactor drawbridge, 1 unit = 1 m scale check |
| `L5_Learning` | L5 | *sum to 10* and *equal to ½* challenges, stealth assessment, badges & points, Teacher View + CSV export |
| `99_Sandbox` | all | an empty level for the learner's own design |

A slide-by-slide map of every lecture topic to the prototype is in **[docs/LECTURE_ALIGNMENT.md](docs/LECTURE_ALIGNMENT.md)**.
The designer manual is **[docs/DESIGN_KIT_GUIDE.md](docs/DESIGN_KIT_GUIDE.md)**.

## Project layout

```
Assets/
  _StarterKit/        Kenney kit (art, sounds, original scripts and scene). Reference only: don't edit.
  DesignKit/
    Runtime/          Core (Switch, Variable, Condition, Action, Sensor, Reactor), Game, Level, Sensors,
                      Reactors, Feedback, UI, Data, Animation, Learning
    Editor/           inspectors, drawers, wiring gizmos, GameObject ▸ Design Kit menu, asset checker, builders
    Data/             sample data assets (created by Build Everything)
    Prefabs/  Materials/  Animation/   (created by Build Everything)
  Scenes/             learner scenes (created by Build Everything)
  Settings/  TextMesh Pro/  UI Toolkit/  InputSystem_Actions.inputactions   (Unity standard locations)
docs/
  DepaGameDesign1–5.pdf      the course lectures
  DESIGN_KIT_GUIDE.md        how to use every component, with recipes
  LECTURE_ALIGNMENT.md       lecture → prototype map and audit
  BOARD.md + tickets/        kanban board (markdown tickets, see CLAUDE.md)
tools/board.py               regenerates docs/BOARD.md from docs/tickets
CLAUDE.md                    instructions for Claude Code (conventions + ticket workflow)
```

## Notes

* **Unity version.** The kit was made in 6000.6; this project targets **6000.3 LTS**. The first open may log "serialized with a newer version" warnings for kit assets. They are harmless. If Package Manager rejects a version, use the version it offers.
* **Rebuild safely.** *Build Everything* never overwrites existing data assets or prefabs, so your tuning survives. Scenes **are** regenerated; use *Rebuild Current Learner Scene* for one scene.
* **Progress stars** persist while the game runs (no save file yet). See the ticket board.
* **In-world text is English.** The default TMP font has no Thai glyphs (see the ticket for a Thai font asset).

## Credits

* Unity port of *Starter Kit 3D Platformer*: © 2026 Frédéric Batardy, MIT License ([original README](docs/starter-kit/ORIGINAL_README.md)).
* Original kit, 3D models, sprites and sounds: [Kenney](https://kenney.nl), CC0.
* Design Kit and course integration: © 2026 MorMai, MIT License (see `LICENSE`).
