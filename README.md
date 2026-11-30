# DepaGame Prototype Template · Design Kit

A **3D platformer prototype template for the Game Designer Course** (การดีไซน์เกม · UX/UI · Unity · 3D Animation · Educational Game Design).
It gives designers **small, reusable Unity components** to combine without writing code, and a **Component Gallery** that shows how each one works. It is not a finished game: learners build their own. Puzzle logic is built from **switches and variables** you connect in the Inspector.

![The start room: one see-through door per gallery room, with the controls and course signs](docs/images/start-room.png)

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
3. Open `Assets/Scenes/00_Title` and press **Play**. Each door in the start room shows the room behind it (a see-through doorway); walk through to see every component.
4. **Build your own game** (the course outcome): **Design Kit ▸ New Level for My Game…** creates a playable level in
   `Assets/MyGame`. Door 9 in the start room, **Build Your Game**, walks through the assignment in-game, and
   **[docs/BUILD_YOUR_GAME.md](docs/BUILD_YOUR_GAME.md)** has every step, lesson by lesson.
5. **Hand it in:** **Design Kit ▸ Prepare My Game for Submission…** checks the game, builds it and zips it with a `SUBMISSION.txt`.

| Control | Keyboard | Gamepad |
|---|---|---|
| Move | WASD / arrows | Left stick |
| Jump (press twice = double jump) | Space | A / Cross |
| Use lever / sign, pick up / put down (bricks, rope end, number blocks) | E | X / Square |
| Fire (after picking up the blaster) | Left mouse / F | Right trigger |
| Pause | Esc | Start |
| Teacher View | Tab | Select |
| Camera | Mouse / scroll | Right stick |

---

## Course outcome: learners build their own game

The Component Gallery shows the pieces. The goal is that every learner **ships their own game with this template**:

| Step | Where | Lesson |
|---|---|---|
| Plan the concept, core loop and level sketch | *Design Kit ▸ Select My Game Concept* | L1 |
| Create your level (start, goal, player, camera, HUD ready) + your own title screen | *Design Kit ▸ New Level for My Game…* → `Assets/MyGame` | L3.1 |
| Blockout and drop in pieces | *GameObject ▸ Design Kit* | L3.1–3.2 |
| Puzzles with switches | Sensor → Switch → Reactor | L3.3 |
| Tune the numbers in your own data assets | `Assets/MyGame/Data` | L3.4 |
| Feedback, signifiers, forgiveness, HUD | Feedback Data, Signifier, Checkpoint | L2 |
| Art and animation | *Check Selected Asset*, 5-state Animator | L4 |
| Learning objective, challenge, Teacher View | Learning components | L5 |
| Playtest, fix, make it standalone | Level Beat ▸ Pain Point, Teacher View | all |
| Build and hand in one .zip | *Design Kit ▸ Prepare My Game for Submission…* → `Builds/` | all |

