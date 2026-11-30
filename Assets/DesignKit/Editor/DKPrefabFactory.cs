using System;
using UnityEditor;
using UnityEngine;

namespace DepaGame.DesignKit.Editor
{
    /// <summary>
    /// Builds the reusable Design Kit prefabs (L3.2 "turn each into a Prefab").
    /// Collider setup follows the L3.2 table:
    ///   Platform: Box, no Rigidbody, not trigger · Hazard: Box, trigger · Coin: Sphere, trigger · Player: Capsule (CharacterController)
    ///   Push Box: Box + Rigidbody (only objects physics moves need a Rigidbody).
    /// Existing prefabs are kept, so designer edits survive a rebuild.
    /// </summary>
    public static partial class DKPrefabFactory
    {
        public static string PathOf(string name)
        {
            return DKAssetFactory.PrefabRoot + "/" + name + ".prefab";
        }

        public static GameObject Load(string name)
        {
            return AssetDatabase.LoadAssetAtPath<GameObject>(PathOf(name));
        }

        private const string VersionLabel = "DKv";

        /// <summary>
        /// Loads the prefab, or builds it. Prefabs are kept so designer edits survive a rebuild, EXCEPT when the kit
        /// raises a prefab's version (e.g. v2 swapped the blockout lever for a Kenney model): then it is rebuilt once,
        /// in place, so links to it keep working. The version is stored as an asset label ("DKv2").
        /// </summary>
        private static GameObject GetOrBuild(string name, Func<GameObject> build, int version = 1)
        {
            GameObject existing = Load(name);
            if (existing != null && VersionOf(existing) >= version) return existing;
            DKAssetFactory.EnsureFolder(DKAssetFactory.PrefabRoot);
            GameObject go = build();
            go.name = name;
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, PathOf(name));
            UnityEngine.Object.DestroyImmediate(go);
            if (prefab != null && version > 1) AssetDatabase.SetLabels(prefab, new[] { VersionLabel + version });
            if (existing != null) Debug.Log("[Design Kit] Upgraded prefab '" + name + "' to kit version " + version + ".");
            return prefab;
        }

        private static int VersionOf(GameObject prefab)
        {
            string[] labels = AssetDatabase.GetLabels(prefab);
            int v = 1;
            for (int i = 0; i < labels.Length; i++)
            {
                int n;
                if (labels[i].StartsWith(VersionLabel) && int.TryParse(labels[i].Substring(VersionLabel.Length), out n) && n > v) v = n;
            }

            return v;
        }

        // ---------------------------------------------------------------- primitives

        public static GameObject Shape(PrimitiveType type, string name, Transform parent, Vector3 localPos, Vector3 scale, Material mat, bool keepCollider)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;
            if (mat != null) go.GetComponent<Renderer>().sharedMaterial = mat;
            if (!keepCollider)
            {
                Collider c = go.GetComponent<Collider>();
                if (c != null) UnityEngine.Object.DestroyImmediate(c);
            }

