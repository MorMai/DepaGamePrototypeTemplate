# Design Kit · Designer Guide

How to build and tune levels with the Design Kit, **without writing code**.
Every component's Inspector shows its lesson, a one-line summary, **"What it does now"** (a sentence built from your current settings) and warnings for missing setup.

---

## 1. Start in 3 steps

1. **Design Kit ▸ Build Everything** (once, or after pulling changes).
2. Open `Assets/Scenes/00_Title` and press **Play**. The hub (`00_StartHere`) has one door per lesson.
3. To practise, open `99_Sandbox` and add pieces with **right-click in the Hierarchy ▸ Design Kit ▸ …**.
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
| **Game Concept** | Title screen, hub | your One-Page Concept + Mini GDD |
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

## 6. Learner scenes

| Scene | Look for |
|---|---|
| `00_Title` | Title → Main Menu → Settings → Back |
| `00_StartHere` | the demo plate and door (turn on Wiring Lines), lesson doors, stars |
| `L1_GameDesign` | Level Beats 1–6 (Scene view), Teach/Test/Twist, bounce pad rule change |
| `L2_UXUI` | coin vs spikes feedback, lever signifier vs plain crate, key → HUD item slot → locked goal, Esc → Settings |
| `L3_Unity` | the Hierarchy groups, Puzzle 1 (switch), Puzzle 2 (AND gate + push boxes), Puzzle 3 (counter), time limit + coin target |
| `L4_Animation` | the Animator window while playing, the drawbridge, the scale station |
| `L5_Learning` | the two challenges, Tab → Teacher View, Result → Teacher View → Export CSV |
| `99_Sandbox` | yours |

---

## 7. Troubleshooting

| Problem | Fix |
|---|---|
| "Scene 'X' is not in the build list" | run **Build Everything** (it sets the scene list) |
| A door/bridge never reacts | select the Switch asset: is it under **Changed by** and **Checked by**? Same asset on both? |
| Nothing happens when I press E | are you within the interact range (Game Feel Data)? Is "Only works when" true? |
| Pink materials | URP is not active: check *Project Settings ▸ Graphics* uses `PC_RPAsset` |
| Thai text shows boxes | known limitation, see ticket T-004 |
| I changed a prefab and Build Everything didn't overwrite it | by design; delete the prefab/asset to regenerate it |
