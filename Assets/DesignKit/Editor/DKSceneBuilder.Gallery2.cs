using System.Collections.Generic;
using UnityEngine;

namespace DepaGame.DesignKit.Editor
{
    /// <summary>
    /// Gallery rooms G7–G8 (kit v2): the gameplay pieces built from the Kenney packs.
    /// G7 Traps &amp; Tools: timed spikes, saw, conveyor, ladder, breakable crates, chest + key.
    /// G8 Blaster &amp; Bricks: blaster, targets, shooting gallery, brick building, floor button + sliding door.
    /// Same layout as G1–G6: one station per piece beside the orange walkway, each with its sign.
    /// </summary>
    public static partial class DKSceneBuilder
    {
        // ---------------------------------------------------------------- G7 Traps & Tools

        private static void G7()
        {
            DKAssetFactory.Kit k = DKAssetFactory.Get();
            const int stations = 6;
            const string scene = "G7_TrapsTools";
            Ctx c = Room(scene, k.gallery[6], "Room 7 · Traps & Tools",
                "Traps with a rhythm, things that move you, things that break and open.\n" +
                "Add them from GameObject > Design Kit > Traps & Tools.", stations);
            Transform demos = Group("Stations", c.level);

            // 1 · Timed spike traps (a wave)
            float x = Station(c, 1, "L1.3 · L2.2", "Spike Trap (timed)",
                "Does: spikes go up and down on a rhythm: safe → warning (they peek and tick) → danger.\n" +
                "Three traps with Start Delay 0 / 0.4 / 0.8 s make a wave. Cross when they are down.\n" +
                "Add: Traps & Tools > Spike Trap. Tune: Trap Timing Data ('TrapTiming_Default'), damage in Hazard Data.");
            Transform s1 = Group("1 · Spike traps", demos);
            for (int i = 0; i < 3; i++)
            {
                GameObject trap = Place("DK Spike Trap (timed)", s1, new Vector3(x - 2f + i * 2f, 0f, 2f));
                trap.name = "Spike Trap (delay " + (i * 0.4f).ToString("0.0") + " s)";
                trap.GetComponent<DKTimedTrap>().startDelay = i * 0.4f;
            }

            Coins(c, s1, new Vector3(x - 2f, 0f, 5f), new Vector3(2f, 0f, 0f), 3);

            // 2 · Saw
            x = Station(c, 2, "L1.3", "Saw (moving hazard)",
                "Does: a spinning blade that slides back and forth (Hazard + Mover + Spin).\n" +
                "Time your run past it to reach the coins.\nAdd: Traps & Tools > Saw. Tune: Hazard Data ('Hazard_Saw'), Mover Data (speed, wait).");
            Transform s2 = Group("2 · Saw", demos);
            GameObject saw = Place("DK Saw", s2, new Vector3(x - 3f, 0f, 3f));
            saw.GetComponent<DKMover>().points = new List<Vector3> { Vector3.zero, new Vector3(6f, 0f, 0f) };
            Coins(c, s2, new Vector3(x - 2f, 0f, 5.5f), new Vector3(2f, 0f, 0f), 3);

            // 3 · Conveyor
            x = Station(c, 3, "L1.3", "Conveyor Belt",
                "Does: carries the player and boxes along its arrows. Walking against it is slow.\n" +
                "Ride it to the island. Push the crate on and watch it travel.\nAdd: Traps & Tools > Conveyor Belt. Tune: Conveyor Data (speed, boxes).", false);
            Transform s3 = Group("3 · Conveyor", demos);
            Block(s3, "Start ledge", new Vector3(x - 1f, 0f, 0.5f), new Vector3(6f, 1f, 3f), k.ground);
            Place("DK Conveyor Belt", s3, new Vector3(x, -0.45f, 4.25f)).name = "Conveyor (forward = toward the island)";
            Block(s3, "Belt support", new Vector3(x, -0.46f, 4.25f), new Vector3(1.5f, 4f, 4.5f), k.wall);
            Block(s3, "Island", new Vector3(x, 0f, 8f), new Vector3(4f, 1f, 3f), k.ground);
            Coins(c, s3, new Vector3(x - 1f, 0f, 8f), new Vector3(1f, 0f, 0f), 3);
            Place("DK Push Box", s3, new Vector3(x - 3f, 0.5f, 1f)).name = "Push Box";

            // 4 · Ladder
            x = Station(c, 4, "L1.3", "Ladder",
                "Does: walk into it and push toward it to climb; push away to go down; Jump lets go.\n" +
                "At the top you step onto the ledge.\nAdd: Traps & Tools > Ladder (its blue arrow points away from the wall). Tune: Player Data > Climb Speed.");
            Transform s4 = Group("4 · Ladder", demos);
            Block(s4, "Tower 4 m", new Vector3(x + 1f, 4f, 4.5f), new Vector3(4f, 4f, 3f), k.path);
            GameObject ladder = Place("DK Ladder", s4, new Vector3(x + 1f, 0f, 2.95f), 180f);
            ladder.name = "Ladder";
            Coins(c, s4, new Vector3(x, 4f, 4.5f), new Vector3(1f, 0f, 0f), 3);

            // 5 · Breakable crates
            x = Station(c, 5, "L1.1 · L2.3", "Crate (breakable)",
                "Does: jump on it (or shoot it with a blaster) to break it. Coins pop out.\n" +
                "Breaking it is a sensor firing: 'Then do…' can run any action.\nAdd: Traps & Tools > Crate. Tune: Hits To Break, Reward, Feedback.");
            Transform s5 = Group("5 · Crates", demos);
            for (int i = 0; i < 3; i++)
            {
                Place("DK Crate (breakable)", s5, new Vector3(x - 2.5f + i * 2.5f, 0f, 3f)).name = "Crate " + (i + 1);
            }

            // 6 · Chest + key
            x = Station(c, 6, "L3.3 · L2.4", "Chest + Key",
                "Does: press E to open. 'Only works when' needs 'G7_Keys' ≥ 1, so find the key first.\n" +
                "Opening uses up the key (Use Up Key) and coins pop out.\nAdd: Traps & Tools > Chest, Collectibles > Key.");
            Transform s6 = Group("6 · Chest + Key", demos);
            DKVariable keys = DKAssetFactory.Variable(scene, "G7_Keys", "Keys carried in Room 7. The chest uses one up.");
            DKScreens screens = c.game.GetComponentInChildren<DKScreens>();
            if (screens != null)
            {
                screens.itemCounter = keys;
                screens.itemLabel = "Keys";
            }

            GameObject key = Place("DK Key", s6, new Vector3(x - 3f, 0f, 5f));
            key.GetComponent<DKCollectible>().counter = keys;
            GameObject chest = Place("DK Chest", s6, new Vector3(x + 1.5f, 0f, 3f), 180f);
            DKChest ch = chest.GetComponent<DKChest>();
            ch.requires.conditions.Add(AtLeast(keys, 1));
            ch.useUpKey = keys;

            Exit(c, stations, "Does: ends the level and opens the Result screen.\nNext takes you back to the start room.");
        }

