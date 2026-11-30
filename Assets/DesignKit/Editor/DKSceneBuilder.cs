using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DepaGame.DesignKit.Editor
{
    /// <summary>
    /// Design Kit ▸ Build Everything: creates data assets, prefabs, animators and the learner scenes:
    ///   00_Title          example Title → Main Menu → Settings screens (a component, L2.4)
    ///   00_StartHere      start room: one see-through door per room, credits, and how to start My Game
    ///   G1–G8             the Component Gallery (DKSceneBuilder.Gallery.cs, .Gallery2.cs): one station per component,
    ///                     each with a sign saying what it does, where to add it and which data asset tunes it
    ///   99_BuildYourGame  the assignment as a walk-through (plan → level → puzzle → data → playtest → build &amp; hand in)
    ///                     plus an empty practice pad (DKSceneBuilder.BuildYourGame.cs)
    /// The prototype is a kit, not a finished game: it shows the components; learners build their own game
    /// in Assets/MyGame. The path runs along +X (the camera looks that way). Every level is grouped under
    /// "--- SETUP ---", "--- LEVEL ---" and "--- GUIDE ---" (L3.1: group objects under empty parents).
    /// </summary>
    public static partial class DKSceneBuilder
    {
        public static readonly string[] SceneOrder =
        {
            "00_Title", "00_StartHere", "G1_LevelPieces", "G2_HazardsItems", "G3_PuzzleKit", "G4_FeedbackUI", "G5_Animation", "G6_Learning",
            "G7_TrapsTools", "G8_BlastBuild", BuildYourGameScene
        };

        /// <summary>Scenes and assets from older kit versions that Build Everything removes.</summary>
        private static readonly string[] LegacyAssets =
        {
            "Assets/Scenes/99_Sandbox.unity",
            "Assets/DesignKit/Data/Levels/Level_Sandbox.asset",
            "Assets/DesignKit/Prefabs/DK Enemy (Slime).prefab",
            "Assets/DesignKit/Data/Enemies/Enemy_Slime.asset",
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
                RemoveLegacyAssets();
                DKAssetFactory.Get();
                EditorUtility.DisplayProgressBar("Design Kit", "Building animators…", 0.15f);
                DKAnimatorFactory.PlayerController();
                DKAnimatorFactory.DrawbridgeController();
                EditorUtility.DisplayProgressBar("Design Kit", "Building prefabs…", 0.25f);
                DKPrefabFactory.BuildAll();

                // The start room is built last: its doors show look-only copies of the finished rooms.
                for (int i = 0; i < SceneOrder.Length; i++)
                {
                    if (SceneOrder[i] == HubScene) continue;
                    EditorUtility.DisplayProgressBar("Design Kit", "Building scene " + SceneOrder[i] + "…", 0.3f + 0.6f * i / SceneOrder.Length);
                    BuildScene(SceneOrder[i]);
                }

                EditorUtility.DisplayProgressBar("Design Kit", "Building the start room and its see-through doors…", 0.93f);
                BuildScene(HubScene);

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

        private const string HubScene = "00_StartHere";

        public static string ScenePath(string name)
        {
            return DKAssetFactory.SceneRoot + "/" + name + ".unity";
        }

        private static void RemoveLegacyAssets()
        {
            for (int i = 0; i < LegacyAssets.Length; i++)
            {
                if (!string.IsNullOrEmpty(AssetDatabase.AssetPathToGUID(LegacyAssets[i])) && System.IO.File.Exists(LegacyAssets[i]))
                {
                    AssetDatabase.DeleteAsset(LegacyAssets[i]);
                    Debug.Log("[Design Kit] Removed old kit asset " + LegacyAssets[i]);
                }
            }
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
                if (System.Array.IndexOf(LegacyAssets, old[i].path) >= 0) continue;
                bool isKit = false;
                for (int j = 0; j < SceneOrder.Length; j++) isKit |= old[i].path == ScenePath(SceneOrder[j]);
                if (!isKit) scenes.Add(old[i]);
            }

            EditorBuildSettings.scenes = scenes.ToArray();
        }

        // ---------------------------------------------------------------- the learner's own game (course outcome)

        /// <summary>Where the learner's own game lives. Build Everything never touches this folder.</summary>
        public const string MyGameRoot = "Assets/MyGame";

        /// <summary>The learner's own title screen scene (made with their first level).</summary>
        public const string MyGameTitle = "MyGame_Title";

        /// <summary>The learner's own One-Page Concept. Created blank on first use; never overwritten.</summary>
        public static DKGameConcept EnsureMyGameConcept()
        {
            DKGameConcept concept = DKAssetFactory.GetOrCreate<DKGameConcept>(MyGameRoot + "/Data/MyGame_Concept.asset", c =>
            {
                c.title = "My Game";
                c.genre = "Genre + your twist";
                c.targetPlayer = "Who is it for?";
                c.goal = "What does the player try to do?";
                c.coreMechanic = "Main verb (jump, push, answer…)";
                c.hook = "";
                c.loopAction = "Action?";
                c.loopFeedback = "Feedback?";
                c.loopReward = "Reward?";
                c.loopProgression = "Progression?";
                c.objective = "";
                c.subject = "";
                c.educationalType = "";
                c.educationalPurpose = "";
                c.levelElementThatTeaches = "";
            });
            AssetDatabase.SaveAssets();
            return concept;
        }

        /// <summary>The last level of the learner's game in the build list, or null if they have none yet.</summary>
        public static string LastMyGameScene()
        {
            string last = null;
            EditorBuildSettingsScene[] list = EditorBuildSettings.scenes;
            for (int i = 0; list != null && i < list.Length; i++)
            {
                if (list[i] != null && !string.IsNullOrEmpty(list[i].path) && list[i].path.StartsWith(MyGameRoot + "/Scenes/") &&
                    System.IO.Path.GetFileNameWithoutExtension(list[i].path) != MyGameTitle && System.IO.File.Exists(list[i].path))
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
            DKGameConcept myConcept = EnsureMyGameConcept();
            List<EditorBuildSettingsScene> build = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);

            // First level: also make the learner's own title screen (Play loads this level, Quit returns to it).
            string titlePath = MyGameRoot + "/Scenes/" + MyGameTitle + ".unity";
            bool madeTitle = false;
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(titlePath) == null)
            {
                Scene titleScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                TitleScreen(myConcept, safe, "", "");
                EditorSceneManager.SaveScene(titleScene, titlePath);
                build.Add(new EditorBuildSettingsScene(titlePath, true));
                madeTitle = true;
            }

            // L3.4: the level's numbers live in its own Level Data asset, next to the scene.
            DKLevelData data = DKAssetFactory.GetOrCreate<DKLevelData>(MyGameRoot + "/Data/" + safe + "_LevelData.asset", d =>
            {
                d.levelName = levelName.Trim();
                d.objective = "Reach the flag";
                d.hubScene = MyGameTitle;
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
            Goal(c, new Vector3(36f, 0f, 0f));
            Sign(c, new Vector3(0f, 1f, 4.6f), "My game · " + levelName.Trim(), "Build your level here",
                "1. Fill in your Game Concept (Design Kit > Select My Game Concept).\n" +
                "2. Blockout with cubes, add pieces: GameObject > Design Kit.\n" +
                "3. Tune numbers in data assets (Assets/MyGame/Data).\n" +
                "4. Play, watch a friend play, fix. Delete this sign when done.\nFull steps: docs/BUILD_YOUR_GAME.md", 5.5f);
            Beat(c, new Vector3(-2f, 0f, -2.5f), DKBeat.Start, 1, "Start: safe area", DKJourneyStage.Start);
            Beat(c, new Vector3(36f, 0f, -2.5f), DKBeat.Goal, 9, "Goal", DKJourneyStage.Finish);
            EditorSceneManager.SaveScene(scene, scenePath);

            build.Add(new EditorBuildSettingsScene(scenePath, true));
            EditorBuildSettings.scenes = build.ToArray();

            Selection.activeObject = data;
            EditorUtility.DisplayDialog("Design Kit",
                "Created " + scenePath + " and its Level Data (selected).\n\n" +
                (madeTitle ? "Also made your title screen (" + titlePath + ") and a blank Game Concept (" + MyGameRoot + "/Data/MyGame_Concept).\n\n" : "") +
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
                case "G1_LevelPieces": G1(); break;
                case "G2_HazardsItems": G2(); break;
                case "G3_PuzzleKit": G3(); break;
                case "G4_FeedbackUI": G4(); break;
                case "G5_Animation": G5(); break;
                case "G6_Learning": G6(); break;
                case "G7_TrapsTools": G7(); break;
                case "G8_BlastBuild": G8(); break;
                case BuildYourGameScene: BuildYourGame(); break;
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

        private static DKGoal Goal(Ctx c, Vector3 pos)
        {
            GameObject go = Place("DK Goal Flag", c.level, pos, 90f);
            go.name = "Goal";
            return go.GetComponent<DKGoal>();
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
            TitleScreen(k.concept, "00_StartHere", "DESIGN KIT  ·  EXAMPLE TITLE SCREEN (L2.4)", "Design Kit · Example screens");

            // L1.3 BGM: the title has no Level Data, so a Music Change with an empty "When…" plays from the start.
            // The start room asks for the same track, so it keeps playing without a restart.
            GameObject music = new GameObject("Music (Music Change: title BGM)");
            music.AddComponent<DKMusicChange>().music = k.musicHub;
        }

        /// <summary>Camera + Title and Main Menu (L2.4) in the open scene. Shared by 00_Title and the learner's own title.</summary>
        private static void TitleScreen(DKGameConcept concept, string playScene, string header, string menuLabel)
        {
            GameObject cam = new GameObject("Main Camera");
            cam.tag = "MainCamera";
            Camera camera = cam.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = DKPalette.Navy;
            cam.AddComponent<AudioListener>();

            GameObject menu = new GameObject("Title & Main Menu");
            DKMainMenu m = menu.AddComponent<DKMainMenu>();
            m.concept = concept;
            m.playScene = playScene;
            m.headerText = header;
            m.menuLabel = menuLabel;
            m.BuildDefaultLayout();
            DKUIFactory.EnsureEventSystem();
        }

        // ---------------------------------------------------------------- 00_StartHere (hub)

        private static void Hub()
        {
            Ctx c = Level("00_StartHere", DKAssetFactory.Get().levelHub, new Vector3(-9f, 0f, 0f));
            Transform ground = Group("Ground (blockout)", c.level);
            Block(ground, "Start Room Floor", new Vector3(6f, 0f, 0f), new Vector3(34f, 1f, 40f), c.k.ground);
            Block(ground, "Path to the doors", new Vector3(4.5f, 0.01f, 0f), new Vector3(25f, 1f, 3f), c.k.path);

            Sign(c, new Vector3(-4f, 1f, 3.5f), "Game Designer Course · Design Kit", "A kit, not a game",
                "Each door opens a gallery room. Every station shows ONE component:\nwhat it does · where to add it · which data asset tunes it.\n" +
                "Your assignment: build YOUR own game with these pieces.");
            Sign(c, new Vector3(-4f, 1f, -3.5f), "Controls", "Move · Jump · Use",
                "WASD / left stick: move\nSpace / A: jump (twice for double jump)\nE / X: use levers, pick up / put down\nLeft mouse / F / RT: fire (blaster)\n" +
                "Esc / Start: pause\nTab / Select: teacher view\nMouse / right stick: camera");

            // The whole kit in one picture: Sensor → Switch → Reactor.
            Transform demo = Group("Demo · Sensor → Switch → Reactor", c.level);
            DKSwitch demoSwitch = Sw("00_StartHere", "Hub_DemoPlate", "ON while something stands on the demo plate.");
            GameObject plate = Place("DK Pressure Plate", demo, new Vector3(4f, 0f, 6f));
            DKPressurePlate p = plate.GetComponent<DKPressurePlate>();
            p.onActivate.actions.Add(new DKAction { type = DKActionType.SwitchOn, switchAsset = demoSwitch });
            p.onExit.actions.Add(new DKAction { type = DKActionType.SwitchOff, switchAsset = demoSwitch });
            GameObject door = Place("DK Door", demo, new Vector3(8f, 0f, 6f), 0f);
            door.GetComponent<DKMover>().when.conditions.Add(IsOn(demoSwitch));
            Sign(c, new Vector3(6f, 1f, 9.5f), "How the puzzle kit works", "Sensor → Switch → Reactor",
                "Stand on the plate (SENSOR). It turns the Switch asset 'Hub_DemoPlate' ON. The door (REACTOR) slides up while it is ON.\n" +
                "Turn on Design Kit > Show Wiring Lines to see the link.");

            // One door per gallery room, plus Room 9 · Build Your Game (the assignment). Each doorway shows a look-only copy of its room (stencil portal).
            string[] scenes = { "G1_LevelPieces", "G2_HazardsItems", "G3_PuzzleKit", "G4_FeedbackUI", "G5_Animation", "G6_Learning", "G7_TrapsTools", "G8_BlastBuild", BuildYourGameScene };
            string[] titles = { "Level Pieces", "Hazards & Items", "Puzzle Kit", "Feedback & UI", "Animation & Art", "Learning Tools", "Traps & Tools", "Blaster & Bricks", "Build Your Game" };
            string[] bodies =
            {
                "Player, checkpoints, platforms, bounce pad, push box, goal", "Spikes, pools, enemy, coins, gems, keys",
                "Plates, levers, zones, timers, logic gates, counters, rope", "Feedback Data, signifiers, HUD, screens",
                "Animator Bridge, Animator Reactor, model scale", "Challenges, puzzle answers, tracker, badges",
                "Timed spikes, saw, conveyor, ladder, crates, chest", "Blaster, targets, bricks, floor button, sliding door",
                "Your assignment step by step: plan, build, playtest, build & hand in. Practice pad at the end"
            };
            string[] lessons = { "L1 · L3", "L1 · L2", "L3", "L2", "L4", "L5", "L1 · L3", "L1 · L3", "all" };
            Transform doors = Group("Gallery Doors (see-through)", c.level);
            for (int i = 0; i < scenes.Length; i++)
            {
                float z = 16f - i * 4f;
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
                Sign(c, new Vector3(16.6f, 4.6f, z), i < 8 ? "Room " + (i + 1) + " · " + lessons[i] : "Room 9 · Assignment", titles[i], bodies[i], 3.2f);
                PortalDoorway(c, portal, scenes[i], new Vector3(18f, 0f, z), i + 1);
            }

            // Course outcome: the learner's job is their own game.
            Sign(c, new Vector3(12.5f, 1f, -18f), "Your assignment", "Build YOUR game with this kit",
                "Door 9 (Build Your Game) walks you through it, from the one-page concept to the .zip you hand in.\n" +
                "Start: Design Kit > New Level for My Game…  Guide: docs/BUILD_YOUR_GAME.md", 5.5f);

            // Credits: the kit stands on Kenney's free (CC0) packs.
            Sign(c, new Vector3(-4f, 1f, -10.5f), "Credits", "Assets by Kenney · kenney.nl",
                "Models, UI, icons, sounds and music: Kenney (CC0). Thank you, Kenney!\n" +
                "Music: \"Hirusagari Kibun\" and \"Nichiyou no Gogo\" by KK.\n" +
                "Starter Kit 3D Platformer port: Frédéric Batardy · Outlines: Linework Lite by Alexander Ameye.\n" +
                "Full list: Title > Credits, and CREDITS.md", 5f);

            DKGameConcept concept = c.k.concept;
            Sign(c, new Vector3(6f, 1f, -14f), "Example One-Page Concept (L1.1)", concept.title,
                concept.genre + " · for " + concept.targetPlayer + "\nGoal: " + concept.goal + "\nCore loop: " + concept.CoreLoopText +
                "\nThis is an example. Write your own in Assets/MyGame.", 5.5f);
            Clouds(c, 30f);
        }
    }
}
