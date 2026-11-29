using System;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// A whole number saved as an asset: coins, keys, score, how many plates are pressed...
    /// Create one with: Project window ▸ right-click ▸ Create ▸ Design Kit ▸ Variable.
    /// </summary>
    [DKInfo("L3.3", "A number memory shared by objects: coins, keys, gems, score (like RPG Maker variables).")]
    [CreateAssetMenu(fileName = "New Variable", menuName = "Design Kit/Variable (Number)", order = 1)]
    public class DKVariable : DKStateAsset
    {
        [Tooltip("Value when the scene starts.")]
        public int startValue;

        [Tooltip("Keep the value between Min and Max.")]
        public bool clamp;
        public int min;
        public int max = 99;

        [NonSerialized] private int m_Value;

        public int Value
        {
            get { return m_Value; }
        }

        public override string ValueText
        {
            get { return m_Value.ToString(); }
        }

        public void Set(int value)
        {
            if (clamp)
            {
                value = Mathf.Clamp(value, min, max);
            }

            if (m_Value == value)
            {
                return;
            }

            m_Value = value;
            RaiseChanged();
        }

        public void Add(int amount)
        {
            Set(m_Value + amount);
        }

        public override void ResetToStart()
        {
            m_Value = clamp ? Mathf.Clamp(startValue, min, max) : startValue;
        }

        /// <summary>Makes a throw-away variable that only exists while playing.</summary>
        public static DKVariable CreateRuntime(string displayName, int start)
        {
            DKVariable variable = CreateInstance<DKVariable>();
            variable.name = displayName;
            variable.startValue = start;
            variable.ResetToStart();
            return variable;
        }
    }
}
