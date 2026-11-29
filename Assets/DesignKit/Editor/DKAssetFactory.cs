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

        // ---------------------------------------------------------------- the sample asset set

        /// <summary>All sample assets, created on first use.</summary>
        public class Kit
        {
            // Materials
            public Material ground, path, wall, danger, interactive, bridge, answer, card, enemy, gemMat, box, white, goal;

            // Feedback (L2.3)
            public DKFeedbackData fbCoin, fbDamage, fbCheckpoint, fbJump, fbLand, fbGoal, fbUnlock, fbBounce, fbPlatformShake,
                fbEnemyDefeat, fbCorrect, fbWrong, fbKey, fbPress;

            // Data (L3.4)
            public DKGameFeelData feel;
            public DKPlayerData player;
            public DKItemData coin, gem, key;
            public DKEnemyData slime;
            public DKHazardData spikes, dangerPool, water;
            public DKMoverData moverPlatform, moverDoor, moverElevator, moverLoop;
            public DKFallingPlatformData falling;
            public DKBouncePadData bounce, bounceHigh;
            public DKLevelData levelHub, levelL1, levelL2, levelL3, levelL4, levelL5, levelSandbox;

            // Learning (L5)
            public DKLearningObjective objSum10, objHalf;
            public DKBadge badgeFirstTry, badgeSpeedy, badgeLearner;
            public DKChallengeData challengeSum10, challengeHalf;
            public DKVariable correctAnswers, wrongAnswers, points;

            // Concept & specs
            public DKGameConcept concept;
            public DKAssetSpecData specCharacter, specEnemy, specProp;

            // Progression (L5.2): survive scene loads
            public DKSwitch[] cleared = new DKSwitch[5];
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

            k.slime = GetOrCreate<DKEnemyData>(DataRoot + "/Enemies/Enemy_Slime.asset", e => { e.displayName = "Slime"; e.defeatFeedback = k.fbEnemyDefeat; });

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

            string lv = DataRoot + "/Levels/";
            k.levelHub = GetOrCreate<DKLevelData>(lv + "Level_Hub.asset", l => { l.levelName = "Start Here"; l.objective = "Walk into a lesson door"; l.fallCostsHealth = false; });
            k.levelL1 = GetOrCreate<DKLevelData>(lv + "Level_L1_GameDesign.asset", l => { l.levelName = "L1 · Game Design"; l.objective = "Reach the flag: jump the gaps, grab coins"; l.nextScene = "L2_UXUI"; });
            k.levelL2 = GetOrCreate<DKLevelData>(lv + "Level_L2_UXUI.asset", l => { l.levelName = "L2 · UX/UI"; l.objective = "Find the key, then reach the flag"; l.nextScene = "L3_Unity"; });
            k.levelL3 = GetOrCreate<DKLevelData>(lv + "Level_L3_Unity.asset", l => { l.levelName = "L3 · Unity"; l.objective = "Solve 3 switch puzzles, collect 5 coins, reach the flag"; l.coinTarget = 5; l.timeLimit = 300f; l.nextScene = "L4_Animation"; });
            k.levelL4 = GetOrCreate<DKLevelData>(lv + "Level_L4_Animation.asset", l => { l.levelName = "L4 · Animation"; l.objective = "Pull the lever to lower the drawbridge"; l.nextScene = "L5_Learning"; });
            k.levelL5 = GetOrCreate<DKLevelData>(lv + "Level_L5_Learning.asset", l => { l.levelName = "L5 · Educational Design"; l.objective = "Answer the challenges to build the bridges"; l.fallCostsHealth = false; });
            k.levelSandbox = GetOrCreate<DKLevelData>(lv + "Level_Sandbox.asset", l => { l.levelName = "Sandbox"; l.objective = "Build your own level here"; });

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
            k.correctAnswers = Variable("Learning", "CorrectAnswers", "Correct answers this session (written by the Learning Tracker).", false);
            k.wrongAnswers = Variable("Learning", "WrongAnswers", "Wrong answers this session.", false);
            k.points = Variable("Learning", "Points", "Points from correct answers and badges (L5.2). Shown as SCORE on the HUD.", false);

            for (int i = 0; i < 5; i++)
            {
                k.cleared[i] = Switch("Progress", "Progress_L" + (i + 1) + "_Cleared",
                    "ON after the Lesson " + (i + 1) + " goal is reached. Keeps its value between scenes (Reset On Scene Load is off).", false);
            }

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
            s_Kit = k;
            return k;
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
