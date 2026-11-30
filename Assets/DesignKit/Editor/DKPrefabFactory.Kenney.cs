using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace DepaGame.DesignKit.Editor
{
    /// <summary>
    /// Kit v2 prefabs built from the Kenney packs in Assets/_StarterKit/3rdParty/KenneyNL
    /// (Platformer Kit, Prototype Kit, Blaster Kit, Brick Kit, Mini Dungeon).
    /// Pieces that used blockout shapes (lever, enemy, checkpoint, spikes…) are upgraded once (version 2).
    /// If a model is missing, the old blockout shape is used, so the kit still works.
    /// </summary>
    public static partial class DKPrefabFactory
    {
        private const int V2 = 2;
        private const int V3 = 3;
        private const int V4 = 4;

        // ---------------------------------------------------------------- helpers

        /// <summary>Places a Kenney model (as a nested model prefab) under parent. Returns null if the pack is missing.</summary>
        public static GameObject KModel(string pack, string model, Transform parent, Vector3 localPos, float scale, float yaw = 0f)
        {
            GameObject asset = DKAssetFactory.KModel(pack, model);
            if (asset == null)
            {
                Debug.LogWarning("[Design Kit] Kenney model not found: " + pack + "/" + model + ". Using a blockout shape.");
                return null;
            }

            GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(asset);
            go.name = "Model · " + model;
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            go.transform.localScale = Vector3.one * scale;
            return go;
        }

        /// <summary>Finds a child anywhere below root by name (glTF node names, e.g. "handle", "lid").</summary>
        public static Transform FindDeep(Transform root, string name)
        {
            if (root == null) return null;
            if (root.name == name) return root;
            for (int i = 0; i < root.childCount; i++)
            {
                Transform t = FindDeep(root.GetChild(i), name);
                if (t != null) return t;
            }

            return null;
        }

        /// <summary>
        /// Kit v3: a plate or button top that changes colour gets the kit's white "State colour" material, so the state colour
        /// (Game Feel Data: idle orange → pressed green) shows true instead of being multiplied into the model's red texture.
        /// </summary>
        private static void StateTop(Transform top, DKAssetFactory.Kit k)
        {
            if (top == null || k.stateTop == null) return;
            Renderer r = top.GetComponent<Renderer>();
            if (r == null) return;
            Material[] mats = new Material[Mathf.Max(1, r.sharedMaterials.Length)];
            for (int i = 0; i < mats.Length; i++) mats[i] = k.stateTop;
            r.sharedMaterials = mats;
        }

        /// <summary>
        /// Kit v3: indicators (checkpoint ring, socket light, grid cells) are signs, not scenery: unlit, so they keep their full
        /// colour in shadow, and they neither cast nor receive shadows. keepTexture copies the model's own colours.
        /// </summary>
        private static void Indicator(GameObject root, Material plain, bool keepTexture)
        {
            if (root == null) return;
            Renderer[] rs = root.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < rs.Length; i++)
            {
                Renderer r = rs[i];
                Material[] src = r.sharedMaterials;
                Material[] mats = new Material[src.Length];
                for (int m = 0; m < src.Length; m++) mats[m] = keepTexture ? UnlitCopy(src[m], plain) : plain;
                r.sharedMaterials = mats;
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                r.receiveShadows = false;
            }
        }

        private static readonly string[] k_TextureProps = { "baseColorTexture", "_BaseMap", "_MainTex", "_BaseColorMap" };

        /// <summary>An unlit copy of a model material (same texture), saved next to the kit's materials.</summary>
        private static Material UnlitCopy(Material src, Material fallback)
        {
            if (src == null) return fallback;
            Texture tex = null;
            for (int i = 0; i < k_TextureProps.Length && tex == null; i++)
            {
                if (src.HasProperty(k_TextureProps[i])) tex = src.GetTexture(k_TextureProps[i]);
            }

            if (tex == null) return fallback;
            string path = DKAssetFactory.MaterialRoot + "/Indicator_" + tex.name + " (unlit).mat";
            Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m != null) return m;
            Shader unlit = Shader.Find("Universal Render Pipeline/Unlit");
            if (unlit == null) return fallback;
            m = new Material(unlit);
            m.SetTexture("_BaseMap", tex);
            m.SetColor("_BaseColor", Color.white);
            AssetDatabase.CreateAsset(m, path);
            return m;
        }

        private static BoxCollider Box(GameObject go, Vector3 size, Vector3 center, bool trigger)
        {
            BoxCollider b = go.AddComponent<BoxCollider>();
            b.size = size;
            b.center = center;
            b.isTrigger = trigger;
            return b;
        }

        // ---------------------------------------------------------------- upgraded pieces (v2)

        private static GameObject Pickup(string name, DKItemData item, string model, float scale, float y, Material fallbackMat, Vector3 fallbackScale)
        {
            return GetOrBuild(name, () =>
            {
                GameObject go = new GameObject(name);
                GameObject visual = KModel("Platformer-Kit", model, go.transform, new Vector3(0f, y, 0f), scale);
                if (visual == null)
                {
                    visual = Cube("Model", go.transform, new Vector3(0f, 0.6f, 0f), fallbackScale, fallbackMat, false);
                    visual.transform.localRotation = Quaternion.Euler(45f, 0f, 45f);
                }

                Box(go, new Vector3(1.1f, 1.2f, 1.1f), new Vector3(0f, 0.6f, 0f), true);
                DKCollectible c = go.AddComponent<DKCollectible>();
                c.item = item;
                c.onlyOnce = true;
                c.visual = visual.transform;
                return go;
            }, V2);
        }

        public static GameObject Gem(DKAssetFactory.Kit k)
        {
            if (k.gem.pickupFeedback == k.fbCoin)
            {
                k.gem.pickupFeedback = k.fbGem;
                EditorUtility.SetDirty(k.gem);
            }

            return Pickup("DK Gem", k.gem, "jewel", 2.2f, 0.15f, k.gemMat, new Vector3(0.45f, 0.45f, 0.45f));
        }

        public static GameObject Key(DKAssetFactory.Kit k)
        {
            return Pickup("DK Key", k.key, "key", 2.8f, 0.3f, k.interactive, new Vector3(0.25f, 0.7f, 0.25f));
        }

        public static GameObject BouncePad(DKAssetFactory.Kit k)
        {
            return GetOrBuild("DK Bounce Pad", () =>
            {
                GameObject go = new GameObject("DK Bounce Pad");
                Box(go, new Vector3(1.6f, 0.8f, 1.6f), new Vector3(0f, 0.4f, 0f), false);
                GameObject visual = new GameObject("Visual");
                visual.transform.SetParent(go.transform, false);
                if (KModel("Platformer-Kit", "spring", visual.transform, Vector3.zero, 2.4f) == null)
                {
                    Shape(PrimitiveType.Cylinder, "Base", visual.transform, new Vector3(0f, 0.1f, 0f), new Vector3(1.6f, 0.1f, 1.6f), k.wall, false);
                    Shape(PrimitiveType.Cylinder, "Top", visual.transform, new Vector3(0f, 0.3f, 0f), new Vector3(1.3f, 0.08f, 1.3f), k.gemMat, false);
                }

                DKBouncePad pad = go.AddComponent<DKBouncePad>();
                pad.data = k.bounce;
                pad.visual = visual.transform;
                return go;
            }, V2);
        }

        public static GameObject Spikes(DKAssetFactory.Kit k)
        {
            return GetOrBuild("DK Spikes", () =>
            {
                GameObject go = new GameObject("DK Spikes");
                if (KModel("Platformer-Kit", "trap-spikes-large", go.transform, Vector3.zero, 2.6f) == null)
                {
                    Cube("Base", go.transform, new Vector3(0f, 0.1f, 0f), new Vector3(2f, 0.2f, 2f), k.danger);
                }

                Box(go, new Vector3(2f, 0.8f, 2f), new Vector3(0f, 0.45f, 0f), true);
                go.AddComponent<DKHazard>().data = k.spikes;
                return go;
            }, V2);
        }

        public static GameObject Enemy(DKAssetFactory.Kit k)
        {
            return GetOrBuild("DK Enemy", () =>
            {
                GameObject go = new GameObject("DK Enemy");
                string modelPath = DKAssetFactory.Kenney + "Mini-Dungeon/Models/character-orc.glb";
                GameObject body = KModel("Mini-Dungeon", "character-orc", go.transform, Vector3.zero, 1.4f);
                Animator animator = null;
                if (body != null)
                {
                    body.name = "Body (swap for your own model)";
                    animator = body.GetComponentInChildren<Animator>();
                    if (animator == null) animator = body.AddComponent<Animator>();
                    animator.runtimeAnimatorController = DKAnimatorFactory.EnemyController(modelPath);
                }
                else
                {
                    GameObject blob = Shape(PrimitiveType.Sphere, "Body (swap for your own model)", go.transform, new Vector3(0f, 0.45f, 0f), new Vector3(1f, 0.8f, 1f), k.enemy, false);
                    Shape(PrimitiveType.Sphere, "Eye L", blob.transform, new Vector3(-0.2f, 0.15f, 0.42f), new Vector3(0.18f, 0.22f, 0.1f), k.white, false);
                    Shape(PrimitiveType.Sphere, "Eye R", blob.transform, new Vector3(0.2f, 0.15f, 0.42f), new Vector3(0.18f, 0.22f, 0.1f), k.white, false);
                }

                Box(go, new Vector3(1f, 1.2f, 1f), new Vector3(0f, 0.6f, 0f), true);
                DKPatrolEnemy e = go.AddComponent<DKPatrolEnemy>();
                e.data = k.orc;
                e.patrolDirection = Vector3.right;
                e.animator = animator;
                return go;
            });
        }

        public static GameObject PressurePlate(DKAssetFactory.Kit k)
        {
            return GetOrBuild("DK Pressure Plate", () =>
            {
                GameObject go = new GameObject("DK Pressure Plate");
                GameObject model = KModel("Platformer-Kit", "button-square", go.transform, Vector3.zero, 2.6f);
                Transform top = model != null ? FindDeep(model.transform, "button") : null;
                if (top == null)
                {
                    Shape(PrimitiveType.Cylinder, "Base", go.transform, new Vector3(0f, 0.04f, 0f), new Vector3(1.8f, 0.04f, 1.8f), k.wall, false);
                    top = Shape(PrimitiveType.Cylinder, "Top", go.transform, new Vector3(0f, 0.12f, 0f), new Vector3(1.4f, 0.05f, 1.4f), k.interactive, false).transform;
                }

                Box(go, new Vector3(1.6f, 0.8f, 1.6f), new Vector3(0f, 0.4f, 0f), true);
                StateTop(top, k);
                DKPressurePlate plate = go.AddComponent<DKPressurePlate>();
                plate.who = DKWho.PlayerOrRigidbody;
                plate.plateTop = top;
                plate.feedback = k.fbPress;
                return go;
            }, V3);
        }

        public static GameObject Lever(DKAssetFactory.Kit k)
        {
            return GetOrBuild("DK Lever", () =>
            {
                GameObject go = new GameObject("DK Lever");
                GameObject model = KModel("Platformer-Kit", "lever", go.transform, Vector3.zero, 2.2f);
                Transform handle = model != null ? FindDeep(model.transform, "handle") : null;
                if (handle == null)
                {
                    Cube("Base", go.transform, new Vector3(0f, 0.2f, 0f), new Vector3(0.8f, 0.4f, 0.5f), k.wall);
                    GameObject pivot = new GameObject("Pivot");
                    pivot.transform.SetParent(go.transform, false);
                    pivot.transform.localPosition = new Vector3(0f, 0.4f, 0f);
                    Cube("Stick", pivot.transform, new Vector3(0f, 0.45f, 0f), new Vector3(0.12f, 0.9f, 0.12f), k.interactive, false);
                    Shape(PrimitiveType.Sphere, "Knob", pivot.transform, new Vector3(0f, 0.95f, 0f), new Vector3(0.25f, 0.25f, 0.25f), k.interactive, false);
                    handle = pivot.transform;
                }
                else
                {
                    Box(go, new Vector3(1.3f, 0.75f, 1f), new Vector3(0f, 0.37f, 0f), false);
                }

                DKInteractable it = go.AddComponent<DKInteractable>();
                it.prompt = "Press E to pull the lever";
                it.lever = handle;
                it.feedback = k.fbLever;
                go.AddComponent<DKSignifier>();
                return go;
            }, V2);
        }

        public static GameObject Door(DKAssetFactory.Kit k)
        {
            return GetOrBuild("DK Door", () =>
            {
                GameObject go = new GameObject("DK Door");
                GameObject model = KModel("Mini-Dungeon", "gate", go.transform, Vector3.zero, 4f, 90f);
                if (model == null) Cube("Panel", go.transform, new Vector3(0f, 1.5f, 0f), new Vector3(0.4f, 3f, 3f), k.wall);
                else Box(go, new Vector3(0.6f, 3f, 3.2f), new Vector3(0f, 1.5f, 0f), false);
                DKMover m = go.AddComponent<DKMover>();
                m.data = k.moverDoor;
                m.points = new List<Vector3> { Vector3.zero, new Vector3(0f, 3.2f, 0f) };
                return go;
            }, V2);
        }

        public static GameObject PushBox(DKAssetFactory.Kit k)
        {
            return GetOrBuild("DK Push Box", () =>
            {
                GameObject go;
                if (DKAssetFactory.KModel("Platformer-Kit", "crate") != null)
                {
                    go = new GameObject("DK Push Box");
                    KModel("Platformer-Kit", "crate", go.transform, new Vector3(0f, -0.5f, 0f), 2f);
                    Box(go, Vector3.one, Vector3.zero, false);
                }
                else
                {
                    go = Cube("DK Push Box", null, Vector3.zero, new Vector3(1f, 1f, 1f), k.box);
                }

                Rigidbody rb = go.AddComponent<Rigidbody>();
                rb.mass = 2f;
                rb.interpolation = RigidbodyInterpolation.Interpolate;
                return go;
            }, V2);
        }

        public static GameObject Checkpoint(DKAssetFactory.Kit k)
        {
            return GetOrBuild("DK Checkpoint", () =>
            {
                GameObject go = new GameObject("DK Checkpoint");
                GameObject ring = KModel("Prototype-Kit", "indicator-round-a", go.transform, new Vector3(0f, 0.01f, 0f), 1.8f);
                GameObject flag = KModel("Platformer-Kit", "flag", go.transform, Vector3.zero, 2f);
                DKCheckpoint cp;
                if (ring != null && flag != null)
                {
                    Indicator(ring, k.indicator, true);
                    Transform spin = FindDeep(ring.transform, "rotate-y");
                    if (spin != null)
                    {
                        DKSpin s = spin.gameObject.AddComponent<DKSpin>();
                        s.axis = Vector3.up;
                        s.degreesPerSecond = 45f;
                    }

                    cp = go.AddComponent<DKCheckpoint>();
                    cp.flag = flag.transform;
                    cp.flagStyle = DKCheckpoint.FlagStyle.Pop;
                }
                else
                {
                    if (ring != null) Object.DestroyImmediate(ring);
                    if (flag != null) Object.DestroyImmediate(flag);
                    Cube("Pole", go.transform, new Vector3(0f, 1f, 0f), new Vector3(0.12f, 2f, 0.12f), k.white, false);
                    GameObject cube = Cube("Flag", go.transform, new Vector3(0.35f, 0.7f, 0f), new Vector3(0.6f, 0.4f, 0.05f), k.bridge, false);
                    Shape(PrimitiveType.Cylinder, "Pad", go.transform, new Vector3(0f, 0.03f, 0f), new Vector3(1.6f, 0.03f, 1.6f), k.bridge, false);
                    cp = go.AddComponent<DKCheckpoint>();
                    cp.flag = cube.transform;
                }

                Box(go, new Vector3(2f, 3f, 2f), new Vector3(0f, 1.5f, 0f), true);
                cp.onlyOnce = true;
                cp.feedback = k.fbCheckpoint;
                return go;
            }, V3);
        }

        // ---------------------------------------------------------------- new pieces (Traps & Tools, Blaster, Bricks, Rope, Prototype)

        public static void BuildKenneyPieces(DKAssetFactory.Kit k)
        {
            GameObject coin = Load("DK Coin");
            SpikeTrap(k);
            Saw(k);
            Conveyor(k);
            Ladder(k);
            Crate(k, coin);
            Chest(k, coin);
            GameObject dart = Dart(k);
            if (k.blaster.dartPrefab == null && dart != null)
            {
                k.blaster.dartPrefab = dart;
                EditorUtility.SetDirty(k.blaster);
            }

            Blaster(k);
            GameObject fragment = TargetFragment();
            Target(k, fragment);
            GameObject brick = Brick(k);
            BrickPile(k, brick);
            BuildGrid(k);
            Rope(k);
            RopeSocket(k);
            NumberBlock(k);
            AnswerSlot(k);
            FloorButton(k);
            SlidingDoor(k);
        }

        public static GameObject SpikeTrap(DKAssetFactory.Kit k)
        {
            return GetOrBuild("DK Spike Trap (timed)", () =>
            {
                GameObject go = new GameObject("DK Spike Trap (timed)");
                GameObject model = KModel("Platformer-Kit", "trap-spikes-large", go.transform, Vector3.zero, 2.6f);
                Transform spikes = model != null ? FindDeep(model.transform, "spikes") : null;
                if (spikes == null)
                {
                    Cube("Base", go.transform, new Vector3(0f, 0.1f, 0f), new Vector3(2f, 0.2f, 2f), k.wall);
                    spikes = Cube("Spikes", go.transform, new Vector3(0f, -0.1f, 0f), new Vector3(1.6f, 0.4f, 1.6f), k.danger, false).transform;
                }
                else
                {
                    // Start hidden inside the base; the trap raises them on its rhythm.
                    spikes.localPosition += Vector3.down * 0.16f;
                }

                Box(go, new Vector3(2f, 0.8f, 2f), new Vector3(0f, 0.45f, 0f), true);
                DKTimedTrap trap = go.AddComponent<DKTimedTrap>();
                trap.data = k.spikes;
                trap.timing = k.trapTiming;
                trap.spikes = spikes;
                return go;
            });
        }

        public static GameObject Saw(DKAssetFactory.Kit k)
        {
            return GetOrBuild("DK Saw", () =>
            {
                GameObject go = new GameObject("DK Saw");
                GameObject blade = KModel("Platformer-Kit", "saw", go.transform, new Vector3(0f, 0.9f, 0f), 2f);
                if (blade == null)
                {
                    blade = Shape(PrimitiveType.Cylinder, "Blade", go.transform, new Vector3(0f, 0.9f, 0f), new Vector3(1.6f, 0.1f, 1.6f), k.danger, false);
                    blade.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                }

                DKSpin spin = blade.AddComponent<DKSpin>();
                spin.axis = ModelAxis(blade);
                spin.degreesPerSecond = 540f;
                Box(go, new Vector3(1.5f, 1.5f, 0.5f), new Vector3(0f, 0.9f, 0f), true);
                go.AddComponent<DKHazard>().data = k.saw;
                DKMover m = go.AddComponent<DKMover>();
                m.data = k.moverPlatform;
                m.points = new List<Vector3> { Vector3.zero, new Vector3(4f, 0f, 0f) };
                return go;
            });
        }

        // Kenney's saw lies in the XY plane (thin along Z); the blockout cylinder was turned to match.
        private static Vector3 ModelAxis(GameObject blade)
        {
            return blade.name.StartsWith("Model") ? Vector3.forward : Vector3.up;
        }

        public static GameObject Conveyor(DKAssetFactory.Kit k)
        {
            return GetOrBuild("DK Conveyor Belt", () =>
            {
                GameObject go = new GameObject("DK Conveyor Belt");
                DKConveyor c = go.AddComponent<DKConveyor>();
                c.data = k.conveyor;
                c.length = 4.5f;
                bool kenney = DKAssetFactory.KModel("Platformer-Kit", "conveyor-belt") != null;
                for (int i = 0; i < 3; i++)
                {
                    Vector3 pos = new Vector3(0f, 0f, -1.5f + i * 1.5f);
                    if (kenney)
                    {
                        GameObject tile = KModel("Platformer-Kit", "conveyor-belt", go.transform, pos, 1.5f);
                        Transform arrow = FindDeep(tile.transform, "arrow");
                        if (arrow != null) c.arrows.Add(arrow);
                    }
                    else
                    {
                        Cube("Belt " + (i + 1), go.transform, pos + new Vector3(0f, 0.2f, 0f), new Vector3(1.5f, 0.4f, 1.5f), k.wall, false);
                    }
                }

                Box(go, new Vector3(1.5f, 0.45f, 4.5f), new Vector3(0f, 0.225f, 0f), false);
                return go;
            });
        }

        public static GameObject Ladder(DKAssetFactory.Kit k)
        {
            return GetOrBuild("DK Ladder", () =>
            {
                GameObject go = new GameObject("DK Ladder");
                GameObject model = KModel("Platformer-Kit", "ladder", go.transform, Vector3.zero, 1f);
                if (model != null) model.transform.localScale = new Vector3(2f, 4f, 2f);
                else Cube("Ladder", go.transform, new Vector3(0f, 2f, 0f), new Vector3(1f, 4f, 0.1f), k.interactive, false);
                DKLadder ladder = go.AddComponent<DKLadder>();
                ladder.height = 4f;
                return go;
            });
        }

        public static GameObject Crate(DKAssetFactory.Kit k, GameObject coin)
        {
            return GetOrBuild("DK Crate (breakable)", () =>
            {
                GameObject go = new GameObject("DK Crate (breakable)");
                if (KModel("Platformer-Kit", "crate-item", go.transform, Vector3.zero, 2f) == null)
                {
                    Cube("Crate", go.transform, new Vector3(0f, 0.5f, 0f), Vector3.one, k.box, false);
                }

                Box(go, Vector3.one, new Vector3(0f, 0.5f, 0f), false);
                DKBreakable b = go.AddComponent<DKBreakable>();
                b.onlyOnce = true;
                b.feedback = k.fbCrateBreak;
                b.reward = coin;
                b.rewardCount = 3;
                return go;
            });
        }

        public static GameObject Chest(DKAssetFactory.Kit k, GameObject coin)
        {
            return GetOrBuild("DK Chest", () =>
            {
                GameObject go = new GameObject("DK Chest");
                GameObject model = KModel("Platformer-Kit", "chest", go.transform, Vector3.zero, 2.5f);
                Transform lid = model != null ? FindDeep(model.transform, "lid") : null;
                if (model == null)
                {
                    Cube("Box", go.transform, new Vector3(0f, 0.3f, 0f), new Vector3(1.2f, 0.6f, 0.9f), k.box, false);
                    GameObject pivot = new GameObject("Lid pivot");
                    pivot.transform.SetParent(go.transform, false);
                    pivot.transform.localPosition = new Vector3(0f, 0.6f, -0.45f);
                    Cube("Lid", pivot.transform, new Vector3(0f, 0.1f, 0.45f), new Vector3(1.2f, 0.2f, 0.9f), k.interactive, false);
                    lid = pivot.transform;
                }

                Box(go, new Vector3(1.3f, 0.8f, 1.3f), new Vector3(0f, 0.4f, 0f), false);
                DKChest chest = go.AddComponent<DKChest>();
                chest.lid = lid;
                chest.feedback = k.fbChest;
                chest.reward = coin;
                chest.rewardCount = 3;
                chest.lockedMessage = "Locked: you need a key.";
                go.AddComponent<DKSignifier>();
                return go;
            });
        }

        public static GameObject Dart(DKAssetFactory.Kit k)
        {
            return GetOrBuild("DK Foam Dart", () =>
            {
                GameObject go = new GameObject("DK Foam Dart");
                GameObject model = KModel("Blaster-Kit", "bullet-foam-thick", go.transform, Vector3.zero, 9f);
                if (model != null) model.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                else Shape(PrimitiveType.Capsule, "Dart", go.transform, Vector3.zero, new Vector3(0.12f, 0.25f, 0.12f), null, false).transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                // A short trail so a fast dart can be followed with the eye.
                TrailRenderer trail = go.AddComponent<TrailRenderer>();
                trail.time = 0.12f;
                trail.startWidth = 0.12f;
                trail.endWidth = 0f;
                trail.sharedMaterial = k.white;
                trail.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                go.AddComponent<DKDart>();
                return go;
            }, V2);
        }

        public static GameObject Blaster(DKAssetFactory.Kit k)
        {
            return GetOrBuild("DK Blaster", () =>
            {
                GameObject go = new GameObject("DK Blaster");
                GameObject pivot = new GameObject("Model pivot");
                pivot.transform.SetParent(go.transform, false);
                pivot.transform.localPosition = new Vector3(0f, 0.7f, 0f);
                if (KModel("Blaster-Kit", "blaster-a", pivot.transform, Vector3.zero, 2.5f, 180f) == null)
                {
                    Cube("Blaster", pivot.transform, Vector3.zero, new Vector3(0.25f, 0.3f, 0.9f), k.interactive, false);
                }

                GameObject muzzle = new GameObject("Muzzle");
                muzzle.transform.SetParent(pivot.transform, false);
                muzzle.transform.localPosition = new Vector3(0f, 0.2f, 1.1f);
                Box(go, new Vector3(1.2f, 1.4f, 1.2f), new Vector3(0f, 0.7f, 0f), true);
                DKBlaster b = go.AddComponent<DKBlaster>();
                b.data = k.blaster;
                b.model = pivot.transform;
                b.muzzle = muzzle.transform;
                go.AddComponent<DKSignifier>();
                DKOutline o = go.AddComponent<DKOutline>();
                o.show = DKOutline.When.PlayerIsNear;
                o.distance = 4f;
                return go;
            }, V3);
        }

        public static GameObject TargetFragment()
        {
            return GetOrBuild("DK Target Fragment", () =>
            {
                GameObject go = new GameObject("DK Target Fragment");
                if (KModel("Blaster-Kit", "target-fragment-large", go.transform, Vector3.zero, 4f) == null)
                {
                    Cube("Piece", go.transform, Vector3.zero, new Vector3(0.1f, 0.3f, 0.2f), null, false);
                }

                Box(go, new Vector3(0.15f, 0.6f, 0.4f), Vector3.zero, false);
                Rigidbody rb = go.AddComponent<Rigidbody>();
                rb.mass = 0.2f;
                return go;
            });
        }

        public static GameObject Target(DKAssetFactory.Kit k, GameObject fragment)
        {
            return GetOrBuild("DK Target", () =>
            {
                GameObject go = new GameObject("DK Target");
                Shape(PrimitiveType.Cylinder, "Stand", go.transform, new Vector3(0f, 0.5f, 0f), new Vector3(0.12f, 0.5f, 0.12f), k.wall, false);
                GameObject face = new GameObject("Target face");
                face.transform.SetParent(go.transform, false);
                face.transform.localPosition = new Vector3(0f, 1.25f, 0f);
                if (KModel("Blaster-Kit", "target-large", face.transform, Vector3.zero, 4f, 90f) == null)
                {
                    Shape(PrimitiveType.Cylinder, "Disc", face.transform, Vector3.zero, new Vector3(1.3f, 0.05f, 1.3f), k.danger, false).transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                }

                Box(go, new Vector3(1.4f, 1.4f, 0.4f), new Vector3(0f, 1.25f, 0f), true);
                DKTarget t = go.AddComponent<DKTarget>();
                t.model = face.transform;
                t.fragment = fragment;
                t.feedback = k.fbTargetBreak;
                t.onlyOnce = false;
                return go;
            });
        }

        public static GameObject Brick(DKAssetFactory.Kit k)
        {
            return GetOrBuild("DK Brick", () =>
            {
                GameObject go = new GameObject("DK Brick");
                if (KModel("Brick-Kit", "bevel-hq-brick-2x2", go.transform, Vector3.zero, 6.25f) == null)
                {
                    Cube("Brick", go.transform, new Vector3(0f, 0.35f, 0f), new Vector3(1f, 0.7f, 1f), k.box, false);
                }

                Box(go, new Vector3(1f, 0.69f, 1f), new Vector3(0f, 0.345f, 0f), false);
                Rigidbody rb = go.AddComponent<Rigidbody>();
                rb.mass = 1f;
                rb.interpolation = RigidbodyInterpolation.Interpolate;
                DKBrick b = go.AddComponent<DKBrick>();
                b.feedback = k.fbPickUp;
                b.dropFeedback = k.fbPutDown;
                return go;
            });
        }

        public static GameObject BrickPile(DKAssetFactory.Kit k, GameObject brick)
        {
            return GetOrBuild("DK Brick Pile", () =>
            {
                GameObject go = new GameObject("DK Brick Pile");
                Vector3[] spots = { new Vector3(-0.3f, 0f, 0f), new Vector3(0.55f, 0f, 0.2f), new Vector3(0.1f, 0.69f, 0.1f) };
                for (int i = 0; i < spots.Length; i++)
                {
                    GameObject m = KModel("Brick-Kit", "bevel-hq-brick-2x2", go.transform, spots[i], 6.25f, i * 20f);
                    if (m == null) Cube("Brick " + (i + 1), go.transform, spots[i] + new Vector3(0f, 0.35f, 0f), new Vector3(1f, 0.69f, 1f), k.box, false);
                }

                Box(go, new Vector3(1.9f, 1.4f, 1.4f), new Vector3(0.1f, 0.7f, 0.1f), false);
                DKBrickPile pile = go.AddComponent<DKBrickPile>();
                pile.brickPrefab = brick;
                pile.feedback = k.fbPickUp;
                go.AddComponent<DKSignifier>();
                return go;
            });
        }

        public static GameObject BuildGrid(DKAssetFactory.Kit k)
        {
            return GetOrBuild("DK Build Grid", () =>
            {
                GameObject go = new GameObject("DK Build Grid");
                DKBuildGrid g = go.AddComponent<DKBuildGrid>();
                g.cells = new Vector2Int(3, 2);
                g.cellSize = 1f;
                g.brickHeight = 0.69f;
                g.maxStack = 4;
                g.target = 6;
                g.placeFeedback = k.fbBrickPlace;
                Material cell = DKAssetFactory.Mat("Indicator yellow (unlit, no shadow)", DKPalette.Yellow, true);
                for (int x = 0; x < g.cells.x; x++)
                {
                    for (int z = 0; z < g.cells.y; z++)
                    {
                        GameObject marker = Cube("Cell marker " + x + "," + z, go.transform, new Vector3(x + 0.5f, 0.02f, z + 0.5f), new Vector3(0.9f, 0.04f, 0.9f), cell, false);
                        Indicator(marker, cell, false);
                    }
                }

                return go;
            }, V2);
        }

        public static GameObject Rope(DKAssetFactory.Kit k)
        {
            return GetOrBuild("DK Rope", () =>
            {
                GameObject go = new GameObject("DK Rope");
                Cube("Post", go.transform, new Vector3(0f, 0.7f, 0f), new Vector3(0.35f, 1.4f, 0.35f), k.wall);
                GameObject anchor = new GameObject("Anchor (rope tied here)");
                anchor.transform.SetParent(go.transform, false);
                anchor.transform.localPosition = new Vector3(0f, 1.3f, 0.25f);

                GameObject end = new GameObject("Rope End (carry me)");
                end.transform.SetParent(go.transform, false);
                end.transform.localPosition = new Vector3(0f, 0.3f, 1.5f);
                Shape(PrimitiveType.Cylinder, "Plug", end.transform, Vector3.zero, new Vector3(0.3f, 0.15f, 0.3f), k.interactive, false);
                Shape(PrimitiveType.Sphere, "Plug tip", end.transform, new Vector3(0f, 0.18f, 0f), new Vector3(0.22f, 0.22f, 0.22f), k.interactive, false);
                DKRopeEnd re = end.AddComponent<DKRopeEnd>();
                re.feedback = k.fbPickUp;
                re.dropFeedback = k.fbPutDown;
                end.AddComponent<DKSignifier>();

                LineRenderer line = go.AddComponent<LineRenderer>();
                line.sharedMaterial = k.rope;
                line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
                line.textureMode = LineTextureMode.Tile;
                DKRope rope = go.AddComponent<DKRope>();
                rope.data = k.ropeData;
                rope.anchor = anchor.transform;
                rope.end = re;
                re.rope = rope;
                return go;
            });
        }

        public static GameObject RopeSocket(DKAssetFactory.Kit k)
        {
            return GetOrBuild("DK Rope Socket", () =>
            {
                GameObject go = new GameObject("DK Rope Socket");
                Cube("Post", go.transform, new Vector3(0f, 0.5f, 0f), new Vector3(0.5f, 1f, 0.5f), k.wall);
                GameObject ring = Shape(PrimitiveType.Cylinder, "Socket light", go.transform, new Vector3(0f, 1.03f, 0f), new Vector3(0.6f, 0.04f, 0.6f), k.indicator, false);
                Indicator(ring, k.indicator, false);
                GameObject plug = new GameObject("Plug point");
                plug.transform.SetParent(go.transform, false);
                plug.transform.localPosition = new Vector3(0f, 1.15f, 0f);
                DKRopeSocket s = go.AddComponent<DKRopeSocket>();
                s.plugPoint = plug.transform;
                s.indicator = ring.GetComponent<Renderer>();
                s.feedback = k.fbRopePlug;
                return go;
            }, V2);
        }

        public static GameObject NumberBlock(DKAssetFactory.Kit k)
        {
            return GetOrBuild("DK Number Block (answer)", () =>
            {
                GameObject go = new GameObject("DK Number Block (answer)");
                if (KModel("Prototype-Kit", "crate-color", go.transform, new Vector3(0f, -0.5f, 0f), 2f) == null)
                {
                    Cube("Block", go.transform, Vector3.zero, Vector3.one, k.answer, false);
                }

                Box(go, Vector3.one, Vector3.zero, false);
                Rigidbody rb = go.AddComponent<Rigidbody>();
                rb.mass = 2f;
                rb.interpolation = RigidbodyInterpolation.Interpolate;
                DKCarryable c = go.AddComponent<DKCarryable>();
                c.prompt = "Press E to pick up";
                c.feedback = k.fbPickUp;
                c.dropFeedback = k.fbPutDown;
                DKAnswer a = go.AddComponent<DKAnswer>();
                a.label = "7";
                a.value = 7f;
                return go;
            });
        }

        public static GameObject AnswerSlot(DKAssetFactory.Kit k)
        {
            return GetOrBuild("DK Answer Slot", () =>
            {
                GameObject go = new GameObject("DK Answer Slot");
                GameObject model = KModel("Prototype-Kit", "button-floor-square", go.transform, Vector3.zero, 1.6f);
                Transform top = model != null ? FindDeep(model.transform, "button") : null;
                if (top == null) top = Cube("Slot", go.transform, new Vector3(0f, 0.05f, 0f), new Vector3(1.5f, 0.1f, 1.5f), k.interactive, false).transform;
                Box(go, new Vector3(1.5f, 1.2f, 1.5f), new Vector3(0f, 0.6f, 0f), true);
                StateTop(top, k);
                DKAnswerSlot slot = go.AddComponent<DKAnswerSlot>();
                slot.indicator = top.GetComponent<Renderer>();
                slot.feedback = k.fbPress;
                return go;
            }, V2);
        }

        public static GameObject FloorButton(DKAssetFactory.Kit k)
        {
            return GetOrBuild("DK Floor Button", () =>
            {
                GameObject go = new GameObject("DK Floor Button");
                GameObject model = KModel("Prototype-Kit", "button-floor-round", go.transform, Vector3.zero, 3f);
                Transform top = model != null ? FindDeep(model.transform, "button") : null;
                if (top == null) top = Shape(PrimitiveType.Cylinder, "Top", go.transform, new Vector3(0f, 0.1f, 0f), new Vector3(1.2f, 0.05f, 1.2f), k.interactive, false).transform;
                Box(go, new Vector3(1.4f, 0.8f, 1.4f), new Vector3(0f, 0.4f, 0f), true);
                StateTop(top, k);
                DKPressurePlate p = go.AddComponent<DKPressurePlate>();
                p.who = DKWho.PlayerOrRigidbody;
                p.plateTop = top;
                p.feedback = k.fbPress;
                return go;
            }, V2);
        }

        public static GameObject SlidingDoor(DKAssetFactory.Kit k)
        {
            return GetOrBuild("DK Sliding Door", () =>
            {
                GameObject go = new GameObject("DK Sliding Door");
                DKSlidingDoor door = go.AddComponent<DKSlidingDoor>();
                door.openFeedback = k.fbUnlock;
                GameObject model = KModel("Prototype-Kit", "door-sliding-double", go.transform, Vector3.zero, 3.6f);
                Transform left = model != null ? FindDeep(model.transform, "door-left") : null;
                Transform right = model != null ? FindDeep(model.transform, "door-right") : null;
                if (left == null || right == null)
                {
                    left = Cube("Panel L", go.transform, new Vector3(0f, 1.45f, -0.8f), new Vector3(0.3f, 2.9f, 1.6f), k.wall, false).transform;
                    right = Cube("Panel R", go.transform, new Vector3(0f, 1.45f, 0.8f), new Vector3(0.3f, 2.9f, 1.6f), k.wall, false).transform;
                    door.panels.Add(new DKSlidingDoor.Panel { transform = left, openOffset = new Vector3(0f, 0f, -1.6f) });
                    door.panels.Add(new DKSlidingDoor.Panel { transform = right, openOffset = new Vector3(0f, 0f, 1.6f) });
                    Box(left.gameObject, Vector3.one, Vector3.zero, false);
                    Box(right.gameObject, Vector3.one, Vector3.zero, false);
                }
                else
                {
                    door.panels.Add(new DKSlidingDoor.Panel { transform = left, openOffset = new Vector3(0f, 0f, -0.44f) });
                    door.panels.Add(new DKSlidingDoor.Panel { transform = right, openOffset = new Vector3(0f, 0f, 0.44f) });
                    Box(left.gameObject, new Vector3(0.35f, 0.8f, 0.45f), new Vector3(0f, 0.4f, -0.225f), false);
                    Box(right.gameObject, new Vector3(0.35f, 0.8f, 0.45f), new Vector3(0f, 0.4f, 0.225f), false);
                }

                return go;
            });
        }
    }
}
