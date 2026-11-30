using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace DepaGame.DesignKit.Editor
{
    /// <summary>
    /// Creates the sample DATA ASSETS (L3.4), materials and switch/variable assets the learner scenes use.
    /// Existing assets are never overwritten, so designers can tune them and rebuild safely.
    /// </summary>
    public static class DKAssetFactory
    {
        public const string Root = "Assets/DesignKit";
        public const string DataRoot = Root + "/Data";
        public const string MaterialRoot = Root + "/Materials";
        public const string PrefabRoot = Root + "/Prefabs";
        public const string AnimationRoot = Root + "/Animation";
        public const string SceneRoot = "Assets/Scenes";

        public const string KitRoot = "Assets/_StarterKit";
        public const string KitModels = KitRoot + "/3rdParty/KenneyNL/Starter-Kit-3D-Platformer/models/";
        public const string KitSounds = KitRoot + "/3rdParty/KenneyNL/Starter-Kit-3D-Platformer/sounds/";
        public const string KitPrefabs = KitRoot + "/Prefabs/";
        public const string KitParticles = KitRoot + "/Art/Particles/";
        public const string KitSkybox = KitRoot + "/Art/Materials/Skybox.mat";
        /// <summary>Kenney asset packs (models, audio, UI, particles), one folder per pack.</summary>
        public const string Kenney = KitRoot + "/3rdParty/KenneyNL/";

        // ---------------------------------------------------------------- generic helpers

        public static void EnsureFolder(string path)
        {
            path = path.Replace('\\', '/').TrimEnd('/');
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        /// <summary>Loads the asset at path, or creates it and runs init ONCE (never overwrites tuning).</summary>
        public static T GetOrCreate<T>(string path, Action<T> init) where T : ScriptableObject
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null) return asset;
            EnsureFolder(Path.GetDirectoryName(path));
            asset = ScriptableObject.CreateInstance<T>();
            if (init != null) init(asset);
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        public static string DefaultFolderFor(Type type)
        {
            if (typeof(DKSwitch).IsAssignableFrom(type) || typeof(DKVariable).IsAssignableFrom(type)) return DataRoot + "/Switches & Variables";
            if (type == typeof(DKRopeData)) return DataRoot + "/Puzzle";
            if (type == typeof(DKTrapTimingData)) return DataRoot + "/Hazards";
            if (type == typeof(DKConveyorData)) return DataRoot + "/Platforms";
            if (type == typeof(DKBlasterData)) return DataRoot + "/Gameplay";
            if (type == typeof(DKFeedbackData)) return DataRoot + "/Feedback";
            if (type == typeof(DKPlayerData)) return DataRoot + "/Player";
            if (type == typeof(DKItemData)) return DataRoot + "/Items";
            if (type == typeof(DKEnemyData)) return DataRoot + "/Enemies";
            if (type == typeof(DKHazardData)) return DataRoot + "/Hazards";
            if (type == typeof(DKLevelData)) return DataRoot + "/Levels";
            if (type == typeof(DKMoverData) || type == typeof(DKFallingPlatformData) || type == typeof(DKBouncePadData)) return DataRoot + "/Platforms";
            if (type == typeof(DKChallengeData) || type == typeof(DKLearningObjective) || type == typeof(DKBadge)) return DataRoot + "/Learning";
            if (type == typeof(DKAssetSpecData)) return DataRoot + "/Asset Specs";
            return DataRoot;
        }

        public static string PrefixFor(Type type)
        {
            if (type == typeof(DKSwitch)) return "Switch_";
            if (type == typeof(DKVariable)) return "Var_";
            if (type == typeof(DKFeedbackData)) return "Feedback_";
            if (type == typeof(DKItemData)) return "Item_";
            if (type == typeof(DKEnemyData)) return "Enemy_";
            if (type == typeof(DKHazardData)) return "Hazard_";
            if (type == typeof(DKLevelData)) return "Level_";
            if (type == typeof(DKMoverData)) return "Mover_";
            if (type == typeof(DKFallingPlatformData)) return "FallingPlatform_";
            if (type == typeof(DKBouncePadData)) return "BouncePad_";
            if (type == typeof(DKChallengeData)) return "Challenge_";
            return DKEditorUI.NiceName(type).Replace(" ", "") + "_";
        }

        public static AudioClip Sound(string file)
        {
            return AssetDatabase.LoadAssetAtPath<AudioClip>(KitSounds + file);
        }

        /// <summary>A clip from one of the Kenney audio packs, e.g. KSound("Audio-rpg-audio/doorOpen_1").</summary>
        public static AudioClip KSound(string pathInKenney)
        {
            AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(Kenney + pathInKenney + ".ogg");
            if (clip == null) Debug.LogWarning("[Design Kit] Sound not found: " + pathInKenney);
            return clip;
        }

        /// <summary>Several clips that differ only by number, e.g. KSounds("Audio-impact-sounds/impactPunch_medium_00", 0, 3).</summary>
        public static AudioClip[] KSounds(string prefix, int from, int to)
        {
            System.Collections.Generic.List<AudioClip> list = new System.Collections.Generic.List<AudioClip>();
            for (int i = from; i <= to; i++)
            {
                AudioClip c = AssetDatabase.LoadAssetAtPath<AudioClip>(Kenney + prefix + i + ".ogg");
                if (c != null) list.Add(c);
            }

            return list.ToArray();
        }

        /// <summary>A Kenney model (glb), e.g. KModel("Platformer-Kit", "lever").</summary>
        public static GameObject KModel(string pack, string model)
        {
            return AssetDatabase.LoadAssetAtPath<GameObject>(Kenney + pack + "/Models/" + model + ".glb");
        }

        public static GameObject Particles(string prefabName)
        {
            return AssetDatabase.LoadAssetAtPath<GameObject>(KitParticles + prefabName + ".prefab");
        }

        public static DKSwitch Switch(string folder, string name, string note, bool resetOnLoad = true)
        {
            return GetOrCreate<DKSwitch>(DataRoot + "/Switches & Variables/" + folder + "/" + name + ".asset", s =>
            {
                s.note = note;
                s.resetOnSceneLoad = resetOnLoad;
            });
        }

        public static DKVariable Variable(string folder, string name, string note, bool resetOnLoad = true)
        {
            return GetOrCreate<DKVariable>(DataRoot + "/Switches & Variables/" + folder + "/" + name + ".asset", v =>
            {
                v.note = note;
                v.resetOnSceneLoad = resetOnLoad;
            });
        }

        // ---------------------------------------------------------------- materials (L1.3 colour: warm = safe, cool/dark = danger)

        public static Material Mat(string name, Color color, bool unlit = false)
        {
            string path = MaterialRoot + "/" + name + ".mat";
            Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m != null) return m;
            EnsureFolder(MaterialRoot);
            Shader shader = Shader.Find(unlit ? "Universal Render Pipeline/Unlit" : "Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find(unlit ? "Unlit/Color" : "Standard");
            m = new Material(shader);
            m.name = name;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
            if (m.HasProperty("_Color")) m.SetColor("_Color", color);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.15f);
            AssetDatabase.CreateAsset(m, path);
            return m;
        }

        /// <summary>A material asset that uses one of the kit's own shaders (Assets/DesignKit/Shaders).</summary>
        public static Material ShaderMat(string name, string shaderName)
        {
            string path = MaterialRoot + "/" + name + ".mat";
            Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m != null) return m;
            Shader shader = Shader.Find(shaderName);
            if (shader == null)
            {
                Debug.LogWarning("[Design Kit] Shader not found: " + shaderName);
                return null;
            }

            EnsureFolder(MaterialRoot);
            m = new Material(shader);
            m.name = name;
            AssetDatabase.CreateAsset(m, path);
            return m;
        }

        // ---------------------------------------------------------------- the sample asset set

        /// <summary>All sample assets, created on first use.</summary>
        public class Kit
        {
            // Materials
            public Material ground, path, wall, danger, interactive, bridge, answer, card, enemy, gemMat, box, white, goal;

            // Feedback (L2.3)
            public DKFeedbackData fbCoin, fbDamage, fbCheckpoint, fbJump, fbLand, fbGoal, fbUnlock, fbBounce, fbPlatformShake,
                fbEnemyDefeat, fbCorrect, fbWrong, fbKey, fbPress;

            // Feedback added with the Kenney packs (one sound per kind of object)
            public DKFeedbackData fbGem, fbLever, fbChest, fbCrateBreak, fbFire, fbDartHit, fbTargetBreak, fbBrickPlace, fbPickUp, fbPutDown,
                fbRopePlug, fbTrapUp, fbTrapWarn, fbBlasterPickup;

            // Materials and data for the gameplay pieces
            public Material rope, portalMask, portalRipple, stateTop, indicator;
            public DKMusicData musicHub, musicRooms;
            public DKRopeData ropeData;
            public DKTrapTimingData trapTiming;
            public DKConveyorData conveyor;
            public DKBlasterData blaster;
            public DKHazardData saw;
            public DKUISkin uiSkin;

            // Data (L3.4)
            public DKGameFeelData feel;
            public DKPlayerData player;
            public DKItemData coin, gem, key;
            public DKEnemyData orc;
            public DKHazardData spikes, dangerPool, water;
            public DKMoverData moverPlatform, moverDoor, moverElevator, moverLoop;
            public DKFallingPlatformData falling;
            public DKBouncePadData bounce, bounceHigh;
            public DKLevelData levelHub, levelBuild;
            public DKLevelData[] gallery = new DKLevelData[8];

            // Learning (L5)
            public DKLearningObjective objSum10, objHalf;
            public DKBadge badgeFirstTry, badgeSpeedy, badgeLearner;
            public DKChallengeData challengeSum10, challengeHalf, challengeLever, challengeBlock, challengeRope;
            public DKLearningObjective objTimes, objMissing, objEven;
            public DKVariable correctAnswers, wrongAnswers, points;

            // Concept & specs
            public DKGameConcept concept;
            public DKAssetSpecData specCharacter, specEnemy, specProp;
        }

        private static Kit s_Kit;

        public static Kit Get()
        {
            if (s_Kit != null && s_Kit.player != null) return s_Kit;
            Kit k = new Kit();

            k.ground = Mat("Blockout_Ground (warm, safe)", DKPalette.Hex(0xEAD7B0));
            k.path = Mat("Blockout_Path (warm, follow me)", DKPalette.Hex(0xF2A65A));
            k.wall = Mat("Blockout_Wall (neutral)", DKPalette.Hex(0x6B7AA6));
            k.danger = Mat("Blockout_Danger (cool, dark)", DKPalette.Hex(0x3B1F5E));
            k.interactive = Mat("Blockout_Interactive (signifier yellow)", DKPalette.Yellow);
            k.bridge = Mat("Blockout_Bridge (positive green)", DKPalette.Green);
            k.answer = Mat("Blockout_Answer", DKPalette.CardLight);
            k.card = Mat("UI_Card (unlit navy)", DKPalette.Navy, true);
            k.enemy = Mat("Blockout_Enemy", DKPalette.Hex(0x8E3B8F));
            k.gemMat = Mat("Blockout_Gem", DKPalette.Magenta);
            k.box = Mat("Blockout_Box (physics)", DKPalette.Hex(0xC68B59));
            k.white = Mat("Blockout_White", Color.white);
            k.goal = Mat("Blockout_Goal", DKPalette.Yellow);

            FixMeshParticleMaterial();
            DKOutlineSetup.Ensure();
            string fb = DataRoot + "/Feedback/";
            GameObject coinFx = Particles("CoinParticles");
            GameObject dustFx = Particles("DustParticles");
            GameObject brickFx = Particles("BrickParticles");
            AudioClip sCoin = Sound("coin.ogg"), sJump = Sound("jump.ogg"), sLand = Sound("land.ogg"), sBreak = Sound("break.ogg"), sFall = Sound("fall.ogg");

            k.fbCoin = GetOrCreate<DKFeedbackData>(fb + "Feedback_Coin.asset", f => Fb(f, "Coin collected", DKFeedbackKind.Positive, "Coins are good: grab them.",
                coinFx, "+{value}", sCoin, 0.95f, 1.1f, 0f, 0f, 0f, false, 0f));
            k.fbDamage = GetOrCreate<DKFeedbackData>(fb + "Feedback_Damage.asset", f => Fb(f, "Damage", DKFeedbackKind.Negative, "That hurts: avoid it next time.",
                null, "", sBreak, 0.55f, 0.65f, 0.6f, 0.3f, 0.5f, true, 0.08f));
            k.fbCheckpoint = GetOrCreate<DKFeedbackData>(fb + "Feedback_Checkpoint.asset", f => Fb(f, "Checkpoint", DKFeedbackKind.Positive, "Progress is saved here.",
                coinFx, "SAVED", sCoin, 1.4f, 1.5f, 0.1f, 0.25f, 0f, false, 0f));
            k.fbJump = GetOrCreate<DKFeedbackData>(fb + "Feedback_Jump.asset", f => Fb(f, "Jump", DKFeedbackKind.Neutral, "The jump button worked.",
                dustFx, "", sJump, 0.95f, 1.05f, 0f, 0f, 0f, false, 0f));
            k.fbLand = GetOrCreate<DKFeedbackData>(fb + "Feedback_Land.asset", f => Fb(f, "Land", DKFeedbackKind.Neutral, "I am back on solid ground.",
                dustFx, "", sLand, 0.95f, 1.05f, 0f, 0.1f, 0f, false, 0f));
            k.fbGoal = GetOrCreate<DKFeedbackData>(fb + "Feedback_Goal.asset", f => Fb(f, "Goal reached", DKFeedbackKind.Positive, "I finished the level!",
                coinFx, "GOAL!", sCoin, 1.2f, 1.3f, 0.3f, 0.3f, 0.2f, true, 0f));
            k.fbUnlock = GetOrCreate<DKFeedbackData>(fb + "Feedback_Unlock.asset", f => Fb(f, "Something opened", DKFeedbackKind.Positive, "My action changed the world.",
                dustFx, "", sCoin, 0.7f, 0.8f, 0.2f, 0.1f, 0.15f, false, 0f));
            k.fbBounce = GetOrCreate<DKFeedbackData>(fb + "Feedback_Bounce.asset", f => Fb(f, "Bounce", DKFeedbackKind.Positive, "Pads throw me high.",
                dustFx, "", sJump, 1.3f, 1.4f, 0.2f, 0.2f, 0.1f, false, 0f));
            k.fbPlatformShake = GetOrCreate<DKFeedbackData>(fb + "Feedback_PlatformShake.asset", f => Fb(f, "Platform about to fall", DKFeedbackKind.Negative, "Move on, this platform will fall.",
                dustFx, "", sFall, 0.95f, 1.05f, 0f, 0f, 0f, false, 0f));
            k.fbEnemyDefeat = GetOrCreate<DKFeedbackData>(fb + "Feedback_EnemyDefeat.asset", f => Fb(f, "Enemy defeated", DKFeedbackKind.Positive, "Jumping on enemies works.",
                brickFx, "+1", sBreak, 1.1f, 1.2f, 0.3f, 0.2f, 0.25f, false, 0.05f));
            k.fbCorrect = GetOrCreate<DKFeedbackData>(fb + "Feedback_Correct.asset", f => Fb(f, "Correct answer", DKFeedbackKind.Positive, "My answer was right.",
                coinFx, "CORRECT!", sCoin, 1.2f, 1.25f, 0.2f, 0.3f, 0f, true, 0f));
            k.fbWrong = GetOrCreate<DKFeedbackData>(fb + "Feedback_Wrong.asset", f => Fb(f, "Wrong answer", DKFeedbackKind.Negative, "Not right yet: think again (safe failure).",
                null, "TRY AGAIN", sBreak, 0.7f, 0.75f, 0.3f, 0.3f, 0.15f, true, 0f));
            k.fbKey = GetOrCreate<DKFeedbackData>(fb + "Feedback_Key.asset", f => Fb(f, "Key collected", DKFeedbackKind.Positive, "I can open something now.",
                coinFx, "KEY!", sCoin, 1.3f, 1.35f, 0.2f, 0.2f, 0f, false, 0f));
            k.fbPress = GetOrCreate<DKFeedbackData>(fb + "Feedback_Press.asset", f => Fb(f, "Plate / lever pressed", DKFeedbackKind.Neutral, "That clicked: something happened.",
                null, "", sLand, 1.5f, 1.6f, 0.1f, 0.4f, 0f, false, 0f));

            // One sound per kind of object (Kenney audio packs). New in kit v2.
            k.fbGem = GetOrCreate<DKFeedbackData>(fb + "Feedback_Gem.asset", f => Fb(f, "Gem collected", DKFeedbackKind.Positive, "Gems are special: they count toward something.",
                coinFx, "+{value}", KSound("Audio-interface-sounds/glass_003"), 1f, 1.1f, 0.1f, 0.15f, 0f, false, 0f));
            k.fbLever = GetOrCreate<DKFeedbackData>(fb + "Feedback_Lever.asset", f => Fb(f, "Lever pulled", DKFeedbackKind.Neutral, "The lever moved: something changed.",
                null, "", KSound("Audio-interface-sounds/switch_002"), 0.9f, 1f, 0.1f, 0.3f, 0f, false, 0f));
            k.fbChest = GetOrCreate<DKFeedbackData>(fb + "Feedback_ChestOpen.asset", f => Fb(f, "Chest opened", DKFeedbackKind.Positive, "My key opened something good.",
                coinFx, "", KSound("Audio-rpg-audio/creak3"), 0.95f, 1.05f, 0.2f, 0.2f, 0.1f, false, 0f));
            k.fbCrateBreak = GetOrCreate<DKFeedbackData>(fb + "Feedback_CrateBreak.asset", f => Fb(f, "Crate broken", DKFeedbackKind.Positive, "Crates break: look inside.",
                brickFx, "", sBreak, 0.95f, 1.1f, 0.3f, 0.2f, 0.2f, false, 0.03f));
            k.fbFire = GetOrCreate<DKFeedbackData>(fb + "Feedback_BlasterFire.asset", f => Fb(f, "Blaster fired", DKFeedbackKind.Neutral, "I shot a dart.",
                null, "", KSound("Audio-digital-audio/pepSound2"), 0.95f, 1.1f, 0f, 0.15f, 0f, false, 0f));
            k.fbDartHit = GetOrCreate<DKFeedbackData>(fb + "Feedback_DartHit.asset", f => Fb(f, "Dart hit", DKFeedbackKind.Neutral, "My dart hit something.",
                null, "", KSound("Audio-impact-sounds/impactSoft_medium_000"), 1.1f, 1.3f, 0f, 0f, 0f, false, 0f));
            k.fbTargetBreak = GetOrCreate<DKFeedbackData>(fb + "Feedback_TargetHit.asset", f => Fb(f, "Target hit", DKFeedbackKind.Positive, "Good shot!",
                coinFx, "HIT!", KSound("Audio-impact-sounds/impactPlank_medium_001"), 1f, 1.15f, 0.2f, 0.2f, 0.1f, false, 0.02f));
            k.fbBrickPlace = GetOrCreate<DKFeedbackData>(fb + "Feedback_BrickPlace.asset", f => Fb(f, "Brick placed", DKFeedbackKind.Positive, "The brick snapped in.",
                dustFx, "", KSound("Audio-impact-sounds/impactGeneric_light_000"), 0.95f, 1.1f, 0.1f, 0.2f, 0f, false, 0f));
            k.fbPickUp = GetOrCreate<DKFeedbackData>(fb + "Feedback_PickUp.asset", f => Fb(f, "Picked up", DKFeedbackKind.Neutral, "I am carrying it.",
                null, "", KSound("Audio-rpg-audio/cloth1"), 0.95f, 1.05f, 0f, 0f, 0f, false, 0f));
            k.fbPutDown = GetOrCreate<DKFeedbackData>(fb + "Feedback_PutDown.asset", f => Fb(f, "Put down", DKFeedbackKind.Neutral, "I put it down.",
                dustFx, "", KSound("Audio-impact-sounds/impactSoft_medium_001"), 0.95f, 1.05f, 0f, 0f, 0f, false, 0f));
            k.fbRopePlug = GetOrCreate<DKFeedbackData>(fb + "Feedback_RopePlug.asset", f => Fb(f, "Rope plugged in", DKFeedbackKind.Positive, "The rope is connected.",
                coinFx, "", KSound("Audio-rpg-audio/metalLatch"), 0.95f, 1.05f, 0.2f, 0.3f, 0.05f, false, 0f));
            k.fbTrapUp = GetOrCreate<DKFeedbackData>(fb + "Feedback_TrapUp.asset", f => Fb(f, "Spikes up", DKFeedbackKind.Negative, "The spikes are out: wait.",
                null, "", KSound("Audio-impact-sounds/impactMetal_light_000"), 0.95f, 1.05f, 0f, 0f, 0f, false, 0f));
            k.fbTrapWarn = GetOrCreate<DKFeedbackData>(fb + "Feedback_TrapWarn.asset", f => Fb(f, "Spikes about to rise", DKFeedbackKind.Negative, "Warning: get off now.",
                null, "", KSound("Audio-interface-sounds/tick_002"), 0.95f, 1.05f, 0f, 0f, 0f, false, 0f));
            k.fbBlasterPickup = GetOrCreate<DKFeedbackData>(fb + "Feedback_BlasterPickup.asset", f => Fb(f, "Blaster picked up", DKFeedbackKind.Positive, "I can shoot now.",
                coinFx, "BLASTER!", KSound("Audio-digital-audio/powerUp1"), 1f, 1f, 0.2f, 0.2f, 0f, true, 0f));
            UpgradeFeedbackSounds(k, sCoin, sLand, sBreak, sFall, sJump);
            FixFeedbackSounds(k);

            k.uiSkin = BuildUISkin();
            k.feel = GetOrCreate<DKGameFeelData>(DataRoot + "/Resources/" + DKGameFeelData.ResourceName + ".asset", null);

            k.player = GetOrCreate<DKPlayerData>(DataRoot + "/Player/PlayerData_Default.asset", p =>
            {
                p.jumpFeedback = k.fbJump;
                p.landFeedback = k.fbLand;
                p.hurtFeedback = k.fbDamage;
            });
            GetOrCreate<DKPlayerData>(DataRoot + "/Player/PlayerData_Floaty (try me).asset", p =>
            {
                p.jumpHeight = 3.5f;
                p.timeToPeak = 0.6f;
                p.fallGravityMultiplier = 1f;
                p.airControl = 1f;
                p.maxJumps = 3;
                p.jumpFeedback = k.fbJump;
                p.landFeedback = k.fbLand;
                p.hurtFeedback = k.fbDamage;
            });

            k.coin = GetOrCreate<DKItemData>(DataRoot + "/Items/Item_Coin.asset", i => { i.displayName = "Coin"; i.value = 1; i.pickupFeedback = k.fbCoin; });
            k.gem = GetOrCreate<DKItemData>(DataRoot + "/Items/Item_Gem.asset", i => { i.displayName = "Gem"; i.value = 1; i.pickupFeedback = k.fbCoin; i.spinSpeed = 90f; i.bobHeight = 0.25f; });
            k.key = GetOrCreate<DKItemData>(DataRoot + "/Items/Item_Key.asset", i => { i.displayName = "Key"; i.value = 1; i.pickupFeedback = k.fbKey; i.spinSpeed = 120f; });


            k.spikes = GetOrCreate<DKHazardData>(DataRoot + "/Hazards/Hazard_Spikes.asset", h => { h.displayName = "Spikes"; h.effect = DKHazardEffect.Damage; h.feedback = k.fbDamage; });
            k.dangerPool = GetOrCreate<DKHazardData>(DataRoot + "/Hazards/Hazard_DangerPool.asset", h => { h.displayName = "Danger pool"; h.effect = DKHazardEffect.DamageAndRespawn; h.feedback = k.fbDamage; });
            k.water = GetOrCreate<DKHazardData>(DataRoot + "/Hazards/Hazard_Water.asset", h => { h.displayName = "Water"; h.effect = DKHazardEffect.Respawn; h.damage = 0; h.feedback = k.fbDamage; });

            k.moverPlatform = GetOrCreate<DKMoverData>(DataRoot + "/Platforms/Mover_Platform.asset", m => { m.style = DKMoverStyle.PingPong; m.speed = 2f; m.waitAtPoints = 0.6f; });
            k.moverDoor = GetOrCreate<DKMoverData>(DataRoot + "/Platforms/Mover_Door.asset", m => { m.style = DKMoverStyle.GoToEnd; m.speed = 3f; m.waitAtPoints = 0f; m.smooth = false; m.moveSound = sFall; });
            k.moverElevator = GetOrCreate<DKMoverData>(DataRoot + "/Platforms/Mover_Elevator.asset", m => { m.style = DKMoverStyle.GoToEnd; m.speed = 1.5f; m.waitAtPoints = 0f; });
            k.moverLoop = GetOrCreate<DKMoverData>(DataRoot + "/Platforms/Mover_Loop.asset", m => { m.style = DKMoverStyle.Loop; m.speed = 2.5f; m.waitAtPoints = 0.3f; });
            k.falling = GetOrCreate<DKFallingPlatformData>(DataRoot + "/Platforms/FallingPlatform_Default.asset", f => { f.feedback = k.fbPlatformShake; });
            k.bounce = GetOrCreate<DKBouncePadData>(DataRoot + "/Platforms/BouncePad_Default.asset", b => { b.bounceHeight = 6f; b.feedback = k.fbBounce; });
            k.bounceHigh = GetOrCreate<DKBouncePadData>(DataRoot + "/Platforms/BouncePad_High.asset", b => { b.bounceHeight = 10f; b.feedback = k.fbBounce; });

            if (k.moverDoor.moveSound == sFall)
            {
                k.moverDoor.moveSound = KSound("Audio-rpg-audio/doorOpen_2");
                EditorUtility.SetDirty(k.moverDoor);
            }

            k.blaster = GetOrCreate<DKBlasterData>(DataRoot + "/Gameplay/Blaster_Foam.asset", b =>
            {
                b.fireFeedback = k.fbFire;
                b.hitFeedback = k.fbDartHit;
                b.pickupFeedback = k.fbBlasterPickup;
            });
            k.ropeData = GetOrCreate<DKRopeData>(DataRoot + "/Puzzle/Rope_Default.asset", r => { r.length = 9f; });
            k.trapTiming = GetOrCreate<DKTrapTimingData>(DataRoot + "/Hazards/TrapTiming_Default.asset", t => { t.upFeedback = k.fbTrapUp; t.warnFeedback = k.fbTrapWarn; });
            k.conveyor = GetOrCreate<DKConveyorData>(DataRoot + "/Platforms/Conveyor_Default.asset", c => { c.speed = 2.5f; });
            k.saw = GetOrCreate<DKHazardData>(DataRoot + "/Hazards/Hazard_Saw.asset", h => { h.displayName = "Saw"; h.effect = DKHazardEffect.Damage; h.feedback = k.fbDamage; });
            k.orc = GetOrCreate<DKEnemyData>(DataRoot + "/Enemies/Enemy_Orc.asset", e => { e.displayName = "Orc"; e.defeatFeedback = k.fbEnemyDefeat; });
            k.rope = Mat("Rope (brown)", RopeColor);
            BrightenRope(k.rope);
            k.stateTop = StateMat("State colour (plate and button tops)");
            k.indicator = Mat("Indicator (unlit, no shadow)", Color.white, true);
            k.portalMask = ShaderMat("Portal_Mask (invisible, stencil)", "Design Kit/Portal Mask");
            k.portalRipple = ShaderMat("Portal_Ripple (doorway rings)", "Design Kit/Portal Ripple");

            string lv = DataRoot + "/Levels/";
            k.levelHub = GetOrCreate<DKLevelData>(lv + "Level_Hub.asset", l => { l.levelName = "Start Here"; l.objective = "Walk into a door to open a gallery room"; l.fallCostsHealth = false; });
            k.gallery[0] = GetOrCreate<DKLevelData>(lv + "Level_G1_LevelPieces.asset", l => { l.levelName = "Gallery 1 · Level Pieces"; l.objective = "Try each station, then touch the flag"; l.fallCostsHealth = false; });
            k.gallery[1] = GetOrCreate<DKLevelData>(lv + "Level_G2_HazardsItems.asset", l => { l.levelName = "Gallery 2 · Hazards & Items"; l.objective = "Find the key: it unlocks the flag"; });
            k.gallery[2] = GetOrCreate<DKLevelData>(lv + "Level_G3_PuzzleKit.asset", l => { l.levelName = "Gallery 3 · Puzzle Kit"; l.objective = "Try each puzzle: Sensor → Switch → Reactor"; l.fallCostsHealth = false; });
            k.gallery[3] = GetOrCreate<DKLevelData>(lv + "Level_G4_FeedbackUI.asset", l => { l.levelName = "Gallery 4 · Feedback & UI"; l.objective = "Watch the HUD: coins, time and this objective come from Level Data"; l.coinTarget = 6; l.timeLimit = 300f; });
            k.gallery[4] = GetOrCreate<DKLevelData>(lv + "Level_G5_Animation.asset", l => { l.levelName = "Gallery 5 · Animation & Art"; l.objective = "Pull the lever to lower the drawbridge"; l.fallCostsHealth = false; });
            k.gallery[5] = GetOrCreate<DKLevelData>(lv + "Level_G6_Learning.asset", l => { l.levelName = "Gallery 6 · Learning Tools"; l.objective = "Answer the challenges; press Tab for the Teacher View"; l.fallCostsHealth = false; });
            k.gallery[6] = GetOrCreate<DKLevelData>(lv + "Level_G7_TrapsTools.asset", l => { l.levelName = "Gallery 7 · Traps & Tools"; l.objective = "Try each trap and tool, then touch the flag"; l.fallCostsHealth = false; });
            k.gallery[7] = GetOrCreate<DKLevelData>(lv + "Level_G8_BlastBuild.asset", l => { l.levelName = "Gallery 8 · Blaster, Bricks & Rope"; l.objective = "Shoot, build and connect, then touch the flag"; l.fallCostsHealth = false; });
            k.levelBuild = GetOrCreate<DKLevelData>(lv + "Level_BuildYourGame.asset", l => { l.levelName = "Room 9 · Build Your Game"; l.objective = "Walk the assignment steps, then touch the flag"; l.fallCostsHealth = false; });
            BuildMusic(k);

            string le = DataRoot + "/Learning/";
            k.objSum10 = GetOrCreate<DKLearningObjective>(le + "Objective_NumberBondsTo10.asset", o => { o.actionVerb = "Choose"; o.content = "two numbers that add up to 10"; o.measure = "in under 10 seconds"; o.targetAccuracy = 80; o.targetSeconds = 10f; });
            k.objHalf = GetOrCreate<DKLearningObjective>(le + "Objective_EqualToHalf.asset", o => { o.actionVerb = "Choose"; o.content = "the platform that equals ½"; o.measure = "in under 5 seconds"; o.targetAccuracy = 80; o.targetSeconds = 5f; });
            k.badgeFirstTry = GetOrCreate<DKBadge>(le + "Badge_FirstTry.asset", b => { b.title = "First Try!"; b.description = "Solved a challenge on the first attempt."; b.points = 20; });
            k.badgeSpeedy = GetOrCreate<DKBadge>(le + "Badge_FastThinker.asset", b => { b.title = "Fast Thinker"; b.description = "Answered correctly within the time target."; b.points = 15; });
            k.badgeLearner = GetOrCreate<DKBadge>(le + "Badge_Learner.asset", b => { b.title = "Learner"; b.description = "Two correct answers in this level."; b.points = 10; });
            k.challengeSum10 = GetOrCreate<DKChallengeData>(le + "Challenge_SumTo10.asset", c =>
            {
                c.objective = k.objSum10; c.mode = DKChallengeMode.SumToTarget; c.target = 10f; c.picksPerAnswer = 2;
                c.question = "Jump on TWO platforms that add up to {target}.";
                c.correctMessage = "Yes! {answer}. The bridge appears!";
                c.wrongMessage = "{answer}, not {target}. That platform drops: try another pair!";
                c.hint = "Hint: 7 needs 3 to make 10. What does 4 need?";
                c.correctFeedback = k.fbCorrect; c.wrongFeedback = k.fbWrong;
                c.firstTryBadge = k.badgeFirstTry; c.fastBadge = k.badgeSpeedy; c.fastSeconds = 10f;
            });
            k.challengeHalf = GetOrCreate<DKChallengeData>(le + "Challenge_EqualToHalf.asset", c =>
            {
                c.objective = k.objHalf; c.mode = DKChallengeMode.PickCorrect;
                c.question = "Jump on the platform that equals ½.";
                c.correctMessage = "Correct! {answer} = ½. Great thinking!";
                c.wrongMessage = "{answer} is not ½. Try again!";
                c.hint = "Hint: ½ means the top number is half of the bottom number.";
                c.correctFeedback = k.fbCorrect; c.wrongFeedback = k.fbWrong;
                c.firstTryBadge = k.badgeFirstTry; c.fastBadge = k.badgeSpeedy; c.fastSeconds = 5f;
            });
            // Puzzle-mechanic answers (L5.3): pull a lever, carry a block onto a slot, plug a rope.
            k.objTimes = GetOrCreate<DKLearningObjective>(le + "Objective_TimesTable.asset", o => { o.actionVerb = "Choose"; o.content = "the answer to 3 × 4"; o.measure = "in under 10 seconds"; o.targetAccuracy = 80; o.targetSeconds = 10f; });
            k.objMissing = GetOrCreate<DKLearningObjective>(le + "Objective_MissingNumber.asset", o => { o.actionVerb = "Find"; o.content = "the missing number in 5 + ? = 9"; o.measure = "in under 20 seconds"; o.targetAccuracy = 80; o.targetSeconds = 20f; });
            k.objEven = GetOrCreate<DKLearningObjective>(le + "Objective_EvenNumber.asset", o => { o.actionVerb = "Identify"; o.content = "the even number"; o.measure = "in under 20 seconds"; o.targetAccuracy = 80; o.targetSeconds = 20f; });
            k.challengeLever = GetOrCreate<DKChallengeData>(le + "Challenge_LeverTimesTable.asset", c =>
            {
                c.objective = k.objTimes; c.mode = DKChallengeMode.PickCorrect;
                c.question = "Pull the lever that shows 3 × 4.";
                c.correctMessage = "Yes! 3 × 4 = {answer}. The door opens!";
                c.wrongMessage = "{answer} is not 3 × 4. The lever springs back: try another!";
                c.hint = "Hint: 3 × 4 is four groups of 3: 3, 6, 9, …";
                c.correctFeedback = k.fbCorrect; c.wrongFeedback = k.fbWrong;
                c.firstTryBadge = k.badgeFirstTry; c.fastBadge = k.badgeSpeedy; c.fastSeconds = 10f;
            });
            k.challengeBlock = GetOrCreate<DKChallengeData>(le + "Challenge_BlockMissingNumber.asset", c =>
            {
                c.objective = k.objMissing; c.mode = DKChallengeMode.PickCorrect;
                c.question = "5 + ? = 9. Carry the right number block onto the slot (E to pick up).";
                c.correctMessage = "Right! 5 + {answer} = 9. The door opens!";
                c.wrongMessage = "5 + {answer} is not 9. Take it off and try another block.";
                c.hint = "Hint: count up from 5 to 9 on your fingers.";
                c.correctFeedback = k.fbCorrect; c.wrongFeedback = k.fbWrong;
                c.firstTryBadge = k.badgeFirstTry; c.fastBadge = k.badgeSpeedy; c.fastSeconds = 20f;
            });
            k.challengeRope = GetOrCreate<DKChallengeData>(le + "Challenge_RopeEvenNumber.asset", c =>
            {
                c.objective = k.objEven; c.mode = DKChallengeMode.PickCorrect;
                c.question = "Plug the rope into the EVEN number (E to carry the rope end).";
                c.correctMessage = "Yes! {answer} is even. Power on: the door opens!";
                c.wrongMessage = "{answer} is odd. Unplug it and try another socket.";
                c.hint = "Hint: even numbers end in 0, 2, 4, 6 or 8.";
                c.correctFeedback = k.fbCorrect; c.wrongFeedback = k.fbWrong;
                c.firstTryBadge = k.badgeFirstTry; c.fastBadge = k.badgeSpeedy; c.fastSeconds = 20f;
            });
            k.correctAnswers = Variable("Learning", "CorrectAnswers", "Correct answers this session (written by the Learning Tracker).", false);
            k.wrongAnswers = Variable("Learning", "WrongAnswers", "Wrong answers this session.", false);
            k.points = Variable("Learning", "Points", "Points from correct answers and badges (L5.2). Shown as SCORE on the HUD.", false);

            k.concept = GetOrCreate<DKGameConcept>(DataRoot + "/Concept/GameConcept_Example.asset", c =>
            {
                c.title = "Sky Hop";
                c.genre = "3D platformer + switch puzzles";
                c.targetPlayer = "Students aged 10–14 who like puzzles";
                c.goal = "Reach the flag on every island";
                c.coreMechanic = "Jump";
                c.hook = "Every island is a puzzle you wire with switches";
                c.objective = "Reach the flag on each island by jumping, collecting and solving switch puzzles.";
                c.mechanics.Add(new DKGameConcept.MechanicRow { mechanic = "Jump", servesGoal = "Cross gaps to reach the flag", storyReason = "The hero is a springy sky creature" });
                c.mechanics.Add(new DKGameConcept.MechanicRow { mechanic = "Collect", servesGoal = "Coins unlock the island gate", storyReason = "Coins power the old island machines" });
                c.mechanics.Add(new DKGameConcept.MechanicRow { mechanic = "Puzzle", servesGoal = "Plates and levers open the path", storyReason = "The islands were built by tinkerers" });
                c.requirements.Add(new DKGameConcept.Requirement { feature = "Jump", requirement = "Jump peak 2.5 m, 0.4 s to peak", doneWhen = "Player Data shows 2.5 / 0.4 and the jump clears a 2 m block" });
                c.requirements.Add(new DKGameConcept.Requirement { feature = "Double jump", requirement = "2nd jump in the air, 70% height", doneWhen = "Works on keyboard and gamepad" });
                c.requirements.Add(new DKGameConcept.Requirement { feature = "Coins", requirement = "At least 5 coins per level, counter on HUD", doneWhen = "Counter updates on pickup" });
                c.requirements.Add(new DKGameConcept.Requirement { feature = "Checkpoint", requirement = "Respawn at the last flag within 0.5 s", doneWhen = "Falling never sends you back to the start after a flag" });
                c.requirements.Add(new DKGameConcept.Requirement { feature = "Coyote time", requirement = "Jump still works 0.12 s after leaving a ledge", doneWhen = "Tested by walking off and pressing jump late" });
                c.subject = "Math";
                c.educationalType = "Puzzle";
                c.educationalPurpose = "Players practise number bonds to 10 and simple fractions by choosing platforms.";
                c.levelElementThatTeaches = "Number platforms that build a bridge when right and drop when wrong";
            });

            string sp = DataRoot + "/Asset Specs/";
            k.specCharacter = GetOrCreate<DKAssetSpecData>(sp + "AssetSpec_Character.asset", s => { s.role = DKAssetSpecData.AssetRole.Character; });
            k.specEnemy = GetOrCreate<DKAssetSpecData>(sp + "AssetSpec_Enemy.asset", s => { s.role = DKAssetSpecData.AssetRole.Enemy; s.minTriangles = 2000; s.maxTriangles = 15000; s.expectedHeight = 0.9f; s.requireHumanoidRig = false; s.loopingClips = new[] { "Idle", "Walk" }; });
            k.specProp = GetOrCreate<DKAssetSpecData>(sp + "AssetSpec_Prop.asset", s => { s.role = DKAssetSpecData.AssetRole.Prop; s.minTriangles = 0; s.maxTriangles = 5000; s.minTextureSize = 512; s.maxTextureSize = 1024; s.expectedHeight = 1f; s.requireHumanoidRig = false; s.loopingClips = new string[0]; });

            AssetDatabase.SaveAssets();
            AssetDatabase.SaveAssets();
            s_Kit = k;
            return k;
        }

        // ---------------------------------------------------------------- UI skin (Kenney UI Pack)

        private const string KitIcons = Root + "/UI/Icons/";

        /// <summary>Imports a PNG as a UI sprite (9-slice border in pixels: left, bottom, right, top).</summary>
        public static Sprite UISprite(string path, Vector4 border, bool pixelArt = false)
        {
            TextureImporter ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti == null)
            {
                Debug.LogWarning("[Design Kit] UI sprite not found: " + path);
                return null;
            }

            FilterMode filter = pixelArt ? FilterMode.Point : FilterMode.Bilinear;
            if (ti.textureType != TextureImporterType.Sprite || ti.spriteBorder != border || ti.filterMode != filter)
            {
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.mipmapEnabled = false;
                ti.alphaIsTransparency = true;
                ti.spriteBorder = border;
                ti.filterMode = filter;
                ti.textureCompression = TextureImporterCompression.Uncompressed;
                ti.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        /// <summary>A TextMesh Pro font asset made once from a .ttf (dynamic: characters are added as they are used).</summary>
        public static TMPro.TMP_FontAsset UIFont(string ttfPath, string name)
        {
            string path = Root + "/UI/Fonts/" + name + ".asset";
            TMPro.TMP_FontAsset existing = AssetDatabase.LoadAssetAtPath<TMPro.TMP_FontAsset>(path);
            if (existing != null) return existing;
            Font font = AssetDatabase.LoadAssetAtPath<Font>(ttfPath);
            if (font == null)
            {
                Debug.LogWarning("[Design Kit] Font not found: " + ttfPath);
                return null;
            }

            TMPro.TMP_FontAsset fa = TMPro.TMP_FontAsset.CreateFontAsset(font);
            if (fa == null) return null;
            EnsureFolder(Root + "/UI/Fonts");
            fa.name = name;
            AssetDatabase.CreateAsset(fa, path);
            if (fa.material != null)
            {
                fa.material.name = name + " Material";
                AssetDatabase.AddObjectToAsset(fa.material, fa);
            }

            if (fa.atlasTextures != null)
            {
                for (int i = 0; i < fa.atlasTextures.Length; i++)
                {
                    if (fa.atlasTextures[i] == null) continue;
                    fa.atlasTextures[i].name = name + " Atlas " + i;
                    AssetDatabase.AddObjectToAsset(fa.atlasTextures[i], fa);
                }
            }

            AssetDatabase.SaveAssets();
            return fa;
        }

        /// <summary>
        /// The game UI look (HUD, messages, prompt, menus) from the Kenney UI Pack + Kenney Future fonts.
        /// Lives in Data/Resources so screens built at runtime find it too. Existing skins are kept (re-skin them freely).
        /// </summary>
        public static DKUISkin BuildUISkin()
        {
            string ui = Kenney + "UI-Pack/PNG/";
            Vector4 rect = new Vector4(14f, 16f, 14f, 12f);
            Vector4 square = new Vector4(14f, 16f, 14f, 12f);
            DKUISkin skin = GetOrCreate<DKUISkin>(DataRoot + "/Resources/" + DKUISkin.ResourceName + ".asset", s =>
            {
                s.panel = UISprite(ui + "Blue/button_rectangle_depth_flat.png", rect);
                s.panelLight = UISprite(ui + "Grey/button_rectangle_flat.png", new Vector4(14f, 14f, 14f, 14f));
                s.panelAccent = UISprite(ui + "Yellow/button_rectangle_depth_flat.png", rect);
                s.buttonPrimary = UISprite(ui + "Yellow/button_rectangle_depth_gradient.png", rect);
                s.buttonSecondary = UISprite(ui + "Grey/button_rectangle_depth_gradient.png", rect);
                s.keyCap = UISprite(ui + "Yellow/button_square_depth_flat.png", square);
                s.heart = UISprite(KitIcons + "dk_heart.png", Vector4.zero);
                s.coin = UISprite(Kenney + "Starter-Kit-3D-Platformer/sprites/coin.png", Vector4.zero);
                s.timer = UISprite(KitIcons + "dk_clock.png", Vector4.zero);
                s.star = UISprite(Kenney + "Game-Icons/White/star.png", Vector4.zero);
                s.item = UISprite(KitIcons + "dk_key.png", Vector4.zero);
                s.speech = UISprite(Kenney + "Emotes/emote_dots3.png", Vector4.zero, true);
                s.titleFont = UIFont(Kenney + "UI-Pack/Font/Kenney Future.ttf", "Kenney Future SDF");
                s.bodyFont = UIFont(Kenney + "UI-Pack/Font/Kenney Future Narrow.ttf", "Kenney Future Narrow SDF");
                s.buttonClick = KSound("Audio-ui-audio/click3");
                s.buttonHover = KSound("Audio-ui-audio/rollover2");
                s.messagePop = KSound("Audio-interface-sounds/pluck_002");
            });
            DKUISkin.Active = skin;
            return skin;
        }

        /// <summary>
        /// The starter kit's dust and brick puffs are little 3D meshes drawn with a TRANSPARENT material, so their faces were
        /// sorted wrongly and showed through each other. They never fade (they shrink), so an opaque lit material is correct.
        /// </summary>
        private static void FixMeshParticleMaterial()
        {
            Material m = AssetDatabase.LoadAssetAtPath<Material>(KitRoot + "/Art/Materials/MeshParticle.mat");
            Shader lit = Shader.Find("Universal Render Pipeline/Particles/Lit");
            if (m == null || lit == null) return;
            if (m.shader == lit && m.GetFloat("_Surface") == 0f) return;
            Texture baseMap = m.HasProperty("_BaseMap") ? m.GetTexture("_BaseMap") : null;
            m.shader = lit;
            if (baseMap != null) m.SetTexture("_BaseMap", baseMap);
            m.SetColor("_BaseColor", Color.white);
            m.SetFloat("_Surface", 0f);
            m.SetFloat("_Blend", 0f);
            m.SetFloat("_SrcBlend", 1f);
            m.SetFloat("_DstBlend", 0f);
            m.SetFloat("_ZWrite", 1f);
            m.SetFloat("_Cull", 2f);
            m.SetFloat("_Smoothness", 0.1f);
            m.SetFloat("_Metallic", 0f);
            m.SetColor("_EmissionColor", Color.black);
            m.DisableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            m.DisableKeyword("_EMISSION");
            m.SetOverrideTag("RenderType", "Opaque");
            m.renderQueue = -1;
            m.SetShaderPassEnabled("DepthOnly", true);
            m.SetShaderPassEnabled("ShadowCaster", true);
            EditorUtility.SetDirty(m);
            Debug.Log("[Design Kit] Dust/brick particle material switched to opaque Particles/Lit.");
        }

        /// <summary>
        /// Kit v2: older kits played the same few starter sounds everywhere (the checkpoint used the coin ding).
        /// This gives each event its own Kenney sound, but only where the asset still has the old default,
        /// so sounds a designer picked are kept.
        /// </summary>
        private static void UpgradeFeedbackSounds(Kit k, AudioClip oldCoin, AudioClip oldLand, AudioClip oldBreak, AudioClip oldFall, AudioClip oldJump)
        {
            Swap(k.fbCheckpoint, oldCoin, KSound("Audio-interface-sounds/confirmation_002"), 1f, 1f);
            Swap(k.fbGoal, oldCoin, KSound("Audio-music-jingles/8-Bit jingles/jingles_NES00"), 1f, 1f);
            Swap(k.fbUnlock, oldCoin, KSound("Audio-rpg-audio/doorOpen_1"), 0.95f, 1.05f);
            Swap(k.fbCorrect, oldCoin, KSound("Audio-interface-sounds/confirmation_001"), 1f, 1f);
            Swap(k.fbKey, oldCoin, KSound("Audio-rpg-audio/metalClick"), 1f, 1.1f);
            Swap(k.fbWrong, oldBreak, KSound("Audio-interface-sounds/error_006"), 1f, 1f);
            Swap(k.fbDamage, oldBreak, KSound("Audio-impact-sounds/impactPunch_medium_000"), 0.9f, 1.05f);
            Swap(k.fbEnemyDefeat, oldBreak, KSound("Audio-impact-sounds/impactSoft_heavy_000"), 0.95f, 1.1f);
            Swap(k.fbPress, oldLand, KSound("Audio-impact-sounds/impactPlate_light_000"), 0.95f, 1.05f);
            Swap(k.fbPlatformShake, oldFall, KSound("Audio-rpg-audio/creak2"), 0.95f, 1.05f);
            Swap(k.fbBounce, oldJump, KSound("Audio-digital-audio/phaseJump1"), 0.95f, 1.05f);
            AddVariations(k.fbDamage, KSounds("Audio-impact-sounds/impactPunch_medium_00", 1, 3));
            AddVariations(k.fbEnemyDefeat, KSounds("Audio-impact-sounds/impactSoft_heavy_00", 1, 3));
            AddVariations(k.fbPress, KSounds("Audio-impact-sounds/impactPlate_light_00", 1, 3));
            AddVariations(k.fbBrickPlace, KSounds("Audio-impact-sounds/impactGeneric_light_00", 1, 4));
            AddVariations(k.fbDartHit, KSounds("Audio-impact-sounds/impactSoft_medium_00", 2, 4));
            AddVariations(k.fbLand, KSounds("Audio-impact-sounds/footstep_grass_00", 0, 4));
        }

        // ---------------------------------------------------------------- kit v3 fixes (sound, colour, music)

        /// <summary>Warm, light brown: reads as rope in the bright gallery light (the old one went almost black).</summary>
        private static readonly Color RopeColor = new Color(0.86f, 0.62f, 0.36f);
        private static readonly Color OldRopeColor = new Color(0.62f, 0.42f, 0.25f);

        private static void BrightenRope(Material m)
        {
            if (m == null || !m.HasProperty("_BaseColor")) return;
            Color c = m.GetColor("_BaseColor");
            bool old = Mathf.Abs(c.r - OldRopeColor.r) < 0.01f && Mathf.Abs(c.g - OldRopeColor.g) < 0.01f && Mathf.Abs(c.b - OldRopeColor.b) < 0.01f;
            bool done = m.IsKeywordEnabled("_EMISSION");
            if (!old && done) return; // a colour someone picked: keep it
            if (old) m.SetColor("_BaseColor", RopeColor);
            if (m.HasProperty("_Color")) m.SetColor("_Color", m.GetColor("_BaseColor"));
            // A line renderer's normals face the camera unevenly; a little self-light keeps the rope from going dark.
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", m.GetColor("_BaseColor") * 0.3f);
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            EditorUtility.SetDirty(m);
        }

        /// <summary>White lit material with emission switched on, so plates and buttons can glow in their state colour.</summary>
        private static Material StateMat(string name)
        {
            Material m = Mat(name, Color.white);
            if (m == null || m.IsKeywordEnabled("_EMISSION")) return m;
            m.SetFloat("_Smoothness", 0.35f);
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", Color.black);
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            EditorUtility.SetDirty(m);
            return m;
        }

        /// <summary>The two BGM tracks (KK) and which levels use them: the start room and the title get one, every room the other.</summary>
        private static void BuildMusic(Kit k)
        {
            const string music = "Assets/DesignKit/Audio/Music/";
            AudioClip hub = MusicClip(music + "BGM_Hub_HirusagariKibun_KK.mp3");
            AudioClip rooms = MusicClip(music + "BGM_Rooms_NichiyouNoGogo_KK.mp3");
            string dir = DataRoot + "/Music/";
            k.musicHub = GetOrCreate<DKMusicData>(dir + "Music_Hub.asset", m =>
            {
                m.clip = hub; m.volume = 0.4f; m.fadeSeconds = 1.5f;
                m.credit = "\"Hirusagari Kibun\" (昼下がり気分) by KK";
            });
            k.musicRooms = GetOrCreate<DKMusicData>(dir + "Music_Rooms.asset", m =>
            {
                m.clip = rooms; m.volume = 0.4f; m.fadeSeconds = 1.5f;
                m.credit = "\"Nichiyou no Gogo\" (日曜の午後) by KK";
            });
            if (k.musicHub.clip == null && hub != null) { k.musicHub.clip = hub; EditorUtility.SetDirty(k.musicHub); }
            if (k.musicRooms.clip == null && rooms != null) { k.musicRooms.clip = rooms; EditorUtility.SetDirty(k.musicRooms); }

            SetMusic(k.levelHub, k.musicHub);
            for (int i = 0; i < k.gallery.Length; i++) SetMusic(k.gallery[i], k.musicRooms);
            SetMusic(k.levelBuild, k.musicRooms);
        }

        private static void SetMusic(DKLevelData level, DKMusicData track)
        {
            if (level == null || level.musicTrack != null || level.music != null) return; // keep a choice someone made
            level.musicTrack = track;
            EditorUtility.SetDirty(level);
        }

        /// <summary>Loads a music file and sets it to stream (long tracks would use a lot of memory decompressed).</summary>
        private static AudioClip MusicClip(string path)
        {
            AudioImporter imp = AssetImporter.GetAtPath(path) as AudioImporter;
            if (imp == null)
            {
                Debug.LogWarning("[Design Kit] Music file not found: " + path);
                return null;
            }

            AudioImporterSampleSettings ss = imp.defaultSampleSettings;
            if (ss.loadType != AudioClipLoadType.Streaming)
            {
                ss.loadType = AudioClipLoadType.Streaming;
                imp.defaultSampleSettings = ss;
                imp.loadInBackground = true;
                imp.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
        }

        /// <summary>
        /// Kit v3 sound check. The goal used a falling 8-bit jingle that sounds like Game Over; it now rises.
        /// Every feedback clip is imported normalised (Force To Mono + Normalize), so a quiet file such as the
        /// starter coin (peak −11 dB) is as loud as the rest and the Volume field sets the mix.
        /// </summary>
        private static void FixFeedbackSounds(Kit k)
        {
            AudioClip fail = KSound("Audio-music-jingles/8-Bit jingles/jingles_NES00");
            if (k.fbGoal != null && (k.fbGoal.sound == null || k.fbGoal.sound == fail))
            {
                k.fbGoal.sound = KSound("Audio-music-jingles/8-Bit jingles/jingles_NES03");
                k.fbGoal.pitchRange = new Vector2(1f, 1f);
                EditorUtility.SetDirty(k.fbGoal);
            }

            // Once the files are equally loud, frequent sounds sit lower in the mix and rewards sit on top (L1.3).
            Mix(k.fbLand, 0.35f); Mix(k.fbJump, 0.5f); Mix(k.fbTrapWarn, 0.4f); Mix(k.fbTrapUp, 0.55f);
            Mix(k.fbFire, 0.5f); Mix(k.fbDartHit, 0.6f); Mix(k.fbPickUp, 0.6f); Mix(k.fbPutDown, 0.6f);
            Mix(k.fbPress, 0.65f); Mix(k.fbPlatformShake, 0.6f); Mix(k.fbBrickPlace, 0.7f);
            Mix(k.fbCoin, 0.85f); Mix(k.fbGoal, 1f);

            string[] guids = AssetDatabase.FindAssets("t:DKFeedbackData", new[] { DataRoot + "/Feedback" });
            for (int i = 0; i < guids.Length; i++)
            {
                DKFeedbackData f = AssetDatabase.LoadAssetAtPath<DKFeedbackData>(AssetDatabase.GUIDToAssetPath(guids[i]));
                if (f == null) continue;
                Normalise(f.sound);
                if (f.variations != null) for (int v = 0; v < f.variations.Length; v++) Normalise(f.variations[v]);
            }
        }

        /// <summary>Sets a feedback volume only while it still has the kit's original 0.9, so a mix you tuned is kept.</summary>
        private static void Mix(DKFeedbackData f, float volume)
        {
            if (f == null || Mathf.Abs(f.volume - 0.9f) > 0.001f) return;
            f.volume = volume;
            EditorUtility.SetDirty(f);
        }

        private static void Normalise(AudioClip clip)
        {
            if (clip == null) return;
            AudioImporter imp = AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(clip)) as AudioImporter;
            if (imp == null || imp.forceToMono) return;
            imp.forceToMono = true; // Unity normalises the peak when it mixes to mono (Normalize is on by default)
            SerializedObject so = new SerializedObject(imp);
            SerializedProperty n = so.FindProperty("m_Normalize");
            if (n != null && !n.boolValue) { n.boolValue = true; so.ApplyModifiedPropertiesWithoutUndo(); }
            imp.SaveAndReimport();
        }

        private static void Swap(DKFeedbackData f, AudioClip oldClip, AudioClip newClip, float pitchMin, float pitchMax)
        {
            if (f == null || newClip == null) return;
            if (f.sound != null && f.sound != oldClip) return;
            f.sound = newClip;
            f.pitchRange = new Vector2(pitchMin, pitchMax);
            EditorUtility.SetDirty(f);
        }

        private static void AddVariations(DKFeedbackData f, AudioClip[] clips)
        {
            if (f == null || clips == null || clips.Length == 0) return;
            if (f.variations != null && f.variations.Length > 0) return;
            f.variations = clips;
            EditorUtility.SetDirty(f);
        }

        private static void Fb(DKFeedbackData f, string eventName, DKFeedbackKind kind, string learns, GameObject particles, string pop,
            AudioClip sound, float pitchMin, float pitchMax, float rumbleLow, float rumbleHigh, float shake, bool flash, float hitStop)
        {
            f.eventName = eventName;
            f.kind = kind;
            f.playerLearns = learns;
            f.particles = particles;
            f.popText = pop;
            f.punchAmount = 0f;
            f.sound = sound;
            f.pitchRange = new Vector2(pitchMin, pitchMax);
            f.rumbleLow = rumbleLow;
            f.rumbleHigh = rumbleHigh;
            f.cameraShake = shake;
            f.screenFlash = flash;
            f.hitStopSeconds = hitStop;
        }
    }
}
