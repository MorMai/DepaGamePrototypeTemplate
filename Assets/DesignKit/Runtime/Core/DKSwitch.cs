using System;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// An ON/OFF flag saved as an asset. Sensors turn it ON or OFF; reactors check it.
    /// Create one with: Project window ▸ right-click ▸ Create ▸ Design Kit ▸ Switch.
    /// </summary>
    [DKInfo("L3.3", "An ON/OFF memory shared by objects (like RPG Maker switches).")]
    [CreateAssetMenu(fileName = "New Switch", menuName = "Design Kit/Switch (ON-OFF)", order = 0)]
    public class DKSwitch : DKStateAsset
    {
        [Tooltip("Value when the scene starts.")]
        public bool startsOn;

        [NonSerialized] private bool m_Value;

        public bool IsOn
        {
            get { return m_Value; }
        }

        public override string ValueText
        {
            get { return m_Value ? "ON" : "OFF"; }
        }

        public void Set(bool on)
        {
            if (m_Value == on)
            {
                return;
            }

            m_Value = on;
            RaiseChanged();
        }

        public void TurnOn()
        {
            Set(true);
        }

        public void TurnOff()
        {
            Set(false);
        }

        public void Toggle()
        {
            Set(!m_Value);
        }

        public override void ResetToStart()
        {
            m_Value = startsOn;
        }
    }
}
