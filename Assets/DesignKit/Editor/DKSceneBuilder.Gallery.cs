using System.Collections.Generic;
using UnityEngine;

namespace DepaGame.DesignKit.Editor
{
    /// <summary>
    /// The Component Gallery: rooms G1–G6. The prototype teaches the components, not a finished game.
    /// Each room is a safe orange walkway along +X with one station per component beside it (on the +Z side).
    /// Every station has a sign that answers three questions: what it does, where to add it, what tunes it.
    /// The lesson tag on each sign says which lecture uses the component.
    /// </summary>
    public static partial class DKSceneBuilder
    {
        // Layout constants (metres). Engineering values for the room layout, not designer tuning.
        private const float k_StationSpacing = 12f;
        private const float k_WalkZ = -4f;
        private const float k_PadZ = 2.5f;
        private const float k_SignZ = -7.6f;
        private const float k_SignY = 1f;

        private static float StationX(int index)
        {
            return index * k_StationSpacing - 4f;
        }

        private static float RoomEnd(int stations)
        {
            return StationX(stations) + 10f;
        }

        /// <summary>Starts a gallery room: walkway, intro sign, clouds. Call Exit() at the end.</summary>
        private static Ctx Room(string sceneName, DKLevelData data, string title, string intro, int stations)
        {
            Ctx c = Level(sceneName, data, new Vector3(-6f, 0f, k_WalkZ));
            Transform walk = Group("Walkway (safe path past every station)", c.level);
            float end = RoomEnd(stations);
            Block(walk, "Walkway", new Vector3((end - 12f) * 0.5f, 0f, k_WalkZ), new Vector3(end + 12f, 1f, 5f), c.k.path);
            Sign(c, new Vector3(-1.5f, k_SignY, k_SignZ), "Component Gallery", title, intro, 5f);
            Clouds(c, end);
            return c;
        }

        /// <summary>One station: a sign by the walkway and (optionally) a demo pad. Returns the station's centre X.</summary>
        private static float Station(Ctx c, int index, string lessons, string title, string body, bool pad = true)
        {
            float x = StationX(index);
            if (pad)
            {
                Block(Group("Pad " + index, c.level), "Demo pad", new Vector3(x, 0f, k_PadZ), new Vector3(10f, 1f, 8f), c.k.ground);
            }
            else
            {
                // Stations over a gap: a checkpoint on the walkway, so a fall brings you back here (forgiveness, L2.2).
                Place("DK Checkpoint", c.level, new Vector3(x - 4f, 0f, k_WalkZ), 90f).name = "Checkpoint · station " + index;
            }

            Sign(c, new Vector3(x - 3.5f, k_SignY, k_SignZ), "Station " + index + " · " + lessons, title, body, 5f);
            return x;
        }

        /// <summary>The room's exit: a Goal Flag at the end of the walkway, with its own sign.</summary>
        private static DKGoal Exit(Ctx c, int stations, string body)
        {
            float end = RoomEnd(stations);
            DKGoal goal = Goal(c, new Vector3(end - 3f, 0f, k_WalkZ));
            Sign(c, new Vector3(end - 6f, k_SignY, k_SignZ), "Exit · L1.1", "Goal Flag", body, 5f);
            return goal;
        }

        /// <summary>Coins inside a Show/Hide reactor: they appear when the condition is true.</summary>
        private static DKShowHide RewardCoins(Transform parent, string name, Vector3 from, int count, DKCondition when)
        {
            GameObject root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.position = from;
            for (int i = 0; i < count; i++)
            {
                Place("DK Coin", root.transform, from + new Vector3(i * 1.2f, 0f, 0f)).name = "Coin";
            }

            DKShowHide sh = root.AddComponent<DKShowHide>();
            sh.effect = DKShowHide.Effect.AppearWhenActive;
            sh.when.conditions.Add(when);
            return sh;
        }

        /// <summary>A small walled alcove with a coin inside, closed by a Door (Mover) that opens while the condition is true.</summary>
        private static void Alcove(Ctx c, Transform parent, float x, float z, DKCondition open)
        {
            Transform alcove = Group("Alcove (Door reactor)", parent);
            Block(alcove, "Back wall", new Vector3(x + 3.5f, 3f, z), new Vector3(0.4f, 3f, 4f), c.k.wall);
            Block(alcove, "Side wall L", new Vector3(x + 2f, 3f, z + 1.9f), new Vector3(3.4f, 3f, 0.4f), c.k.wall);
            Block(alcove, "Side wall R", new Vector3(x + 2f, 3f, z - 1.9f), new Vector3(3.4f, 3f, 0.4f), c.k.wall);
            Place("DK Coin", alcove, new Vector3(x + 2f, 0f, z)).name = "Coin (behind the door)";
            GameObject door = Place("DK Door", alcove, new Vector3(x + 0.4f, 0f, z));
            door.transform.localScale = new Vector3(1f, 1f, 1.15f);
            door.GetComponent<DKMover>().when.conditions.Add(open);
        }

        private static void PlatePair(Transform parent, Vector3 pos, DKSwitch sw)
        {
            GameObject plate = Place("DK Pressure Plate", parent, pos);
            plate.name = "Plate · " + sw.name;
            DKPressurePlate p = plate.GetComponent<DKPressurePlate>();
            p.onActivate.actions.Add(new DKAction { type = DKActionType.SwitchOn, switchAsset = sw });
            p.onExit.actions.Add(new DKAction { type = DKActionType.SwitchOff, switchAsset = sw });
        }

        private static void Answer(Transform parent, Vector3 pos, string label, float value, bool correct)
        {
            GameObject a = Place("DK Answer Platform", parent, pos);
            a.name = "Answer " + label;
            DKAnswerPlatform ap = a.GetComponent<DKAnswerPlatform>();
            ap.label = label;
            ap.value = value;
            ap.isCorrect = correct;
            ap.challenge = parent.GetComponent<DKChallenge>();
            ap.BuildLabel();
        }

        // ---------------------------------------------------------------- G1 Level Pieces

