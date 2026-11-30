# Build Your Own Game with the Design Kit

**Course outcome:** by the end of the course you build *your own* game with this template.
The prototype is a kit, not a game: its **Component Gallery** shows you each piece and how to use it.
This page walks you from an empty level to a game you can hand to a friend.

Each step names the lesson it comes from. If a step feels unclear, replay that lesson's scene.

---

## 0. Before you start

- Walk through the eight **gallery rooms** from the start room at least once. Each station's sign says what the piece does,
  where to add it (*GameObject > Design Kit*) and which data asset tunes it.
- Walk through **door 9, Build Your Game**: it shows every step on this page as a station in the game, and its last pad
  is an empty practice area you can break freely.
- Your game lives in **`Assets/MyGame/`**. *Build Everything* never touches this folder, so your work is safe.
  Do not build your game inside the gallery scenes: *Rebuild* resets them.

## 1. Plan on paper first (Lesson 1)

1. **Concept:** run *Design Kit > Select My Game Concept*. It creates your blank concept in `Assets/MyGame/Data` (the filled-in
   *Example Game Concept* shows the format). Fill in the title, genre, target player, goal and core loop
   (Action → Feedback → Reward → Progression). Your title screen shows it.
2. **Six building blocks:** write one line each for Player, Goal, Rule, Challenge, Feedback and the game itself.
   Without a challenge, it is a toy.
3. **Level sketch:** draw each level as **Start → Teach → Test → Twist → Goal**. One new idea per level.

## 2. Make your first level (Lesson 3.1)

1. Run **Design Kit > New Level for My Game…**, type a name (e.g. `Level 1`) and press **Create level**.
2. You get a playable scene in `Assets/MyGame/Scenes/` with a start, a goal flag, the player, the camera, the HUD
   and all screens. It also gets its own **Level Data** asset in `Assets/MyGame/Data/`.
   Your first level also makes **your own title screen** (`MyGame_Title`), which shows your concept's title, and **Play** loads level 1.
3. Press **Play**. Reach the flag. Everything works before you add anything. Now make it yours.

Each time you make another level, it is linked after the previous one: the **Next** button on the Result screen loads it.

## 3. Blockout (Lesson 3.1 · 3.2) · see Gallery Room 1 and 2

- Shape the level with plain cubes first (*GameObject > 3D Object > Cube*). Test the jumps before any art.
- Add ready-made pieces from **GameObject > Design Kit**: platforms, coins, spikes, checkpoints, bounce pads,
  falling platforms, enemies, doors, plates and levers.
- Keep the Hierarchy tidy: put objects under the `--- LEVEL ---` groups.
- Add **Level Beat** markers (Start / Teach / Test / Twist / Goal). They draw your sketch in the Scene view.

## 4. Puzzles with the puzzle kit (Lesson 3.3) · see Gallery Room 3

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

## 6. Feel and clarity (Lesson 2) · see Gallery Room 4

- **Feedback:** each event has a Feedback Data asset (sound, particles, pop text, shake, hit-stop).
  Positive events should feel good, negative ones clear but fair.
- **Signifiers:** things you can use glow (Signifier component), and the one E will use gets a yellow **outline**.
  Add *Feedback ▸ Outline* to point out anything else (a key item, the exit). Keep these rules in your whole game.
- **Forgiveness:** place checkpoints before hard parts. Use coyote time and jump buffer (Player Data).
- **HUD:** status in the corners, objective at the top, centre clear. The objective text comes from Level Data.

## 7. Art and animation (Lesson 4) · see Gallery Room 5

1. Replace blockout cubes with models (Kenney, Meshy, your own). Keep **1 unit = 1 m**: compare with the player.
2. Select a model and run **Design Kit > Check Selected Asset** (triangles, texture size, scale).
3. Characters: use the 5-state Animator (`Idle → Run → Jump → Fall → Land`). Keep the parameter names
   `Speed`, `IsGrounded`, `Jump`, `VelocityY`, and the Animator Bridge drives them.
4. Doors, bridges and traps can play animations through an **Animator Reactor** linked to a Switch.

## 8. Is it an educational game? (Lesson 5) · see Gallery Room 6

1. Write the **learning objective** first (Learning Objective asset): what the player can do after playing.
2. Map it to a mechanic: the player *shows* the skill by playing (Challenge + Answer Platforms).
3. Give feedback that teaches: right → progress, wrong → safe failure plus a hint.
4. Add a **Learning Tracker**. Press **Tab** in play to open the Teacher View. Export CSV for the teacher.
5. Optional rewards: badges and points. Reward the learning, not only the clicking.

## 9. Playtest and improve

- Watch someone else play. Don't explain, just take notes.
- Mark confusing spots with Level Beat → **Pain Point**, then fix them.
- Check the learning results in the Teacher View (L5).
- Repeat: small change → play → watch.

## 10. Make it a standalone game

1. Your levels already return to **your** title screen: each MyGame Level Data has **Hub Scene** = `MyGame_Title`,
   so *Quit* goes there, and *Next* on the last level (empty **Next Scene**) goes there too.
2. Put **your name and your team** on the title screen: select *Title & Main Menu* in `MyGame_Title` and edit
   **Credits** (keep the Kenney line if you use Kenney assets).
3. The next step builds it for you. To do it by hand instead: *File > Build Profiles*, drag `MyGame_Title` to the **top**,
   tick your levels and untick the kit scenes (`00_Title`, `00_StartHere`, the `G…` rooms, `99_BuildYourGame`).

## 11. Hand in your assignment

Run **Design Kit ▸ Prepare My Game for Submission…** (Room 9, station 8):

1. Type your **name / student ID**. The window checks your game for you: concept filled in, title screen, your levels,
   a Goal Flag in every level, a checkpoint, a Switch of your own, your own data assets. Tick the things only you can
   check (playtest, feedback, hazards visible, learning objective).
2. **1 · Use my game's build list** puts `MyGame_Title` first, then your levels. The kit scenes stay in the list, unticked.
3. **2 · Build and zip for hand-in** builds the game for the current platform into `Builds/<your title>/`, writes
   `SUBMISSION.txt` (your concept, scenes and checklist) next to it, and zips the folder as
   `Builds/<your name>_<your title>.zip`. The folder opens when it is done.
4. Run the game from the build folder once, outside Unity, from the title screen to the last level.
5. **Hand in the .zip** (and anything else your teacher asks for, e.g. your one-page concept and playtest notes).

If the build fails, open the Console, fix the first red error and press the button again.

---

### Checklist before you hand it in

- [ ] One-page concept filled in (`MyGame_Concept`)
- [ ] At least 1 level with Start · Teach · Test · Twist · Goal
- [ ] At least 1 switch puzzle (Sensor → Switch → Reactor)
- [ ] Numbers tuned in **your** data assets in `Assets/MyGame/Data`
- [ ] Positive and negative feedback on the key events
- [ ] At least 1 checkpoint before a hard part
- [ ] Models checked with *Check Selected Asset*
- [ ] (Educational) learning objective, challenge, Teacher View report
- [ ] Playtested by someone else, pain points fixed
- [ ] Your name in the Credits on `MyGame_Title`
- [ ] `MyGame_Title` → Play loads your game; a build runs outside Unity
- [ ] The .zip from *Prepare My Game for Submission* handed in
