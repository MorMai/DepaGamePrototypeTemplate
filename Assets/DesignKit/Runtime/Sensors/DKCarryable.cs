using System.Collections.Generic;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// Something the player can pick up and put down: a brick, a rope end, a number block.
    /// Walk close and press E to pick it up; it floats in front of the player. Press E again to put it down.
    /// While it is held, E does nothing else (levers wait until your hands are free).
    /// Picking it up counts as this sensor firing, so 'Then do…' runs on pick-up.
    /// </summary>
    [DKInfo("L3.2", "Pick up with E, carry in front of you, press E again to put it down. Works with or without a Rigidbody.")]
    [AddComponentMenu("Design Kit/Sensors/Carryable (Pick Up)")]
    public class DKCarryable : DKInteractable
    {
        [Header("Carry")]
        [Tooltip("Where it floats while held, relative to the player (x = right, y = up, z = forward).")]
        public Vector3 holdOffset = new Vector3(0f, 1.1f, 1f);
        [Tooltip("Optional: played when it is put down.")]
        public DKFeedbackData dropFeedback;
        [Tooltip("Wiring: actions when it is put down.")]
        public DKActionList onDropped = new DKActionList();

        private const float k_FollowSpeed = 18f;

        private static DKCarryable s_Held;
        private DKPlayerController m_Holder;
        private Rigidbody m_Body;
        private bool m_WasKinematic;
        private int m_PickFrame;
        private readonly List<Collider> m_Colliders = new List<Collider>();

        /// <summary>The object the player is holding right now, or null.</summary>
        public static DKCarryable Held
        {
            get { return s_Held; }
        }

        public bool IsHeld
        {
            get { return m_Holder != null; }
        }

        public DKPlayerController Holder
        {
            get { return m_Holder; }
        }

        protected virtual void Awake()
        {
            m_Body = GetComponent<Rigidbody>();
            if (string.IsNullOrEmpty(prompt) || prompt == "Press E to use") prompt = "Press E to pick up";
        }

        protected override void OnFired()
        {
            DKPlayerController player = FindFirstObjectByType<DKPlayerController>();
            if (player != null) PickUp(player);
        }

        public void PickUp(DKPlayerController player)
        {
            if (s_Held != null && s_Held != this) s_Held.Drop();
            m_Holder = player;
            s_Held = this;
            m_PickFrame = Time.frameCount;
            GetComponentsInChildren(true, m_Colliders);
            CharacterController cc = player.GetComponent<CharacterController>();
            for (int i = 0; i < m_Colliders.Count; i++)
            {
                if (cc != null && m_Colliders[i] != null && !m_Colliders[i].isTrigger) Physics.IgnoreCollision(cc, m_Colliders[i], true);
            }

            if (m_Body != null)
            {
                m_WasKinematic = m_Body.isKinematic;
                m_Body.isKinematic = true;
            }

            OnPickedUp();
        }

        /// <summary>Puts it down in front of the player (or where it is now).</summary>
        public void Drop()
        {
            if (m_Holder == null) return;
            DKPlayerController holder = m_Holder;
            m_Holder = null;
            if (s_Held == this) s_Held = null;

            CharacterController cc = holder != null ? holder.GetComponent<CharacterController>() : null;
            for (int i = 0; i < m_Colliders.Count; i++)
            {
                if (cc != null && m_Colliders[i] != null && !m_Colliders[i].isTrigger) Physics.IgnoreCollision(cc, m_Colliders[i], false);
            }

            if (m_Body != null)
            {
                m_Body.isKinematic = m_WasKinematic;
                if (!m_Body.isKinematic) m_Body.linearVelocity = Vector3.zero;
            }

            if (dropFeedback != null) dropFeedback.Play(transform.position, transform, null);
            OnDropped();
            onDropped.Run(gameObject);
        }

        /// <summary>Called right after the player picks it up.</summary>
        protected virtual void OnPickedUp()
        {
        }

        /// <summary>Called right after it is put down. Override to snap it somewhere (build grid, socket).</summary>
        protected virtual void OnDropped()
        {
        }

        /// <summary>The point in front of the player where it floats.</summary>
        protected Vector3 HoldPoint()
        {
            Transform t = m_Holder.transform;
            return t.position + t.right * holdOffset.x + Vector3.up * holdOffset.y + t.forward * holdOffset.z;
        }

        protected virtual void LateUpdate()
        {
            if (m_Holder == null) return;
            if (!m_Holder.isActiveAndEnabled)
            {
                Drop();
                return;
            }

            Vector3 target = HoldPoint();
            transform.position = Vector3.Lerp(transform.position, target, Time.deltaTime * k_FollowSpeed);
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0f, m_Holder.transform.eulerAngles.y, 0f), Time.deltaTime * k_FollowSpeed);

            bool playing = DKGame.Current == null || DKGame.Current.IsPlaying;
            if (playing && Time.frameCount != m_PickFrame && DKInput.Interact.WasPressedThisFrame())
            {
                Drop();
            }
        }

        protected override void OnDisable()
        {
            if (m_Holder != null) Drop();
            base.OnDisable();
        }

        protected override bool CanFocus()
        {
            return m_Holder == null;
        }

        public override string Explain()
        {
            return "Press E near it" + RequiresText() + " to pick it up; press E again to put it down." +
                   (onActivate.IsEmpty ? "" : " On pick-up: " + onActivate.Describe() + ".") +
                   (onDropped.IsEmpty ? "" : " On put-down: " + onDropped.Describe() + ".");
        }

        public override void CollectWiring(List<DKStateAsset> reads, List<DKStateAsset> writes)
        {
            base.CollectWiring(reads, writes);
            onDropped.CollectWrites(writes);
        }

        public override void Validate(List<string> warnings)
        {
        }
    }
}
