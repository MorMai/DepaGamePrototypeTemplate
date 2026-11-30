using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// A chest opened with E. Usually locked: put 'Keys ≥ 1' in 'Only works when…' and the chest
    /// uses up one key when it opens. The lid swings open and the reward pops out.
    /// </summary>
    [DKInfo("L3.3", "Press E to open. Lock it with 'Only works when' (e.g. Keys ≥ 1); it can use up the key. Drops a reward.")]
    [AddComponentMenu("Design Kit/Sensors/Chest")]
    public class DKChest : DKInteractable
    {
        [Header("Chest")]
        [Tooltip("Part of this prefab: the lid that swings open.")]
        public Transform lid;
        [Tooltip("Lid angle when open (degrees around its local X).")]
        public float openAngle = -110f;
        [Tooltip("Optional wiring: subtract 1 from this Variable when it opens (the key is used up).")]
        public DKVariable useUpKey;
        [Tooltip("Prefab that pops out (e.g. DK Coin or DK Gem). Empty = nothing.")]
        public GameObject reward;
        [Min(0)] public int rewardCount = 3;

        private Quaternion m_LidClosed;
        private bool m_Open;

        private void Awake()
        {
            onlyOnce = true;
            if (lid != null) m_LidClosed = lid.localRotation;
            if (prompt == "Press E to use") prompt = "Press E to open the chest";
        }

        protected override void OnFired()
        {
            m_Open = true;
            if (useUpKey != null) useUpKey.Add(-1);
            for (int i = 0; reward != null && i < rewardCount; i++)
            {
                Vector3 pos = transform.position + transform.forward * 1.3f + transform.right * ((i - (rewardCount - 1) * 0.5f) * 1.1f);
                Instantiate(reward, pos, Quaternion.identity).name = reward.name;
            }
        }

        protected override void Update()
        {
            base.Update();
            if (lid != null)
            {
                Quaternion target = m_Open ? m_LidClosed * Quaternion.Euler(openAngle, 0f, 0f) : m_LidClosed;
                lid.localRotation = Quaternion.Slerp(lid.localRotation, target, Time.deltaTime * 8f);
            }
        }

        public override string Explain()
        {
            return "Press E" + RequiresText() + " to open it" + (useUpKey != null ? ", using up 1 '" + useUpKey.name + "'" : "") +
                   (reward != null ? "; " + rewardCount + " × " + reward.name + " pop out" : "") + (onActivate.IsEmpty ? "." : "; then " + onActivate.Describe() + ".");
        }
    }
}