        private static void G1()
        {
            DKAssetFactory.Kit k = DKAssetFactory.Get();
            const int stations = 7;
            Ctx c = Room("G1_LevelPieces", k.gallery[0], "Room 1 · Level Pieces",
                "The pieces every level is made of. Walk along the orange path: each station shows one piece.\n" +
                "Add them from GameObject > Design Kit > Level (the Player is under Game).", stations);
            Transform demos = Group("Stations", c.level);

            float x = Station(c, 1, "L3.2 · L3.4", "Player + Player Data",
                "Does: runs, jumps (press twice = double jump), uses levers.\nAdd: GameObject > Design Kit > Game > Player\n" +
                "Tune: Player Data: Jump Height, Move Speed, Max Jumps, Coyote Time.\nTry: swap in 'PlayerData_Floaty (try me)' and jump the steps.");
            Transform s1 = Group("1 · Player (jump steps)", demos);
            Block(s1, "Step 1 m", new Vector3(x - 2.5f, 1f, 3f), new Vector3(2f, 1f, 2f), k.path);
            Block(s1, "Step 2 m", new Vector3(x, 2f, 3f), new Vector3(2f, 2f, 2f), k.path);
            Block(s1, "Step 4 m", new Vector3(x + 2.5f, 4f, 3f), new Vector3(2f, 4f, 2f), k.path);
            Place("DK Coin", s1, new Vector3(x + 2.5f, 4f, 3f)).name = "Coin (top step)";

            x = Station(c, 2, "L1.3 · L2.2", "Start Point + Checkpoint",
                "Start Point: where the player appears (you started on one).\nCheckpoint (the flag on the path): touch it to save. Falling into the Kill Zone below " +
                "the level, or losing all health, brings you back here.\nAdd: Level > Start Point / Checkpoint / Kill Zone");
            Place("DK Checkpoint", Group("2 · Checkpoint", demos), new Vector3(x, 0f, k_WalkZ), 90f).name = "Checkpoint (walk through it)";

            x = Station(c, 3, "L1.3", "Moving Platform (Mover)",
                "Does: moves between points and carries the player.\nAdd: Level > Moving Platform, then drag its points in the Scene view.\n" +
                "Tune: Mover Data: Style (Ping-Pong · Loop · Go To End), Speed, Wait.", false);
            Transform s3 = Group("3 · Moving Platform", demos);
            Block(s3, "Island", new Vector3(x, 0f, 8.5f), new Vector3(6f, 1f, 3f), k.ground);
            Place("DK Coin", s3, new Vector3(x, 0f, 8.5f)).name = "Coin";
            GameObject mover = Place("DK Moving Platform", s3, new Vector3(x, 0f, 0.5f));
            mover.GetComponent<DKMover>().points = new List<Vector3> { Vector3.zero, new Vector3(0f, 0f, 4.5f) };

            x = Station(c, 4, "L1.3", "Falling Platform",
                "Does: shakes when you land, falls, then comes back.\nAdd: Level > Falling Platform\n" +
                "Tune: Falling Platform Data: Delay, Return Time, Feedback (the shake).", false);
            Transform s4 = Group("4 · Falling Platforms", demos);
            for (int i = 0; i < 3; i++)
            {
                Place("DK Falling Platform", s4, new Vector3(x, 0f, 0.5f + i * 2.5f)).name = "Falling Platform " + (i + 1);
            }

            Block(s4, "Island", new Vector3(x, 0f, 9f), new Vector3(6f, 1f, 3f), k.ground);
            Place("DK Coin", s4, new Vector3(x, 0f, 9f)).name = "Coin";

            x = Station(c, 5, "L1.2", "Bounce Pad",
                "Does: throws the player up. Same jump, new rule.\nAdd: Level > Bounce Pad\nTune: Bounce Pad Data: Bounce Height. Try 'BouncePad_High'.");
            Transform s5 = Group("5 · Bounce Pad", demos);
            Place("DK Bounce Pad", s5, new Vector3(x - 2.5f, 0f, 1.5f)).name = "Bounce Pad";
            Block(s5, "Ledge 4.5 m", new Vector3(x + 2f, 4.5f, 3.5f), new Vector3(4f, 4.5f, 4f), k.path);
            Coins(c, s5, new Vector3(x + 1f, 4.5f, 3.5f), new Vector3(1f, 0f, 0f), 3);

            x = Station(c, 6, "L3.2", "Push Box (Rigidbody)",
                "Does: a cube that physics moves. Walk into it to push it. Pressure plates notice it.\nAdd: Level > Push Box (Rigidbody)\n" +
                "Only objects that physics moves need a Rigidbody.");
            Transform s6 = Group("6 · Push Boxes", demos);
            Place("DK Push Box", s6, new Vector3(x - 1f, 0.5f, 1.5f)).name = "Push Box 1";
            Place("DK Push Box", s6, new Vector3(x + 1.5f, 0.5f, 3.5f)).name = "Push Box 2";

            x = Station(c, 7, "L1.3 · L3.1", "Level Beat + Signpost",
                "Level Beat: labels for your level sketch (Start, Teach, Test, Twist, Goal). You see them in the Scene view, not in play.\n" +
                "Signpost: world text, like this sign.\nAdd: Level > Level Beat (sketch label) / Signpost");
            DKBeat[] beats = { DKBeat.Start, DKBeat.Teach, DKBeat.Test, DKBeat.Twist, DKBeat.Goal };
            for (int i = 0; i < beats.Length; i++)
            {
                Beat(c, new Vector3(x - 4f + i * 2f, 0f, k_PadZ), beats[i], i + 1, "Example label: " + beats[i]);
            }

            Exit(c, stations,
                "Does: ends the level and opens the Result screen.\nAdd: Level > Goal Flag\n" +
                "Tune: Level Data ('Level_G1_LevelPieces'): Objective, Coin Target, Time Limit, Next Scene.\nNext takes you back to the start room.");
        }

        // ---------------------------------------------------------------- G2 Hazards & Collectibles