Full walkthrough and hand-in checklist: [docs/BUILD_YOUR_GAME.md](docs/BUILD_YOUR_GAME.md).
Prototype guide slides (Canva, lecture deck style): [Prototype Guide · Game Designer Course](https://www.canva.com/design/DAHcT8om9kg). It walks learners through the start room and the gallery rooms, shows which room to look at for each lesson, and ends with the final checklist for their own game.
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
* **Outlines (L2.2 signifier):** the Interactable that E will use gets a yellow outline (Linework Lite *Free Outline*).
  Add **Feedback ▸ Outline** to outline anything else. Colour and width: `Assets/DesignKit/Rendering/DK_OutlineSettings`.
* **Music (BGM):** each level's music is *Level Data ▸ Music Track*. One player plays it for the whole game: the same
  track keeps playing from scene to scene and a new one cross-fades in. **Reactors ▸ Music Change** swaps the music while a
  condition is true (a boss area, a calm corner) or, with an empty *When…*, from the start (the title screen).
* **Design Kit ▸ Show Wiring Lines** draws sensor → switch → reactor links in the Scene view.
* Every component shows **"What it does now"** in the Inspector, as a plain-English sentence, plus warnings for missing setup.

## Numbers live in data assets (Lesson 3.4)

Components hold only **scene wiring** (which switch, which objects, the path points). Every **number or sound** lives in a data asset that many objects share:

| Asset | Lesson | Holds |
|---|---|---|
| Player Data | L3.3/3.4 | speed, acceleration, air control, jump height 2.5 m / 0.4 s to peak, coyote time, jump buffer, health, feedback |
| Item Data | L3.4 | value, pickup feedback, spin/bob |
| Enemy Data | L3.4 | speed, damage, patrol range, stomp |
| Level Data | L3.4 | objective, time limit, coin target, lives, next level, music track |
| Music Data | L1.3 | one BGM track: file, volume, fade time, credit line. Used by Level Data and the *Music Change* component |
| Feedback Data | L2.3 | one row of the feedback template: event, +/−, visual, audio, haptic, hit-stop, *player learns* |
| Hazard / Mover / Falling Platform / Bounce Pad Data | L1.2–L3.2 | how each kind of object behaves |
| Trap Timing · Conveyor · Rope · Blaster Data | L1.3–L3.4 | timed spike rhythm, belt speed, rope length and sag, blaster rate, range and aim help |
| UI Skin | L2.4 | the game UI look: Kenney UI Pack panels and buttons, Kenney Future fonts, icons, UI sounds |
| Challenge Data · Learning Objective · Badge | L5 | the learning chain, measures, points & badges |
| Game Feel Data | L2.2 | project-wide timing, shake, signifier look, outline on the focused interactable (consistency) |
| Game Concept | L1.1/1.4/5.1 | One-Page Concept, core loop, mechanics map, Mini GDD requirements, educational purpose |
| Asset Spec | L4.1 | polygon/texture budgets, scale, rig: used by *Design Kit ▸ Check Selected Asset* |

## The Component Gallery (learner scenes)

The prototype is **a kit, not a finished game**. The scenes show what each component does and how to use it;
the learner's job is to build their own game with them (see *Course outcome* above).
Every station has a sign with three lines: **Does** (what it does) · **Add** (where to find it in *GameObject ▸ Design Kit*) ·
**Tune** (which data asset holds its numbers). The tag on each sign names the lecture that uses it.

| Scene | Lectures | Stations |
|---|---|---|
| `00_Title` | L2.4 | an **example** Title → Main Menu (Play · Settings · Credits · Quit) → Settings / Credits (Back). Its title comes from the example Game Concept |
| `00_StartHere` | — | start room: controls, a live *Sensor → Switch → Reactor* demo, one see-through door per gallery room (stencil portal with a ripple on the frame), Room 9 *Build Your Game*, a credits sign, how to start *My Game* |
| `G1_LevelPieces` | L1 · L3 | Player + Player Data, Start Point + Checkpoint + Kill Zone, Moving Platform, Falling Platform, Bounce Pad, Push Box, Level Beat + Signpost, Goal Flag |
| `G2_HazardsItems` | L1 · L2 | Spikes, Danger Pool (+ water), Enemy, Coin, Gem + Variable counter, Key + HUD item slot + locked Goal |
| `G3_PuzzleKit` | L3.3 | Plate → Bridge, Lever → Door, Trigger Zone → Show Message, Timer → Show/Hide, Event AND gate, Variable counter → Elevator, physics Rope → Rope Socket → Sliding Door |
| `G4_FeedbackUI` | L2 | Feedback Data (+/−), Camera Shake, Signifier vs plain crate, Screens and HUD (Level Data drives objective, time, coin target), Pause/Settings/Result/Game Over, Music Change (a music corner) |
| `G5_Animation` | L4 | Animator Bridge (5 states), scale check + *Check Selected Asset*, Animator Reactor drawbridge, enemy model swap |
| `G6_Learning` | L5 | Challenge + Answer Platforms (sum, pick the right one), puzzle answers (pull the right lever, carry the right number block onto an Answer Slot, plug the rope into the right socket), Learning Tracker + Teacher View (Tab, CSV), Badge Award + Points |
| `G7_TrapsTools` | L1 · L3 | Timed Spike Trap (a wave), Saw, Conveyor Belt, Ladder, breakable Crate, Chest + Key |
| `G8_BlastBuild` | L1 · L3 | Blaster (pick-up), Target → counter → Sliding Door, shooting gallery, Brick Pile + Build Grid (build stairs), Floor Button + Sliding Door |
| `99_BuildYourGame` | all | **the assignment, step by step**: one-page concept, level sketch as beats, *New Level for My Game*, blockout Teach → Test, one switch puzzle, same prefab with two data assets, playtest + Pain Point, build & hand in; then an empty practice pad |

A slide-by-slide map of every lecture topic to the prototype is in **[docs/LECTURE_ALIGNMENT.md](docs/LECTURE_ALIGNMENT.md)**.
The designer manual is **[docs/DESIGN_KIT_GUIDE.md](docs/DESIGN_KIT_GUIDE.md)**.

## Project layout

```
Assets/
  _StarterKit/        Kenney kit (art, sounds, original scripts and scene). Reference only: don't edit.
    3rdParty/KenneyNL/ Kenney packs used by the kit (CC0): Platformer, Prototype, Blaster, Brick, Factory kits,
                       Mini Dungeon/Arena/Arcade/Characters, Cube Pets, UI Pack, Game Icons, Emotes, Particle Pack,
                       and six audio packs. Every model is a .glb you can drag into your own levels.
  DesignKit/
    Runtime/          Core (Switch, Variable, Condition, Action, Sensor, Reactor), Game, Level, Sensors,
                      Reactors, Feedback, UI, Data, Animation, Learning
    Editor/           inspectors, drawers, wiring gizmos, GameObject ▸ Design Kit menu, asset checker, builders
    Shaders/          Portal Mask / Portal Interior / Portal Ripple (the see-through doors)
    Rendering/        DK_OutlineSettings (outline colour and width; made by Build Everything)
    UI/               UI icons and the Kenney Future TMP fonts (made by Build Everything)
    Data/             sample data assets (created by Build Everything)
    Audio/Music/      the two BGM tracks by KK (start room + title, and the rooms)
    Prefabs/  Materials/  Animation/   (created by Build Everything)
  Scenes/             Component Gallery scenes (created by Build Everything)
  MyGame/             the learner's own game (created by New Level for My Game; never touched by builders)
Packages/dev.ameye.linework-lite/   Linework Lite (free outline renderer feature)
Builds/               your hand-in builds and .zip (made by Prepare My Game for Submission; not in git)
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
* **Before you publish the template:** run *Build Everything*, play every room, then **Design Kit ▸ Tools ▸ Test Build (ticked scenes)**.
  It builds the kit into `Builds/KitTest` (not in git) and reports errors.
* **Rebuild safely.** *Build Everything* never overwrites existing data assets or prefabs, so your tuning survives. Scenes **are** regenerated; use *Rebuild Current Learner Scene* for one scene.
* **Settings** (volume, fullscreen) last while the game runs; there is no save file yet. See the ticket board.
* **One harmless console warning** on load: *Missing types referenced from component UniversalRenderPipelineGlobalSettings … PathTracing*. It comes from the URP settings asset made in 6000.6 and does not affect play.
* **In-world text is English.** The default TMP font has no Thai glyphs (see the ticket for a Thai font asset).

## Credits

The game itself credits Kenney too: the **Credits** button on the title screen (also on your own `MyGame_Title`; edit the
text on its *Title and Main Menu* component) and a sign in the start room. Full list: [CREDITS.md](CREDITS.md).

* Unity port of *Starter Kit 3D Platformer*: © 2026 Frédéric Batardy, MIT License ([original README](docs/starter-kit/ORIGINAL_README.md)).
* Original kit, 3D models, sprites and sounds: [Kenney](https://kenney.nl), CC0.
* Extra Kenney packs (all CC0, licence file in each folder under `Assets/_StarterKit/3rdParty/KenneyNL`): Platformer Kit,
  Prototype Kit, Blaster Kit 2.1, Brick Kit, Factory Kit 3.0, Mini Dungeon, Mini Arena, Mini Arcade, Mini Characters,
  Cube Pets, UI Pack, Game Icons, Emotes Pack, Board Game Info, Particle Pack, Yellow Paint Pack, and the Digital, Impact,
  Interface, Music Jingles, RPG and UI audio packs.
* Music: *昼下がり気分 (Hirusagari Kibun)* (start room and title) and *日曜の午後 (Nichiyou no Gogo)* (rooms) by KK.
* Outlines: [Linework Lite](https://github.com/alexanderameye/linework-lite) by Alexander Ameye (see its licence in `Packages/dev.ameye.linework-lite`).
* Design Kit and course integration: © 2026 MorMai, MIT License (see `LICENSE`).
