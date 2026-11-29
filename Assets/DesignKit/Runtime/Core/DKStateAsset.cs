using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// Base class for the two "memory" assets of the Design Kit: <see cref="DKSwitch"/> (ON/OFF)
    /// and <see cref="DKVariable"/> (a whole number). Like RPG Maker's Switches and Variables,
    /// they live in the Project window, so many objects in a scene can share one.
    /// </summary>
    public abstract class DKStateAsset : ScriptableObject
    {
        [Tooltip("Write what this means in your game, e.g. 'Bridge over the lava is open'.")]
        [TextArea(2, 4)]
        public string note;

        [Tooltip("Go back to the start value every time a scene loads. Turn off to carry it between levels.")]
        public bool resetOnSceneLoad = true;

        /// <summary>Raised whenever the value changes.</summary>
        public event Action Changed;

        public abstract string ValueText { get; }

        /// <summary>Puts the value back to the start value (no Changed event).</summary>
        public abstract void ResetToStart();

        protected virtual void OnEnable()
        {
            DKStateRegistry.Register(this);
            ResetToStart();
        }

        protected virtual void OnDisable()
        {
            DKStateRegistry.Unregister(this);
        }

        protected void RaiseChanged()
        {
            Action handler = Changed;
            if (handler != null)
            {
                handler();
            }
        }
    }

    /// <summary>Keeps every loaded switch/variable so they can be reset on play and on scene load.</summary>
    public static class DKStateRegistry
    {
        private static readonly HashSet<DKStateAsset> s_Assets = new HashSet<DKStateAsset>();
        private static bool s_Hooked;

        public static IEnumerable<DKStateAsset> All
        {
            get { return s_Assets; }
        }

        public static void Register(DKStateAsset asset)
        {
            if (asset != null)
            {
                s_Assets.Add(asset);
            }
        }

        public static void Unregister(DKStateAsset asset)
        {
            s_Assets.Remove(asset);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void OnEnterPlayMode()
        {
            // Works even with "Enter Play Mode Options" (no domain reload).
            s_Hooked = false;
            foreach (DKStateAsset asset in s_Assets)
            {
                if (asset != null)
                {
                    asset.ResetToStart();
                }
            }

            Hook();
        }

        private static void Hook()
        {
            if (s_Hooked)
            {
                return;
            }

            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
            s_Hooked = true;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (mode == LoadSceneMode.Additive)
            {
                return;
            }

            foreach (DKStateAsset asset in s_Assets)
            {
                if (asset != null && asset.resetOnSceneLoad)
                {
                    asset.ResetToStart();
                }
            }
        }
    }
}