        private static void G2()
        {
            DKAssetFactory.Kit k = DKAssetFactory.Get();
            const int stations = 6;
            Ctx c = Room("G2_HazardsItems", k.gallery[1], "Room 2 · Hazards & Items",
                "Things that hurt and things you collect. Each one plays a Feedback Data asset.\n" +
                "Add them from GameObject > Design Kit > Level and > Collectibles.", stations);
            Transform demos = Group("Stations", c.level);

            DKVariable keys = DKAssetFactory.Variable("G2_HazardsItems", "G2_Keys", "Keys carried. The HUD item slot shows it only while > 0.");
            DKScreens screens = c.game.GetComponentInChildren<DKScreens>();
            if (screens != null)
            {
                screens.itemCounter = keys;
                screens.itemLabel = "Keys";
            }

            float x = Station(c, 1, "L1.1 · L2.3", "Spikes (Hazard)",
                "Does: hurts the player on touch.\nAdd: Level > Spikes (Hazard)\nTune: Hazard Data ('Hazard_Spikes'): Damage, Effect " +
                "(Damage · Respawn · Damage + Respawn), Feedback.");
            Place("DK Spikes", Group("1 · Spikes", demos), new Vector3(x, 0f, k_PadZ)).name = "Spikes";

            x = Station(c, 2, "L1.1 · L2.2", "Danger Pool (Hazard)",
                "Does: hurts, then sends the player back to the last checkpoint.\nAdd: Level > Danger Pool (Hazard)\n" +
                "Tune: Hazard Data ('Hazard_DangerPool'). For safe failure use 'Hazard_Water' (respawn, no damage).");
            Place("DK Danger Pool", Group("2 · Danger Pool", demos), new Vector3(x, 0f, 3f)).name = "Danger Pool";

            x = Station(c, 3, "L1.1 · L4.2", "Enemy (Patrol)",
                "Does: walks back and forth. Jump on it to defeat it; touching it hurts.\nAdd: Level > Enemy (Patrol)\n" +
                "Tune: Enemy Data ('Enemy_Orc'): Move Speed, Patrol Range, Damage. Swap the Body child for your own model.");
            Place("DK Enemy", Group("3 · Enemy", demos), new Vector3(x - 1.5f, 0f, 3f)).name = "Enemy";

            x = Station(c, 4, "L1.1 · L2.3", "Coin (Collectible)",
                "Does: +1 coin on the HUD with a sparkle, '+1' and a ding.\nAdd: Collectibles > Coin\n" +
                "Tune: Item Data ('Item_Coin'): Value, Spin, Pickup Feedback. Level Data: Coin Target.");
            Coins(c, Group("4 · Coins", demos), new Vector3(x - 3f, 0f, k_PadZ), new Vector3(1.5f, 0f, 0f), 5);

            x = Station(c, 5, "L3.3", "Gem + Counter (Variable)",
                "Does: each gem adds 1 to the Variable 'G2_Gems' (Collectible > Counter).\nA Show/Hide reactor shows the coins WHEN 'G2_Gems' ≥ 3.\n" +
                "Add: Collectibles > Gem. Create Variables: Project > Create > Design Kit.");
            Transform s5 = Group("5 · Gems + counter", demos);
            DKVariable gems = DKAssetFactory.Variable("G2_HazardsItems", "G2_Gems", "Gems collected in this room. Reward coins appear at 3.");
            Vector3[] gemPos = { new Vector3(x - 3.5f, 0f, 1f), new Vector3(x - 2f, 0f, 5f), new Vector3(x - 0.5f, 0f, 1f) };
            for (int i = 0; i < gemPos.Length; i++)
            {
                GameObject g = Place("DK Gem", s5, gemPos[i]);
                g.name = "Gem " + (i + 1);
                g.GetComponent<DKCollectible>().counter = gems;
            }

            RewardCoins(s5, "Reward coins (Show/Hide: G2_Gems ≥ 3)", new Vector3(x + 1.5f, 0f, 4f), 3, AtLeast(gems, 3));

            x = Station(c, 6, "L2.4 · L3.3", "Key + Item Slot",
                "Does: the key adds 1 to 'G2_Keys'. The HUD item slot (bottom-right) shows it.\nThe Goal Flag's Requires list needs 'G2_Keys' ≥ 1, " +
                "so the flag stays locked without it.\nAdd: Collectibles > Key");
            GameObject key = Place("DK Key", Group("6 · Key", demos), new Vector3(x, 0f, 4f));
            key.GetComponent<DKCollectible>().counter = keys;

            DKGoal goal = Exit(c, stations,
                "Does: ends the level. This one is locked: Requires 'G2_Keys' ≥ 1 (find the key).\nAdd: Level > Goal Flag\n" +
                "Tune: Goal > Requires, Locked Message. Level Data: Coin Target, Next Scene.");
            goal.requires.conditions.Add(AtLeast(keys, 1));
            goal.lockedMessage = "Locked: find the key first (watch the HUD item slot).";
        }

        // ---------------------------------------------------------------- G3 Puzzle Kit