            return go;
        }

        public static GameObject Cube(string name, Transform parent, Vector3 localPos, Vector3 scale, Material mat, bool collider = true)
        {
            return Shape(PrimitiveType.Cube, name, parent, localPos, scale, mat, collider);
        }

        private static GameObject InstantiateKit(string kitPrefab)
        {
            GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(DKAssetFactory.KitPrefabs + kitPrefab + ".prefab");
            if (asset == null)
            {
                Debug.LogWarning("[Design Kit] Kit prefab not found: " + kitPrefab + ". Using a blockout cube instead.");
                return null;
            }

            GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(asset);
            PrefabUtility.UnpackPrefabInstance(go, PrefabUnpackMode.OutermostRoot, InteractionMode.AutomatedAction);
            return go;
        }

        public static GameObject InstantiateKitModel(string modelFile, Transform parent)
        {
            GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(DKAssetFactory.KitModels + modelFile);
            if (asset == null) return null;
            GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(asset);
            if (parent != null) go.transform.SetParent(parent, false);
            return go;
        }

        private static void RemoveKitScript(GameObject go, string typeName)
        {
            Component c = go.GetComponent(typeName);
            if (c != null) UnityEngine.Object.DestroyImmediate(c);
        }

        // ---------------------------------------------------------------- all prefabs

        public static void BuildAll()
        {
            DKAssetFactory.Kit k = DKAssetFactory.Get();
            Player(k);
            GameManager(k);
            Coin(k);
            Gem(k);
            Key(k);
            FallingPlatform(k);
            MovingPlatform(k);
            BouncePad(k);
            Spikes(k);
            DangerPool(k);
            KillZone();
            Enemy(k);
            PressurePlate(k);
            Lever(k);
            Door(k);
            Bridge(k);
            PushBox(k);
            Checkpoint(k);
            Goal(k);
            StartPoint();
            Signpost(k);
            AnswerPlatform(k);
            BuildKenneyPieces(k);
            Empty("DK Trigger Zone", go => { go.AddComponent<DKTriggerZone>(); });
            Empty("DK Event (When - Do)", go => { go.AddComponent<DKEvent>(); });
            Empty("DK Timer", go => { go.AddComponent<DKTimer>(); });
            Empty("DK Level Beat", go => { go.AddComponent<DKLevelBeat>(); });
            Empty("DK Challenge", go => { go.AddComponent<DKChallenge>(); });
            Empty("DK Learning Tracker", go => { go.AddComponent<DKLearningTracker>(); });
            AssetDatabase.SaveAssets();
        }

        private static GameObject Empty(string name, Action<GameObject> setup)
        {
            return GetOrBuild(name, () =>
            {
                GameObject go = new GameObject(name);
                setup(go);
                return go;
            });
        }

        public static GameObject Player(DKAssetFactory.Kit k)
        {
            return GetOrBuild("DK Player", () =>
            {
                GameObject go = InstantiateKit("Player");
                if (go == null)
                {
                    go = new GameObject("DK Player");
                    CharacterController cc = go.AddComponent<CharacterController>();
                    cc.height = 1.8f;
                    cc.center = new Vector3(0f, 0.9f, 0f);
                    Shape(PrimitiveType.Capsule, "Model", go.transform, new Vector3(0f, 0.9f, 0f), Vector3.one, k.path, false);
                }

                Transform model = null;
                Animator animator = go.GetComponentInChildren<Animator>();
                ParticleSystem trail = null;
                AudioSource footsteps = go.GetComponent<AudioSource>();
                Component kitPlayer = go.GetComponent("Player");
                if (kitPlayer != null)
                {
                    SerializedObject so = new SerializedObject(kitPlayer);
                    model = so.FindProperty("m_Model").objectReferenceValue as Transform;
                    Animator a = so.FindProperty("m_Animator").objectReferenceValue as Animator;
                    if (a != null) animator = a;
                    trail = so.FindProperty("m_RunTrail").objectReferenceValue as ParticleSystem;
                    AudioSource f = so.FindProperty("m_FootstepsAudio").objectReferenceValue as AudioSource;
                    if (f != null) footsteps = f;
                    UnityEngine.Object.DestroyImmediate(kitPlayer);
                }

                DKPlayerController pc = go.AddComponent<DKPlayerController>();
                pc.data = k.player;
                pc.model = model;
                pc.runTrail = trail;
                pc.footsteps = footsteps;

                if (animator != null)
                {
                    animator.runtimeAnimatorController = DKAnimatorFactory.PlayerController();
                    DKAnimatorBridge bridge = go.AddComponent<DKAnimatorBridge>();
                    bridge.player = pc;
                    bridge.animator = animator;
                }

                return go;
            });
        }

        /// <summary>
        /// Prefabs are never rebuilt (designer edits survive), so kit updates to the HUD and screens
        /// need this explicit step. It replaces the HUD/screens inside the Game Manager prefab with the current default layout.
        /// </summary>
        [MenuItem("Design Kit/Rebuild HUD & Screens (Game Manager prefab)", false, 4)]
        public static void RebuildHud()
        {
            if (Load("DK Game Manager") == null)
            {
                EditorUtility.DisplayDialog("Design Kit", "No Game Manager prefab yet. Run Design Kit > Build Everything first.", "OK");
                return;
            }

            if (!EditorUtility.DisplayDialog("Design Kit",
                    "Replace the HUD and screens in the 'DK Game Manager' prefab with the kit's current default layout?\n\n" +
                    "Changes you made to the HUD boxes are lost. Then run Build Everything (or Rebuild Current Learner Scene).",
                    "Rebuild HUD", "Cancel")) return;

            GameObject root = PrefabUtility.LoadPrefabContents(PathOf("DK Game Manager"));
            try
            {
                DKScreens screens = root.GetComponentInChildren<DKScreens>(true);
                if (screens != null) screens.BuildDefaultLayout();
                PrefabUtility.SaveAsPrefabAsset(root, PathOf("DK Game Manager"));
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }

            Debug.Log("[Design Kit] HUD & screens rebuilt in the Game Manager prefab.");
        }

        public static GameObject GameManager(DKAssetFactory.Kit k)
        {
            return GetOrBuild("DK Game Manager", () =>
            {
                GameObject go = new GameObject("DK Game Manager");
                DKGame game = go.AddComponent<DKGame>();
                game.feel = k.feel;
                GameObject screens = new GameObject("Screens & HUD");
                screens.transform.SetParent(go.transform, false);
                screens.AddComponent<DKScreens>().BuildDefaultLayout();
                return go;
            }, 2);
        }

        public static GameObject Coin(DKAssetFactory.Kit k)
        {
            return GetOrBuild("DK Coin", () =>
            {
                GameObject go = InstantiateKit("Coin");
                if (go == null)
                {
                    go = new GameObject("DK Coin");
                    Shape(PrimitiveType.Cylinder, "Model", go.transform, new Vector3(0f, 0.5f, 0f), new Vector3(0.6f, 0.05f, 0.6f), k.goal, false)
                        .transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                }

                RemoveKitScript(go, "Coin");
                DKCollectible c = go.AddComponent<DKCollectible>();
                c.item = k.coin;
                c.onlyOnce = true;
                for (int i = 0; i < go.transform.childCount; i++)
                {
                    Transform child = go.transform.GetChild(i);
                    if (child.GetComponentInChildren<ParticleSystem>() == null)
                    {
                        c.visual = child;
                        break;
                    }
                }

                if (go.GetComponent<Collider>() == null)
                {
                    SphereCollider s = go.AddComponent<SphereCollider>();
                    s.radius = 0.6f;
                    s.center = new Vector3(0f, 0.5f, 0f);
                    s.isTrigger = true;
                }

                return go;
            });
        }

        public static GameObject FallingPlatform(DKAssetFactory.Kit k)
        {
            return GetOrBuild("DK Falling Platform", () =>
            {
                GameObject go = InstantiateKit("Platform Falling");
                if (go == null)
                {
                    go = new GameObject("DK Falling Platform");
                    Cube("Model", go.transform, new Vector3(0f, -0.25f, 0f), new Vector3(2f, 0.5f, 2f), k.path);
                }

                RemoveKitScript(go, "PlatformFalling");
                go.AddComponent<DKFallingPlatform>().data = k.falling;
                return go;
            });
        }

        public static GameObject MovingPlatform(DKAssetFactory.Kit k)
        {
            return GetOrBuild("DK Moving Platform", () =>
            {
                GameObject go = new GameObject("DK Moving Platform");
                GameObject model = InstantiateKit("Platform");
                if (model != null)
                {
                    model.transform.SetParent(go.transform, false);
                }
                else
                {
                    Cube("Model", go.transform, new Vector3(0f, -0.25f, 0f), new Vector3(3f, 0.5f, 3f), k.path);
                }

                DKMover mover = go.AddComponent<DKMover>();
                mover.data = k.moverPlatform;
                mover.points = new System.Collections.Generic.List<Vector3> { Vector3.zero, new Vector3(5f, 0f, 0f) };
                return go;
            });
        }

        public static GameObject DangerPool(DKAssetFactory.Kit k)
        {
            return GetOrBuild("DK Danger Pool", () =>
            {
                GameObject go = new GameObject("DK Danger Pool");
                Cube("Surface", go.transform, new Vector3(0f, 0.05f, 0f), new Vector3(4f, 0.1f, 4f), k.danger, false);
                BoxCollider trigger = go.AddComponent<BoxCollider>();
                trigger.isTrigger = true;
                trigger.size = new Vector3(4f, 0.6f, 4f);
                trigger.center = new Vector3(0f, 0.3f, 0f);
                go.AddComponent<DKHazard>().data = k.dangerPool;
                return go;
            });
        }

        public static GameObject KillZone()
        {
            return GetOrBuild("DK Kill Zone", () =>
            {
                GameObject go = new GameObject("DK Kill Zone");
                BoxCollider box = go.AddComponent<BoxCollider>();
                box.isTrigger = true;
                box.size = new Vector3(400f, 2f, 400f);
                go.AddComponent<DKKillZone>();
                return go;
            });
        }

        public static GameObject Bridge(DKAssetFactory.Kit k)
        {
            return GetOrBuild("DK Bridge", () =>
            {
                GameObject go = new GameObject("DK Bridge");
                for (int i = 0; i < 6; i++)
                {
                    Cube("Plank " + (i + 1), go.transform, new Vector3(i * 1f + 0.5f, -0.15f, 0f), new Vector3(0.9f, 0.3f, 2.4f), k.bridge);
                }

                DKShowHide sh = go.AddComponent<DKShowHide>();
                sh.effect = DKShowHide.Effect.AppearWhenActive;
                sh.feedback = k.fbUnlock;
                return go;
            });
        }

        public static GameObject Goal(DKAssetFactory.Kit k)
        {
            return GetOrBuild("DK Goal Flag", () =>
            {
                GameObject go = InstantiateKit("Flag");
                if (go == null)
                {
                    go = new GameObject("DK Goal Flag");
                    Cube("Pole", go.transform, new Vector3(0f, 1.5f, 0f), new Vector3(0.15f, 3f, 0.15f), k.white, false);
                    Cube("Flag", go.transform, new Vector3(0.5f, 2.5f, 0f), new Vector3(0.9f, 0.6f, 0.05f), k.goal, false);
                }

                BoxCollider trigger = go.AddComponent<BoxCollider>();
                trigger.isTrigger = true;
                trigger.size = new Vector3(1.6f, 3f, 1.6f);
                trigger.center = new Vector3(0f, 1.5f, 0f);
                DKGoal goal = go.AddComponent<DKGoal>();
                goal.feedback = k.fbGoal;
                return go;
            });
        }

        public static GameObject StartPoint()
        {
            return Empty("DK Start Point", go => { go.AddComponent<DKStartPoint>(); });
        }

        public static GameObject Signpost(DKAssetFactory.Kit k)
        {
            return GetOrBuild("DK Signpost", () =>
            {
                GameObject go = new GameObject("DK Signpost");
                GameObject card = Cube("Card", go.transform, new Vector3(0f, 0f, 0.03f), new Vector3(4.4f, 2f, 0.02f), k.card, false);
                DKSignpost s = go.AddComponent<DKSignpost>();
                s.SetBacking(card.transform);
                return go;
            });
        }

        public static GameObject AnswerPlatform(DKAssetFactory.Kit k)
        {
            return GetOrBuild("DK Answer Platform", () =>
            {
                GameObject go = new GameObject("DK Answer Platform");
                Cube("Surface", go.transform, new Vector3(0f, -0.2f, 0f), new Vector3(2f, 0.4f, 2f), k.answer);
                go.AddComponent<DKAnswerPlatform>();
                return go;
            });
        }
    }
}
