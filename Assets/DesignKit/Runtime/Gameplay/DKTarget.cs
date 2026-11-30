using System.Collections.Generic;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// A target for the blaster. When it has been hit enough times it breaks: plays its feedback,
    /// runs 'Then do…' (e.g. add 1 to 'TargetsHit') and flies apart. It can pop back up for a shooting gallery.
    /// </summary>
    [DKInfo("L3.3", "Blaster target (sensor). Breaks after N hits and runs its actions, e.g. add 1 to a counter. Can reset for a shooting gallery.")]
    [AddComponentMenu("Design Kit/Gameplay/Target")]
    public class DKTarget : DKSensor
    {
        [Header("Target")]
        [Tooltip("Dart hits needed to break it.")]
        [Min(1)] public int hitsToBreak = 1;
        [Tooltip("Seconds until it pops back up. 0 = stays broken.")]
        [Min(0f)] public float resetAfter;
        [Tooltip("Part of this prefab: the model that wobbles and disappears.")]
        public Transform model;
        [Tooltip("Optional: pieces that fly off when it breaks (prefab, a few copies).")]
        public GameObject fragment;

        private static readonly List<DKTarget> s_All = new List<DKTarget>();
        private int m_Hits;
        private bool m_Broken;

        public static List<DKTarget> All
        {
            get { return s_All; }
        }

        public bool IsBroken
        {
            get { return m_Broken; }
        }

        public Vector3 AimPoint
        {
            get
            {
                Renderer r = model != null ? model.GetComponentInChildren<Renderer>() : GetComponentInChildren<Renderer>();
                return r != null ? r.bounds.center : transform.position;
            }
        }

        private void OnEnable()
        {
            s_All.Add(this);
        }

        private void OnDisable()
        {
            s_All.Remove(this);
        }

        private void Awake()
        {
            DKUtil.EnsureTrigger(gameObject, new Vector3(1.2f, 1.2f, 0.4f), new Vector3(0f, 1f, 0f));
        }

        /// <summary>Called by a dart.</summary>
        public void Hit()
        {
            if (m_Broken) return;
            m_Hits++;
            if (m_Hits < hitsToBreak)
            {
                DKRuntime.Run(Wobble());
                return;
            }

            if (TryFire())
            {
                m_Broken = true;
                Break();
            }
            else
            {
                m_Hits--;
            }
        }

        private void Break()
        {
            if (fragment != null)
            {
                for (int i = 0; i < 4; i++)
                {
                    GameObject f = Instantiate(fragment, AimPoint + Random.insideUnitSphere * 0.2f, Random.rotation);
                    Rigidbody rb = f.GetComponent<Rigidbody>();
                    if (rb == null) rb = f.AddComponent<Rigidbody>();
                    rb.linearVelocity = (Random.onUnitSphere + Vector3.up) * 4f;
                    Destroy(f, 2f);
                }
            }

            GameObject visual = model != null ? model.gameObject : gameObject;
            DKUtil.SetVisibleAndSolid(visual, false);
            if (resetAfter > 0f) DKRuntime.Run(ResetLater(visual));
        }

        private System.Collections.IEnumerator ResetLater(GameObject visual)
        {
            yield return new WaitForSeconds(resetAfter);
            if (this == null) yield break;
            m_Hits = 0;
            m_Broken = false;
            DKUtil.SetVisibleAndSolid(visual, true);
            if (visual != gameObject) DKUtil.SetVisibleAndSolid(gameObject, true);
        }

        private System.Collections.IEnumerator Wobble()
        {
            Transform t = model != null ? model : transform;
            Quaternion r = t.localRotation;
            for (float a = 0f; a < 0.25f && t != null; a += Time.deltaTime)
            {
                t.localRotation = r * Quaternion.Euler(0f, Mathf.Sin(a * 60f) * 12f * (1f - a / 0.25f), 0f);
                yield return null;
            }

            if (t != null) t.localRotation = r;
        }

        public override string Explain()
        {
            return "When hit by " + hitsToBreak + " dart" + (hitsToBreak > 1 ? "s" : "") + RequiresText() + ": " + onActivate.Describe() + "." +
                   (resetAfter > 0f ? " Pops back up after " + resetAfter + " s." : "");
        }
    }
}