        private static void G3()
        {
            DKAssetFactory.Kit k = DKAssetFactory.Get();
            const int stations = 7;
            Ctx c = Room("G3_PuzzleKit", k.gallery[2], "Room 3 · Puzzle Kit",
                "SENSOR notices something → turns a SWITCH (ON/OFF) or VARIABLE (number) asset → a REACTOR does something.\n" +
                "Turn on Design Kit > Show Wiring Lines to see every link in the Scene view.", stations);
            Transform demos = Group("Stations", c.level);
            const string scene = "G3_PuzzleKit";

            // 1 · Pressure Plate → Bridge
            float x = Station(c, 1, "L3.3", "Pressure Plate → Bridge",
                "Pressure Plate (sensor): Turn 'G3_BridgeOn' ON.\nBridge (Show/Hide reactor): appears while 'G3_BridgeOn' is ON.\n" +
                "Add: Puzzle · Sensors > Pressure Plate, Puzzle · Reactors > Bridge", false);
            Transform s1 = Group("1 · Plate → Bridge", demos);
            Block(s1, "Pad", new Vector3(x, 0f, 0.5f), new Vector3(10f, 1f, 4f), k.ground);
            DKSwitch bridgeOn = Sw(scene, "G3_BridgeOn", "ON once the plate is pressed: the bridge appears.");
            GameObject plate = Place("DK Pressure Plate", s1, new Vector3(x - 2.5f, 0f, 0.5f));
            DKPressurePlate pp = plate.GetComponent<DKPressurePlate>();
            pp.latch = true;
            pp.onActivate.actions.Add(new DKAction { type = DKActionType.SwitchOn, switchAsset = bridgeOn });
            GameObject bridge = Place("DK Bridge", s1, new Vector3(x + 1.5f, 0f, 2.5f), -90f);
            bridge.GetComponent<DKShowHide>().when.conditions.Add(IsOn(bridgeOn));
            Block(s1, "Island", new Vector3(x + 1.5f, 0f, 10f), new Vector3(4f, 1f, 3f), k.ground);
            Place("DK Coin", s1, new Vector3(x + 1.5f, 0f, 10f)).name = "Coin";

            // 2 · Lever → Door
            x = Station(c, 2, "L3.3 · L2.2", "Lever → Door",
                "Lever (Interactable, press E): Toggle 'G3_DoorOpen'.\nDoor (Mover reactor): slides up while 'G3_DoorOpen' is ON.\n" +
                "Add: Puzzle · Sensors > Lever, Puzzle · Reactors > Door");
            Transform s2 = Group("2 · Lever → Door", demos);
            DKSwitch doorOpen = Sw(scene, "G3_DoorOpen", "Toggled by the lever: the door is up while ON.");
            GameObject lever = Place("DK Lever", s2, new Vector3(x - 3f, 0f, 1f), 90f);
            DKInteractable li = lever.GetComponent<DKInteractable>();
            li.onActivate.actions.Add(new DKAction { type = DKActionType.SwitchToggle, switchAsset = doorOpen });
            li.mirrorSwitch = doorOpen;
            Alcove(c, s2, x, 3.5f, IsOn(doorOpen));

            // 3 · Trigger Zone → Show Message
            x = Station(c, 3, "L3.3", "Trigger Zone → Show Message",
                "Trigger Zone (sensor): notices when the player walks in (the yellow square).\nHere its action is 'Show Message'. Other actions: " +
                "switch, variable, show/hide, play feedback, load scene.\nAdd: Puzzle · Sensors > Trigger Zone");
            Transform s3 = Group("3 · Trigger Zone", demos);
            GameObject zone = Place("DK Trigger Zone", s3, new Vector3(x, 0f, k_PadZ));
            zone.name = "Trigger Zone (Show Message)";
            BoxCollider zb = zone.GetComponent<BoxCollider>();
            if (zb == null) zb = zone.AddComponent<BoxCollider>();
            zb.isTrigger = true;
            zb.size = new Vector3(4f, 3f, 4f);
            zb.center = new Vector3(0f, 1.5f, 0f);
            zone.GetComponent<DKTriggerZone>().onActivate.actions.Add(new DKAction
            {
                type = DKActionType.ShowMessage, text = "You walked into a Trigger Zone. Its action list showed this message."
            });
            DKPrefabFactory.Cube("Zone marker (visual only)", s3, Vector3.zero, new Vector3(4f, 0.04f, 4f), k.interactive, false)
                .transform.position = new Vector3(x, 0.03f, k_PadZ);

            // 4 · Timer → blinking platform
            x = Station(c, 4, "L3.3", "Timer → Show/Hide",
                "Timer (sensor): after 1 s, then every 2 s: Toggle 'G3_Tick'.\nThe green block (Show/Hide reactor) appears while 'G3_Tick' is ON.\n" +
                "Add: Puzzle · Sensors > Timer");
            Transform s4 = Group("4 · Timer", demos);
            DKSwitch tick = Sw(scene, "G3_Tick", "Toggled by the timer every 2 seconds.");
            GameObject timer = Place("DK Timer", s4, new Vector3(x - 3f, 0.5f, 1f));
            timer.name = "Timer (every 2 s)";
            DKTimer t = timer.GetComponent<DKTimer>();
            t.delay = 1f;
            t.repeat = true;
            t.interval = 2f;
            t.onActivate.actions.Add(new DKAction { type = DKActionType.SwitchToggle, switchAsset = tick });
            GameObject blink = new GameObject("Blinking block (Show/Hide)");
            blink.transform.SetParent(s4, false);
            blink.transform.position = new Vector3(x + 1f, 0f, 3.5f);
            Block(blink.transform, "Block", new Vector3(x + 1f, 1.5f, 3.5f), new Vector3(3f, 1.5f, 3f), k.bridge);
            DKShowHide bsh = blink.AddComponent<DKShowHide>();
            bsh.effect = DKShowHide.Effect.AppearWhenActive;
            bsh.when.conditions.Add(IsOn(tick));

            // 5 · AND gate (Event)
            x = Station(c, 5, "L3.3", "Event (When → Do): AND gate",
                "WHEN 'G3_PlateA' is ON AND 'G3_PlateB' is ON → Turn 'G3_GateOpen' ON. Push both boxes onto the plates.\n" +
                "Try: Match ANY (= OR), or a condition 'is OFF' (= NOT).\nAdd: Puzzle · Reactors > Event (When - Do, logic gate)");
            Transform s5 = Group("5 · AND gate", demos);
            DKSwitch plateA = Sw(scene, "G3_PlateA", "ON while plate A is pressed.");
            DKSwitch plateB = Sw(scene, "G3_PlateB", "ON while plate B is pressed.");
            DKSwitch gateOpen = Sw(scene, "G3_GateOpen", "Result of the AND gate: ON while both plates are pressed.");
            PlatePair(s5, new Vector3(x - 1f, 0f, 1f), plateA);
            PlatePair(s5, new Vector3(x - 1f, 0f, 5f), plateB);
            Place("DK Push Box", s5, new Vector3(x - 3.5f, 0.5f, 1f)).name = "Push Box A";
            Place("DK Push Box", s5, new Vector3(x - 3.5f, 0.5f, 5f)).name = "Push Box B";
            GameObject andGate = Place("DK Event (When - Do)", s5, new Vector3(x + 1f, 0.5f, 3f));
            andGate.name = "AND Gate (Event)";
            DKEvent ev = andGate.GetComponent<DKEvent>();
            ev.when.match = DKMatch.All;
            ev.when.conditions.Add(IsOn(plateA));
            ev.when.conditions.Add(IsOn(plateB));
            ev.mode = DKReactMode.FollowCondition;
            ev.whenTrue.actions.Add(new DKAction { type = DKActionType.SwitchOn, switchAsset = gateOpen });
            ev.whenFalseAgain.actions.Add(new DKAction { type = DKActionType.SwitchOff, switchAsset = gateOpen });
            RewardCoins(s5, "Reward coins (Show/Hide: G3_GateOpen)", new Vector3(x + 2.5f, 0f, 3f), 2, IsOn(gateOpen));

            // 6 · Counter → Elevator
            x = Station(c, 6, "L3.3", "Variable Counter → Elevator",
                "Each gem adds 1 to the Variable 'G3_Gems'.\nThe elevator (Mover reactor) rises WHEN 'G3_Gems' ≥ 3.\n" +
                "Create Switches and Variables: Project > Create > Design Kit.");
            Transform s6 = Group("6 · Counter", demos);
            DKVariable gems = DKAssetFactory.Variable(scene, "G3_Gems", "Gems collected in this room. The elevator rises at 3.");
            Vector3[] gemPos = { new Vector3(x - 3.5f, 0f, 0.5f), new Vector3(x - 3.5f, 0f, 4.5f), new Vector3(x - 1f, 0f, 6f) };
            for (int i = 0; i < gemPos.Length; i++)
            {
                GameObject g = Place("DK Gem", s6, gemPos[i]);
                g.name = "Gem " + (i + 1);
                g.GetComponent<DKCollectible>().counter = gems;
            }

            GameObject elevator = Place("DK Moving Platform", s6, new Vector3(x + 2f, 0f, 2f));
            elevator.name = "Elevator (Mover)";
            DKMover em = elevator.GetComponent<DKMover>();
            em.data = k.moverElevator;
            em.points = new List<Vector3> { Vector3.zero, new Vector3(0f, 5f, 0f) };
            em.when.conditions.Add(AtLeast(gems, 3));
            Block(s6, "Upper ledge 5 m", new Vector3(x + 2f, 5f, 5.6f), new Vector3(4f, 5f, 2.4f), k.path);
            Coins(c, s6, new Vector3(x + 1f, 5f, 5.6f), new Vector3(1f, 0f, 0f), 3);

            // 7 · Rope → Socket → Sliding Door
            x = Station(c, 7, "L3.3", "Rope → Rope Socket (physics rope)",
                "Rope End (press E): carry it; the rope drapes over things and pulls you back when tight.\nRope Socket (sensor): plugged in → Turn 'G3_Power' ON; " +
                "unplugged → OFF.\nSliding Door (reactor) opens while 'G3_Power' is ON.\nAdd: Gameplay > Rope / Rope Socket. Tune: Rope Data.");
            Transform s7 = Group("7 · Rope → Socket", demos);
            DKSwitch power = Sw(scene, "G3_Power", "ON while the rope is plugged into the socket.");
            Place("DK Rope", s7, new Vector3(x - 4f, 0f, 0f), 0f).name = "Rope (carry the yellow end)";
            GameObject socket = Place("DK Rope Socket", s7, new Vector3(x - 1f, 0f, 5.5f));
            DKRopeSocket rs = socket.GetComponent<DKRopeSocket>();
            rs.onActivate.actions.Add(new DKAction { type = DKActionType.SwitchOn, switchAsset = power });
            rs.onUnplugged.actions.Add(new DKAction { type = DKActionType.SwitchOff, switchAsset = power });
            SlideAlcove(c, s7, x + 3.5f, 2.5f, IsOn(power));

            Exit(c, stations, "Does: ends the level and opens the Result screen.\nNext takes you back to the start room.");
        }

