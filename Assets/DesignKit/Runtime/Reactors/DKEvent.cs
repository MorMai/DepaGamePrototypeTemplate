using System.Collections.Generic;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// The puzzle-logic block, like an RPG Maker event page: WHEN the condition is true, DO the actions.
    /// Use it as a logic gate:
    ///   AND  → Match: ALL,  conditions "Plate A is ON", "Plate B is ON"
    ///   OR   → Match: ANY
    ///   NOT  → "Switch X is OFF"
    ///   COUNTER → "Variable Gems ≥ 3"
    /// and write the result into another Switch, show a message, play a feedback, load a scene…
    /// </summary>
    [DKInfo("L3.3", "Logic block: WHEN the condition is true, DO the actions. Use it as AND / OR / NOT / counter gates.")]
    [AddComponentMenu("Design Kit/Reactors/Event (When - Do)")]
    public class DKEvent : DKReactor
    {
        [Header("Do…")]
        public DKActionList whenTrue = new DKActionList();

        [Tooltip("Only used in 'Follow the condition' mode.")]
        public DKActionList whenFalseAgain = new DKActionList();

        [Tooltip("Seconds to wait before running the actions (e.g. a door that opens a moment after the puzzle is solved).")]
        [Min(0f)] public float delay;

        protected override void OnActivate(bool instant)
        {
            Run(whenTrue);
        }

        protected override void OnDeactivate(bool instant)
        {
            if (instant)
            {
                // At level start the condition being false is not a change; do nothing.
                return;
            }

            Run(whenFalseAgain);
        }

        private void Run(DKActionList list)
        {
            if (delay <= 0f || !isActiveAndEnabled)
            {
                list.Run(gameObject);
                return;
            }

            StartCoroutine(RunLater(list));
        }

        private System.Collections.IEnumerator RunLater(DKActionList list)
        {
            yield return new WaitForSeconds(delay);
            list.Run(gameObject);
        }

        public override void CollectWiring(List<DKStateAsset> reads, List<DKStateAsset> writes)
        {
            base.CollectWiring(reads, writes);
            whenTrue.CollectWrites(writes);
            whenFalseAgain.CollectWrites(writes);
        }

        public override string Explain()
        {
            string s = WhenText() + (delay > 0f ? " (after " + delay + " s)" : "") + ": " + whenTrue.Describe() + ".";
            if (mode == DKReactMode.FollowCondition && !whenFalseAgain.IsEmpty)
            {
                s += " When it turns false again: " + whenFalseAgain.Describe() + ".";
            }

            return s;
        }

        public override void Validate(List<string> warnings)
        {
            if (whenTrue.IsEmpty)
            {
                warnings.Add("'Do…' is empty. Add an action, e.g. 'Switch ▸ Turn ON' to store the result of this gate.");
            }
        }
    }
}
