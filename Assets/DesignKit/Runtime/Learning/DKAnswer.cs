using System.Collections.Generic;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// Turns any sensor into a challenge answer. Put it on a lever, a rope socket or a target:
    /// when that sensor fires, this answer is sent to the Challenge.
    /// Put it on a carryable block instead (no sensor) and an Answer Slot sends it when the block is set down on the slot.
    /// Puzzle mechanics + learning: "pull the lever that says 12", "push the ½ block onto the slot", "plug the rope into 8".
    /// </summary>
    [DKInfo("L5.3", "Makes a lever, rope socket, target or number block an answer. Its sensor (or an Answer Slot) sends it to the Challenge.")]
    [AddComponentMenu("Design Kit/Learning/Answer (any sensor)")]
    public class DKAnswer : DKAnswerBase
    {
        [Tooltip("Wiring: the sensor that gives this answer. Empty = the sensor on this object. " +
                 "Leave it empty on a block that goes onto an Answer Slot.")]
        public DKSensor sensor;
        [Tooltip("Seconds before a wrong lever flips back so the player can try again.")]
        [Min(0f)] public float resetDelay = 0.2f;

        protected override void Awake()
        {
            if (sensor == null) sensor = GetComponent<DKSensor>();
            // A carried block is a sensor too, but picking it up is not answering.
            DKCarryable carry = sensor as DKCarryable;
            if (carry != null)
            {
                sensor = null;
                if (carry.prompt == "Press E to pick up") carry.prompt = "Press E to pick up " + label;
            }

            base.Awake();
        }

        private void OnEnable()
        {
            if (sensor != null) sensor.Fired += OnSensorFired;
        }

        private void OnDisable()
        {
            if (sensor != null) sensor.Fired -= OnSensorFired;
        }

        private void OnSensorFired(DKSensor s)
        {
            Submit();
        }

        /// <summary>Levers and blocks keep their own colours (signifiers pulse them); the label shows the state instead.</summary>
        public override void SetLook(DKAnswerLook look)
        {
            if (m_Label == null) return;
            DKGameFeelData feel = DKGameFeelData.Active;
            Color c = Color.white;
            if (look == DKAnswerLook.Selected) c = feel.answerSelectedColor;
            if (look == DKAnswerLook.Correct) c = feel.answerCorrectColor;
            if (look == DKAnswerLook.Wrong) c = feel.answerWrongColor;
            m_Label.color = c;
        }

        public override void ResetAfterWrong()
        {
            DKInteractable lever = sensor as DKInteractable;
            if (lever != null) lever.ResetLever();
        }

        public override string Explain()
        {
            string how = sensor != null ? "When '" + sensor.GetType().Name.Replace("DK", "") + "' fires" : "When this is set down on an Answer Slot";
            string role = challenge == null ? " (no Challenge found: make it a child of one, or set Challenge)" : ", it answers '" + challenge.name + "'";
            return how + role + " with '" + label + "' (value " + value + (isCorrect ? ", marked correct" : "") + ").";
        }

        public override void Validate(List<string> warnings)
        {
            if (challenge == null && GetComponentInParent<DKChallenge>() == null)
                warnings.Add("No Challenge: make this a child of a Challenge or drag one into 'Challenge'.");
        }
    }
}
