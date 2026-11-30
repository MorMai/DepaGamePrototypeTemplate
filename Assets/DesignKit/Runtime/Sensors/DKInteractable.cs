using System.Collections.Generic;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// Use-button trigger: a lever, button, sign or NPC.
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

        protected virtual void OnEnable()
        {
            s_All.Add(this);
        }

        protected virtual void OnDisable()
        {
            s_All.Remove(this);
            if (s_Focused == this)
            {
                s_Focused = null;
                DKScreens.HidePrompt(this);
                SetFocusOutline(this, false);
            }
        }

        protected virtual void Update()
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
            // Hands full: E puts the held object down, so nothing else takes focus.
            if (DKCarryable.Held != null)
            {
                if (s_Focused != null)
                {
                    DKScreens.HidePrompt(s_Focused);
                    SetFocusOutline(s_Focused, false);
                }

                s_Focused = null;
                return;
            }

            float bestDist = float.MaxValue;
            float range = DKGameFeelData.Active.interactRange;
            Vector3 p = m_Player.transform.position;
            for (int i = 0; i < s_All.Count; i++)
            {
                DKInteractable it = s_All[i];
                if (it == null || (it.onlyOnce && it.HasFired) || !it.CanFocus()) continue;
                float d = Vector3.Distance(p, it.transform.position);
                if (d <= range && d < bestDist)
                {
                    best = it;
                    bestDist = d;
                }
            }

            if (best != s_Focused)
            {
                if (s_Focused != null)
                {
                    DKScreens.HidePrompt(s_Focused);
                    SetFocusOutline(s_Focused, false);
                }

                s_Focused = best;
                if (s_Focused != null)
                {
                    DKScreens.ShowPrompt(s_Focused, s_Focused.PromptText);
                    SetFocusOutline(s_Focused, true);
                }
            }
        }

        /// <summary>L2.2: the one E will use gets an outline (Game Feel Data → Outline Focused). A DKOutline on the same object keeps its own setting.</summary>
        private static void SetFocusOutline(DKInteractable it, bool on)
        {
            if (it == null || !DKGameFeelData.Active.outlineFocused) return;
            DKOutline own = it.GetComponent<DKOutline>();
            if (!on && own != null && own.isActiveAndEnabled) return;
            DKOutline.Set(it.gameObject, on);
        }

        /// <summary>Flips the lever back to Off (used after a wrong answer). Does nothing with a Mirror Switch.</summary>
        public void ResetLever()
        {
            if (mirrorSwitch == null) m_LeverOn = false;
        }

        /// <summary>False while this object cannot be used right now (e.g. it is being carried).</summary>
        protected virtual bool CanFocus()
        {
            return true;
        }

        /// <summary>Text shown in the prompt. Override to change it with the object's state.</summary>
        public virtual string PromptText
        {
            get { return prompt; }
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