        /// <summary>Like Alcove, but closed by a Sliding Door (Kenney prototype doors) that opens while the condition is true.</summary>
        private static void SlideAlcove(Ctx c, Transform parent, float x, float z, DKCondition open)
        {
            Transform alcove = Group("Alcove (Sliding Door reactor)", parent);
            Block(alcove, "Back wall", new Vector3(x - 1.9f, 3f, z + 3.5f), new Vector3(4f, 3f, 0.4f), c.k.wall);
            Block(alcove, "Side wall L", new Vector3(x - 3.7f, 3f, z + 2f), new Vector3(0.4f, 3f, 3.4f), c.k.wall);
            Block(alcove, "Side wall R", new Vector3(x - 0.1f, 3f, z + 2f), new Vector3(0.4f, 3f, 3.4f), c.k.wall);
            Place("DK Coin", alcove, new Vector3(x - 1.9f, 0f, z + 2f)).name = "Coin (behind the door)";
            GameObject door = Place("DK Sliding Door", alcove, new Vector3(x - 1.9f, 0f, z + 0.4f), 90f);
            door.GetComponent<DKSlidingDoor>().when.conditions.Add(open);
        }

        // ---------------------------------------------------------------- G4 Feedback & UI

        private static void G4()
        {
            DKAssetFactory.Kit k = DKAssetFactory.Get();
            const int stations = 6;
            Ctx c = Room("G4_FeedbackUI", k.gallery[3], "Room 4 · Feedback & UI",
                "How the game answers the player: feedback on every event, signifiers on usable things, the HUD and the screens.\n" +
                "Watch the HUD while you walk.", stations);
            Transform demos = Group("Stations", c.level);

            float x = Station(c, 1, "L2.3", "Feedback Data · positive",
                "Every event plays a Feedback Data asset: sound, particles, pop text, shake, flash, hit-stop, rumble.\n" +
                "Coin = positive: sparkle, '+1', ding.\nFind them all in Assets/DesignKit/Data/Feedback.");
            Coins(c, Group("1 · Positive feedback", demos), new Vector3(x - 3f, 0f, k_PadZ), new Vector3(1.5f, 0f, 0f), 4);

            x = Station(c, 2, "L2.3", "Feedback Data · negative + Camera Shake",
                "Spikes = negative: red flash, low hit, short pause, rumble.\nCamera Shake (on the Main Camera) plays the Shake amount from Feedback Data.\n" +
                "Your own sensors can play any feedback with the action 'Play Feedback'.");
            Place("DK Spikes", Group("2 · Negative feedback", demos), new Vector3(x, 0f, k_PadZ)).name = "Spikes";

            x = Station(c, 3, "L2.2", "Signifier (Glow + Marker)",
                "The lever glows and has a ▼ marker, so players know they can use it. The plain crate has none, so nobody tries it.\n" +
                "Add: Component > Design Kit > Feedback > Signifier on any object.\nThe look is shared in Game Feel Data.");
            Transform s3 = Group("3 · Signifier", demos);
            DKSwitch lit = Sw("G4_FeedbackUI", "G4_Lever", "Toggled by the lever: shows the reward coins.");
            GameObject lever = Place("DK Lever", s3, new Vector3(x - 2.5f, 0f, 1.5f), 90f);
            DKInteractable li = lever.GetComponent<DKInteractable>();
            li.onActivate.actions.Add(new DKAction { type = DKActionType.SwitchToggle, switchAsset = lit });
            li.mirrorSwitch = lit;
            DKPrefabFactory.Cube("Crate (no signifier)", s3, Vector3.zero, Vector3.one, k.box).transform.position = new Vector3(x - 2.5f, 0.5f, 4.5f);
            RewardCoins(s3, "Reward coins (Show/Hide: G4_Lever)", new Vector3(x + 1f, 0f, 3f), 3, IsOn(lit));

            x = Station(c, 4, "L2.4", "Screens and HUD",
                "On the Game Manager: health top-left, coins / score / time top-right, objective top-centre, item slot bottom-right.\n" +
                "The objective, time limit and coin target here come from 'Level_G4_FeedbackUI'.\nRearrange the boxes under Canvas.");
            Coins(c, Group("4 · HUD coins", demos), new Vector3(x - 1f, 0f, k_PadZ), new Vector3(1.5f, 0f, 0f), 2);

            Station(c, 5, "L2.4", "Screens: Pause · Settings · Result · Game Over",
                "Esc: Pause → Settings → Back. The flag: Result. No health left: Game Over. Tab: Teacher View.\n" +
                "Title and Main Menu: open the 00_Title scene (an example).\nEach screen has one job and a way back.");

            x = Station(c, 6, "L1.3", "Music Change (BGM)",
                "Walk onto this pad: the music changes, and changes back when you leave.\nTrigger Zone (sensor) turns 'G4_MusicCorner' ON / OFF; " +
                "Music Change (reactor) plays 'Music_Hub' while it is ON.\nLevel music: Level Data > Music Track. Tune: Music Data (file, volume, fade).");
            Transform s6 = Group("6 · Music corner", demos);
            DKSwitch corner = Sw("G4_FeedbackUI", "G4_MusicCorner", "ON while the player stands in the music corner (station 6).");
            GameObject zone = Place("DK Trigger Zone", s6, new Vector3(x, 0f, k_PadZ));
            zone.name = "Music corner (Trigger Zone)";
            BoxCollider zb = zone.GetComponent<BoxCollider>();
            if (zb == null) zb = zone.AddComponent<BoxCollider>();
            zb.isTrigger = true;
            zb.size = new Vector3(8f, 3f, 6f);
            zb.center = new Vector3(0f, 1.5f, 0f);
            DKTriggerZone tz = zone.GetComponent<DKTriggerZone>();
            tz.onActivate.actions.Add(new DKAction { type = DKActionType.SwitchOn, switchAsset = corner });
            tz.onExit.actions.Add(new DKAction { type = DKActionType.SwitchOff, switchAsset = corner });
            GameObject musicGo = new GameObject("Music Change (while G4_MusicCorner is ON)");
            musicGo.transform.SetParent(s6, false);
            musicGo.transform.position = new Vector3(x, 0f, k_PadZ);
            DKMusicChange mc = musicGo.AddComponent<DKMusicChange>();
            mc.music = k.musicHub;
            mc.when.conditions.Add(IsOn(corner));

            Exit(c, stations,
                "Does: ends the level. This flag needs 6 coins: Level Data > Coin Target (watch the HUD counter).\n" +
                "Turn off Goal > Require Coin Target to skip that.\nNext takes you back to the start room.");
        }

