using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace DepaGame.DesignKit.Editor
{
    /// <summary>
    /// Builds the Animator Controllers used in Lesson 4.4, exactly as on the slides:
    ///   States:  Idle → Run → Jump → Fall → Land
    ///   Parameters:  Speed (Float) · IsGrounded (Bool) · Jump (Trigger) · VelocityY (Float)
    ///   Transitions: Idle→Run Speed &gt; 0.1 · Run→Idle Speed &lt; 0.1 · Any→Jump Jump · Jump→Fall VelocityY &lt; 0 · Fall→Land IsGrounded = true
    /// </summary>
    public static class DKAnimatorFactory
    {
        public const string PlayerControllerPath = DKAssetFactory.AnimationRoot + "/DK_PlatformerAnimator.controller";
        public const string DrawbridgeControllerPath = DKAssetFactory.AnimationRoot + "/DK_Drawbridge.controller";

        /// <summary>Clips found in the kit character model, matched by name.</summary>
        private static AnimationClip FindClip(List<AnimationClip> clips, params string[] keywords)
        {
            for (int k = 0; k < keywords.Length; k++)
            {
                for (int i = 0; i < clips.Count; i++)
                {
                    if (clips[i].name.ToLowerInvariant().Contains(keywords[k])) return clips[i];
                }
            }

            return clips.Count > 0 ? clips[0] : null;
        }

        public static AnimatorController PlayerController()
        {
            AnimatorController existing = AssetDatabase.LoadAssetAtPath<AnimatorController>(PlayerControllerPath);
            if (existing != null) return existing;

            DKAssetFactory.EnsureFolder(DKAssetFactory.AnimationRoot);
            List<AnimationClip> clips = new List<AnimationClip>();
            foreach (Object o in AssetDatabase.LoadAllAssetsAtPath(DKAssetFactory.KitModels + "character.glb"))
            {
                AnimationClip clip = o as AnimationClip;
                if (clip != null && !clip.name.StartsWith("__preview__")) clips.Add(clip);
            }

            AnimationClip idle = FindClip(clips, "idle");
            AnimationClip run = FindClip(clips, "sprint", "run", "walk");
            AnimationClip jump = FindClip(clips, "jump");
            AnimationClip fall = FindClip(clips, "fall", "jump");
            AnimationClip land = FindClip(clips, "land", "idle");

            AnimatorController c = AnimatorController.CreateAnimatorControllerAtPath(PlayerControllerPath);
            c.AddParameter("Speed", AnimatorControllerParameterType.Float);
            c.AddParameter("IsGrounded", AnimatorControllerParameterType.Bool);
            c.AddParameter("Jump", AnimatorControllerParameterType.Trigger);
            c.AddParameter("VelocityY", AnimatorControllerParameterType.Float);

            AnimatorStateMachine sm = c.layers[0].stateMachine;
            AnimatorState sIdle = sm.AddState("Idle", new Vector3(300f, 0f, 0f));
            AnimatorState sRun = sm.AddState("Run", new Vector3(560f, 0f, 0f));
            AnimatorState sJump = sm.AddState("Jump", new Vector3(300f, 140f, 0f));
            AnimatorState sFall = sm.AddState("Fall", new Vector3(560f, 140f, 0f));
            AnimatorState sLand = sm.AddState("Land", new Vector3(820f, 140f, 0f));
            sIdle.motion = idle;
            sRun.motion = run;
            sJump.motion = jump;
            sFall.motion = fall;
            sLand.motion = land;
            sm.defaultState = sIdle;

            Transition(sIdle, sRun, AnimatorConditionMode.Greater, 0.1f, "Speed");
            Transition(sRun, sIdle, AnimatorConditionMode.Less, 0.1f, "Speed");

            AnimatorStateTransition anyJump = sm.AddAnyStateTransition(sJump);
            anyJump.AddCondition(AnimatorConditionMode.If, 0f, "Jump");
            anyJump.hasExitTime = false;
            anyJump.duration = 0.05f;
            anyJump.canTransitionToSelf = false;

            Transition(sJump, sFall, AnimatorConditionMode.Less, 0f, "VelocityY");
            Transition(sFall, sLand, AnimatorConditionMode.If, 0f, "IsGrounded");

            // Walking off a ledge: Idle/Run → Fall when not grounded and moving down.
            AnimatorStateTransition idleFall = Transition(sIdle, sFall, AnimatorConditionMode.IfNot, 0f, "IsGrounded");
            idleFall.AddCondition(AnimatorConditionMode.Less, -1f, "VelocityY");
            AnimatorStateTransition runFall = Transition(sRun, sFall, AnimatorConditionMode.IfNot, 0f, "IsGrounded");
            runFall.AddCondition(AnimatorConditionMode.Less, -1f, "VelocityY");

            // Land plays briefly then returns to Idle or Run.
            AnimatorStateTransition landIdle = sLand.AddTransition(sIdle);
            landIdle.hasExitTime = true;
            landIdle.exitTime = 0.25f;
            landIdle.duration = 0.1f;
            AnimatorStateTransition landRun = Transition(sLand, sRun, AnimatorConditionMode.Greater, 0.1f, "Speed");
            landRun.duration = 0.1f;

            AssetDatabase.SaveAssets();
            return c;
        }

        /// <summary>
        /// Idle ⇄ Walk on the float 'Speed' (what Patrol Enemy sends), using the clips inside a Kenney character model.
        /// One controller per model: DK_Enemy_[model].controller.
        /// </summary>
        public static AnimatorController EnemyController(string modelPath)
        {
            string name = System.IO.Path.GetFileNameWithoutExtension(modelPath);
            string path = DKAssetFactory.AnimationRoot + "/DK_Enemy_" + name + ".controller";
            AnimatorController existing = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
            if (existing != null) return existing;

            List<AnimationClip> clips = new List<AnimationClip>();
            foreach (Object o in AssetDatabase.LoadAllAssetsAtPath(modelPath))
            {
                AnimationClip clip = o as AnimationClip;
                if (clip != null && !clip.name.StartsWith("__preview__")) clips.Add(clip);
            }

            if (clips.Count == 0) return null;
            DKAssetFactory.EnsureFolder(DKAssetFactory.AnimationRoot);
            AnimatorController c = AnimatorController.CreateAnimatorControllerAtPath(path);
            c.AddParameter("Speed", AnimatorControllerParameterType.Float);
            AnimatorStateMachine sm = c.layers[0].stateMachine;
            AnimatorState sIdle = sm.AddState("Idle", new Vector3(300f, 0f, 0f));
            AnimatorState sWalk = sm.AddState("Walk", new Vector3(560f, 0f, 0f));
            sIdle.motion = FindClip(clips, "idle");
            sWalk.motion = FindClip(clips, "walk", "run");
            sm.defaultState = sIdle;
            Transition(sIdle, sWalk, AnimatorConditionMode.Greater, 0.1f, "Speed");
            Transition(sWalk, sIdle, AnimatorConditionMode.Less, 0.1f, "Speed");
            AssetDatabase.SaveAssets();
            return c;
        }

        private static AnimatorStateTransition Transition(AnimatorState from, AnimatorState to, AnimatorConditionMode mode, float threshold, string parameter)
        {
            AnimatorStateTransition t = from.AddTransition(to);
            t.hasExitTime = false;
            t.duration = 0.1f;
            t.AddCondition(mode, threshold, parameter);
            return t;
        }

        /// <summary>Two-state drawbridge (Closed ⇄ Open on Bool IsOpen) with generated clips rotating the child "Plank".</summary>
        public static AnimatorController DrawbridgeController()
        {
            AnimatorController existing = AssetDatabase.LoadAssetAtPath<AnimatorController>(DrawbridgeControllerPath);
            if (existing != null) return existing;

            DKAssetFactory.EnsureFolder(DKAssetFactory.AnimationRoot);
            AnimationClip closed = RotationClip("Drawbridge_Closed", -80f, -80f, true);
            AnimationClip opening = RotationClip("Drawbridge_Open", -80f, 0f, false);

            AnimatorController c = AnimatorController.CreateAnimatorControllerAtPath(DrawbridgeControllerPath);
            c.AddParameter("IsOpen", AnimatorControllerParameterType.Bool);
            AnimatorStateMachine sm = c.layers[0].stateMachine;
            AnimatorState sClosed = sm.AddState("Closed", new Vector3(300f, 0f, 0f));
            AnimatorState sOpen = sm.AddState("Open", new Vector3(560f, 0f, 0f));
            sClosed.motion = closed;
            sOpen.motion = opening;
            sm.defaultState = sClosed;
            Transition(sClosed, sOpen, AnimatorConditionMode.If, 0f, "IsOpen");
            Transition(sOpen, sClosed, AnimatorConditionMode.IfNot, 0f, "IsOpen");
            AssetDatabase.SaveAssets();
            return c;
        }

        private static AnimationClip RotationClip(string name, float fromX, float toX, bool loop)
        {
            string path = DKAssetFactory.AnimationRoot + "/" + name + ".anim";
            AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if (clip != null) return clip;
            clip = new AnimationClip();
            clip.name = name;
            const float duration = 1.2f;
            clip.SetCurve("Plank", typeof(Transform), "localEulerAnglesRaw.x", AnimationCurve.EaseInOut(0f, fromX, duration, toX));
            clip.SetCurve("Plank", typeof(Transform), "localEulerAnglesRaw.y", AnimationCurve.Linear(0f, 0f, duration, 0f));
            clip.SetCurve("Plank", typeof(Transform), "localEulerAnglesRaw.z", AnimationCurve.Linear(0f, 0f, duration, 0f));
            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            AssetDatabase.CreateAsset(clip, path);
            return clip;
        }
    }
}
