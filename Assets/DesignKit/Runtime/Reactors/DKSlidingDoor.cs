using System.Collections.Generic;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// A door whose panels slide sideways while its condition is true (a reactor, like the Door Mover).
    /// Each panel slides by its own offset, so a double door opens to both sides.
    /// </summary>
    [DKInfo("L3.3", "Reactor: door panels slide open while 'When…' is true and close when it is false.")]
    [AddComponentMenu("Design Kit/Reactors/Sliding Door")]
    public class DKSlidingDoor : DKReactor
    {
        [System.Serializable]
        public class Panel
        {
            public Transform transform;
            [Tooltip("How far this panel moves when open (local space of its parent).")]
            public Vector3 openOffset = new Vector3(0f, 0f, 1f);
        }

        [Header("Sliding Door")]
        [Tooltip("Part of this prefab: the moving panels.")]
        public List<Panel> panels = new List<Panel>();
        [Tooltip("Metres per second.")]
        [Min(0.1f)] public float speed = 3f;
        [Tooltip("Played when it starts opening.")]
        public DKFeedbackData openFeedback;

        private readonly List<Vector3> m_Closed = new List<Vector3>();
        private bool m_Open;

        private void Awake()
        {
            for (int i = 0; i < panels.Count; i++) m_Closed.Add(panels[i].transform != null ? panels[i].transform.localPosition : Vector3.zero);
        }

        protected override void OnActivate(bool instant)
        {
            m_Open = true;
            if (!instant && openFeedback != null) openFeedback.Play(transform.position);
            if (instant) Snap();
        }

        protected override void OnDeactivate(bool instant)
        {
            m_Open = false;
            if (instant) Snap();
        }

        private void Snap()
        {
            for (int i = 0; i < panels.Count; i++)
            {
                if (panels[i].transform != null) panels[i].transform.localPosition = m_Closed[i] + (m_Open ? panels[i].openOffset : Vector3.zero);
            }
        }

        private void Update()
        {
            for (int i = 0; i < panels.Count; i++)
            {
                Transform t = panels[i].transform;
                if (t == null) continue;
                Vector3 target = m_Closed[i] + (m_Open ? panels[i].openOffset : Vector3.zero);
                t.localPosition = Vector3.MoveTowards(t.localPosition, target, speed * Time.deltaTime / Mathf.Max(0.01f, t.parent != null ? t.parent.lossyScale.x : 1f));
            }
        }

        public override string Explain()
        {
            return "Slides " + panels.Count + " panel" + (panels.Count == 1 ? "" : "s") + " open while " + (when.IsEmpty ? "always" : when.Describe()) + ".";
        }
    }
}