        // ---------------------------------------------------------------- G5 Animation & Art

        private static void G5()
        {
            DKAssetFactory.Kit k = DKAssetFactory.Get();
            const int stations = 4;
            Ctx c = Room("G5_Animation", k.gallery[4], "Room 5 · Animation & Art",
                "How models and animation plug into the kit. Keep 1 unit = 1 m and the same Animator parameter names.", stations);
            Transform demos = Group("Stations", c.level);

            Station(c, 1, "L4.4", "Animator Bridge (Player)",
                "Sends Speed (Float), IsGrounded (Bool), Jump (Trigger) and VelocityY (Float) to the player's Animator every frame.\n" +
                "States in 'DK_PlatformerAnimator': Idle → Run → Jump → Fall → Land.\nSwap in your own character: keep the same parameter names.");

            float x = Station(c, 2, "L4.1 · L4.2", "Scale check + Check Selected Asset",
                "Reference human 1.8 m and cube 1 m. Put your model on the yellow pedestal and compare.\n" +
                "Select a model, then Design Kit > Check Selected Asset (triangles, texture size, scale).\nTargets live in Asset Spec data.");
            Transform s2 = Group("2 · Scale check (1 unit = 1 m)", demos);
            DKPrefabFactory.Shape(PrimitiveType.Capsule, "Reference human 1.8 m", s2, Vector3.zero, new Vector3(0.5f, 0.9f, 0.5f), k.white, false)
                .transform.position = new Vector3(x - 2f, 0.9f, 3f);
            DKPrefabFactory.Cube("Reference cube 1 m", s2, Vector3.zero, Vector3.one, k.wall, false).transform.position = new Vector3(x - 0.5f, 0.5f, 3f);
            Block(s2, "Pedestal · put your model here", new Vector3(x + 1.5f, 0.3f, 3f), new Vector3(1.5f, 0.3f, 1.5f), k.interactive);

            x = Station(c, 3, "L4.4 · L3.3", "Animator Reactor (drawbridge)",
                "Lever (sensor): Toggle 'G5_DrawbridgeOpen'.\nAnimator Reactor: sets the Bool 'IsOpen' on the drawbridge's Animator while it is ON.\n" +
                "In 'DK_Drawbridge' the arrow Closed → Open needs IsOpen = true.", false);
            Transform s3 = Group("3 · Animator Reactor", demos);
            Block(s3, "Pad", new Vector3(x, 0f, 0f), new Vector3(10f, 1f, 3f), k.ground);
            DKSwitch open = Sw("G5_Animation", "G5_DrawbridgeOpen", "ON after the lever: the drawbridge Animator gets IsOpen = true.");
            GameObject lever = Place("DK Lever", s3, new Vector3(x - 3f, 0f, 0f), 90f);
            DKInteractable li = lever.GetComponent<DKInteractable>();
            li.onActivate.actions.Add(new DKAction { type = DKActionType.SwitchToggle, switchAsset = open });
            li.mirrorSwitch = open;

            GameObject drawbridge = new GameObject("Drawbridge (Animator)");
            drawbridge.transform.SetParent(s3, false);
            drawbridge.transform.position = new Vector3(x + 1f, 0f, 1.5f);
            GameObject plank = new GameObject("Plank");
            plank.transform.SetParent(drawbridge.transform, false);
            plank.transform.localRotation = Quaternion.Euler(-80f, 0f, 0f);
            DKPrefabFactory.Cube("Deck", plank.transform, new Vector3(0f, -0.15f, 4f), new Vector3(2.6f, 0.3f, 8f), k.bridge);
            Animator anim = drawbridge.AddComponent<Animator>();
            anim.runtimeAnimatorController = DKAnimatorFactory.DrawbridgeController();
            DKAnimatorReactor ar = drawbridge.AddComponent<DKAnimatorReactor>();
            ar.animator = anim;
            ar.parameterType = DKAnimatorReactor.ParameterType.Bool;
            ar.parameter = "IsOpen";
            ar.when.conditions.Add(IsOn(open));
            Block(s3, "Island", new Vector3(x + 1f, 0f, 11f), new Vector3(4f, 1f, 3f), k.ground);
            Place("DK Coin", s3, new Vector3(x + 1f, 0f, 11f)).name = "Coin";

            x = Station(c, 4, "L4.2 · L4.4", "Enemy model swap",
                "Keep the Enemy component; replace the 'Body' child (a Kenney orc) with your model.\nGive it an Animator with Idle and Walk " +
                "(see 'AssetSpec_Enemy' and 'DK_Enemy_character-orc'), then link it in Patrol Enemy > Animator.");
            Place("DK Enemy", Group("4 · Enemy", demos), new Vector3(x - 1.5f, 0f, 3f)).name = "Enemy (swap the Body for your model)";

            Exit(c, stations, "Does: ends the level and opens the Result screen.\nNext takes you back to the start room.");
        }

