using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// A plate on the floor. Pressed while the player or a box stands on it.
    /// Classic use: "Turn Switch [Gate] ON" when pressed, "Turn Switch [Gate] OFF" when released.
    /// </summary>
    [DKInfo("L3.3", "Floor plate pressed by the player or a box. Runs actions on press and on release.")]
    [AddComponentMenu("Design Kit/Sensors/Pressure Plate")]
    public class DKPressurePlate : DKTriggerZone
    {
        [Header("Pressure Plate")]
        [Tooltip("Part of this prefab: the top that sinks and changes colour (depth and colours are in Game Feel Data).")]
        public Transform plateTop;
        [Tooltip("Logic: stay pressed forever after the first press.")]
        public bool latch;

        private const float k_PressSpeed = 15f;

        private Vector3 m_TopStart;
        private bool m_Pressed;
        private Renderer m_TopRenderer;
        private MaterialPropertyBlock m_Block;

        public bool IsPressed
        {
            get { return m_Pressed; }
        }

        private void Reset()
        {
            who = DKWho.PlayerOrRigidbody;
            DKUtil.EnsureTrigger(gameObject, new Vector3(1.6f, 0.8f, 1.6f), new Vector3(0f, 0.4f, 0f));
        }

        protected override void Awake()
        {
            DKUtil.EnsureTrigger(gameObject, new Vector3(1.6f, 0.8f, 1.6f), new Vector3(0f, 0.4f, 0f));
            if (plateTop != null)
            {
                m_TopStart = plateTop.localPosition;
                m_TopRenderer = plateTop.GetComponent<Renderer>();
            }

            m_Block = new MaterialPropertyBlock();
            Paint();
        }

        private void Update()
        {
            if (plateTop != null)
            {
                Vector3 target = m_TopStart + (m_Pressed ? Vector3.down * DKGameFeelData.Active.platePressDepth : Vector3.zero);
                plateTop.localPosition = Vector3.Lerp(plateTop.localPosition, target, Time.deltaTime * k_PressSpeed);
            }
        }

        protected override void OnFirstEnter(Collider other)
        {
            if (m_Pressed)
            {
                return;
            }

            if (TryFire())
            {
                m_Pressed = true;
                Paint();
            }
        }

        protected override void OnLastExit(Collider other)
        {
            if (!m_Pressed || latch)
            {
                return;
            }

            m_Pressed = false;
            Paint();
            onExit.Run(gameObject);
        }

        private void Paint()
        {
            if (m_TopRenderer == null)
            {
                return;
            }

            DKGameFeelData feel = DKGameFeelData.Active;
            DKUtil.SetTintGlow(m_TopRenderer, m_Block, m_Pressed ? feel.platePressedColor : feel.plateIdleColor);
        }

        public override string Explain()
        {
            string s = "When " + WhoText() + " stands on it" + RequiresText() + ": " + onActivate.Describe() + ".";
            if (latch) s += " Stays pressed forever.";
            else if (!onExit.IsEmpty) s += " When released: " + onExit.Describe() + ".";
            else s += " (Tip: add 'When released' actions, e.g. turn the same switch OFF.)";
            return s;
        }
    }
}
