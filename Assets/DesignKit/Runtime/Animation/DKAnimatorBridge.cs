using System.Collections.Generic;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// L4.4 Transition & Parameters: sends the player's movement to the Animator every frame.
    /// The Animator Controller uses these parameters on its transition arrows (same names as the slide):
    ///   Speed (Float)       Idle ↔ Run        e.g. Speed &gt; 0.1
    ///   IsGrounded (Bool)   Fall → Land       e.g. IsGrounded = true
    ///   Jump (Trigger)      Any → Jump
    ///   VelocityY (Float)   Jump → Fall       e.g. VelocityY &lt; 0
    /// Parameters that do not exist in the controller are skipped, so you can swap in a Mixamo character
    /// with any subset of them.
    /// </summary>
    [DKInfo("L4.4", "Feeds Speed / IsGrounded / Jump / VelocityY to the character's Animator. Missing parameters are skipped.")]
    [AddComponentMenu("Design Kit/Animation/Animator Bridge (Player)")]
    public class DKAnimatorBridge : DKBehaviour
    {
        public DKPlayerController player;
        [Tooltip("The Animator on the character model (your Mixamo model in L4.3).")]
        public Animator animator;

        [Header("Parameter names (must match the Animator window)")]
        public string speedFloat = "Speed";
        public string groundedBool = "IsGrounded";
        public string jumpTrigger = "Jump";
        public string velocityYFloat = "VelocityY";
        [Tooltip("Optional extra Bool that is true while falling (velocity < 0 and not grounded).")]
        public string fallingBool = "IsFalling";

        private readonly HashSet<string> m_Available = new HashSet<string>();
        private Animator m_Cached;

        private void Reset()
        {
            player = GetComponentInParent<DKPlayerController>();
            animator = GetComponentInChildren<Animator>();
        }

        private void Awake()
        {
            if (player == null) player = GetComponentInParent<DKPlayerController>();
            if (animator == null) animator = GetComponentInChildren<Animator>();
        }

        private void OnEnable()
        {
            if (player != null) player.Jumped += OnJumped;
        }

        private void OnDisable()
        {
            if (player != null) player.Jumped -= OnJumped;
        }

        private void CacheParameters()
        {
            m_Cached = animator;
            m_Available.Clear();
            if (animator == null || animator.runtimeAnimatorController == null)
            {
                return;
            }

            AnimatorControllerParameter[] parameters = animator.parameters;
            for (int i = 0; i < parameters.Length; i++)
            {
                m_Available.Add(parameters[i].name);
            }
        }

        private bool Has(string parameter)
        {
            if (m_Cached != animator)
            {
                CacheParameters();
            }

            return !string.IsNullOrEmpty(parameter) && m_Available.Contains(parameter);
        }

        private void LateUpdate()
        {
            if (player == null || animator == null || !animator.isActiveAndEnabled)
            {
                return;
            }

            if (Has(speedFloat)) animator.SetFloat(speedFloat, player.Speed01);
            if (Has(groundedBool)) animator.SetBool(groundedBool, player.IsGrounded);
            if (Has(velocityYFloat)) animator.SetFloat(velocityYFloat, player.VerticalVelocity);
            if (Has(fallingBool)) animator.SetBool(fallingBool, !player.IsGrounded && player.VerticalVelocity < 0f);
        }

        private void OnJumped()
        {
            if (animator != null && animator.isActiveAndEnabled && Has(jumpTrigger))
            {
                animator.SetTrigger(jumpTrigger);
            }
        }

        /// <summary>Which parameters were found, for the Inspector.</summary>
        public string ParameterReport()
        {
            if (animator == null) return "No Animator assigned.";
            if (animator.runtimeAnimatorController == null) return "The Animator has no Controller.";
            if (!Application.isPlaying)
            {
                // animator.parameters is only reliable in play mode.
                return "Enter Play mode to see which parameters were found.";
            }

            CacheParameters();
            string[] names = { speedFloat, groundedBool, jumpTrigger, velocityYFloat, fallingBool };
            List<string> parts = new List<string>();
            for (int i = 0; i < names.Length; i++)
            {
                if (string.IsNullOrEmpty(names[i])) continue;
                parts.Add(names[i] + (m_Available.Contains(names[i]) ? " ✓" : " ✗"));
            }

            return string.Join("   ", parts.ToArray());
        }

        public override string Explain()
        {
            return "Every frame sends Speed (0–1), IsGrounded, VelocityY and IsFalling to the Animator, and fires Jump when the player jumps. " +
                   ParameterReport();
        }

        public override void Validate(List<string> warnings)
        {
            if (player == null) warnings.Add("Assign the Player Controller.");
            if (animator == null) warnings.Add("Assign the Animator on the character model.");
        }
    }
}