        // ---------------------------------------------------------------- G8 Blaster & Bricks

        private static void G8()
        {
            DKAssetFactory.Kit k = DKAssetFactory.Get();
            const int stations = 5;
            const string scene = "G8_BlastBuild";
            Ctx c = Room(scene, k.gallery[7], "Room 8 · Blaster, Bricks & Buttons",
                "New verbs: shoot and build. Grab the blaster first, then try every station.\n" +
                "Add them from GameObject > Design Kit > Gameplay and Puzzle.", stations);
            Transform demos = Group("Stations", c.level);

            // 1 · Blaster
            float x = Station(c, 1, "L1.2", "Blaster (pick-up)",
                "Does: walk into it to pick it up. Fire: left mouse, F, or the gamepad right trigger.\n" +
                "Darts hit Targets, break crates and defeat enemies. Aim help turns darts toward close targets.\n" +
                "Add: Gameplay > Blaster. Tune: Blaster Data ('Blaster_Foam'): rate, speed, range, aim help, ammo.");
            Place("DK Blaster", Group("1 · Blaster", demos), new Vector3(x, 0f, 2f)).name = "Blaster (walk into it)";

            // 2 · Targets → counter → sliding door
            x = Station(c, 2, "L3.3", "Target → Counter → Sliding Door",
                "Target (sensor): when hit, Add 1 to 'G8_Targets'.\nSliding Door (reactor) opens WHEN 'G8_Targets' ≥ 3.\n" +
                "Add: Gameplay > Target, Puzzle · Reactors > Sliding Door.");
            Transform s2 = Group("2 · Targets → door", demos);
            DKVariable hits = DKAssetFactory.Variable(scene, "G8_Targets", "Targets hit in Room 8. The door opens at 3.");
            for (int i = 0; i < 3; i++)
            {
                GameObject t = Place("DK Target", s2, new Vector3(x - 4f + i * 1.8f, 0f, 5.5f));
                t.name = "Target " + (i + 1);
                DKTarget tg = t.GetComponent<DKTarget>();
                tg.onlyOnce = true;
                tg.onActivate.actions.Add(new DKAction { type = DKActionType.VariableAdd, variable = hits, amount = 1 });
            }

            SlideAlcove(c, s2, x + 3.5f, 2.5f, AtLeast(hits, 3));

            // 3 · Shooting gallery: targets that pop back up, a crate and an enemy
            x = Station(c, 3, "L1.2 · L2.3", "Shooting gallery",
                "Targets with Reset After = 2 s pop back up. Shoot the crate open. Darts defeat the enemy too\n" +
                "(Blaster Data > Defeats Enemies). Same verb, new targets: that is how one mechanic stays fun.");
            Transform s3 = Group("3 · Shooting gallery", demos);
            for (int i = 0; i < 2; i++)
            {
                GameObject t = Place("DK Target", s3, new Vector3(x - 3f + i * 2f, 0f, 6f));
                t.name = "Gallery target " + (i + 1);
                t.GetComponent<DKTarget>().resetAfter = 2f;
            }

            Place("DK Crate (breakable)", s3, new Vector3(x + 2f, 0f, 5.5f)).name = "Crate (shoot it)";
            Place("DK Enemy", s3, new Vector3(x, 0f, 3f)).name = "Enemy (shoot or stomp)";

            // 4 · Brick building
            x = Station(c, 4, "L1.2 · L3.3", "Brick Pile + Build Grid",
                "Brick Pile: press E to take a brick. Build Grid: put it down over a yellow cell and it snaps and stacks.\n" +
                "Build stairs (1, 2, 3 bricks high) up to the ledge. At 6 bricks the grid's 'When complete' runs.\n" +
                "Add: Gameplay > Brick Pile / Build Grid. The count goes to the Variable 'G8_Bricks'.");
            Transform s4 = Group("4 · Bricks", demos);
            DKVariable bricks = DKAssetFactory.Variable(scene, "G8_Bricks", "Bricks placed on the build grid in Room 8.");
            Place("DK Brick Pile", s4, new Vector3(x - 3.5f, 0f, 1f)).name = "Brick Pile (press E)";
            GameObject grid = Place("DK Build Grid", s4, new Vector3(x - 1.5f, 0f, 3.5f));
            grid.name = "Build Grid (3 × 1)";
            DKBuildGrid g = grid.GetComponent<DKBuildGrid>();
            g.cells = new Vector2Int(3, 1);
            g.target = 6;
            g.counter = bricks;
            g.onComplete.actions.Add(new DKAction { type = DKActionType.ShowMessage, text = "Stairs built! 6 bricks: the grid's 'When complete' ran this message." });
            for (int i = 0; i < 3; i++)
            {
                // The prefab has 3 × 2 markers; hide the back row for this 3 × 1 grid.
                Transform marker = grid.transform.Find("Cell marker " + i + ",1");
                if (marker != null) marker.gameObject.SetActive(false);
            }

            Block(s4, "Ledge 2.1 m", new Vector3(x + 2.5f, 2.1f, 4f), new Vector3(3f, 2.1f, 4f), k.path);
            Coins(c, s4, new Vector3(x + 2f, 2.1f, 4f), new Vector3(0f, 0f, 1f), 2);

            // 5 · Floor button + sliding door
            x = Station(c, 5, "L3.3", "Floor Button + Sliding Door",
                "Floor Button (sensor, like a pressure plate): Turn 'G8_Button' ON while something stands on it.\n" +
                "Push the crate onto it to keep the door open.\nAdd: Puzzle · Sensors > Floor Button, Puzzle · Reactors > Sliding Door.");
            Transform s5 = Group("5 · Floor button", demos);
            DKSwitch button = Sw(scene, "G8_Button", "ON while something stands on the floor button.");
            GameObject fb = Place("DK Floor Button", s5, new Vector3(x - 2.5f, 0f, 1.5f));
            DKPressurePlate fp = fb.GetComponent<DKPressurePlate>();
            fp.onActivate.actions.Add(new DKAction { type = DKActionType.SwitchOn, switchAsset = button });
            fp.onExit.actions.Add(new DKAction { type = DKActionType.SwitchOff, switchAsset = button });
            Place("DK Push Box", s5, new Vector3(x - 4f, 0.5f, 4f)).name = "Push Box";
            SlideAlcove(c, s5, x + 3.5f, 2.5f, IsOn(button));

            Exit(c, stations, "Does: ends the level and opens the Result screen.\nNext takes you back to the start room.");
        }
    }
}