        // ---------------------------------------------------------------- G6 Learning Tools

        private static void G6()
        {
            DKAssetFactory.Kit k = DKAssetFactory.Get();
            const int stations = 7;
            Ctx c = Room("G6_Learning", k.gallery[5], "Room 6 · Learning Tools",
                "Tools for educational games: the player shows a skill by playing, and the game records it.\n" +
                "Add them from GameObject > Design Kit > Learning.", stations);
            c.game.score = k.points;
            Transform demos = Group("Stations", c.level);

            GameObject tracker = Place("DK Learning Tracker", c.setup, Vector3.zero);
            tracker.name = "Learning Tracker";
            DKLearningTracker lt = tracker.GetComponent<DKLearningTracker>();
            lt.correctAnswers = k.correctAnswers;
            lt.wrongAnswers = k.wrongAnswers;
            lt.points = k.points;

            // Safe failure: water under both challenges (respawn, no damage).
            GameObject water = Place("DK Danger Pool", demos, new Vector3((StationX(1) + StationX(2)) * 0.5f, -4f, 7f));
            water.name = "Safety water (respawn, no damage)";
            water.transform.localScale = new Vector3(8f, 1f, 3.5f);
            water.GetComponent<DKHazard>().data = k.water;

            // 1 · Sum to 10
            float x = Station(c, 1, "L5.3", "Challenge + Answer Platforms (sum)",
                "Challenge: 'Jump on TWO platforms that add up to 10.' Right → the bridge appears. Wrong → the platform drops (safe water below).\n" +
                "Add: Learning > Challenge, Answer Platform\nTune: Challenge Data: question, hint, messages, Learning Objective.", false);
            Transform s1 = Group("1 · Challenge (sum to 10)", demos);
            Block(s1, "Pad", new Vector3(x, 0f, 0f), new Vector3(10f, 1f, 3f), k.ground);
            GameObject c1 = Place("DK Challenge", s1, new Vector3(x - 1f, 0f, 5f));
            c1.name = "Challenge · Sum to 10";
            DKChallenge ch1 = c1.GetComponent<DKChallenge>();
            ch1.data = k.challengeSum10;
            DKSwitch bridge1 = Sw("G6_Learning", "G6_Bridge1", "ON when challenge 1 is answered correctly.");
            ch1.onCorrect.actions.Add(new DKAction { type = DKActionType.SwitchOn, switchAsset = bridge1 });
            float[] values = { 3f, 6f, 8f, 7f, 4f, 5f };
            for (int i = 0; i < values.Length; i++)
            {
                Answer(c1.transform, new Vector3(x - 4f + (i % 3) * 3f, 0f, i < 3 ? 3.5f : 6.5f), values[i].ToString(), values[i], false);
            }

            GameObject b1 = Place("DK Bridge", s1, new Vector3(x + 4.3f, 0f, 1.5f), -90f);
            b1.GetComponent<DKShowHide>().when.conditions.Add(IsOn(bridge1));
            Block(s1, "Island", new Vector3(x + 4.3f, 0f, 9f), new Vector3(3f, 1f, 3f), k.ground);
            Place("DK Coin", s1, new Vector3(x + 4.3f, 0f, 9f)).name = "Coin";

            // 2 · Pick ½
            x = Station(c, 2, "L5.3", "Challenge (pick the right one)",
                "'Jump on the platform that equals ½.' Only '3/6' is correct (Answer Platform > Is Correct).\n" +
                "The Learning Objective asset writes it as verb + content + measure: 'Choose the platform that equals ½ in under 5 seconds'.", false);
            Transform s2 = Group("2 · Challenge (equal to ½)", demos);
            Block(s2, "Pad", new Vector3(x, 0f, 0f), new Vector3(10f, 1f, 3f), k.ground);
            GameObject c2 = Place("DK Challenge", s2, new Vector3(x - 1.5f, 0f, 5f));
            c2.name = "Challenge · Equal to ½";
            DKChallenge ch2 = c2.GetComponent<DKChallenge>();
            ch2.data = k.challengeHalf;
            DKSwitch bridge2 = Sw("G6_Learning", "G6_Bridge2", "ON when challenge 2 is answered correctly.");
            ch2.onCorrect.actions.Add(new DKAction { type = DKActionType.SwitchOn, switchAsset = bridge2 });
            string[] labels = { "1/3", "3/6", "1/4", "2/3" };
            for (int i = 0; i < labels.Length; i++)
            {
                Answer(c2.transform, new Vector3(x - 3f + (i % 2) * 3f, 0f, i < 2 ? 3.5f : 6.5f), labels[i], 0f, labels[i] == "3/6");
            }

            GameObject b2 = Place("DK Bridge", s2, new Vector3(x + 3.5f, 0f, 1.5f), -90f);
            b2.GetComponent<DKShowHide>().when.conditions.Add(IsOn(bridge2));
            Block(s2, "Island", new Vector3(x + 3.5f, 0f, 9f), new Vector3(3f, 1f, 3f), k.ground);
            Place("DK Coin", s2, new Vector3(x + 3.5f, 0f, 9f)).name = "Coin";

            // 3 · Puzzle answer: levers
            x = Station(c, 3, "L5.3 · L3.3", "Puzzle answer: Levers",
                "'Pull the lever that shows 3 × 4.' Each lever has an Answer component: when the lever fires, it answers the Challenge.\n" +
                "Wrong = the lever springs back. Right = the door opens.\nAdd: Learning > Challenge, then Lever + Component > Design Kit > Learning > Answer.");
            Transform s3 = Group("3 · Challenge (levers)", demos);
            GameObject c3 = Place("DK Challenge", s3, new Vector3(x - 2f, 0f, 2f));
            c3.name = "Challenge · Lever 3 × 4";
            DKChallenge ch3 = c3.GetComponent<DKChallenge>();
            ch3.data = k.challengeLever;
            DKSwitch door3 = Sw("G6_Learning", "G6_Door3", "ON when the lever challenge is answered correctly.");
            ch3.onCorrect.actions.Add(new DKAction { type = DKActionType.SwitchOn, switchAsset = door3 });
            string[] leverLabels = { "7", "12", "15" };
            for (int i = 0; i < leverLabels.Length; i++)
            {
                GameObject lever = Place("DK Lever", c3.transform, new Vector3(x - 4f + i * 2f, 0f, 1f), 90f);
                lever.name = "Lever answer " + leverLabels[i];
                lever.GetComponent<DKInteractable>().prompt = "Press E to choose " + leverLabels[i];
                DKAnswer a = lever.AddComponent<DKAnswer>();
                a.label = leverLabels[i];
                a.isCorrect = leverLabels[i] == "12";
                a.challenge = ch3;
                a.BuildLabel();
            }

            SlideAlcove(c, s3, x + 3.5f, 2.5f, IsOn(door3));

            // 4 · Puzzle answer: number blocks onto a slot
            x = Station(c, 4, "L5.3 · L3.2", "Puzzle answer: Number Blocks + Answer Slot",
                "'5 + ? = 9': carry (E) or push the right block onto the slot. The Answer Slot reads the block's Answer.\n" +
                "Right = the door opens. Wrong = take it off and try again.\nAdd: Learning > Number Block / Answer Slot.");
            Transform s4 = Group("4 · Challenge (number blocks)", demos);
            GameObject c4 = Place("DK Challenge", s4, new Vector3(x - 2f, 0f, 2f));
            c4.name = "Challenge · Missing number";
            DKChallenge ch4 = c4.GetComponent<DKChallenge>();
            ch4.data = k.challengeBlock;
            DKSwitch door4 = Sw("G6_Learning", "G6_Door4", "ON when the number block challenge is answered correctly.");
            ch4.onCorrect.actions.Add(new DKAction { type = DKActionType.SwitchOn, switchAsset = door4 });
            string[] blockLabels = { "3", "4", "6" };
            for (int i = 0; i < blockLabels.Length; i++)
            {
                GameObject b = Place("DK Number Block (answer)", c4.transform, new Vector3(x - 4.2f + i * 1.5f, 0.5f, 5f));
                b.name = "Number block " + blockLabels[i];
                DKAnswer a = b.GetComponent<DKAnswer>();
                a.label = blockLabels[i];
                a.value = float.Parse(blockLabels[i]);
                a.isCorrect = blockLabels[i] == "4";
                a.challenge = ch4;
                a.BuildLabel();
            }

            GameObject slot = Place("DK Answer Slot", c4.transform, new Vector3(x - 1.5f, 0f, 1f));
            slot.name = "Answer Slot (put a block here)";
            slot.GetComponent<DKAnswerSlot>().challenge = ch4;
            SlideAlcove(c, s4, x + 3.5f, 2.5f, IsOn(door4));

            // 5 · Puzzle answer: rope sockets
            x = Station(c, 5, "L5.3 · L3.3", "Puzzle answer: Rope + Sockets",
                "'Plug the rope into the EVEN number.' Each Rope Socket has an Answer: plugging in answers the Challenge.\n" +
                "Unplug (E) and try again if it is wrong.\nAdd: Gameplay > Rope / Rope Socket + an Answer component on each socket.");
            Transform s5 = Group("5 · Challenge (rope sockets)", demos);
            GameObject c5 = Place("DK Challenge", s5, new Vector3(x - 1f, 0f, 3f));
            c5.name = "Challenge · Even number";
            DKChallenge ch5 = c5.GetComponent<DKChallenge>();
            ch5.data = k.challengeRope;
            DKSwitch door5 = Sw("G6_Learning", "G6_Door5", "ON when the rope challenge is answered correctly.");
            ch5.onCorrect.actions.Add(new DKAction { type = DKActionType.SwitchOn, switchAsset = door5 });
            Place("DK Rope", s5, new Vector3(x - 4f, 0f, 0f)).name = "Rope (carry the yellow end)";
            string[] socketLabels = { "7", "9", "8" };
            for (int i = 0; i < socketLabels.Length; i++)
            {
                GameObject sock = Place("DK Rope Socket", c5.transform, new Vector3(x - 4.8f + i * 1.8f, 0f, 5.5f));
                sock.name = "Socket answer " + socketLabels[i];
                DKAnswer a = sock.AddComponent<DKAnswer>();
                a.label = socketLabels[i];
                a.value = float.Parse(socketLabels[i]);
                a.isCorrect = socketLabels[i] == "8";
                a.challenge = ch5;
                a.BuildLabel();
            }

            SlideAlcove(c, s5, x + 3.5f, 2.5f, IsOn(door5));

            Station(c, 6, "L5.4", "Learning Tracker + Teacher View",
                "The Learning Tracker records every answer: accuracy, time, attempts. No quiz, no break in play.\n" +
                "Press Tab for the Teacher View; it can export a CSV.\nAdd: Learning > Learning Tracker (one per level).");

            x = Station(c, 7, "L5.2", "Badge Award + Points",
                "Badge Award gives a Badge asset WHEN its condition is true (here: 'CorrectAnswers' ≥ 2).\n" +
                "The 'Points' Variable is the SCORE on the HUD. Badges live in Data/Learning.\nReward the learning, not only the clicking.");
            GameObject award = new GameObject("Badge Award · Learner (2 correct)");
            award.transform.SetParent(demos, false);
            award.transform.position = new Vector3(x, 0.5f, k_PadZ);
            DKBadgeAward ba = award.AddComponent<DKBadgeAward>();
            ba.badge = k.badgeLearner;
            ba.mode = DKReactMode.OnceWhenTrue;
            ba.when.conditions.Add(AtLeast(k.correctAnswers, 2));

            Exit(c, stations, "Does: ends the level and opens the Result screen.\nNext takes you back to the start room.");
        }
    }
}
