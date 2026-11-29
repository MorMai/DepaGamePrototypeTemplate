using System.Collections.Generic;
using UnityEngine;

namespace DepaGame.DesignKit
{
    public enum DKReactMode
    {
        [InspectorName("Follow the condition (ON while true, OFF when false)")] FollowCondition,
        [InspectorName("Once, the first time it is true")] OnceWhenTrue,
        [InspectorName("Every time it becomes true")] EveryTimeTrue
    }

    /// <summary>
    /// A REACTOR watches switches/variables and does something when its condition is true:
    /// a door opens, a bridge appears, a platform starts moving.
    /// With an empty condition it is active from the start.
    /// </summary>
    public abstract class DKReactor : DKBehaviour
    {
        [Header("When…")]
        [Tooltip("Leave empty = active from the start.")]
        public DKConditionList when = new DKConditionList();

        public DKReactMode mode = DKReactMode.FollowCondition;

        private bool m_HasState;
        private bool m_LastResult;
        private bool m_FiredOnce;
        private bool m_Started;
        private bool m_Active;

        public bool IsActive
        {
            get { return m_Active; }
        }

        protected virtual void OnEnable()
        {
            when.Subscribe(Evaluate);
            if (m_Started)
            {
                Evaluate();
            }
        }

        protected virtual void OnDisable()
        {
            when.Unsubscribe(Evaluate);
        }

        protected virtual void Start()
        {
            m_Started = true;
            bool now = when.Evaluate();
            m_HasState = true;
            m_LastResult = now;

            if (mode == DKReactMode.FollowCondition)
            {
                m_Active = now;
                if (now)
                {
                    OnActivate(true);
                }
                else
                {
                    OnDeactivate(true);
                }
            }
            else if (now)
            {
                m_FiredOnce = true;
                m_Active = true;
                OnActivate(true);
            }
        }

        /// <summary>Re-check the condition now. Called automatically when a watched switch/variable changes.</summary>
        public void Evaluate()
        {
            if (!m_Started)
            {
                return;
            }

            bool now = when.Evaluate();
            if (m_HasState && now == m_LastResult)
            {
                return;
            }

            m_HasState = true;
            m_LastResult = now;

            switch (mode)
            {
                case DKReactMode.FollowCondition:
                    m_Active = now;
                    if (now) OnActivate(false);
                    else OnDeactivate(false);
                    break;
                case DKReactMode.OnceWhenTrue:
                    if (now && !m_FiredOnce)
                    {
                        m_FiredOnce = true;
                        m_Active = true;
                        OnActivate(false);
                    }
                    break;
                case DKReactMode.EveryTimeTrue:
                    m_Active = now;
                    if (now)
                    {
                        OnActivate(false);
                    }
                    break;
            }
        }

        /// <summary>Called when the reactor turns on. instant = true when called at scene start (skip animations).</summary>
        protected abstract void OnActivate(bool instant);

        /// <summary>Called when the reactor turns off (only in Follow mode).</summary>
        protected virtual void OnDeactivate(bool instant)
        {
        }

        public override void CollectWiring(List<DKStateAsset> reads, List<DKStateAsset> writes)
        {
            when.CollectSources(reads);
        }

        protected string WhenText()
        {
            if (when.IsEmpty)
            {
                return "From the start";
            }

            switch (mode)
            {
                case DKReactMode.OnceWhenTrue: return "The first time " + when.Describe();
                case DKReactMode.EveryTimeTrue: return "Every time " + when.Describe() + " becomes true";
            }

            return "While " + when.Describe();
        }
    }
}
