# Lecture → Prototype alignment

Every topic in `DepaGameDesign1–5.pdf`, and which component supports it. The lectures teach the ideas; the prototype only shows
the components (in the **Component Gallery**, rooms `G1`–`G8`) that learners use to build their own game.
Room 9 (`99_BuildYourGame`) turns the assignment into stations: concept → level sketch → first level → blockout → puzzle →
own data → playtest → *Prepare My Game for Submission* (build + zip).
**✓** = a component for it, shown in a gallery room · **◐** = supported by a tool or asset, the learner does the work · **—** = not in the prototype (lecture theory, or done outside Unity: Canva, Meshy, Mixamo…).

## Design rules derived from the lectures

These rules came out of the audit. They are enforced in code reviews (see `CLAUDE.md`):

| Rule | From | How it is enforced |
|---|---|---|
| Every tunable number or sound lives in a data asset, not in code or on a component | L3.4 *Keep your game's numbers out of the code* | `DKDataAsset` subclasses; components hold wiring only; no fallback literals (`XData.Default`) |
| Many objects share one asset | L3.4 *Many objects can share one asset* | Feedback/Item/Hazard/Mover data are referenced, never copied; the Inspector shows *Used by N objects* |
| Same hint, same behaviour everywhere | L2.2 *Consistency* | Signifier look, interact range, plate colours, message timing, the outline on the focused interactable live in one `Game Feel Data` + one outline settings asset |
| Every event answers back | L1.3 *Every event needs a sound*, L2.3 | Components warn when feedback is missing; `Feedback Data` warns with fewer than 2 channels |
| Mistakes aren't fatal | L2.2 *Forgiveness* | checkpoints, coyote time, jump buffer, returning platforms, safety water (G6) |
| Requirements are testable | L1.4 | numbers in Player Data mirror the slide (2.5 m peak, 0.4 s, 70% air jump); Game Concept warns about requirements without numbers |
| Learning first, mechanics second | L5.3 | Challenge Data requires a Learning Objective (verb + content + measure); weak verbs are flagged |

## Lesson 1 · Game Design

| Slide topic | Prototype | Status |
|---|---|---|
| 1.1 Six building blocks (game, player, goal, rule, challenge, feedback) | the pieces for each: Player, Goal Flag, Level Data, hazards, Feedback Data (G1, G2) | ✓ |
| 1.1 Toy vs game: goal + rules | lecture; Goal Flag + Level Data give a level its goal and rules | ◐ |
| 1.1 Idea → concept; a concept answers 3 questions | `Game Concept` asset: an example (start room, example Title) and the learner's own `MyGame_Concept` (their Title screen) | ◐ |
| 1.1 Core loop Action → Feedback → Reward → Progression | Jump → land sound + dust (Feedback Data) → coin +1 (Item Data) → next area / next level (Level Data) | ✓ |
| 1.1 One-Page Concept template | `Game Concept` asset fields match the template; Room 9 station 1 shows the example | ◐ |
| 1.2 Story elements; mechanics fit the story | `Game Concept ▸ Mechanics Mapping` (mechanic · serves goal · story reason) | ◐ |
| 1.2 Mechanics vs rules; one mechanic, different rules | Bounce pad station (Bounce Pad Data changes the rule); Player Data `maxJumps` | ✓ |
| 1.2 Common mechanics: jump, run, collect, attack, avoid, puzzle | Player, Collectible, stomp an enemy, Hazard, switch puzzles | ✓ |
| 1.3 Level structure Start → Challenge → Reward → Goal | `Level Beat` labels (G1); the learner builds the structure in their own level | ◐ |
| 1.3 Teach → Test → Twist | `Level Beat` labels Teach / Test / Twist; Room 9 stations 2 (sketch as beats) and 4 (a Teach → Test pair) | ◐ |
| 1.3 Visual direction: warm = safe, cool/dark = danger, contrast shows the path | blockout materials: warm ground and path, dark violet danger | ✓ |
| 1.3 BGM / SFX / feedback; every event needs a sound | `Level Data ▸ Music Track` + `Music Change` reactor (G4 music corner); one sound per Feedback Data event, normalised and mixed; warnings | ✓ |
| 1.3 Damage = low hit + short pause | `Feedback_Damage`: low-pitch hit, red flash, rumble, **hit-stop 0.08 s** | ✓ |
| 1.3 Level sketch / level map | `Level Beat` (numbered, dotted path in Scene view) | ✓ |
| 1.4 GDD, 7 sections, idea → feature → requirement, testable requirements | `Game Concept ▸ Mini GDD requirements` (feature · requirement · done when) + warnings | ◐ |

## Lesson 2 · UX/UI

