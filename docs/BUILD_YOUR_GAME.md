# Build Your Own Game with the Design Kit

**Course outcome:** by the end of the course you build *your own* game with this template.
The lesson scenes show you the pieces. This page walks you from an empty level to a game you can hand to a friend.

Each step names the lesson it comes from. If a step feels unclear, replay that lesson's scene.

---

## 0. Before you start

- Play through the hub doors **L1 → L5** at least once.
- Try the **Sandbox** door: it is a practice level you can break freely.
- Your game lives in **`Assets/MyGame/`**. *Build Everything* never touches this folder, so your work is safe.
  Do not build your game inside the lesson scenes: *Rebuild* resets them.

## 1. Plan on paper first (Lesson 1)

1. **Concept:** run *Design Kit > Select Game Concept*. Fill in the title, genre, target player, goal and core loop
   (Action → Feedback → Reward → Progression). The title screen shows it.
2. **Six building blocks:** write one line each for Player, Goal, Rule, Challenge, Feedback and the game itself.
   Without a challenge, it is a toy.
3. **Level sketch:** draw each level as **Start → Teach → Test → Twist → Goal**. One new idea per level.

## 2. Make your first level (Lesson 3.1)

1. Run **Design Kit > New Level for My Game…**, type a name (e.g. `Level 1`) and press **Create level**.
2. You get a playable scene in `Assets/MyGame/Scenes/` with a start, a goal flag, the player, the camera, the HUD
   and all screens. It also gets its own **Level Data** asset in `Assets/MyGame/Data/`.
3. Press **Play**. Reach the flag. Everything works before you add anything. Now make it yours.

Each time you make another level, it is linked after the previous one: the **Next** button on the Result screen loads it.

## 3. Blockout (Lesson 3.1 · 3.2)

- Shape the level with plain cubes first (*GameObject > 3D Object > Cube*). Test the jumps before any art.
- Add ready-made pieces from **GameObject > Design Kit**: platforms, coins, spikes, checkpoints, bounce pads,
  falling platforms, enemies, doors, plates and levers.
- Keep the Hierarchy tidy: put objects under the `--- LEVEL ---` groups.
- Add **Level Beat** markers (Start / Teach / Test / Twist / Goal). They draw your sketch in the Scene view.

## 4. Puzzles with the puzzle kit (Lesson 3.3)

**Sensor → Switch → Reactor**: something notices the player, flips a switch, and something else reacts.

1. Create a Switch: *Project > Create > Design Kit > Switch (ON-OFF)* (save it in `Assets/MyGame/Data`).
2. A **sensor** (Pressure Plate, Lever, Trigger Zone, Timer, Collectible) turns it ON in its *Then do…* list.
3. A **reactor** (Show/Hide, Mover, Event) watches it in its *When…* list.
4. Need AND / OR / NOT / "collect 3"? Use an **Event** with *Match ALL / ANY*, *is OFF*, or a **Variable** with *≥ 3*.
5. Turn on *Design Kit > Show Wiring Lines* to check the links.

Recipes are in [DESIGN_KIT_GUIDE.md § 3](DESIGN_KIT_GUIDE.md#3-recipes).

## 5. Tune the numbers in data assets (Lesson 3.4)

Every number lives in a data asset, never in the scene.

- **Your level:** select its Level Data (`Assets/MyGame/Data/<name>_LevelData`): objective text, time limit, coin target,
  lives, fall costs health, next scene, music.
- **Your own feel:** don't change the kit's shared assets, because that changes the lessons too.
  Duplicate one instead (select it, **Ctrl+D**), move the copy to `Assets/MyGame/Data`, then drag the copy into
  your object's *Data* field. For example: Player Data (speed, jump height), Hazard Data, Mover Data.
- Every inspector explains what its numbers do, and the **New** button next to a data field creates a fresh asset.

## 6. Feel and clarity (Lesson 2)

- **Feedback:** each event has a Feedback Data asset (sound, particles, pop text, shake, hit-stop).
  Positive events should feel good, negative ones clear but fair.
- **Signifiers:** things you can use glow (Signifier component). Keep that rule in your whole game.
- **Forgiveness:** place checkpoints before hard parts. Use coyote time and jump buffer (Player Data).
- **HUD:** status in the corners, objective at the top, centre clear. The objective text comes from Level Data.

## 7. Art and animation (Lesson 4)

1. Replace blockout cubes with models (Kenney, Meshy, your own). Keep **1 unit = 1 m**: compare with the player.
2. Select a model and run **Design Kit > Check Selected Asset** (triangles, texture size, scale).
3. Characters: use the 5-state Animator (`Idle → Run → Jump → Fall → Land`). Keep the parameter names
   `Speed`, `IsGrounded`, `Jump`, `VelocityY`, and the Animator Bridge drives them.
4. Doors, bridges and traps can play animations through an **Animator Reactor** linked to a Switch.

## 8. Is it an educational game? (Lesson 5)

1. Write the **learning objective** first (Learning Objective asset): what the player can do after playing.
2. Map it to a mechanic: the player *shows* the skill by playing (Challenge + Answer Platforms).
3. Give feedback that teaches: right → progress, wrong → safe failure plus a hint.
4. Add a **Learning Tracker**. Press **Tab** in play to open the Teacher View. Export CSV for the teacher.
5. Optional rewards: Badges, points and stars. Reward the learning, not only the clicking.

## 9. Playtest and improve

- Watch someone else play. Don't explain, just take notes.
- Mark confusing spots with Level Beat → **Pain Point**, then fix them.
- Check the learning results in the Teacher View (L5).
- Repeat: small change → play → watch.

## 10. Make it a standalone game

1. Open `Assets/Scenes/00_Title`. Select **Title & Main Menu**. Set **Play Scene** to your first level
   (e.g. `Level_1`) instead of the course hub.
2. In each of your Level Data assets, set **Hub Scene** to `00_Title`. *Quit* then goes back to your menu.
3. In the last level's Level Data, leave **Next Scene** empty. *Next* then returns to the hub scene you set.
4. *File > Build Profiles*: check that `00_Title` is first and your levels are ticked, then press **Build**.
5. Share the build folder.

---

### Checklist before you hand it in

- [ ] One-page concept filled in (Concept asset)
- [ ] At least 1 level with Start · Teach · Test · Twist · Goal
- [ ] At least 1 switch puzzle (Sensor → Switch → Reactor)
- [ ] Numbers tuned in **your** data assets in `Assets/MyGame/Data`
- [ ] Positive and negative feedback on the key events
- [ ] At least 1 checkpoint before a hard part
- [ ] Models checked with *Check Selected Asset*
- [ ] (Educational) learning objective, challenge, Teacher View report
- [ ] Playtested by someone else, pain points fixed
- [ ] Title → Play loads your game; a build runs outside Unity
