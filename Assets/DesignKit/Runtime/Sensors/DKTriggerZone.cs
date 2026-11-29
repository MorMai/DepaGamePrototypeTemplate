using System.Collections.Generic;
using UnityEngine;

namespace DepaGame.DesignKit
{
    public enum DKWho
    {
        [InspectorName("The player")] Player,
        [InspectorName("Anything with a Rigidbody (boxes, balls)")] AnyRigidbody,
        [InspectorName("Player or any Rigidbody")] PlayerOrRigidbody,
        [InspectorName("Objects with a tag")] Tag
    }

    /// <summary>
    /// RPG Maker's "Player Touch" trigger: an invisible box that runs actions when someone walks in (and out).
    /// </summary>
    [DKInfo("L3.3", "Invisible box. Runs actions when the player (or a box) walks in, and optionally when they walk out.")]
    [AddComponentMenu("Design Kit/Sensors/Trigger Zone")]
    public class DKTriggerZone : DKSensor
    {
        [Header("Trigger Zone")]
        public DKWho who = DKWho.Player;
        [Tooltip("Used when 'Who' is Tag.")]
        public string requiredTag = "Untagged";
        [Tooltip("Actions when the last thing leaves the zone.")]
        public DKActionList onExit = new DKActionList();

        private readonly HashSet<Collider> m_Inside = new HashSet<Collider>();

        public int CountInside
        {
            get
            {
                m_Inside.RemoveWhere(c => c == null || !c.enabled || !c.gameObject.activeInHierarchy);
                return m_Inside.Count;
            }
        }

        private void Reset()
        {
            DKUtil.EnsureTrigger(gameObject, new Vector3(3f, 2f, 3f), new Vector3(0f, 1f, 0f));
        }

        protected virtual void Awake()
        {
            DKUtil.EnsureTrigger(gameObject, new Vector3(3f, 2f, 3f), new Vector3(0f, 1f, 0f));
        }

        protected bool Accepts(Collider other)
        {
            switch (who)
            {
                case DKWho.Player:
                    return IsPlayer(other);
                case DKWho.AnyRigidbody:
                    return other.attachedRigidbody != null && !other.attachedRigidbody.isKinematic;
                case DKWho.PlayerOrRigidbody:
                    return IsPlayer(other) || (other.attachedRigidbody != null && !other.attachedRigidbody.isKinematic);
                case DKWho.Tag:
                    return other.CompareTag(requiredTag);
            }

            return false;
        }

        protected virtual void OnTriggerEnter(Collider other)
        {
            if (!Accepts(other))
            {
                return;
            }

            bool wasEmpty = CountInside == 0;
            m_Inside.Add(other);
            if (wasEmpty)
            {
                OnFirstEnter(other);
            }
        }

        protected virtual void OnTriggerExit(Collider other)
        {
            if (!m_Inside.Remove(other))
            {
                return;
            }

            if (CountInside == 0)
            {
                OnLastExit(other);
            }
        }

        protected virtual void OnFirstEnter(Collider other)
        {
            TryFire();
        }

        protected virtual void OnLastExit(Collider other)
        {
            if (HasFired && !onExit.IsEmpty)
            {
                onExit.Run(gameObject);
            }
        }

        public override void CollectWiring(List<DKStateAsset> reads, List<DKStateAsset> writes)
        {
            base.CollectWiring(reads, writes);
            onExit.CollectWrites(writes);
        }

        public override string Explain()
        {
            string s = "When " + WhoText() + " enters" + RequiresText() + ": " + onActivate.Describe() + ".";
            if (!onExit.IsEmpty) s += " When it leaves: " + onExit.Describe() + ".";
            if (onlyOnce) s += " Only once.";
            return s;
        }

        protected string WhoText()
        {
            switch (who)
            {
                case DKWho.AnyRigidbody: return "a physics object";
                case DKWho.PlayerOrRigidbody: return "the player or a physics object";
                case DKWho.Tag: return "an object tagged '" + requiredTag + "'";
            }

            return "the player";
        }

        protected virtual void OnDrawGizmos()
        {
            BoxCollider box = GetComponent<BoxCollider>();
            if (box == null) return;
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.color = new Color(0.18f, 0.77f, 0.94f, 0.08f);
            Gizmos.DrawCube(box.center, box.size);
            Gizmos.color = DKPalette.Cyan;
            Gizmos.DrawWireCube(box.center, box.size);
        }
    }
}
