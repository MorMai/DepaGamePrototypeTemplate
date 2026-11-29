using System.Collections.Generic;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// Makes objects appear or disappear when the condition is true.
    /// "Bridge appears when [Plate] is ON", "Wall vanishes when [Keys] ≥ 3".
    /// </summary>
    [DKInfo("L3.3", "Makes objects appear (bridge) or disappear (wall) while the condition is true. Pops in/out with a scale animation.")]
    [AddComponentMenu("Design Kit/Reactors/Show - Hide Objects")]
    public class DKShowHide : DKReactor
    {
        public enum Effect
        {
            [InspectorName("Appear when active (bridge)")] AppearWhenActive,
            [InspectorName("Disappear when active (wall, door)")] DisappearWhenActive
        }

        [Header("Show / Hide")]
        public Effect effect = Effect.AppearWhenActive;
        [Tooltip("Objects to show/hide. Empty = this object's children.")]
        public List<GameObject> targets = new List<GameObject>();
        [Tooltip("Optional Feedback Data played when the change happens (not at level start). Pop time is in Game Feel Data.")]
        public DKFeedbackData feedback;

        private readonly Dictionary<Transform, Vector3> m_Scales = new Dictionary<Transform, Vector3>();

        private void Awake()
        {
            if (targets.Count == 0)
            {
                for (int i = 0; i < transform.childCount; i++)
                {
                    targets.Add(transform.GetChild(i).gameObject);
                }
            }

            for (int i = 0; i < targets.Count; i++)
            {
                if (targets[i] != null && !m_Scales.ContainsKey(targets[i].transform))
                {
                    m_Scales[targets[i].transform] = targets[i].transform.localScale;
                }
            }
        }

        protected override void OnActivate(bool instant)
        {
            Apply(effect == Effect.AppearWhenActive, instant);
        }

        protected override void OnDeactivate(bool instant)
        {
            Apply(effect != Effect.AppearWhenActive, instant);
        }

        private void Apply(bool visible, bool instant)
        {
            StopAllCoroutines();
            float animationTime = DKGameFeelData.Active.showHideSeconds;
            if (!instant && feedback != null)
            {
                feedback.Play(transform.position);
            }

            for (int i = 0; i < targets.Count; i++)
            {
                GameObject t = targets[i];
                if (t == null) continue;
                if (instant || animationTime <= 0f || !isActiveAndEnabled)
                {
                    t.transform.localScale = m_Scales[t.transform];
                    DKUtil.SetVisibleAndSolid(t, visible);
                }
                else
                {
                    StartCoroutine(Pop(t, visible, animationTime));
                }
            }
        }

        private System.Collections.IEnumerator Pop(GameObject t, bool visible, float animationTime)
        {
            Vector3 full = m_Scales[t.transform];
            if (visible)
            {
                t.transform.localScale = Vector3.zero;
                DKUtil.SetVisibleAndSolid(t, true);
            }

            float time = 0f;
            while (time < animationTime)
            {
                time += Time.deltaTime;
                float k = Mathf.SmoothStep(0f, 1f, time / animationTime);
                // Overshoot a little when appearing: feels juicy (L2.3).
                float s = visible ? k + Mathf.Sin(k * Mathf.PI) * 0.15f : 1f - k;
                t.transform.localScale = full * s;
                yield return null;
            }

            t.transform.localScale = full;
            if (!visible)
            {
                DKUtil.SetVisibleAndSolid(t, false);
            }
        }

        public override string Explain()
        {
            string what = targets.Count == 0 ? "its children" : targets.Count + " object(s)";
            return WhenText() + ": " + what + (effect == Effect.AppearWhenActive ? " appear." : " disappear.") +
                   (mode == DKReactMode.FollowCondition
                       ? " Otherwise they are " + (effect == Effect.AppearWhenActive ? "hidden." : "visible.")
                       : "");
        }

        public override void Validate(List<string> warnings)
        {
            if (targets.Count == 0 && transform.childCount == 0)
            {
                warnings.Add("No targets: add objects to 'Targets' or put them as children of this object.");
            }

            for (int i = 0; i < targets.Count; i++)
            {
                if (targets[i] == gameObject)
                {
                    warnings.Add("Do not hide the object that holds this component; put the bridge as a child instead.");
                }
            }
        }
    }
}
