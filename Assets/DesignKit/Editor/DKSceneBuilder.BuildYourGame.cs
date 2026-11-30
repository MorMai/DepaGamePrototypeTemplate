using UnityEngine;

namespace DepaGame.DesignKit.Editor
{
    /// <summary>
    /// Room 9 · Build Your Game: the course assignment as a walk-through.
    /// Each station is one step from the one-page concept to the zipped build the learner hands in
    /// (Design Kit ▸ Prepare My Game for Submission…). The last pad is an empty practice area.
    /// Same layout as the gallery rooms: one station per step beside the orange walkway.
    /// </summary>
    public static partial class DKSceneBuilder
    {
        public const string BuildYourGameScene = "99_BuildYourGame";

        private static void BuildYourGame()
        {
            DKAssetFactory.Kit k = DKAssetFactory.Get();
            const int stations = 9;
            const string scene = BuildYourGameScene;
            Ctx c = Room(scene, k.levelBuild, "Room 9 · Build Your Game",
                "Your assignment, one step per station: plan it, build it, test it, hand it in.\n" +
                "The full guide is docs/BUILD_YOUR_GAME.md. The last pad is yours to practise on.", stations);
            Transform demos = Group("Stations", c.level);

            // 1 · One-page concept
            float x = Station(c, 1, "L1.1", "Plan it on one page",
                "Before Unity, write your One-Page Concept: title, target player, goal and core loop\n" +
                "(Action → Feedback → Reward → Progression). Your title screen shows it.\n" +
                "Open yours: Design Kit > Select My Game Concept. The sign on this pad is the example.");
            DKGameConcept concept = k.concept;
            Sign(c, new Vector3(x + 1f, k_SignY, 3f), "Example One-Page Concept", concept.title,
                concept.genre + " · for " + concept.targetPlayer + "\nGoal: " + concept.goal + "\nCore loop: " + concept.CoreLoopText, 5f);

            // 2 · Level sketch as beats
            x = Station(c, 2, "L1.2 · L3.1", "Sketch each level",
                "Draw every level as Start → Teach → Test → Twist → Goal, with one new idea per level.\n" +
                "The five steps on this pad are that sketch. In your scene, add Level Beat markers\n" +
                "(GameObject > Design Kit > Level Beat): they draw the sketch in the Scene view.");
            Transform s2 = Group("2 · Beats (Start → Goal)", demos);
            Material[] beatMats = { k.ground, k.path, k.interactive, k.danger, k.goal };
            DKBeat[] beats = { DKBeat.Start, DKBeat.Teach, DKBeat.Test, DKBeat.Twist, DKBeat.Goal };
            for (int i = 0; i < 5; i++)
            {
                Vector3 top = new Vector3(x - 4f + i * 2f, 0.3f + i * 0.45f, 3.5f);
                Block(s2, "Step " + (i + 1) + " · " + beats[i], top, new Vector3(1.8f, top.y + 0.2f, 3f), beatMats[i]);
                Beat(c, top, beats[i], i + 1, beats[i] + " (example sketch)");
            }

            Coins(c, s2, new Vector3(x + 4f, 2.1f, 3.5f), Vector3.zero, 1);

            // 3 · First level
            x = Station(c, 3, "L3.1", "Make your first level",
                "Design Kit > New Level for My Game… → type a name → Create level.\n" +
                "You get a playable scene in Assets/MyGame/Scenes (player, camera, HUD, start, goal) and your own\n" +
                "title screen, MyGame_Title. Press Play and reach the flag before you change anything.");
            Transform s3 = Group("3 · A blank level", demos);
            Place("DK Checkpoint", s3, new Vector3(x - 3f, 0f, 3f), 90f).name = "Start (checkpoint)";
            Coins(c, s3, new Vector3(x - 1f, 0f, 3f), new Vector3(1.5f, 0f, 0f), 3);

            // 4 · Blockout: teach, then test
            x = Station(c, 4, "L3.1 · L3.2", "Block it out, then add pieces",
                "Shape the jumps with plain cubes first; add pieces from GameObject > Design Kit after.\n" +
                "Here is a Teach → Test pair: a short, safe gap first, then a longer gap that lands next to spikes.\n" +
                "The checkpoint before it is forgiveness (L2.2).", false);
            Transform s4 = Group("4 · Teach → Test", demos);
            Block(s4, "Ledge (joins the walkway)", new Vector3(x, 0f, 0f), new Vector3(3f, 1f, 3f), k.ground);
            Block(s4, "Teach: after a 1 m gap", new Vector3(x, 0f, 3.5f), new Vector3(3f, 1f, 2f), k.path);
            Block(s4, "Test: after a 1.5 m gap, spikes", new Vector3(x, 0f, 7.25f), new Vector3(3f, 1f, 2.5f), k.path);
            Place("DK Spikes", s4, new Vector3(x + 0.8f, 0f, 7.25f)).name = "Spikes (test)";
            Coins(c, s4, new Vector3(x - 0.8f, 0f, 7.8f), Vector3.zero, 1);

            // 5 · Puzzle wiring
            x = Station(c, 5, "L3.3", "Wire one puzzle",
                "Sensor → Switch → Reactor. The lever (sensor) toggles the Switch 'B9_Door';\n" +
                "the door (reactor) is open while it is ON. Make your own Switch in Assets/MyGame/Data:\n" +
                "Project > Create > Design Kit > Switch. Design Kit > Show Wiring Lines checks the links.");
            Transform s5 = Group("5 · Lever → Door", demos);
            DKSwitch door = Sw(scene, "B9_Door", "Toggled by the lever in station 5: the door is open while ON.");
            GameObject lever = Place("DK Lever", s5, new Vector3(x - 3f, 0f, 1f), 90f);
            DKInteractable li = lever.GetComponent<DKInteractable>();
            li.onActivate.actions.Add(new DKAction { type = DKActionType.SwitchToggle, switchAsset = door });
            li.mirrorSwitch = door;
            Alcove(c, s5, x, 3.5f, IsOn(door));

            // 6 · Tune in data
            x = Station(c, 6, "L3.4", "Tune numbers in your own data",
                "Same prefab, different data: the left pad uses 'BouncePad_Default' (6 m), the right pad 'BouncePad_High' (10 m).\n" +
                "For your game: select a data asset, press Ctrl+D, move the copy to Assets/MyGame/Data,\n" +
                "then drag the copy into the Data field. The kit's own assets stay as they are.");
            Transform s6 = Group("6 · Same pad, two data assets", demos);
            GameObject low = Place("DK Bounce Pad", s6, new Vector3(x - 2f, 0f, 3f));
            low.name = "Bounce Pad · BouncePad_Default";
            DKBouncePad lowPad = low.GetComponent<DKBouncePad>();
            if (lowPad != null) lowPad.data = k.bounce;
            GameObject high = Place("DK Bounce Pad", s6, new Vector3(x + 2f, 0f, 3f));
            high.name = "Bounce Pad · BouncePad_High";
            DKBouncePad highPad = high.GetComponent<DKBouncePad>();
            if (highPad != null) highPad.data = k.bounceHigh;
            Coins(c, s6, new Vector3(x + 2f, 8f, 3f), Vector3.zero, 1);

            // 7 · Playtest
            x = Station(c, 7, "L2 · L5", "Playtest and fix",
                "Watch a friend play. Don't explain; write down where they stop or die.\n" +
                "Mark each spot with a Level Beat set to Pain Point, fix it, then test again.\n" +
                "Check: goal reachable? hazards easy to see? checkpoint before hard parts? feedback on coins and hits?");
            Transform s7 = Group("7 · Pain point", demos);
            Beat(c, new Vector3(x, 0f, 3f), DKBeat.Test, 1, "Playtest note", DKJourneyStage.None, true,
                "Tester walked past the lever: add a signifier");
            Place("DK Push Box", s7, new Vector3(x + 2f, 0.5f, 3f)).name = "Push Box (try it)";

            // 8 · Build and hand in
            x = Station(c, 8, "Assignment", "Build it and hand it in",
                "Design Kit > Prepare My Game for Submission… checks your game, puts MyGame_Title first in the\n" +
                "build list, builds the game and zips it into the Builds folder with a SUBMISSION.txt.\n" +
                "Hand in that .zip. Open the chest: that's the feeling of shipping.");
            Transform s8 = Group("8 · Ship it", demos);
            GameObject chest = Place("DK Chest", s8, new Vector3(x + 1f, 0f, 3f), 180f);
            chest.name = "Chest (you shipped it)";

            // 9 · Practice area
            x = Station(c, 9, "Practice", "Practice area",
                "An empty pad for trying pieces. Stop Play, add anything from GameObject > Design Kit here,\n" +
                "press Play and break it freely. Build Everything resets this room, so build your real game\n" +
                "in Assets/MyGame (Design Kit > New Level for My Game…).");
            Beat(c, new Vector3(x, 0f, 3f), DKBeat.Teach, 1, "Your practice pad");

            Exit(c, stations, "Does: ends the level and opens the Result screen.\nThat's the tour. Now make your own game!");
        }
    }
}
