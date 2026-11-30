# Design Kit · Designer Guide

How to build and tune levels with the Design Kit, **without writing code**.
Every component's Inspector shows its lesson, a one-line summary, **"What it does now"** (a sentence built from your current settings) and warnings for missing setup.

---

## 1. Start in 3 steps

1. **Design Kit ▸ Build Everything** (once, or after pulling changes).
2. Open `Assets/Scenes/00_Title` and press **Play**. The start room (`00_StartHere`) has one door per gallery room.
3. Door 9, **Build Your Game** (`99_BuildYourGame`), walks through the assignment; its last pad is empty for practice.
   Add pieces with **right-click in the Hierarchy ▸ Design Kit ▸ …**.
4. To build **your own game** (the course outcome), use **Design Kit ▸ New Level for My Game…** and follow
   [BUILD_YOUR_GAME.md](BUILD_YOUR_GAME.md).

---

## 2. The puzzle kit (Sensor → Switch → Reactor)

| Role | What it is | Components |
|---|---|---|
| **Switch** | an ON/OFF memory, saved as an asset | *Create ▸ Design Kit ▸ Switch* |
| **Variable** | a number memory, saved as an asset | *Create ▸ Design Kit ▸ Variable* |
| **Sensor** | notices something, then runs **actions** | Trigger Zone, Pressure Plate, Interactable (Press E), Timer, Collectible, Checkpoint |
| **Reactor** | watches a **condition**, then does something | Show/Hide Objects, Mover, Event (When → Do), Animator Reactor, Badge Award |

### Conditions (reactors' "When…")
A list of checks joined by **ALL (AND)** or **ANY (OR)**:
- `Switch [Gate] is ON` · `Switch [Gate] is OFF` (= NOT)
- `Variable [Gems] ≥ 3` (also = ≠ > < ≤)
- Empty list = always true (active from the start).

**Mode:** *Follow the condition* (ON while true, OFF when false) · *Once, the first time it is true* · *Every time it becomes true*.

### Actions (sensors' "Then do…")
`Switch ▸ Turn ON / Turn OFF / Toggle` · `Variable ▸ Add / Set` · `Object ▸ Show / Hide` · `Show Message` · `Play Feedback` · `Load Scene`.
Plus *Extra* (a UnityEvent) for advanced calls.

Sensors also have **Only works when…** (a condition), **Only once**, **Cooldown** and a **Locked message**.

### See the wiring
**Design Kit ▸ Show Wiring Lines** draws a coloured arrow from each sensor to each reactor that share a switch or variable, labelled with its name. Select a Switch asset to see **Changed by** / **Checked by** lists. In Play mode it shows the live value, with buttons to test.

---

## 3. Recipes

| Puzzle | Sensor (Then do…) | Switch / Variable | Reactor (When…) |
|---|---|---|---|
| Plate opens a door **while** pressed | Pressure Plate: *Turn ON* · When released: *Turn OFF* | `DoorPlate` | Door (Mover, Mover_Door): `DoorPlate is ON`, Follow |
| Plate builds a bridge **for good** | Pressure Plate (Latch): *Turn ON* | `BridgeOn` | Bridge (Show/Hide, Appear): `BridgeOn is ON` |
| Lever toggles a gate | Lever: *Switch ▸ Toggle* (Mirror Switch = same) | `Gate` | Door: `Gate is ON` |
| Two plates at once (**AND**) | Plate A / Plate B: ON while pressed | `PlateA`, `PlateB` → `GateOpen` | Event: ALL `PlateA ON`, `PlateB ON` → *Turn GateOpen ON*; when false again → *OFF*. Door: `GateOpen is ON` |
| Either of two levers (**OR**) | Levers toggle `LeverA` / `LeverB` | | Event: ANY … |
| Collect 3 gems (**counter**) | Gem (Collectible, Counter = `Gems`) | `Gems` | Elevator (Mover, Mover_Elevator): `Gems ≥ 3` |
| Locked goal | Key (Collectible, Counter = `Keys`) | `Keys` | Goal ▸ Locked until `Keys ≥ 1` + Locked message |
| Lava that turns off | Lever toggles `Cooling` | `Cooling` | Hazard ▸ Active when `Cooling is OFF` |
| Talk to an NPC once | Interactable (Only once): *Show Message* | | |
| Timed door | Plate: *Turn ON*; Timer (delay 5, Only when `Door ON`): *Turn OFF* | `Door` | Door: `Door is ON` |
| Cutscene-ish chain | Event 1 *(delay 1 s)* → Turn `Step2` ON → Event 2 … | `Step1…n` | Events in a chain |