| Slide topic | Prototype | Status |
|---|---|---|
| 2.1 UX vs UI; good UX is invisible | lecture | — |
| 2.1 Goal / motivation / expectation | objective text on the HUD from Level Data (G4); Signpost | ✓ |
| 2.1 Player journey Start → Game Play → Challenge → Reward → Finish, emotions, pain point | `Level Beat ▸ Journey stage` + `Pain point` flag (red label) | ✓ |
| 2.2 Clarity · Consistency · Feedback · Forgiveness | HUD objective · Game Feel Data · Feedback Data · checkpoints, coyote time, returning platforms | ✓ |
| 2.2 Affordance & signifier | `Signifier` (pulse + ▼ marker) on the lever vs a plain crate (G4); every interactable gets an outline while E would use it; `Outline` component for anything else | ✓ |
| 2.2 Common problems (complex menus, lost players, overload) | max-2-press screen flow; objective always visible; item slot only when needed | ✓ |
| 2.3 Input → feedback → decision; game feel / juice | squash & stretch, particles, number pop, camera shake, hit-stop | ✓ |
| 2.3 Visual / audio / haptic channels | Feedback Data channels (gamepad rumble) | ✓ |
| 2.3 Positive vs negative; negative should teach | `kind` + *player learns* field; red flash + clear message | ✓ |
| 2.3 Feedback design template (event, +/−, visual, audio, haptic, player learns) | one `Feedback Data` asset = one template row | ✓ |
| 2.4 Screens: Title, Main Menu, Gameplay (HUD), Pause, Settings, Game Over, Result | example `00_Title` (Title → Main Menu → Settings / Credits) + `Screens & HUD` (G4); learners get their own `MyGame_Title` | ✓ |
| 2.4 Diegetic vs non-diegetic UI | world signposts (diegetic-style) vs HUD overlay | ✓ |
| 2.4 HUD: health, score, objective, item; corners for status; centre clear | `Screens & HUD` default layout | ✓ |
| 2.4 Every screen needs a way back; max 2 presses to play | Pause → Resume / Settings / Restart / Quit; Settings → Back; Game Over → Retry / Hub | ✓ |
| 2.4 Wireframe UI | the HUD is plain boxes under `Canvas`, ready to rearrange | ◐ |

## Lesson 3 · Unity

| Slide topic | Prototype | Status |
|---|---|---|
| 3.1 Editor windows, new scene, ground, light, camera, player | every gallery room and every *New Level for My Game* scene has these, grouped | ✓ |
| 3.1 Blockout first | all gallery platforms are cubes with blockout materials | ✓ |
| 3.1 Transform, grid/snapping, group under empty parents | `--- SETUP --- / --- LEVEL --- / --- GUIDE ---` and sub-groups; menu snaps to whole units | ✓ |
| 3.2 Everything is a GameObject; component-based design | 60+ small components, each with one job | ✓ |
| 3.2 Collider / Rigidbody / Is Trigger; collision vs trigger | prefabs follow the lecture's collider rules; Push Box station (G1) shows the Rigidbody case | ✓ |
| 3.2 Platform, hazard, collectible prefabs | `DK Spikes`, `DK Coin`, `DK Moving Platform`… via GameObject ▸ Design Kit | ✓ |
| 3.3 Movement: input, camera-relative, CharacterController; speed / acceleration / air control | `Player Controller` + Player Data | ✓ |
| 3.3 Jump logic, ground check, coyote time, jump buffer, variable height | Player Controller + Player Data | ✓ |
| 3.3 Trigger events: coin (score, SFX, destroy), checkpoint (respawn point), finish (Result) | Collectible, Checkpoint, Goal | ✓ |
| 3.3 Respawn at checkpoint when hitting a hazard | Hazard Data `Damage + respawn` (Danger Pool) | ✓ |
| 3.4 Hard-coded vs data-driven; benefits | every tunable number in data assets (see rules above) | ✓ |
| 3.4 ScriptableObject: define → create → reference | Inspector **New** button creates and assigns the asset; inline editing | ✓ |
| 3.4 Item stats, enemy config, level parameters | Item Data, Enemy Data, Level Data | ✓ |
| 3.4 Mini project: PlayerData, item + enemy data, LevelData, tune & replay | `PlayerData_Default` + `PlayerData_Floaty (try me)`; samples for each | ✓ |

## Lesson 4 · 3D Animation

