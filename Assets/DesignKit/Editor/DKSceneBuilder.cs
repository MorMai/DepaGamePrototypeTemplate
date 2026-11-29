using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DepaGame.DesignKit.Editor
{
    /// <summary>
    /// Design Kit ▸ Build Everything: creates data assets, prefabs, animators and the learner scenes:
    ///   00_Title (Title → Main Menu → Settings)        L2.4
    ///   00_StartHere (hub: one door per lesson)
    ///   L1_GameDesign  Start/Challenge/Reward/Goal · Teach/Test/Twist · core loop · mechanics vs rules
    ///   L2_UXUI        feedback (+/−), signifiers, forgiveness, HUD & screens, item slot
    ///   L3_Unity       blockout, components & colliders, 3 switch puzzles, data assets
    ///   L4_Animation   5-state Animator, Animator Reactor drawbridge, asset scale check
    ///   L5_Learning    learning chain challenges, stealth assessment, badges, teacher view
    ///   99_Sandbox     empty level for the learner's own design
    /// The path runs along +X (the camera looks that way). Every level is grouped under
    /// "--- SETUP ---", "--- LEVEL ---" and "--- GUIDE ---" (L3.1: group objects under empty parents).
    /// </summary>
    public static class DKSceneBuilder
    {
        public static readonly string[] SceneOrder =
        {
            "00_Title", "00_StartHere", "L1_GameDesign", "L2_UXUI", "L3_Unity", "L4_Animation", "L5_Learning", "99_Sandbox"
        };

        private class Ctx
        {
            public DKAssetFactory.Kit k;
            public Transform setup, level, guide;
            public DKGame game;
            public DKPlayerController player;
            public string sceneName;
        }

        // ---------------------------------------------------------------- menu

        [MenuItem("Design Kit/Build Everything (data, prefabs, scenes)", false, 1)]
        public static void BuildEverything()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            try
            {
                EditorUtility.DisplayProgressBar("Design Kit", "Creating data assets…", 0.05f);
                DKAssetFactory.Get();
                EditorUtility.DisplayProgressBar("Design Kit", "Building animators…", 0.15f);
                DKAnimatorFactory.PlayerController();
                DKAnimatorFactory.DrawbridgeController();
                EditorUtility.DisplayProgressBar("Design Kit", "Building prefabs…", 0.25f);
                DKPrefabFactory.BuildAll();

                for (int i = 0; i < SceneOrder.Length; i++)
                {
                    EditorUtility.DisplayProgressBar("Design Kit", "Building scene " + SceneOrder[i] + "…", 0.3f + 0.65f * i / SceneOrder.Length);
                    BuildScene(SceneOrder[i]);
                }

                SetBuildScenes();
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }

            EditorSceneManager.OpenScene(ScenePath("00_Title"));
            EditorUtility.DisplayDialog("Design Kit",
                "Done! Scenes are in Assets/Scenes and in the build list.\n\nPress Play in 00_Title (or open 00_StartHere).\n\n" +
                "Tip: Design Kit > Show Wiring Lines draws sensor → switch → reactor links in the Scene view.", "OK");
        }

        [MenuItem("Design Kit/Rebuild Current Learner Scene", false, 2)]
        public static void RebuildCurrent()
        {
            string name = SceneManager.GetActiveScene().name;
            if (System.Array.IndexOf(SceneOrder, name) < 0)
            {
                EditorUtility.DisplayDialog("Design Kit", "The open scene is not one of the learner scenes.", "OK");
                return;
            }

            if (!EditorUtility.DisplayDialog("Design Kit", "Rebuild '" + name + "' from scratch? Changes you made in this scene are lost " +
                                                           "(data assets and prefabs are kept).", "Rebuild", "Cancel")) return;
            DKAssetFactory.Get();
            DKPrefabFactory.BuildAll();
            BuildScene(name);
        }

        public static string ScenePath(string name)
        {
            return DKAssetFactory.SceneRoot + "/" + name + ".unity";
        }

        private static void SetBuildScenes()
        {
            List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>();
            for (int i = 0; i < SceneOrder.Length; i++)
            {
                scenes.Add(new EditorBuildSettingsScene(ScenePath(SceneOrder[i]), true));
            }

            // Keep the learner's own scenes (Assets/MyGame) in the list after the kit scenes.
            EditorBuildSettingsScene[] old = EditorBuildSettings.scenes;
            for (int i = 0; old != null && i < old.Length; i++)
            {
                if (old[i] == null || string.IsNullOrEmpty(old[i].path) || !System.IO.File.Exists(old[i].path)) continue;
                bool isKit = false;
                for (int j = 0; j < SceneOrder.Length; j++) isKit |= old[i].path == ScenePath(SceneOrder[j]);
                if (!isKit) scenes.Add(old[i]);
            }

            EditorBuildSettings.scenes = scenes.ToArray();
        }

        // ---------------------------------------------------------------- the learner's own game (course outcome)

        /// <summary>Where the learner's own game lives. Build Everything never touches this folder.</summary>
        public const string MyGameRoot = "Assets/MyGame";

        /// <summary>The last level of the learner's game in the build list, or null if they have none yet.</summary>
        public static string LastMyGameScene()
        {
            string last = null;
            EditorBuildSettingsScene[] list = EditorBuildSettings.scenes;
            for (int i = 0; list != null && i < list.Length; i++)
            {
                if (list[i] != null && !string.IsNullOrEmpty(list[i].path) && list[i].path.StartsWith(MyGameRoot + "/Scenes/") &&
                    System.IO.File.Exists(list[i].path))
                {
                    last = System.IO.Path.GetFileNameWithoutExtension(list[i].path);
                }
            }

            return last;
        }

        /// <summary>
        /// Course outcome: learners build their own game with this kit. Makes a ready-to-play level
        /// (start, goal, player, camera, HUD, screens) in Assets/MyGame with its own Level Data asset,
        /// links it after the previous MyGame level and adds it to the build list. Returns the scene path, or null.
        /// </summary>
        public static string CreateMyGameLevel(string levelName)
        {
            string safe = SafeFileName(levelName);
            if (string.IsNullOrEmpty(safe))
            {
                EditorUtility.DisplayDialog("Design Kit", "Give the level a name first.", "OK");
                return null;
            }

            string scenePath = MyGameRoot + "/Scenes/" + safe + ".unity";
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath) != null)
            {
                EditorUtility.DisplayDialog("Design Kit", "'" + scenePath + "' already exists. Pick another name.", "OK");
                return null;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return null;

            DKAssetFactory.Kit k = DKAssetFactory.Get();
            if (DKPrefabFactory.Load("DK Player") == null) DKPrefabFactory.BuildAll();
            DKAssetFactory.EnsureFolder(MyGameRoot + "/Scenes");
            DKAssetFactory.EnsureFolder(MyGameRoot + "/Data");

            // L3.4: the level's numbers live in its own Level Data asset, next to the scene.
            DKLevelData data = DKAssetFactory.GetOrCreate<DKLevelData>(MyGameRoot + "/Data/" + safe + "_LevelData.asset", d =>
            {
                d.levelName = levelName.Trim();
                d.objective = "Reach the flag";
            });

            // Chain levels: reaching the flag in the previous level loads this one (Result screen > Next).
            string previous = LastMyGameScene();
            if (previous != null)
            {
                DKLevelData prevData = AssetDatabase.LoadAssetAtPath<DKLevelData>(MyGameRoot + "/Data/" + previous + "_LevelData.asset");
                if (prevData != null && string.IsNullOrEmpty(prevData.nextScene))
                {
                    prevData.nextScene = safe;
                    EditorUtility.SetDirty(prevData);
                    AssetDatabase.SaveAssets();
                }
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Ctx c = Level(safe, data, new Vector3(-6f, 0f, 0f));
            Transform ground = Group("Platforms (blockout: build your level here)", c.level);
            Block(ground, "Start area", new Vector3(-1f, 0f, 0f), new Vector3(14f, 1f, 8f), k.ground);
            Block(ground, "Goal area", new Vector3(34f, 0f, 0f), new Vector3(8f, 1f, 8f), k.ground);
            Goal(c, new Vector3(36f, 0f, 0f), 0);
            Sign(c, new Vector3(0f, 1.8f, 4.6f), "My game · " + levelName.Trim(), "Build your level here",
                "1. Fill in your Game Concept (Design Kit > Select Game Concept).\n" +
                "2. Blockout with cubes, add pieces: GameObject > Design Kit.\n" +
                "3. Tune numbers in data assets (Assets/MyGame/Data).\n" +
                "4. Play, watch a friend play, fix. Delete this sign when done.\nFull steps: docs/BUILD_YOUR_GAME.md", 5.5f);
            Beat(c, new Vector3(-2f, 0f, -2.5f), DKBeat.Start, 1, "Start: safe area", DKJourneyStage.Start);
            Beat(c, new Vector3(36f, 0f, -2.5f), DKBeat.Goal, 9, "Goal", DKJourneyStage.Finish);
            EditorSceneManager.SaveScene(scene, scenePath);

            List<EditorBuildSettingsScene> build = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            build.Add(new EditorBuildSettingsScene(scenePath, true));
            EditorBuildSettings.scenes = build.ToArray();

            Selection.activeObject = data;
            EditorUtility.DisplayDialog("Design Kit",
                "Created " + scenePath + " and its Level Data (selected).\n\n" +
                (previous != null ? "Reaching the flag in '" + previous + "' now loads '" + safe + "'.\n\n" : "") +
                "Press Play to test it. Next steps: docs/BUILD_YOUR_GAME.md", "OK");
            return scenePath;
        }

        private static string SafeFileName(string name)
        {
            if (name == null) return null;
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            foreach (char ch in name.Trim())
            {
                if (char.IsLetterOrDigit(ch) || ch == '_' || ch == '-') sb.Append(ch);
                else if (ch == ' ') sb.Append('_');
            }

            return sb.ToString();
        }

        private static void BuildScene(string name)
        {
            DKAssetFactory.EnsureFolder(DKAssetFactory.SceneRoot);
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            switch (name)
            {
                case "00_Title": Title(); break;
                case "00_StartHere": Hub(); break;
                case "L1_GameDesign": L1(); break;
                case "L2_UXUI": L2(); break;
                case "L3_Unity": L3(); break;
                case "L4_Animation": L4(); break;
                case "L5_Learning": L5(); break;
                case "99_Sandbox": Sandbox(); break;
            }

            EditorSceneManager.SaveScene(scene, ScenePath(name));
        }

        // ---------------------------------------------------------------- shared setup

        private static Transform Group(string name, Transform parent = null)
        {
            GameObject go = new GameObject(name);
            if (parent != null) go.transform.SetParent(parent, false);
            return go.transform;
        }

        private static GameObject Place(string prefab, Transform parent, Vector3 position, float yaw = 0f)
        {
            GameObject asset = DKPrefabFactory.Load(prefab);
            if (asset == null)
            {
                Debug.LogError("[Design Kit] Missing prefab " + prefab);
                return new GameObject(prefab + " (missing)");
            }

            GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(asset);
            go.transform.SetParent(parent, false);
            go.transform.position = position;
            go.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            return go;
        }

        private static GameObject PlaceKit(string kitPrefab, Transform parent, Vector3 position, float scale = 1f)
        {
            GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(DKAssetFactory.KitPrefabs + kitPrefab + ".prefab");
            if (asset == null) return null;
            GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(asset);
            go.transform.SetParent(parent, false);
            go.transform.position = position;
            go.transform.localScale = Vector3.one * scale;
            return go;
        }

        /// <summary>Blockout box whose TOP is at topCenter (L3.1: build with simple cubes first).</summary>
        private static GameObject Block(Transform parent, string name, Vector3 topCenter, Vector3 size, Material mat)
        {
            GameObject go = DKPrefabFactory.Cube(name, parent, Vector3.zero, size, mat);
            go.transform.position = topCenter - new Vector3(0f, size.y * 0.5f, 0f);
            go.isStatic = true;
            return go;
        }

        private static Ctx Level(string sceneName, DKLevelData levelData, Vector3 start)
        {
            Ctx c = new Ctx { k = DKAssetFactory.Get(), sceneName = sceneName };
            c.setup = Group("--- SETUP ---");
            c.level = Group("--- LEVEL ---");
            c.guide = Group("--- GUIDE (signposts & level sketch) ---");

            // Light & sky (L1.3 mood: warm light = safe and inviting).
            GameObject sun = new GameObject("Directional Light");
            sun.transform.SetParent(c.setup, false);
            sun.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            Light light = sun.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.96f, 0.88f);
            light.intensity = 1.1f;
            light.shadows = LightShadows.Soft;
            RenderSettings.sun = light;
            Material sky = AssetDatabase.LoadAssetAtPath<Material>(DKAssetFactory.KitSkybox);
            if (sky != null) RenderSettings.skybox = sky;
            // Trilight ambient needs no light baking, so generated scenes are never dark.
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.9f, 0.93f, 1f);
            RenderSettings.ambientEquatorColor = new Color(0.62f, 0.66f, 0.75f);
            RenderSettings.ambientGroundColor = new Color(0.38f, 0.35f, 0.32f);

            // Camera: the kit's orbit rig + a Main Camera it drives.
            GameObject cam = new GameObject("Main Camera");
            cam.transform.SetParent(c.setup, false);
            cam.tag = "MainCamera";
            Camera camera = cam.AddComponent<Camera>();
            camera.clearFlags = sky != null ? CameraClearFlags.Skybox : CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.86f, 0.88f, 0.91f);
            cam.AddComponent<AudioListener>();
            cam.AddComponent<DKCameraShake>();
            cam.transform.position = start + new Vector3(-6f, 4f, 0f);
            cam.transform.rotation = Quaternion.Euler(25f, 90f, 0f);

            // Game manager + screens (L2.4).
            GameObject gm = Place("DK Game Manager", c.setup, Vector3.zero);
            c.game = gm.GetComponent<DKGame>();
            c.game.level = levelData;
            c.game.feel = c.k.feel;

            // Player at the start point (L1.3 Start: a safe area).
            GameObject start0 = Place("DK Start Point", c.level, start, 90f);
            start0.name = "Start Point";
            GameObject player = Place("DK Player", c.setup, start, 90f);
            player.name = "Player";
            c.player = player.GetComponent<DKPlayerController>();
            c.game.player = c.player;

            GameObject rig = PlaceKit("Camera", c.setup, start);
            if (rig != null)
            {
                rig.name = "Camera Rig (kit orbit camera)";
                Component view = rig.GetComponent("View");
                if (view != null)
                {
                    SerializedObject so = new SerializedObject(view);
                    SerializedProperty target = so.FindProperty("m_Target");
                    if (target != null)
                    {
                        target.objectReferenceValue = player.transform;
                        so.ApplyModifiedPropertiesWithoutUndo();
                    }
                }
            }

            DKUIFactory.EnsureEventSystem();
            GameObject es = GameObject.Find("EventSystem");
            if (es != null) es.transform.SetParent(c.setup, false);

            GameObject kill = Place("DK Kill Zone", c.level, new Vector3(0f, -14f, 0f));
            kill.name = "Kill Zone (falling = back to checkpoint)";
            return c;
        }

        private static DKSignpost Sign(Ctx c, Vector3 pos, string header, string title, string body, float width = 4.5f, float showDistance = 0f)
        {
            GameObject go = Place("DK Signpost", c.guide, pos, 90f);
            go.name = "Sign · " + title;
            DKSignpost s = go.GetComponent<DKSignpost>();
            s.header = header;
            s.title = title;
            s.body = body;
            s.width = width;
            s.showDistance = showDistance;
            s.Refresh();
            return s;
        }

        private static void Beat(Ctx c, Vector3 pos, DKBeat beat, int order, string note, DKJourneyStage journey = DKJourneyStage.None,
            bool pain = false, string painNote = "")
        {
            GameObject go = Place("DK Level Beat", c.guide, pos);
            go.name = "Beat " + order + " · " + beat;
            DKLevelBeat b = go.GetComponent<DKLevelBeat>();
            b.beat = beat;
            b.order = order;
            b.note = note;
            b.journeyStage = journey;
            b.painPoint = pain;
            b.painPointNote = painNote;
        }

        private static void Coins(Ctx c, Transform parent, Vector3 from, Vector3 step, int count)
        {
            for (int i = 0; i < count; i++)
            {
                Place("DK Coin", parent, from + step * i).name = "Coin";
            }
        }

        private static DKGoal Goal(Ctx c, Vector3 pos, int lesson)
        {
            GameObject go = Place("DK Goal Flag", c.level, pos, 90f);
            go.name = "Goal";
            DKGoal goal = go.GetComponent<DKGoal>();
            if (lesson >= 1 && lesson <= 5)
            {
                // L5.2 Progression: remember that this lesson was cleared (shown as a star in the hub).
                goal.onReached.actions.Add(new DKAction { type = DKActionType.SwitchOn, switchAsset = c.k.cleared[lesson - 1] });
            }

            return goal;
        }

        private static DKSwitch Sw(string scene, string name, string note)
        {
            return DKAssetFactory.Switch(scene, name, note);
        }

        private static DKCondition IsOn(DKSwitch s)
        {
            return new DKCondition { type = DKConditionType.Switch, switchAsset = s, switchIsOn = true };
        }

        private static DKCondition AtLeast(DKVariable v, int value)
        {
            return new DKCondition { type = DKConditionType.Variable, variable = v, compare = DKCompare.GreaterOrEqual, value = value };
        }

        private static void Clouds(Ctx c, float length)
        {
            Transform deco = Group("Decoration (kit clouds)", c.level);
            for (float x = -10f; x < length; x += 18f)
            {
                PlaceKit("Cloud", deco, new Vector3(x, 9f + Mathf.Repeat(x, 5f), 14f), 1.5f);
                PlaceKit("Cloud", deco, new Vector3(x + 9f, 7f, -15f), 1.2f);
            }
        }

        // ---------------------------------------------------------------- 00_Title (L2.4)

        private static void Title()
        {
            DKAssetFactory.Kit k = DKAssetFactory.Get();
            GameObject cam = new GameObject("Main Camera");
            cam.tag = "MainCamera";
            Camera camera = cam.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = DKPalette.Navy;
            cam.AddComponent<AudioListener>();

            GameObject menu = new GameObject("Title & Main Menu");
            DKMainMenu m = menu.AddComponent<DKMainMenu>();
            m.concept = k.concept;
            m.playScene = "00_StartHere";
            m.BuildDefaultLayout();
            DKUIFactory.EnsureEventSystem();
        }

        // ---------------------------------------------------------------- 00_StartHere (hub)

        private static void Hub()
        {
            Ctx c = Level("00_StartHere", DKAssetFactory.Get().levelHub, new Vector3(-9f, 0f, 0f));
            Transform ground = Group("Ground (blockout)", c.level);
            Block(ground, "Hub Floor", new Vector3(6f, 0f, 0f), new Vector3(34f, 1f, 30f), c.k.ground);
            Block(ground, "Path to the doors", new Vector3(4.5f, 0.01f, 0f), new Vector3(25f, 1f, 3f), c.k.path);

            Sign(c, new Vector3(-2f, 1.6f, 5f), "Game Designer Course · Prototype", "Welcome!",
                "This is a playable 3D platformer built from small, reusable pieces.\nEach door teaches one lesson. Clear a lesson to light its star.\n" +
                "Course goal: build YOUR own game with these pieces (see the sign by the Sandbox door).");
            Sign(c, new Vector3(-2f, 1.6f, -5f), "Controls", "Move · Jump · Use",
                "WASD / left stick: move\nSpace / A: jump (twice for double jump)\nE / X: use levers\nEsc / Start: pause\nTab / Select: teacher view\nMouse / right stick: camera");

            // Live demo of the whole kit: Sensor → Switch → Reactor.
            Transform demo = Group("Demo · Sensor → Switch → Reactor", c.level);
            DKSwitch demoSwitch = Sw("00_StartHere", "Hub_DemoPlate", "ON while something stands on the demo plate.");
            GameObject plate = Place("DK Pressure Plate", demo, new Vector3(4f, 0f, 6f));
            DKPressurePlate p = plate.GetComponent<DKPressurePlate>();
            p.onActivate.actions.Add(new DKAction { type = DKActionType.SwitchOn, switchAsset = demoSwitch });
            p.onExit.actions.Add(new DKAction { type = DKActionType.SwitchOff, switchAsset = demoSwitch });
            GameObject door = Place("DK Door", demo, new Vector3(8f, 0f, 6f), 0f);
            door.GetComponent<DKMover>().when.conditions.Add(IsOn(demoSwitch));
            Sign(c, new Vector3(6f, 1.8f, 9.5f), "How the puzzle kit works", "Sensor → Switch → Reactor",
                "Stand on the plate (SENSOR). It turns the Switch asset 'Hub_DemoPlate' ON. The door (REACTOR) slides up while it is ON.\n" +
                "Turn on Design Kit > Show Wiring Lines to see the link.");

            // One door per lesson (+ sandbox). Stars show progression (L5.2).
            string[] scenes = { "L1_GameDesign", "L2_UXUI", "L3_Unity", "L4_Animation", "L5_Learning", "99_Sandbox" };
            string[] titles = { "L1 · Game Design", "L2 · UX/UI", "L3 · Unity", "L4 · 3D Animation", "L5 · Educational", "Sandbox" };
            string[] bodies =
            {
                "Concept, core loop, Teach-Test-Twist level", "Feedback, signifiers, HUD, screens", "Blockout, components, switch puzzles, data",
                "Animator states, parameters, asset scale", "Learning objectives, assessment, badges", "An empty level for your own design"
            };
            Transform doors = Group("Lesson Doors", c.level);
            for (int i = 0; i < scenes.Length; i++)
            {
                float z = 10f - i * 4f;
                Transform portal = Group("Door · " + titles[i], doors);
                portal.position = new Vector3(18f, 0f, z);
                Block(portal, "Post L", new Vector3(18f, 3f, z + 1.4f), new Vector3(0.5f, 3f, 0.4f), c.k.path);
                Block(portal, "Post R", new Vector3(18f, 3f, z - 1.4f), new Vector3(0.5f, 3f, 0.4f), c.k.path);
                Block(portal, "Top", new Vector3(18f, 3.4f, z), new Vector3(0.5f, 0.4f, 3.2f), c.k.path);
                GameObject zone = Place("DK Trigger Zone", portal, new Vector3(18f, 0f, z));
                zone.name = "Enter → load " + scenes[i];
                BoxCollider box = zone.GetComponent<BoxCollider>();
                if (box == null) box = zone.AddComponent<BoxCollider>();
                box.isTrigger = true;
                box.size = new Vector3(1f, 3f, 2.4f);
                box.center = new Vector3(0f, 1.5f, 0f);
                DKTriggerZone tz = zone.GetComponent<DKTriggerZone>();
                tz.onActivate.actions.Add(new DKAction { type = DKActionType.LoadScene, text = scenes[i] });
                Sign(c, new Vector3(16.6f, 4.6f, z), "Door " + (i + 1), titles[i], bodies[i], 3.2f);

                if (i < 5)
                {
                    GameObject star = new GameObject("Cleared Star (Show-Hide)");
                    star.transform.SetParent(portal, false);
                    star.transform.position = new Vector3(18f, 6.4f, z);
                    DKPrefabFactory.Shape(PrimitiveType.Sphere, "Star", star.transform, Vector3.zero, Vector3.one * 0.6f, c.k.goal, false);
                    DKShowHide sh = star.AddComponent<DKShowHide>();
                    sh.effect = DKShowHide.Effect.AppearWhenActive;
                    sh.when.conditions.Add(IsOn(c.k.cleared[i]));
                }
            }

            // Course outcome (L1–L5 → your game): tell the learner where the lessons lead.
            Sign(c, new Vector3(12.5f, 1.8f, -13f), "Course goal", "Build YOUR game with this kit",
                "Lessons 1–5 teach the pieces. Then make your own game:\n" +
                "Design Kit > New Level for My Game… creates a playable level in Assets/MyGame.\n" +
                "Practise first in the Sandbox door. Steps: docs/BUILD_YOUR_GAME.md", 5.5f);

            DKGameConcept concept = c.k.concept;
            Sign(c, new Vector3(8f, 1.8f, -9.5f), "Your One-Page Concept (L1.1)", concept.title,
                concept.genre + " · for " + concept.targetPlayer + "\nGoal: " + concept.goal + "\nCore loop: " + concept.CoreLoopText +
                "\nEdit it: Assets/DesignKit/Data/Concept.", 5.5f);
            Clouds(c, 30f);
        }

        // ---------------------------------------------------------------- L1 Game Design

        private static void L1()
        {
            DKAssetFactory.Kit k = DKAssetFactory.Get();
            Ctx c = Level("L1_GameDesign", k.levelL1, new Vector3(-6f, 0f, 0f));
            Transform ground = Group("Platforms", c.level);
            Transform hazards = Group("Hazards", c.level);
            Transform pickups = Group("Collectibles", c.level);
            Transform moving = Group("Moving & Falling", c.level);

            // START (safe, teaches controls)
            Block(ground, "A · Start area", new Vector3(-1f, 0f, 0f), new Vector3(14f, 1f, 8f), k.ground);
            Coins(c, pickups, new Vector3(2f, 0f, 0f), new Vector3(1.2f, 0f, 0f), 3);
            Beat(c, new Vector3(0f, 0f, -2.5f), DKBeat.Start, 1, "Safe area: learn to move", DKJourneyStage.Start);
            Sign(c, new Vector3(0f, 1.6f, 4.6f), "L1.1 · What makes a game", "6 Building Blocks",
                "Game · Player · Goal (the flag) · Rule (gravity, gaps) · Challenge (jumps, spikes) · Feedback (sounds, coins).\nRemove one and it becomes a toy.");
            Sign(c, new Vector3(4f, 1.6f, -4.6f), "L1.1 · Core loop", "Action → Feedback → Reward → Progression",
                "Jump across platforms → landing sound + dust → coin +1 → unlock the next area.");

            // TEACH: small, safe gap
            Block(ground, "B · Teach platform", new Vector3(10f, 0f, 0f), new Vector3(4f, 1f, 4f), k.path);
            Place("DK Coin", pickups, new Vector3(7f, 1.6f, 0f)).name = "Coin (over the gap)";
            Beat(c, new Vector3(7f, 0f, 0f), DKBeat.Teach, 2, "Small gap: introduce jump safely", DKJourneyStage.GamePlay);
            Sign(c, new Vector3(9f, 1.6f, 3.4f), "L1.3 · Level design", "Teach → Test → Twist",
                "Teach: a mechanic in a safe place.\nTest: use it again with real risk.\nTwist: combine it with something new.");

            // TEST: wider gap with danger below, spikes on the far platform
            Block(ground, "C · Test platform", new Vector3(18.25f, 0f, 0f), new Vector3(5.5f, 1f, 6f), k.ground);
            Block(ground, "Pit floor", new Vector3(13.75f, -4f, 0f), new Vector3(3.5f, 1f, 6f), k.danger);
            GameObject pool = Place("DK Danger Pool", hazards, new Vector3(13.75f, -4f, 0f));
            pool.transform.localScale = new Vector3(0.9f, 1f, 1.5f);
            Place("DK Spikes", hazards, new Vector3(19.5f, 0f, 2f));
            Beat(c, new Vector3(13.75f, 0f, -2.5f), DKBeat.Test, 3, "Same jump, real risk", DKJourneyStage.Challenge, true,
                "First fall sends you back: is the checkpoint close enough?");

            // REWARD + CHECKPOINT
            Place("DK Checkpoint", ground, new Vector3(17f, 0f, -1.5f), 90f).name = "Checkpoint";
            Coins(c, pickups, new Vector3(18f, 0f, -1f), new Vector3(1f, 0f, 0f), 3);
            Beat(c, new Vector3(17f, 0f, -3f), DKBeat.Reward, 4, "Coins + checkpoint", DKJourneyStage.Reward);

            // TWIST: moving platform, then falling platforms
            GameObject mover = Place("DK Moving Platform", moving, new Vector3(22.5f, 0f, 0f));
            mover.GetComponent<DKMover>().points = new List<Vector3> { Vector3.zero, new Vector3(5.5f, 0f, 0f) };
            Block(ground, "D · Island", new Vector3(31.25f, 0f, 0f), new Vector3(3.5f, 1f, 4f), k.ground);
            for (int i = 0; i < 3; i++)
            {
                Place("DK Falling Platform", moving, new Vector3(35f + i * 2.5f, 0f, 0f)).name = "Falling Platform " + (i + 1);
            }

            Beat(c, new Vector3(25f, 0f, -2.5f), DKBeat.Twist, 5, "Jump + moving + falling");

            // Mechanics vs rules: bounce pad to the upper ledge
            Block(ground, "E · Bounce area", new Vector3(44f, 0f, 0f), new Vector3(4f, 1f, 5f), k.ground);
            Place("DK Bounce Pad", ground, new Vector3(44.5f, 0f, 0f)).name = "Bounce Pad";
            Sign(c, new Vector3(43f, 1.6f, 4.4f), "L1.2 · Mechanics vs rules", "Same verb, different rules",
                "The jump is the same mechanic; the pad changes the rule (how high).\nNo limit = flying game · gravity = platformer · 1 jump per screen = puzzle.");
            Block(ground, "F · Upper ledge", new Vector3(51f, 4.5f, 0f), new Vector3(10f, 1f, 6f), k.path);
            Coins(c, pickups, new Vector3(47.5f, 4.5f, 1.5f), new Vector3(1f, 0f, 0f), 3);
            GameObject enemy = Place("DK Enemy (Slime)", hazards, new Vector3(51f, 4.5f, -1f));
            enemy.name = "Enemy";

            Goal(c, new Vector3(54.5f, 4.5f, 0f), 1);
            Beat(c, new Vector3(54f, 4.5f, -2.5f), DKBeat.Goal, 6, "Flag = finish", DKJourneyStage.Finish);
            Clouds(c, 60f);
        }

        // ---------------------------------------------------------------- L2 UX/UI

        private static void L2()
        {
            DKAssetFactory.Kit k = DKAssetFactory.Get();
            Ctx c = Level("L2_UXUI", k.levelL2, new Vector3(-6f, 0f, 0f));
            Transform ground = Group("Platforms", c.level);
            Transform stations = Group("Stations", c.level);

            DKVariable keys = DKAssetFactory.Variable("L2_UXUI", "L2_Keys", "Keys carried. The HUD item slot shows it only while > 0.");
            DKScreens screens = c.game.GetComponentInChildren<DKScreens>();
            if (screens != null)
            {
                screens.itemCounter = keys;
                screens.itemLabel = "Keys";
            }

            Block(ground, "A · Start", new Vector3(0f, 0f, 0f), new Vector3(16f, 1f, 8f), k.ground);
            Sign(c, new Vector3(-1f, 1.6f, 4.6f), "L2.1 · UX in games", "Good UX is invisible",
                "UX = how it feels to play. UI = what you see and touch.\nPlayers notice UX only when it fails.");
            Sign(c, new Vector3(-1f, 1.6f, -4.6f), "L2.2 · Usability", "Clarity · Consistency · Feedback · Forgiveness",
                "One clear next step (objective at the top). Same button, same action. Every input answers. Mistakes aren't fatal.");

            // Station 1: positive vs negative feedback
            Transform s1 = Group("Station 1 · Feedback", stations);
            Coins(c, s1, new Vector3(3f, 0f, 2.2f), new Vector3(1.2f, 0f, 0f), 4);
            Place("DK Spikes", s1, new Vector3(6f, 0f, -2.2f));
            Sign(c, new Vector3(4f, 1.8f, -5.2f), "L2.3 · Feedback design", "Positive vs Negative",
                "Coin: sparkle + '+1' + ding (positive).\nSpikes: red flash + low hit + short pause + rumble (negative).\n" +
                "Each is a Feedback Data asset in Data/Feedback: one row of the template.", 5f);

            // Station 2: forgiveness (checkpoint + falling platforms that come back)
            Block(ground, "B · Checkpoint", new Vector3(13f, 0f, 0f), new Vector3(6f, 1f, 6f), k.ground);
            Place("DK Checkpoint", ground, new Vector3(12f, 0f, 0f), 90f).name = "Checkpoint";
            Transform s2 = Group("Station 2 · Forgiveness", stations);
            for (int i = 0; i < 3; i++) Place("DK Falling Platform", s2, new Vector3(18.5f + i * 2.5f, 0f, 0f)).name = "Falling Platform " + (i + 1);
            Sign(c, new Vector3(15f, 1.8f, 3.6f), "L2.2 · Forgiveness", "Mistakes aren't fatal",
                "Checkpoint saves progress. Falling platforms come back. Coyote time and jump buffer make jumps fair (Player Data).");

            // Station 3: affordance & signifier
            Block(ground, "C · Signifier area", new Vector3(31f, 0f, 0f), new Vector3(10f, 1f, 6f), k.ground);
            Transform s3 = Group("Station 3 · Signifier", stations);
            DKSwitch gate = Sw("L2_UXUI", "L2_GateLever", "ON after the lever is pulled: opens the gate.");
            GameObject lever = Place("DK Lever", s3, new Vector3(29f, 0f, 2f), 90f);
            DKInteractable li = lever.GetComponent<DKInteractable>();
            li.onActivate.actions.Add(new DKAction { type = DKActionType.SwitchToggle, switchAsset = gate });
            li.mirrorSwitch = gate;
            DKPrefabFactory.Cube("Crate (no signifier: can I use it?)", s3, Vector3.zero, Vector3.one, k.box).transform.position = new Vector3(29f, 0.5f, -2f);
            GameObject door = Place("DK Door", s3, new Vector3(34f, 0f, 0f));
            door.transform.localScale = new Vector3(1f, 2f, 2f);
            DKMover gateMover = door.GetComponent<DKMover>();
            gateMover.points = new List<Vector3> { Vector3.zero, new Vector3(0f, 6.2f, 0f) };
            gateMover.when.conditions.Add(IsOn(gate));
            Sign(c, new Vector3(28f, 2f, 3.6f), "L2.2 · Affordance & signifier", "Glow = you can use this",
                "The lever pulses yellow with a ▼ marker (signifier). The plain crate has none, so players don't try it.\nThe look is shared in Game Feel Data.");

            // Station 4: HUD & screens, item slot
            Block(ground, "D · Goal area", new Vector3(42f, 0f, 0f), new Vector3(10f, 1f, 6f), k.ground);
            Transform s4 = Group("Station 4 · HUD & items", stations);
            GameObject key = Place("DK Key", s4, new Vector3(40f, 0f, -2f));
            key.GetComponent<DKCollectible>().counter = keys;
            Sign(c, new Vector3(39f, 2f, 3.6f), "L2.4 · HUD & screens", "Corners for status, centre clear",
                "Health top-left · coins/time top-right · objective top-centre · the KEY slot appears bottom-right only when you have one.\n" +
                "Press Esc: Pause → Settings → Back (never trapped).");
            DKGoal goal = Goal(c, new Vector3(45.5f, 0f, 0f), 2);
            goal.requires.conditions.Add(AtLeast(keys, 1));
            goal.lockedMessage = "Locked: find the key first (watch the HUD item slot).";
            Clouds(c, 50f);
        }

        // ---------------------------------------------------------------- L3 Unity

        private static void L3()
        {
            DKAssetFactory.Kit k = DKAssetFactory.Get();
            Ctx c = Level("L3_Unity", k.levelL3, new Vector3(-6f, 0f, 0f));
            Transform ground = Group("Platforms (blockout cubes)", c.level);
            Transform pickups = Group("Collectibles", c.level);
            Transform puzzles = Group("Puzzles", c.level);

            Block(ground, "A · Start", new Vector3(0f, 0f, 0f), new Vector3(16f, 1f, 8f), k.ground);
            Sign(c, new Vector3(-1f, 1.6f, 4.6f), "L3.1 · Scene design", "Blockout first",
                "Every platform here is a plain cube. Test the space and the jumps, replace with art later.\n" +
                "Look at the Hierarchy: objects are grouped under empty parents.");
            Sign(c, new Vector3(-1f, 1.6f, -4.6f), "L3.2 · Components & colliders", "One object, many small parts",
                "Platform: Box Collider · Hazard: Box, Is Trigger · Coin: Sphere, Is Trigger · Player: Character Controller · " +
                "Push box: Box + Rigidbody (only physics objects need one).", 5f);
            Coins(c, pickups, new Vector3(1f, 0f, -2f), new Vector3(1.2f, 0f, 0f), 2);

            // Puzzle 1: plate → switch → bridge appears
            Transform p1 = Group("Puzzle 1 · Switch → Show/Hide", puzzles);
            DKSwitch bridgeOn = Sw("L3_Unity", "L3_BridgeOn", "ON once the first plate is pressed: the bridge appears.");
            GameObject plate = Place("DK Pressure Plate", p1, new Vector3(6f, 0f, 2.5f));
            DKPressurePlate pp = plate.GetComponent<DKPressurePlate>();
            pp.latch = true;
            pp.onActivate.actions.Add(new DKAction { type = DKActionType.SwitchOn, switchAsset = bridgeOn });
            GameObject bridge = Place("DK Bridge", p1, new Vector3(8f, 0f, 0f));
            bridge.transform.localScale = new Vector3(8f / 6f, 1f, 1f);
            bridge.GetComponent<DKShowHide>().when.conditions.Add(IsOn(bridgeOn));
            Sign(c, new Vector3(5f, 1.8f, 4.6f), "Puzzle 1 · Sensor → Switch → Reactor", "Plate builds the bridge",
                "Pressure Plate (sensor): Turn 'L3_BridgeOn' ON.\nBridge (Show/Hide reactor): appears while 'L3_BridgeOn' is ON.");

            // Puzzle 2: AND gate
            Block(ground, "B · AND gate room", new Vector3(21f, 0f, 0f), new Vector3(10f, 1f, 7f), k.ground);
            Transform p2 = Group("Puzzle 2 · AND gate", puzzles);
            DKSwitch plateA = Sw("L3_Unity", "L3_PlateA", "ON while plate A is pressed.");
            DKSwitch plateB = Sw("L3_Unity", "L3_PlateB", "ON while plate B is pressed.");
            DKSwitch gateOpen = Sw("L3_Unity", "L3_GateOpen", "Result of the AND gate: ON while both plates are pressed.");
            PlatePair(p2, new Vector3(19f, 0f, 2.5f), plateA);
            PlatePair(p2, new Vector3(19f, 0f, -2.5f), plateB);
            Place("DK Push Box", p2, new Vector3(22f, 0.5f, -2f)).name = "Push Box 1";
            Place("DK Push Box", p2, new Vector3(22f, 0.5f, 2f)).name = "Push Box 2";
            GameObject andGate = Place("DK Event (When - Do)", p2, new Vector3(21f, 0.5f, 0f));
            andGate.name = "AND Gate (Event)";
            DKEvent ev = andGate.GetComponent<DKEvent>();
            ev.when.match = DKMatch.All;
            ev.when.conditions.Add(IsOn(plateA));
            ev.when.conditions.Add(IsOn(plateB));
            ev.mode = DKReactMode.FollowCondition;
            ev.whenTrue.actions.Add(new DKAction { type = DKActionType.SwitchOn, switchAsset = gateOpen });
            ev.whenFalseAgain.actions.Add(new DKAction { type = DKActionType.SwitchOff, switchAsset = gateOpen });
            GameObject door = Place("DK Door", p2, new Vector3(25.6f, 0f, 0f));
            door.transform.localScale = new Vector3(1f, 2f, 2.4f);
            DKMover dm = door.GetComponent<DKMover>();
            dm.points = new List<Vector3> { Vector3.zero, new Vector3(0f, 6.2f, 0f) };
            dm.when.conditions.Add(IsOn(gateOpen));
            Sign(c, new Vector3(18f, 2f, 4.2f), "Puzzle 2 · Logic gate", "AND: both plates",
                "Event (When → Do): WHEN 'L3_PlateA' is ON AND 'L3_PlateB' is ON → turn 'L3_GateOpen' ON.\nPush the boxes onto the plates.\n" +
                "Try: change Match to ANY (OR), or a condition to OFF (NOT).", 5f);

            // Puzzle 3: counter
            Block(ground, "C · Gem room", new Vector3(33f, 0f, 0f), new Vector3(14f, 1f, 7f), k.ground);
            Transform p3 = Group("Puzzle 3 · Counter", puzzles);
            DKVariable gems = DKAssetFactory.Variable("L3_Unity", "L3_Gems", "Gems collected in L3. The elevator rises at 3.");
            Vector3[] gemPos = { new Vector3(29f, 0f, 2.5f), new Vector3(33f, 0f, -2.5f), new Vector3(36f, 0f, 2.5f) };
            for (int i = 0; i < gemPos.Length; i++)
            {
                GameObject g = Place("DK Gem", p3, gemPos[i]);
                g.name = "Gem " + (i + 1);
                g.GetComponent<DKCollectible>().counter = gems;
            }

            GameObject pool = Place("DK Danger Pool", p3, new Vector3(33f, 0f, 1f));
            pool.transform.localScale = new Vector3(0.5f, 1f, 0.5f);
            pool.name = "Danger Pool (damage + respawn, L3.3 hands-on)";
            Coins(c, pickups, new Vector3(30f, 0f, -1f), new Vector3(1.5f, 0f, 0f), 3);

            GameObject elevator = Place("DK Moving Platform", p3, new Vector3(39f, 0f, 0f));
            elevator.name = "Elevator (Mover)";
            DKMover em = elevator.GetComponent<DKMover>();
            em.data = k.moverElevator;
            em.points = new List<Vector3> { Vector3.zero, new Vector3(0f, 5f, 0f) };
            em.when.conditions.Add(AtLeast(gems, 3));
            Sign(c, new Vector3(32f, 2f, 4.2f), "Puzzle 3 · Counter", "Collect 3 gems",
                "Each gem adds 1 to the Variable 'L3_Gems'. The elevator (Mover) rises WHEN 'L3_Gems' ≥ 3.");

            Block(ground, "D · Upper ledge", new Vector3(45f, 5f, 0f), new Vector3(8f, 1f, 6f), k.path);
            Coins(c, pickups, new Vector3(42f, 5f, 1.5f), new Vector3(1.2f, 0f, 0f), 2);
            Sign(c, new Vector3(43f, 7.6f, -3.6f), "L3.4 · ScriptableObject & data", "Numbers live in assets",
                "Select Player > Player Controller > Player Data. Change Jump Height or swap in 'PlayerData_Floaty (try me)'. " +
                "This level's time limit (300 s) and coin target (5) live in 'Level_L3_Unity'.", 5f);
            Goal(c, new Vector3(47.5f, 5f, 0f), 3);
            Clouds(c, 50f);
        }

        private static void PlatePair(Transform parent, Vector3 pos, DKSwitch sw)
        {
            GameObject plate = Place("DK Pressure Plate", parent, pos);
            plate.name = "Plate · " + sw.name;
            DKPressurePlate p = plate.GetComponent<DKPressurePlate>();
            p.onActivate.actions.Add(new DKAction { type = DKActionType.SwitchOn, switchAsset = sw });
            p.onExit.actions.Add(new DKAction { type = DKActionType.SwitchOff, switchAsset = sw });
        }

        // ---------------------------------------------------------------- L4 Animation

        private static void L4()
        {
            DKAssetFactory.Kit k = DKAssetFactory.Get();
            Ctx c = Level("L4_Animation", k.levelL4, new Vector3(-6f, 0f, 0f));
            Transform ground = Group("Platforms", c.level);
            Transform stations = Group("Stations", c.level);

            Block(ground, "A · Start", new Vector3(0f, 0f, 0f), new Vector3(16f, 1f, 9f), k.ground);
            Sign(c, new Vector3(-1f, 1.8f, 5f), "L4.4 · Animation state machine", "Idle → Run → Jump → Fall → Land",
                "Open Assets/DesignKit/Animation/DK_PlatformerAnimator (Animator window).\n" +
                "Idle→Run: Speed > 0.1 · Run→Idle: Speed < 0.1 · Any→Jump: Jump trigger · Jump→Fall: VelocityY < 0 · Fall→Land: IsGrounded = true", 5.5f);
            Sign(c, new Vector3(-1f, 1.8f, -5f), "L4.4 · Parameters", "Sent by the Animator Bridge",
                "Player > Animator Bridge sends Speed (Float), IsGrounded (Bool), Jump (Trigger) and VelocityY (Float) every frame.\n" +
                "Swap in your Mixamo character: keep the same parameter names.", 5f);

            // Asset pipeline: scale reference (L4.1 / 4.2: 1 unit = 1 m, check scale next to the player)
            Transform scale = Group("Station · Scale check (1 unit = 1 m)", stations);
            DKPrefabFactory.Shape(PrimitiveType.Capsule, "Reference human 1.8 m", scale, Vector3.zero, new Vector3(0.5f, 0.9f, 0.5f), k.white, false)
                .transform.position = new Vector3(4f, 0.9f, 3f);
            DKPrefabFactory.Cube("Reference cube 1 m", scale, Vector3.zero, Vector3.one, k.wall, false).transform.position = new Vector3(5.5f, 0.5f, 3f);
            Block(scale, "Pedestal · put your Meshy model here", new Vector3(7f, 0.3f, 3f), new Vector3(1.5f, 0.3f, 1.5f), k.interactive);
            Sign(c, new Vector3(5.5f, 2.4f, 3.8f), "L4.1 · Asset requirements", "Set targets before you generate",
                "Character 10–30k tris · props < 5k · textures 1024–2048 px · FBX for Unity · 1 unit = 1 m.\n" +
                "Select your model, then Design Kit > Check Selected Asset.", 5f);

            // Animator Reactor drawbridge
            Transform db = Group("Station · Animator Reactor (drawbridge)", stations);
            DKSwitch open = Sw("L4_Animation", "L4_DrawbridgeOpen", "ON after the lever: the drawbridge Animator gets IsOpen = true.");
            GameObject lever = Place("DK Lever", db, new Vector3(6f, 0f, -2.5f), 90f);
            DKInteractable li = lever.GetComponent<DKInteractable>();
            li.onActivate.actions.Add(new DKAction { type = DKActionType.SwitchToggle, switchAsset = open });
            li.mirrorSwitch = open;

            GameObject drawbridge = new GameObject("Drawbridge (Animator)");
            drawbridge.transform.SetParent(db, false);
            drawbridge.transform.position = new Vector3(8f, 0f, 0f);
            drawbridge.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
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
            Sign(c, new Vector3(9f, 2.4f, 4.2f), "L4.4 + puzzle kit", "Animator Reactor",
                "Lever (sensor) toggles 'L4_DrawbridgeOpen'. The Animator Reactor sets Bool 'IsOpen'. " +
                "In DK_Drawbridge the arrow Closed → Open has the condition IsOpen = true.", 5f);

            Block(ground, "B · Far side", new Vector3(21f, 0f, 0f), new Vector3(10f, 1f, 6f), k.ground);
            Place("DK Enemy (Slime)", stations, new Vector3(21f, 0f, -1.5f)).name = "Enemy (swap the body for your Meshy model)";
            Coins(c, stations, new Vector3(18f, 0f, 1.5f), new Vector3(1.2f, 0f, 0f), 3);
            Goal(c, new Vector3(24.5f, 0f, 0f), 4);
            Clouds(c, 30f);
        }

        // ---------------------------------------------------------------- L5 Educational design

        private static void L5()
        {
            DKAssetFactory.Kit k = DKAssetFactory.Get();
            Ctx c = Level("L5_Learning", k.levelL5, new Vector3(-6f, 0f, 0f));
            c.game.score = k.points;
            Transform ground = Group("Platforms", c.level);
            Transform learning = Group("Learning", c.level);

            GameObject tracker = Place("DK Learning Tracker", c.setup, Vector3.zero);
            tracker.name = "Learning Tracker (stealth assessment)";
            DKLearningTracker t = tracker.GetComponent<DKLearningTracker>();
            t.correctAnswers = k.correctAnswers;
            t.wrongAnswers = k.wrongAnswers;
            t.points = k.points;

            Block(ground, "A · Start", new Vector3(-1f, 0f, 0f), new Vector3(14f, 1f, 8f), k.ground);
            Sign(c, new Vector3(-1f, 1.8f, 4.6f), "L5.3 · The learning chain", "Objective → Action → Feedback",
                "Objective: choose two numbers that add up to 10 in under 10 s.\nAction: jump on two platforms.\n" +
                "Feedback: right = the bridge appears, wrong = the platform drops.", 5f);
            Sign(c, new Vector3(-1f, 1.8f, -4.6f), "L5.4 · Stealth assessment", "Play is evidence",
                "Every jump on an answer is recorded: accuracy, time, attempts. No quiz, no break in flow.\n" +
                "Press Tab any time for the Teacher View.", 5f);

            // Safety net below the challenges (safe failure, L5.1)
            GameObject water = Place("DK Danger Pool", learning, new Vector3(20f, -5f, 0f));
            water.name = "Safety water (respawn, no damage)";
            water.transform.localScale = new Vector3(8f, 1f, 4f);
            water.GetComponent<DKHazard>().data = k.water;

            // Challenge 1: sum to 10
            Transform ch1 = Group("Challenge 1 · Sum to 10", learning);
            GameObject c1 = Place("DK Challenge", ch1, new Vector3(11f, 0f, 0f));
            c1.name = "Challenge · Sum to 10";
            DKChallenge challenge1 = c1.GetComponent<DKChallenge>();
            challenge1.data = k.challengeSum10;
            DKSwitch bridge1 = Sw("L5_Learning", "L5_Bridge1", "ON when challenge 1 is answered correctly.");
            challenge1.onCorrect.actions.Add(new DKAction { type = DKActionType.SwitchOn, switchAsset = bridge1 });
            float[] values1 = { 3f, 6f, 8f, 7f, 4f, 5f };
            for (int i = 0; i < values1.Length; i++)
            {
                float x = 8.5f + (i % 3) * 3f;
                float z = i < 3 ? 3f : -3f;
                Answer(c1.transform, new Vector3(x, 0f, z), values1[i].ToString(), values1[i], false);
            }

            GameObject b1 = Place("DK Bridge", ch1, new Vector3(6f, 0f, 0f));
            b1.transform.localScale = new Vector3(2f, 1f, 1f);
            b1.GetComponent<DKShowHide>().when.conditions.Add(IsOn(bridge1));

            // Checkpoint + challenge 2: pick ½
            Block(ground, "B · Middle", new Vector3(22f, 0f, 0f), new Vector3(8f, 1f, 8f), k.ground);
            Place("DK Checkpoint", ground, new Vector3(19.5f, 0f, -2f), 90f).name = "Checkpoint";
            Transform ch2 = Group("Challenge 2 · Equal to ½", learning);
            GameObject c2 = Place("DK Challenge", ch2, new Vector3(29f, 0f, 0f));
            c2.name = "Challenge · Equal to ½";
            DKChallenge challenge2 = c2.GetComponent<DKChallenge>();
            challenge2.data = k.challengeHalf;
            DKSwitch bridge2 = Sw("L5_Learning", "L5_Bridge2", "ON when challenge 2 is answered correctly.");
            challenge2.onCorrect.actions.Add(new DKAction { type = DKActionType.SwitchOn, switchAsset = bridge2 });
            string[] labels2 = { "1/3", "3/6", "1/4", "2/3" };
            float[] z2 = { 6f, 3f, -3f, -6f };
            for (int i = 0; i < labels2.Length; i++)
            {
                Answer(c2.transform, new Vector3(28f, 0f, z2[i]), labels2[i], 0f, labels2[i] == "3/6");
            }

            GameObject b2 = Place("DK Bridge", ch2, new Vector3(26f, 0f, 0f));
            b2.transform.localScale = new Vector3(2f, 1f, 1f);
            b2.GetComponent<DKShowHide>().when.conditions.Add(IsOn(bridge2));
            Sign(c, new Vector3(22f, 2f, 4.6f), "L5.3 · Objective–mechanic mapping", "Weak vs strong objective",
                "Weak: 'understand fractions'.\nStrong: 'choose the platform that equals ½ in under 5 seconds' (verb + content + measure).\n" +
                "Both live in Learning Objective assets.", 5f);

            // Finish: gamification
            Block(ground, "C · Finish", new Vector3(42f, 0f, 0f), new Vector3(8f, 1f, 8f), k.ground);
            GameObject award = new GameObject("Badge Award · Learner (2 correct)");
            award.transform.SetParent(learning, false);
            award.transform.position = new Vector3(40f, 0.5f, 0f);
            DKBadgeAward ba = award.AddComponent<DKBadgeAward>();
            ba.badge = k.badgeLearner;
            ba.mode = DKReactMode.OnceWhenTrue;
            ba.when.conditions.Add(AtLeast(k.correctAnswers, 2));
            Sign(c, new Vector3(40f, 2f, 4.6f), "L5.2 · Gamification", "Points · Badges · Levels · Progression",
                "SCORE = Points variable. Badges: First Try, Fast Thinker, Learner. The hub star shows progression.\n" +
                "Careful: too many rewards can kill interest (overjustification). Keep the puzzle itself fun.", 5f);
            Goal(c, new Vector3(44.5f, 0f, 0f), 5);
            Clouds(c, 50f);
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

        // ---------------------------------------------------------------- 99 Sandbox

        private static void Sandbox()
        {
            DKAssetFactory.Kit k = DKAssetFactory.Get();
            Ctx c = Level("99_Sandbox", k.levelSandbox, new Vector3(-6f, 0f, 0f));
            Transform ground = Group("Platforms (your level goes here)", c.level);
            Block(ground, "Start area", new Vector3(-1f, 0f, 0f), new Vector3(14f, 1f, 8f), k.ground);
            Block(ground, "Goal area", new Vector3(34f, 0f, 0f), new Vector3(8f, 1f, 8f), k.ground);
            Goal(c, new Vector3(36f, 0f, 0f), 0);
            Sign(c, new Vector3(0f, 1.8f, 4.6f), "Your turn · practice", "Build the level from your sketch",
                "1. Mark Start and Goal (done).\n2. Add 3 challenges and 1 checkpoint: GameObject > Design Kit.\n" +
                "3. Place rewards. 4. Pick the mood colour and 2 key sounds (Feedback Data).\n" +
                "Ready for your own game? Design Kit > New Level for My Game…", 5.5f);
            Sign(c, new Vector3(0f, 1.8f, -4.6f), "Puzzle kit", "Sensor → Switch → Reactor",
                "Create a Switch: Project > Create > Design Kit > Switch.\nA sensor turns it ON. A reactor watches it. " +
                "Design Kit > Show Wiring Lines shows the links.", 5f);
            Beat(c, new Vector3(-2f, 0f, -2.5f), DKBeat.Start, 1, "Start", DKJourneyStage.Start);
            Beat(c, new Vector3(36f, 0f, -2.5f), DKBeat.Goal, 9, "Goal", DKJourneyStage.Finish);
        }
    }
}