---

## 4. Data assets: where the numbers live (L3.4)

Never type a tuning number on an object. Change the **asset** instead; every object that uses it updates.
In any component, an empty data field has a **New** button (*Lesson 3.4: Define → Create → Reference*). Once assigned, expand **Edit '…'** to tune it in place.

| Asset (Create ▸ Design Kit ▸ Data) | Used by | Try this |
|---|---|---|
| **Player Data** | Player Controller | Jump Height 2.5 → 4; Coyote Time 0 → feel the difference; swap in `PlayerData_Floaty (try me)` |
| **Item Data** | Collectible | Coin value 1 → 5 |
| **Enemy Data** | Patrol Enemy | Patrol Range, Stompable |
| **Level Data** | Game Manager | Time Limit 60, Coin Target 10, Lives 3, Next Scene |
| **Feedback Data** | everything that gives feedback | one row of the L2.3 template: Kind, Player Learns, Particles, Pop Text (`+{value}`), Sound, Rumble, Shake, Hit-stop |
| **Hazard Data** | Hazard | Effect: Damage / Respawn / Damage + Respawn |
| **Mover Data** | Mover (platforms, doors, elevators) | Style, Speed, Wait |
| **Falling Platform Data** · **Bounce Pad Data** | those pieces | Delay, Respawn After · Bounce Height |
| **Challenge Data**, **Learning Objective**, **Badge** | Challenge | Target 10 → 12; messages; badges |
| **Game Feel Data** (one per project) | screens, signifiers, plates, shake | Message time, signifier colour, interact range |
| **Game Concept** | Title screen, start room | your One-Page Concept + Mini GDD (yours: *Select My Game Concept*) |
| **Asset Spec** | Check Selected Asset | polygon/texture budgets |

**Component vs asset:** a component holds **wiring and placement** (which switch, which objects, path points, the words on a sign). An asset holds **how a kind of thing behaves**.

---

## 5. Components by lesson

### Lesson 1 · Game Design
- **Start Point**: where the player appears (blue arrow = facing).
- **Goal**: finish; can be *Locked until* a condition and the Level Data coin target.
- **Checkpoint**: saves the respawn point; the flag rises.
- **Moving Platform / Door / Elevator (Mover)**: moves along its points while active. The player rides on top.
- **Falling Platform**: shakes, falls, comes back.
- **Bounce Pad**: the same jump with a different rule.
- **Level Beat**: Scene-view sketch label (Start/Challenge/Reward/Goal, Teach/Test/Twist), numbered path, journey stage, pain point.
- **Game Concept** asset: One-Page Concept, core loop, mechanics mapping, Mini GDD requirements.

### Lesson 2 · UX/UI
- **Feedback Data**: visual + audio + haptic + shake + hit-stop. Use at least 2 channels for important events.
- **Signifier**: pulses and floats ▼ over usable things. Same look everywhere (Game Feel Data).
- **Screens & HUD**: health top-left, coins/score/time top-right, objective top-centre, item bottom-right (only when > 0). Pause · Settings · Game Over · Result · Teacher View. Rearrange the boxes under `Canvas` to make your own wireframe.
- **Title & Main Menu** (`00_Title`): Title → Main Menu (Play · Settings · Quit) → Settings (Back).
- **Signpost**: floating tutorial text.