| Slide topic | Prototype | Status |
|---|---|---|
| 4.1 Asset pipeline (concept → model → texture → rig → animate → engine); designer's role | lecture; `Asset Spec` assets + scale-check station (G5) | ◐ |
| 4.1 Where AI helps (Meshy, Mixamo), rights | done outside Unity | — |
| 4.1 Asset requirements: polygons, textures, format, scale 1 unit = 1 m | `Design Kit ▸ Check Selected Asset` against Asset Spec | ✓ |
| 4.2 Prompt recipe, generate, export FBX | Meshy | — |
| 4.2 Import into Unity and check scale next to the player | scale station: 1.8 m reference + 1 m cube + pedestal; checker checks pivot at feet | ✓ |
| 4.3 Rigging, Mixamo markers | Mixamo | — |
| 4.3 Idle/Walk/Run/Jump, In Place, Loop on; import as Humanoid | checker checks Humanoid and looping clips | ✓ |
| 4.4 Animator Controller, states, transitions | generated `DK_PlatformerAnimator` with **Idle, Run, Jump, Fall, Land** | ✓ |
| 4.4 Parameters Float Speed / Bool IsGrounded / Trigger Jump; conditions table | exact names and conditions from the slide; `Animator Bridge` sends them | ✓ |
| 4.4 Set parameters from the movement script | `Animator Bridge` (skips parameters a controller doesn't have) | ✓ |
| extra: animations driven by puzzles | `Animator Reactor` drawbridge (`DK_Drawbridge`, Bool IsOpen) | ✓ |

## Lesson 5 · Educational Game Design

| Slide topic | Prototype | Status |
|---|---|---|
| 5.1 Entertainment vs serious game; learn by doing; safe mistakes | G6: wrong answers drop into safety water and come back | ✓ |
| 5.1 Types (simulation, puzzle, adventure, training); educational purpose | `Game Concept ▸ Educational Purpose` | ◐ |
| 5.2 Gamification vs game; clear goals, instant feedback, visible progress, safe failure | objective HUD, Feedback Data, score, safety water | ✓ |
| 5.2 Points, badges, levels, progression | Points variable (HUD score), Badge assets (First Try, Fast Thinker, Learner), Level Data *Next Scene* | ✓ |
| 5.2 Extrinsic vs intrinsic; overjustification | lecture; the G6 badge sign reminds it; points stay small | ◐ |
| 5.3 Learning objective: action verb + content + measure; weak vs strong | `Learning Objective` asset; weak verbs (understand/know/learn) are flagged | ✓ |
| 5.3 Learning chain Objective → Action → Feedback; sum-to-10 example | `Challenge Data` + `Challenge` + `Answer Platform` (correct = bridge appears, wrong = platform drops) | ✓ |
| 5.3 Objective–mechanic mapping template | `Challenge Data ▸ Explain` prints the mapping row | ✓ |
| 5.4 Stealth assessment; play is evidence | `Learning Tracker` records every answer during play | ✓ |
| 5.4 Track accuracy, time, attempts, progress; learning curve | Teacher View: accuracy, attempts, average time, first try, history, **accuracy per level** | ✓ |
| 5.4 Feedback for learning: immediate, specific, helpful, encouraging | instant message with the answer, hint after N wrong, encouraging copy | ✓ |
| 5.4 How a teacher sees the result | Teacher View (Tab, Result screen) + CSV export | ✓ |

## Audit log (2026-11-29)

Problems found while checking the design against the lectures, and how they were fixed:

1. **Numbers on components.** Mover speed, bounce height, falling timings, hazard damage and the whole feedback definition were per-object fields. Fix: Feedback/Hazard/Mover/Falling Platform/Bounce Pad/Challenge/Game Feel data assets (L3.4).
2. **Hard-coded fallbacks** (enemy `2f`/`3f`, collectible `value = 1`, player `3` health). Fix: `XData.Default` from class defaults, plus a missing-asset warning.
3. **Magic numbers designers would tune** (knockback recovery, hurt hop, squash, spin/bob, respawn fade, toast and message time, shake). Fix: moved into Player, Item and Game Feel data.
4. **Missing screens** (Title, Main Menu, Settings, L2.4). Fix: `00_Title` scene, `DKMainMenu`, Settings reachable from Pause.
5. **Animator didn't match the slides** (the kit had 2 parameters). Fix: generated 5-state controller with the slide's names and conditions; the bridge defaults to `IsGrounded`.
6. **"Damage = low hit + short pause"** had no pause. Fix: hit-stop in Feedback Data.
7. **Player journey and pain points** (L2.1) had no tool. Fix: journey stage and pain-point flag on Level Beat.
8. **Learning curve** (L5.4) was missing. Fix: accuracy per level in the Teacher View.
9. **L3.3 hands-on** says hazards respawn you at the checkpoint. Fix: Hazard Data effect `Damage + respawn` is the default.
10. **Puzzle gaps could be skipped** with a double jump (about 5.7 m). Fix: 8 m puzzle gaps, 6 m doors.
11. **Unity: one ScriptableObject per file.** Platform data was split into three files.
12. **(2026-11-30) The scenes retold the lectures.** The L1–L5 scenes repeated lecture theory on signposts and played like a short game.
    The prototype's job is narrower: show each component and how to use it, so learners build their own game.
    Fix: the **Component Gallery** (G1–G6), one station per component with *Does · Add · Tune*; the start room has no
    progression stars; the Title scene is labelled as an example; learners get their own title screen and blank concept.
13. **(2026-11-30) The assignment had no in-game path and no hand-in step.** The Sandbox door only offered an empty level.
    Fix: Room 9 *Build Your Game* (one station per assignment step + a practice pad) and *Design Kit ▸ Prepare My Game for
    Submission…* (checks, build list, build, `SUBMISSION.txt`, zip). Kenney credits on the title screen and in the start room.
14. **(2026-11-30) Sounds that taught the wrong thing.** The Goal Flag played a falling jingle that reads as Game Over, and the
    starter coin file was 11 dB quieter than the rest, so coins sounded silent (L1.3 *every event needs a sound*, L2.3 positive
    feedback). Fix: a rising goal jingle, every feedback clip normalised on import, a kit mix (frequent sounds lower, rewards on
    top); state colours on plates and buttons no longer multiply into the model texture; indicators are unlit.
