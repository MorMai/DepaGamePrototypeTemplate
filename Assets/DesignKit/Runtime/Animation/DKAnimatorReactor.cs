using System.Collections.Generic;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// L4.4 with the puzzle kit: drives any Animator from switches/variables.
    /// "While Switch [Drawbridge] is ON → set Bool IsOpen = true" (the arrow Closed → Open uses IsOpen).
    /// </summary>
    [DKInfo("L4.4", "Sets an Animator parameter (Bool / Trigger / Int) from a condition, e.g. a drawbridge that opens when a switch is ON.")]
    [AddComponentMenu("Design Kit/Animation/Animator Reactor")]
    public class DKAnimatorReactor : DKReactor
    {
        public enum ParameterType
        {
            Bool,
            Trigger,
            Int
        }

        [Header("Animator")]
        public Animator animator;
        public ParameterType parameterType = ParameterType.Bool;
        public string parameter = "IsOpen";
        [Tooltip("Int value when active (Int only).")]
        public int intWhenActive = 1;
        [Tooltip("Int value when not active (Int only).")]
        public int intWhenInactive;

        private void Reset()
        {
            animator = GetComponentInChildren<Animator>();
        }

        protected override void OnActivate(bool instant)
        {
            Apply(true, instant);
        }

        protected override void OnDeactivate(bool instant)
        {
            Apply(false, instant);
        }

        private void Apply(bool active, bool instant)
        {
            if (animator == null || string.IsNullOrEmpty(parameter))
            {
                return;
            }

            switch (parameterType)
            {
                case ParameterType.Bool:
                    animator.SetBool(parameter, active);
                    break;
                case ParameterType.Trigger:
                    if (active) animator.SetTrigger(parameter);
                    break;
                case ParameterType.Int:
                    animator.SetInteger(parameter, active ? intWhenActive : intWhenInactive);
                    break;
            }
        }

        public override string Explain()
        {
            string a = animator != null ? animator.name : "(no Animator)";
            switch (parameterType)
            {
                case ParameterType.Trigger:
                    return WhenText() + ": fire Trigger '" + parameter + "' on " + a + ".";
                case ParameterType.Int:
                    return WhenText() + ": set Int '" + parameter + "' = " + intWhenActive + " on " + a + " (otherwise " + intWhenInactive + ").";
            }

            return WhenText() + ": set Bool '" + parameter + "' = true on " + a + " (otherwise false).";
        }

        public override void Validate(List<string> warnings)
        {
            if (animator == null) warnings.Add("Assign an Animator.");
        }
    }
}