### Lesson 3 · Unity
- **Player Controller**: CharacterController movement; all numbers in Player Data.
- **Hazard / Kill Zone**: trigger colliders. **Collectible**: sphere trigger. **Push Box**: the only piece with a Rigidbody.
- **Trigger Zone, Pressure Plate, Interactable, Timer**: sensors. **Show/Hide, Mover, Event**: reactors.
- **Patrol Enemy**: uses Enemy Data; stomp to defeat.
- **Game Manager**: coins, checkpoints, lives, timer, screen flow.

### Lesson 4 · 3D Animation
- **Animator Bridge**: sends `Speed`, `IsGrounded`, `Jump`, `VelocityY`, `IsFalling` to the character's Animator (skips missing ones).
- **DK_PlatformerAnimator**: Idle, Run, Jump, Fall, Land with the slide's transitions. Use it for your Mixamo character.
- **Animator Reactor**: sets an Animator Bool/Trigger/Int from a condition (the drawbridge).
- **Design Kit ▸ Check Selected Asset**: triangles, textures, height (1 unit = 1 m), pivot at the feet, Humanoid rig, looping clips.

### Lesson 5 · Educational Game Design
- **Learning Objective**: action verb + content + measure (weak verbs are flagged).
- **Challenge + Answer Platforms**: *pick the correct one* or *add up to the target*; right → *On Correct* actions; wrong → the platform drops and comes back, with a hint after N wrong answers.
- **Learning Tracker**: records accuracy, time, attempts; **Teacher View** (Tab) with learning curve; **Export CSV** (saved to `persistentDataPath/DesignKit`).
- **Badge** + **Badge Award**: milestones that add points (shown as SCORE).

---

## 6. The Component Gallery

The scenes show how each component works; they are not a game to finish. Each station's sign says
**Does** · **Add** (menu path) · **Tune** (data asset). Open a room, press Play, read the sign, try the piece,
then select it in the Hierarchy to see its Inspector explanation.

| Scene | Look for |
|---|---|
| `00_Title` | an example Title → Main Menu → Settings / Credits → Back (title from the example Game Concept) |
| `00_StartHere` | the demo plate and door (turn on Wiring Lines), one see-through door per gallery room (stencil portal, Play mode only), a credits sign, how to start My Game |
| `G1_LevelPieces` | jump steps (try *PlayerData_Floaty*), checkpoint on the path, moving and falling platforms, bounce pad, push boxes, Level Beats (Scene view), Goal Flag + Level Data |
| `G2_HazardsItems` | spikes, danger pool, enemy, coins, gems → Variable → reward coins, key → HUD item slot → locked flag |
| `G3_PuzzleKit` | seven Sensor → Switch → Reactor setups: plate → bridge, lever → door, zone → message, timer → blinking block, AND gate, counter → elevator, rope → socket → sliding door |
| `G4_FeedbackUI` | coin vs spikes feedback, lever signifier vs plain crate, the HUD driven by Level Data, Esc → Settings, Result, a music corner (Trigger Zone → Switch → Music Change) |
| `G5_Animation` | the Animator window while playing, the scale station, the Animator Reactor drawbridge, the enemy body to swap |
| `G6_Learning` | the two platform challenges, the three puzzle-answer challenges (levers, number blocks on a slot, rope sockets), Tab → Teacher View, Result → Teacher View → Export CSV, the badge at 2 correct answers |
| `G7_TrapsTools` | a wave of timed spike traps, a saw, a conveyor to ride, a ladder to climb, crates to break, a chest that needs the key |
| `G8_BlastBuild` | the blaster, targets that open a sliding door, a shooting gallery, a brick pile + build grid to build stairs, a floor button + sliding door |
| `99_BuildYourGame` | the assignment, one station per step: concept, level sketch (beats), New Level for My Game, Teach → Test blockout, one switch puzzle, one prefab with two data assets, playtest + Pain Point, *Prepare My Game for Submission*; then an empty practice pad |


