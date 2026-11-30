using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// The free end of a Rope. Press E to pick it up, E again to put it down.
    /// Put it down near a Rope Socket and it plugs in. Pick it up again to unplug it.
    /// </summary>
    [DKInfo("L3.3", "The end of a Rope you carry with E. Put it down near a Rope Socket to plug it in.")]
    [AddComponentMenu("Design Kit/Level/Rope End")]
    public class DKRopeEnd : DKCarryable
    {
        [Tooltip("Wiring: the rope this end belongs to. Found in parents if empty.")]
        public DKRope rope;

        private DKRopeSocket m_Socket;

        public bool IsPlugged
        {
            get { return m_Socket != null; }
        }

        public DKRopeSocket Socket
        {
            get { return m_Socket; }
        }

        /// <summary>Where the rope's last point is held: the socket, or this object while carried.</summary>
        public Vector3 PinPosition
        {
            get { return m_Socket != null ? m_Socket.PlugPoint : transform.position; }
        }

        protected override void Awake()
        {
            base.Awake();
            if (rope == null) rope = GetComponentInParent<DKRope>();
            if (prompt == "Press E to pick up") prompt = "Press E to pick up the rope";
        }

        protected override bool CanFocus()
        {
            if (m_Socket != null && m_Socket.lockWhenPlugged) return false;
            return base.CanFocus();
        }

        public override string PromptText
        {
            get { return m_Socket != null ? "Press E to unplug the rope" : prompt; }
        }

        /// <summary>The rope moves the end while nobody holds it and it is not plugged in.</summary>
        public void FollowRope(Vector3 point)
        {
            if (!IsHeld && m_Socket == null) transform.position = point;
        }

        protected override void OnPickedUp()
        {
            if (m_Socket != null)
            {
                DKRopeSocket s = m_Socket;
                m_Socket = null;
                s.Unplug(this);
            }
        }

        protected override void OnDropped()
        {
            DKRopeSocket best = DKRopeSocket.Nearest(transform.position, this);
            if (best != null && best.TryPlug(this))
            {
                m_Socket = best;
                transform.position = best.PlugPoint;
            }
        }

        public override string Explain()
        {
            return "Press E to carry the rope end. Put it down within a socket's snap distance to plug it in" +
                   (m_Socket != null ? " (now in '" + m_Socket.name + "')." : ".");
        }
    }
}
