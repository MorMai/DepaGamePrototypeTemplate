using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace DepaGame.DesignKit
{
    public enum DKConditionType
    {
        Switch,
        Variable
    }

    public enum DKCompare
    {
        [InspectorName("=")] Equal,
        [InspectorName("≠")] NotEqual,
        [InspectorName(">")] Greater,
        [InspectorName("≥")] GreaterOrEqual,
        [InspectorName("<")] Less,
        [InspectorName("≤")] LessOrEqual
    }

    public enum DKMatch
    {
        [InspectorName("ALL are true (AND)")] All,
        [InspectorName("ANY is true (OR)")] Any
    }

    /// <summary>
    /// One check, written like a sentence: "Switch [Gate] is ON" or "Variable [Coins] ≥ 5".
    /// </summary>
    [Serializable]
    public class DKCondition
    {
        public DKConditionType type = DKConditionType.Switch;

        public DKSwitch switchAsset;
        [Tooltip("ON = the switch must be ON. OFF = the switch must be OFF (this is how you write NOT).")]
        public bool switchIsOn = true;

        public DKVariable variable;
        public DKCompare compare = DKCompare.GreaterOrEqual;
        public int value = 1;

        public DKStateAsset Source
        {
            get
            {
                if (type == DKConditionType.Switch)
                {
                    return switchAsset;
                }

                return variable;
            }
        }

        public bool IsValid
        {
            get { return Source != null; }
        }

        public bool Evaluate()
        {
            if (type == DKConditionType.Switch)
            {
                return switchAsset != null && switchAsset.IsOn == switchIsOn;
            }

            if (variable == null)
            {
                return false;
            }

            return Compare(variable.Value, compare, value);
        }

        public static bool Compare(int left, DKCompare op, int right)
        {
            switch (op)
            {
                case DKCompare.Equal: return left == right;
                case DKCompare.NotEqual: return left != right;
                case DKCompare.Greater: return left > right;
                case DKCompare.GreaterOrEqual: return left >= right;
                case DKCompare.Less: return left < right;
                case DKCompare.LessOrEqual: return left <= right;
            }

            return false;
        }

        public static string Symbol(DKCompare op)
        {
            switch (op)
            {
                case DKCompare.Equal: return "=";
                case DKCompare.NotEqual: return "≠";
                case DKCompare.Greater: return ">";
                case DKCompare.GreaterOrEqual: return "≥";
                case DKCompare.Less: return "<";
                case DKCompare.LessOrEqual: return "≤";
            }

            return "?";
        }

        public string Describe()
        {
            if (type == DKConditionType.Switch)
            {
                string name = switchAsset != null ? switchAsset.name : "(no switch)";
                return "Switch '" + name + "' is " + (switchIsOn ? "ON" : "OFF");
            }

            string varName = variable != null ? variable.name : "(no variable)";
            return "'" + varName + "' " + Symbol(compare) + " " + value;
        }
    }

    /// <summary>
    /// A list of checks joined by AND or OR. An empty list is always true.
    /// </summary>
    [Serializable]
    public class DKConditionList
    {
        public DKMatch match = DKMatch.All;
        public List<DKCondition> conditions = new List<DKCondition>();

        public bool IsEmpty
        {
            get
            {
                if (conditions == null)
                {
                    return true;
                }

                for (int i = 0; i < conditions.Count; i++)
                {
                    if (conditions[i] != null && conditions[i].IsValid)
                    {
                        return false;
                    }
                }

                return true;
            }
        }

        public bool Evaluate()
        {
            if (IsEmpty)
            {
                return true;
            }

            bool any = false;
            for (int i = 0; i < conditions.Count; i++)
            {
                DKCondition c = conditions[i];
                if (c == null || !c.IsValid)
                {
                    continue;
                }

                bool result = c.Evaluate();
                if (match == DKMatch.All && !result)
                {
                    return false;
                }

                if (result)
                {
                    any = true;
                }
            }

            return match == DKMatch.All || any;
        }

        public void Subscribe(Action callback)
        {
            if (conditions == null || callback == null)
            {
                return;
            }

            HashSet<DKStateAsset> seen = new HashSet<DKStateAsset>();
            for (int i = 0; i < conditions.Count; i++)
            {
                DKCondition c = conditions[i];
                if (c != null && c.Source != null && seen.Add(c.Source))
                {
                    c.Source.Changed += callback;
                }
            }
        }

        public void Unsubscribe(Action callback)
        {
            if (conditions == null || callback == null)
            {
                return;
            }

            for (int i = 0; i < conditions.Count; i++)
            {
                DKCondition c = conditions[i];
                if (c != null && c.Source != null)
                {
                    c.Source.Changed -= callback;
                }
            }
        }

        public void CollectSources(List<DKStateAsset> into)
        {
            if (conditions == null)
            {
                return;
            }

            for (int i = 0; i < conditions.Count; i++)
            {
                if (conditions[i] != null && conditions[i].Source != null)
                {
                    into.Add(conditions[i].Source);
                }
            }
        }

        public string Describe()
        {
            if (IsEmpty)
            {
                return "always";
            }

            StringBuilder sb = new StringBuilder();
            string joiner = match == DKMatch.All ? " AND " : " OR ";
            bool first = true;
            for (int i = 0; i < conditions.Count; i++)
            {
                DKCondition c = conditions[i];
                if (c == null || !c.IsValid)
                {
                    continue;
                }

                if (!first)
                {
                    sb.Append(joiner);
                }

                sb.Append(c.Describe());
                first = false;
            }

            return sb.ToString();
        }
    }
}
