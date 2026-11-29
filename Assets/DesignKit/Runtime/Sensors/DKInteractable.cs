using System.Collections.Generic;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// RPG Maker's "Action Button" trigger: a lever, button, sign or NPC.
    /// The player walks close and presses E (gamepad X/Square) to use it.
    /// </summary>
    [DKInfo("L3.3", "Lever, button, sign or NPC. Walk close and press E (gamepad: X/Square) to run its actions.")]
    [AddComponentMenu("Design Kit/Sensors/Interactable (Press E)")]
    public class DKInteractable : DKSensor
    {
        [Header("Interactable")]
        [Tooltip("Content: the prompt text. (The range is the same for every interactable: Game Feel Data, L2.2 Consistency.)")]
        public string prompt = "Press E to use";

        [Header("Lever visual (part of this prefab)")]
        [Tooltip("Rotates between Off and On angles each time it is used.")]
        public Transform lever;
        public Vector3 leverOffAngles = new Vector3(0f, 0f, 35f);
        public Vector3 leverOnAngles = new Vector3(0f, 0f, -35f);
        [Tooltip("Optional: show this switch's state on the lever instead of flipping on every use.")]
        public DKSwitch mirrorSwitch;

        private static readonly List<DKInteractable> s_All = new List<DKInteractable>();
        private static DKInteractable s_Focused;

        private const float k_LeverTurnSpeed = 12f;
        private DKPlayerController m_Player;
        private bool m_LeverOn;

        public static DKInteractable Focused
        {
            get { return s_Focused; }
        }

        private void OnEnable()
        {
            s_All.Add(this);
        }

        private void OnDisable()
        {
            s_All.Remove(this);
            if (s_Focused == this)
            {
                s_Focused = null;
                DKScreens.HidePrompt(this);
            }
        }

        private void Update()
        {
            if (m_Player == null)
            {
                m_Player = FindFirstObjectByType<DKPlayerController>();
                if (m_Player == null) return;
            }

            UpdateFocus();

            bool playing = DKGame.Current == null || DKGame.Current.IsPlaying;
            if (s_Focused == this && playing && DKInput.Interact.WasPressedThisFrame())
            {
                if (TryFire() && mirrorSwitch == null)
                {
                    m_LeverOn = !m_LeverOn;
                }
            }

            if (lever != null)
            {
                bool on = mirrorSwitch != null ? mirrorSwitch.IsOn : m_LeverOn;
                Quaternion target = Quaternion.Euler(on ? leverOnAngles : leverOffAngles);
                lever.localRotation = Quaternion.Slerp(lever.localRotation, target, Time.deltaTime * k_LeverTurnSpeed);
            }
        }

        private void UpdateFocus()
        {
            // Only the closest interactable in range shows its prompt.
            DKInteractable best = null;
            float bestDist = float.MaxValue;
            float range = DKGameFeelData.Active.interactRange;
            Vector3 p = m_Player.transform.position;
            for (int i = 0; i < s_All.Count; i++)
            {
                DKInteractable it = s_All[i];
                if (it == null || (it.onlyOnce && it.HasFired)) continue;
                float d = Vector3.Distance(p, it.transform.position);
                if (d <= range && d < bestDist)
                {
                    best = it;
                    bestDist = d;
                }
            }

            if (best != s_Focused)
            {
                if (s_Focused != null) DKScreens.HidePrompt(s_Focused);
                s_Focused = best;
                if (s_Focused != null) DKScreens.ShowPrompt(s_Focused, s_Focused.prompt);
            }
        }

        public override string Explain()
        {
            return "When the player is within " + DKGameFeelData.Active.interactRange + " m and presses E" + RequiresText() + ": " + onActivate.Describe() + "." +
                   (onlyOnce ? " Only once." : "");
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = DKPalette.Magenta;
            Gizmos.DrawWireSphere(transform.position, DKGameFeelData.Active.interactRange);
        }
    }
}
