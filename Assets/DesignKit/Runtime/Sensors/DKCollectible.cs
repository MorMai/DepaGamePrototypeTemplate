using System.Collections.Generic;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// L3.2 "Collectible" + L3.3 trigger event "Coin: add score, play SFX, destroy".
    /// Sphere Collider with Is Trigger, no Rigidbody (L3.2 setup table).
    /// Value, pickup feedback and idle animation come from an Item Data asset (L3.4 "Item Stats").
    /// </summary>
    [DKInfo("L3.2", "Coin, gem or key. Touch to collect: adds the Item Data value to a counter, plays its feedback, then is destroyed.")]
    [AddComponentMenu("Design Kit/Sensors/Collectible")]
    public class DKCollectible : DKSensor
    {
        [Header("Collectible")]
        [Tooltip("Value, feedback and idle animation (Create ▸ Design Kit ▸ Data ▸ Item Data).")]
        public DKItemData item;
        [Tooltip("Wiring: counter to add to. Empty = the Game Manager's Coins.")]
        public DKVariable counter;
        [Tooltip("Part of this prefab that spins and bobs. Defaults to the first child.")]
        public Transform visual;

        // Engineering constant: seconds before destroying after pickup, so particles can finish.
        private const float k_DestroyDelay = 1f;

        private Vector3 m_VisualStart;
        private float m_Time;
        private bool m_Collected;

        private DKItemData D
        {
            get { return item != null ? item : DKItemData.Default; }
        }

        private void Reset()
        {
            onlyOnce = true;
            if (GetComponent<Collider>() == null)
            {
                SphereCollider sphere = gameObject.AddComponent<SphereCollider>();
                sphere.radius = 0.6f;
                sphere.center = new Vector3(0f, 0.5f, 0f);
            }

            DKUtil.EnsureTrigger(gameObject, Vector3.one, Vector3.zero);
        }

        private void Awake()
        {
            onlyOnce = true;
            DKUtil.EnsureTrigger(gameObject, Vector3.one, new Vector3(0f, 0.5f, 0f));
            if (visual == null && transform.childCount > 0)
            {
                visual = transform.GetChild(0);
            }

            if (visual != null)
            {
                m_VisualStart = visual.localPosition;
            }

            m_Time = Random.value * 3f;
        }

        private void Update()
        {
            if (m_Collected || visual == null)
            {
                return;
            }

            DKItemData d = D;
            m_Time += Time.deltaTime;
            if (d.spinSpeed != 0f)
            {
                visual.Rotate(Vector3.up, d.spinSpeed * Time.deltaTime, Space.World);
            }

            if (d.bobHeight > 0f)
            {
                visual.localPosition = m_VisualStart + Vector3.up * (Mathf.Sin(m_Time * d.bobSpeed) * d.bobHeight);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!m_Collected && IsPlayer(other))
            {
                TryFire();
            }
        }

        protected override void OnFired()
        {
            m_Collected = true;
            DKItemData d = D;

            // 1. Add score
            DKVariable target = counter != null ? counter : DKGame.Instance.coins;
            if (target != null)
            {
                target.Add(d.value);
            }

            // 2. Play SFX (+ visual / haptic channels of the feedback asset)
            if (d.pickupFeedback != null)
            {
                d.pickupFeedback.Play(transform.position, null, d.value.ToString());
            }

            // 3. Destroy (after hiding, so particles can finish)
            DKUtil.SetVisibleAndSolid(gameObject, false);
            ParticleSystem[] particles = GetComponentsInChildren<ParticleSystem>();
            for (int i = 0; i < particles.Length; i++)
            {
                particles[i].Stop();
            }

            Destroy(gameObject, k_DestroyDelay);
        }

        public override string Explain()
        {
            DKItemData d = D;
            string what = item != null ? "'" + item.displayName + "'" : "(no Item Data: class defaults)";
            string to = counter != null ? "'" + counter.name + "'" : "the level's Coins";
            string s = what + ": when the player touches it" + RequiresText() + ", add " + d.value + " to " + to +
                       ", play " + (d.pickupFeedback != null ? "'" + d.pickupFeedback.name + "'" : "no feedback");
            if (!onActivate.IsEmpty) s += ", then " + onActivate.Describe();
            return s + ", and destroy it.";
        }

        public override void CollectWiring(List<DKStateAsset> reads, List<DKStateAsset> writes)
        {
            base.CollectWiring(reads, writes);
            if (counter != null) writes.Add(counter);
        }

        public override void Validate(List<string> warnings)
        {
            if (item == null)
            {
                warnings.Add("Assign Item Data (L3.4 Item Stats: value, sound).");
            }
            else if (item.pickupFeedback == null)
            {
                warnings.Add("'" + item.name + "' has no pickup feedback. Every event needs a sound (L1.3).");
            }
        }
    }
}