### Kit v2 pieces (Kenney packs)

| Piece | Menu (GameObject ▸ Design Kit) | Tune in |
|---|---|---|
| Spike Trap (timed) | Traps & Tools | Trap Timing Data (safe · warning · danger seconds), Hazard Data |
| Saw | Traps & Tools | Hazard Data (`Hazard_Saw`), Mover Data |
| Conveyor Belt | Traps & Tools | Conveyor Data (speed, carries boxes); optional *Runs while* condition |
| Ladder | Traps & Tools | Player Data ▸ Climb Speed. Blue arrow points away from the wall |
| Crate (breakable) | Traps & Tools | Hits To Break, Reward + Count, Feedback |
| Chest | Traps & Tools | *Only works when* (e.g. Keys ≥ 1), Use Up Key, Reward |
| Blaster · Target | Gameplay | Blaster Data (rate, dart speed, range, aim help, ammo, defeats enemies); Target: Hits To Break, Reset After |
| Brick Pile · Build Grid | Gameplay | Grid: cells, stack height, Counter Variable, Target + *When complete* |
| Rope · Rope Socket | Gameplay | Rope Data (length, sag, stiffness, pull-back); Socket: *Then do…* on plug, *When unplugged* |
| Floor Button · Sliding Door | Puzzle · Sensors / Reactors | Sliding Door: panels + open offset, speed, *When…* |
| Number Block · Answer Slot | Learning | Answer (label, value, is correct) on the block; the slot sends it to the Challenge |
| Answer (any sensor) | Component ▸ Design Kit ▸ Learning | add to a Lever, Rope Socket or Target to make it a challenge answer |
| Carryable (Pick Up) | Component ▸ Design Kit ▸ Sensors | make any Rigidbody object something the player can carry with E |
| Outline | Feedback (Component ▸ Design Kit ▸ Feedback ▸ Outline) | *Always* or *Player is near*; colour and width in `Rendering/DK_OutlineSettings`. Interactables outline themselves while E would use them (Game Feel Data ▸ Outline Focused) |
| Music Change (BGM) | Component ▸ Design Kit ▸ Reactors | Music Data (`Data/Music`: file, volume, fade). Empty *When…* = play from the start; *Return To Previous Music* when the condition turns off. Level music: Level Data ▸ Music Track |
| UI Skin | `Data/Resources/DK_UISkin` | the HUD/menu look (Kenney UI Pack sprites, Kenney Future fonts, UI sounds). Then *Rebuild HUD & Screens* |

Prefabs built from Blockout shapes in older kits are upgraded once (label `DKv2`) by Build Everything; your own prefabs and data assets are kept.
Every Kenney model is a `.glb` in `Assets/_StarterKit/3rdParty/KenneyNL/<pack>/Models`: drag one into your level for decoration,
or replace a prefab's `Model · …` child with another one.

Your own game goes in `Assets/MyGame`: **Design Kit ▸ New Level for My Game…** (see [BUILD_YOUR_GAME.md](BUILD_YOUR_GAME.md)).

---

## 7. Troubleshooting

| Problem | Fix |
|---|---|
| "Scene 'X' is not in the build list" | run **Build Everything** (it sets the scene list) |
| A door/bridge never reacts | select the Switch asset: is it under **Changed by** and **Checked by**? Same asset on both? |
| Nothing happens when I press E | are you within the interact range (Game Feel Data)? Is "Only works when" true? |
| Pink materials | URP is not active: check *Project Settings ▸ Graphics* uses `PC_RPAsset` |
| Thai text shows boxes | known limitation, see ticket T-004 |
| No outline on levers | the free *Linework Lite* package must be in the project; then **Design Kit ▸ Tools ▸ Set Up Outlines** |
| I changed a prefab and Build Everything didn't overwrite it | by design; delete the prefab/asset to regenerate it |
