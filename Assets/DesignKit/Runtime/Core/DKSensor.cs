using System;
using System.Collections.Generic;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// A SENSOR notices something in the world (touch, stand, press E, time...) and then runs its actions.
    /// Typical use: a sensor turns a Switch ON, and a Reactor somewhere else reacts to that Switch.
    /// </summary>
    public abstract class DKSensor : DKBehaviour
    {
        [Header("Only works when…")]
        [Tooltip("Leave empty to always work.")]
        public DKConditionList requires = new DKConditionList();

        [Header("Then do…")]
        public DKActionList onActivate = new DKActionList();

        [Header("Options")]
        [Tooltip("Optional Feedback Data asset (sound, particles, shake) played when this sensor fires.")]
        public DKFeedbackData feedback;

        [Tooltip("Fire only the first time.")]
        public bool onlyOnce;

        [Tooltip("Seconds to wait before it can fire again.")]
        [Min(0f)] public float cooldown;

        [Tooltip("Message shown when the sensor is touched but 'Only works when' is false. Leave empty for none.")]
        public string lockedMessage;

        public event Action<DKSensor> Fired;

        private bool m_Used;
        private float m_NextAllowedTime;

        public bool HasFired
        {
            get { return m_Used; }
        }

        /// <summary>Checks the rules, runs the actions. Returns true when it actually fired.</summary>
        protected bool TryFire()
        {
            if (!isActiveAndEnabled)
            {
                return false;
            }

            if (onlyOnce && m_Used)
            {
                return false;
            }

            if (Time.time < m_NextAllowedTime)
            {
                return false;
            }

            if (!requires.Evaluate())
            {
                if (!string.IsNullOrEmpty(lockedMessage))
                {
                    DKScreens.ShowMessage(lockedMessage);
                }

                return false;
            }

            m_Used = true;
            m_NextAllowedTime = Time.time + cooldown;

            onActivate.Run(gameObject);
            if (feedback != null)
            {
                feedback.Play(transform.position, transform, null);
            }

            OnFired();
            Action<DKSensor> handler = Fired;
            if (handler != null)
            {
                handler(this);
            }

            return true;
        }

        protected virtual void OnFired()
        {
        }

        public override void CollectWiring(List<DKStateAsset> reads, List<DKStateAsset> writes)
        {
            requires.CollectSources(reads);
            onActivate.CollectWrites(writes);
        }

        protected string RequiresText()
        {
            return requires.IsEmpty ? string.Empty : " (only when " + requires.Describe() + ")";
        }

        public override void Validate(List<string> warnings)
        {
            if (onActivate.IsEmpty && feedback == null)
            {
                warnings.Add("'Then do…' is empty, so nothing will happen. Add an action, e.g. 'Switch ▸ Turn ON'.");
            }
        }
    }
}
