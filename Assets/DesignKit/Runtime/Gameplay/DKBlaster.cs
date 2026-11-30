using System.Collections.Generic;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// A blaster lying in the level. Walk into it to pick it up; then Fire (left mouse, F, or gamepad right trigger)
    /// shoots foam darts the way you face. Darts hit Targets, break crates and (if the data says so) defeat enemies.
    /// Numbers live in Blaster Data.
    /// </summary>
    [DKInfo("L1.2", "Pick-up blaster. Fire (mouse / F / right trigger) shoots darts at Targets, crates and enemies. Tune in Blaster Data.")]
    [AddComponentMenu("Design Kit/Gameplay/Blaster")]
    public class DKBlaster : DKBehaviour
    {
        [Tooltip("Rate, speed, range, aim help, ammo, sounds (Create ▸ Design Kit ▸ Data ▸ Blaster Data).")]
        public DKBlasterData data;
        [Tooltip("Part of this prefab: the model (spins while it waits to be picked up).")]
        public Transform model;
        [Tooltip("Part of this prefab: where darts come out.")]
        public Transform muzzle;
        [Tooltip("Where it sits on the player (metres: x = right, y = up, z = forward).")]
        public Vector3 holdOffset = new Vector3(0.45f, 0.75f, 0.3f);
        [Tooltip("Model size while held (the pick-up is shown bigger so it is easy to spot).")]
        [Range(0.1f, 2f)] public float heldScale = 0.45f;
        [Tooltip("Wiring: actions when the player picks it up.")]
        public DKActionList onPickedUp = new DKActionList();

        private static readonly List<DKBlaster> s_Held = new List<DKBlaster>();
        private DKPlayerController m_Player;
        private float m_NextShot;
        private int m_Ammo;

        private DKBlasterData D
        {
            get { return data != null ? data : DKBlasterData.Default; }
        }

        public bool IsHeld
        {
            get { return m_Player != null; }
        }

        private void Awake()
        {
            DKUtil.EnsureTrigger(gameObject, new Vector3(1.2f, 1.4f, 1.2f), new Vector3(0f, 0.7f, 0f));
        }

        private void OnTriggerEnter(Collider other)
        {
            if (m_Player != null) return;
            DKPlayerController p = PlayerOf(other);
            if (p != null) Equip(p);
        }

        public void Equip(DKPlayerController player)
        {
            // One blaster at a time: the old one is dropped where it was picked up from.
            for (int i = s_Held.Count - 1; i >= 0; i--)
            {
                if (s_Held[i] != null && s_Held[i] != this && s_Held[i].m_Player == player) s_Held[i].gameObject.SetActive(false);
            }

            m_Player = player;
            m_Ammo = D.ammo;
            s_Held.Add(this);
            Collider c = GetComponent<Collider>();
            if (c != null) c.enabled = false;
            // Follow the player in LateUpdate (not parented, so the player's own scale does not change the blaster).
            if (model != null)
            {
                model.localPosition = Vector3.zero;
                model.localRotation = Quaternion.identity;
                model.localScale = Vector3.one * heldScale;
            }

            DKSignifier signifier = GetComponent<DKSignifier>();
            if (signifier != null) signifier.enabled = false;
            DKOutline outline = GetComponent<DKOutline>();
            if (outline != null) outline.enabled = false; // OnDisable removes the outline
            Transform marker = transform.Find("Signifier Marker");
            if (marker != null) marker.gameObject.SetActive(false);
            FollowPlayer();
            if (D.pickupFeedback != null) D.pickupFeedback.Play(transform.position, model, null);
            onPickedUp.Run(gameObject);
            DKScreens.ShowMessage("Blaster! Fire: left mouse / F / right trigger.");
        }

        private void OnDestroy()
        {
            s_Held.Remove(this);
        }

        private void Update()
        {
            if (m_Player == null)
            {
                if (model != null) model.Rotate(Vector3.up, 90f * Time.deltaTime, Space.World);
                return;
            }

            bool playing = DKGame.Current == null || DKGame.Current.IsPlaying;
            bool fire = DKInput.Fire.WasPressedThisFrame() || DKInput.Fire.IsPressed();
            if (!playing || !fire || Time.time < m_NextShot) return;
            DKBlasterData d = D;
            if (d.ammo > 0 && m_Ammo <= 0) return;
            m_NextShot = Time.time + 1f / Mathf.Max(0.1f, d.shotsPerSecond);
            Shoot(d);
        }

        private void LateUpdate()
        {
            if (m_Player != null) FollowPlayer();
        }

        private void FollowPlayer()
        {
            Transform p = m_Player.transform;
            Vector3 forward = p.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.0001f) forward = Vector3.forward;
            forward.Normalize();
            Vector3 right = Vector3.Cross(Vector3.up, forward);
            transform.position = p.position + right * holdOffset.x + Vector3.up * holdOffset.y + forward * holdOffset.z;
            transform.rotation = Quaternion.LookRotation(forward);
        }

        private void Shoot(DKBlasterData d)
        {
            if (d.dartPrefab == null) return;
            if (d.ammo > 0) m_Ammo--;
            Vector3 from = muzzle != null ? muzzle.position : transform.position + m_Player.transform.forward * 0.5f;
            Vector3 dir = AimDirection(from, d);
            GameObject go = Instantiate(d.dartPrefab, from, Quaternion.LookRotation(dir));
            DKDart dart = go.GetComponent<DKDart>();
            if (dart == null) dart = go.AddComponent<DKDart>();
            dart.Launch(dir * d.dartSpeed, d.range, d, m_Player);
            if (d.fireFeedback != null) d.fireFeedback.Play(from, model, null);
        }

        /// <summary>Straight ahead, or toward the closest target / enemy inside the aim-help cone.</summary>
        private Vector3 AimDirection(Vector3 from, DKBlasterData d)
        {
            Vector3 forward = m_Player.transform.forward;
            forward.y = 0f;
            forward.Normalize();
            if (d.aimAssistAngle <= 0f) return forward;

            Vector3 best = forward;
            float bestScore = float.MaxValue;
            List<Vector3> candidates = new List<Vector3>();
            foreach (DKTarget t in DKTarget.All) if (t != null && !t.IsBroken) candidates.Add(t.AimPoint);
            foreach (DKPatrolEnemy e in FindObjectsByType<DKPatrolEnemy>(FindObjectsSortMode.None)) if (e != null && e.isActiveAndEnabled) candidates.Add(e.transform.position + Vector3.up * 0.6f);
            for (int i = 0; i < candidates.Count; i++)
            {
                Vector3 to = candidates[i] - from;
                float dist = to.magnitude;
                if (dist > d.range || dist < 0.5f) continue;
                Vector3 flat = new Vector3(to.x, 0f, to.z);
                float angle = Vector3.Angle(forward, flat);
                if (angle > d.aimAssistAngle) continue;
                float score = angle + dist * 0.5f;
                if (score < bestScore)
                {
                    bestScore = score;
                    best = to / dist;
                }
            }

            return best;
        }

        public override string Explain()
        {
            return "Walk into it to pick it up. Then Fire shoots darts: " + D.Explain() + (onPickedUp.IsEmpty ? "" : " On pick-up: " + onPickedUp.Describe() + ".");
        }

        public override void CollectWiring(List<DKStateAsset> reads, List<DKStateAsset> writes)
        {
            onPickedUp.CollectWrites(writes);
        }

        public override void Validate(List<string> warnings)
        {
            if (data == null) warnings.Add("Assign Blaster Data so designers tune it without code.");
        }
    }
}
