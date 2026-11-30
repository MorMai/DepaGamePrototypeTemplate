using System.Collections.Generic;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// A socket a Rope End plugs into. Plugging in counts as this sensor firing ('Then do…'),
    /// unplugging runs 'When unplugged'. Classic use: turn Switch [Power] ON when plugged, OFF when unplugged.
    /// Put an Answer component on it to make it a challenge answer ("plug the rope into 12").
    /// </summary>
    [DKInfo("L3.3", "Rope socket (sensor). Fires when a rope end is plugged in; runs 'When unplugged' when it is pulled out.")]
    [AddComponentMenu("Design Kit/Sensors/Rope Socket")]
    public class DKRopeSocket : DKSensor
    {
        [Header("Rope Socket")]
        [Tooltip("Optional: only this rope fits. Empty = any rope.")]
        public DKRope onlyRope;
        [Tooltip("How close (metres) the rope end must be put down to plug in.")]
        [Min(0.2f)] public float snapDistance = 1.4f;
        [Tooltip("Once plugged in, the rope cannot be taken out again.")]
        public bool lockWhenPlugged;
        [Tooltip("Part of this prefab: where the rope end sits. Defaults to this object.")]
        public Transform plugPoint;
        [Tooltip("Part of this prefab: lights up while a rope is plugged in.")]
        public Renderer indicator;

        [Header("When unplugged…")]
        public DKActionList onUnplugged = new DKActionList();

        private static readonly List<DKRopeSocket> s_All = new List<DKRopeSocket>();
        private DKRopeEnd m_Plugged;
        private MaterialPropertyBlock m_Block;

        public bool IsPlugged
        {
            get { return m_Plugged != null; }
        }

        public DKRopeEnd PluggedEnd
        {
            get { return m_Plugged; }
        }

        public Vector3 PlugPoint
        {
            get { return plugPoint != null ? plugPoint.position : transform.position + Vector3.up * 0.6f; }
        }

        private void OnEnable()
        {
            s_All.Add(this);
            Paint();
        }

        private void OnDisable()
        {
            s_All.Remove(this);
        }

        /// <summary>The closest free socket that accepts this rope end, within its snap distance.</summary>
        public static DKRopeSocket Nearest(Vector3 position, DKRopeEnd end)
        {
            DKRopeSocket best = null;
            float bestDist = float.MaxValue;
            for (int i = 0; i < s_All.Count; i++)
            {
                DKRopeSocket s = s_All[i];
                if (s == null || s.m_Plugged != null) continue;
                if (s.onlyRope != null && end != null && end.rope != s.onlyRope) continue;
                float d = Vector3.Distance(position, s.PlugPoint);
                if (d <= s.snapDistance && d < bestDist)
                {
                    best = s;
                    bestDist = d;
                }
            }

            return best;
        }

        /// <summary>Plugs the end in if the rules allow it. Fires the sensor.</summary>
        public bool TryPlug(DKRopeEnd end)
        {
            if (m_Plugged != null) return false;
            if (!TryFire()) return false;
            m_Plugged = end;
            Paint();
            return true;
        }

        public void Unplug(DKRopeEnd end)
        {
            if (m_Plugged != end) return;
            m_Plugged = null;
            Paint();
            onUnplugged.Run(gameObject);
        }

        private void Paint()
        {
            if (indicator == null) return;
            if (m_Block == null) m_Block = new MaterialPropertyBlock();
            DKGameFeelData feel = DKGameFeelData.Active;
            DKUtil.SetTintGlow(indicator, m_Block, m_Plugged != null ? feel.platePressedColor : feel.plateIdleColor);
        }

        public override string Explain()
        {
            string s = "When a rope" + (onlyRope != null ? " ('" + onlyRope.name + "')" : "") + " is plugged in" + RequiresText() + ": " + onActivate.Describe() + ".";
            if (!onUnplugged.IsEmpty) s += " When unplugged: " + onUnplugged.Describe() + ".";
            else if (!lockWhenPlugged) s += " (Tip: add 'When unplugged' actions, e.g. turn the same switch OFF.)";
            if (lockWhenPlugged) s += " The rope stays in for good.";
            return s;
        }

        public override void CollectWiring(List<DKStateAsset> reads, List<DKStateAsset> writes)
        {
            base.CollectWiring(reads, writes);
            onUnplugged.CollectWrites(writes);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = DKPalette.Yellow;
            Gizmos.DrawWireSphere(PlugPoint, snapDistance);
        }
    }
}
