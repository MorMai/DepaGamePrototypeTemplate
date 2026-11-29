using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Events;

namespace DepaGame.DesignKit
{
    public enum DKActionType
    {
        [InspectorName("Switch ▸ Turn ON")] SwitchOn,
        [InspectorName("Switch ▸ Turn OFF")] SwitchOff,
        [InspectorName("Switch ▸ Toggle")] SwitchToggle,
        [InspectorName("Variable ▸ Add")] VariableAdd,
        [InspectorName("Variable ▸ Set")] VariableSet,
        [InspectorName("Object ▸ Show")] ShowObject,
        [InspectorName("Object ▸ Hide")] HideObject,
        [InspectorName("Show Message")] ShowMessage,
        [InspectorName("Play Feedback")] PlayFeedback,
        [InspectorName("Load Scene")] LoadScene
    }

    /// <summary>
    /// One step to run, like an RPG Maker event command: "Turn Switch [Gate] ON", "Add 1 to [Keys]".
    /// </summary>
    [Serializable]
    public class DKAction
    {
        public DKActionType type = DKActionType.SwitchOn;
        public DKSwitch switchAsset;
        public DKVariable variable;
        public int amount = 1;
        public GameObject target;
        public DKFeedbackData feedback;
        [TextArea(1, 3)] public string text;

        public DKStateAsset Writes
        {
            get
            {
                switch (type)
                {
                    case DKActionType.SwitchOn:
                    case DKActionType.SwitchOff:
                    case DKActionType.SwitchToggle:
                        return switchAsset;
                    case DKActionType.VariableAdd:
                    case DKActionType.VariableSet:
                        return variable;
                }

                return null;
            }
        }

        public void Run(GameObject source)
        {
            switch (type)
            {
                case DKActionType.SwitchOn:
                    if (switchAsset != null) switchAsset.Set(true);
                    break;
                case DKActionType.SwitchOff:
                    if (switchAsset != null) switchAsset.Set(false);
                    break;
                case DKActionType.SwitchToggle:
                    if (switchAsset != null) switchAsset.Toggle();
                    break;
                case DKActionType.VariableAdd:
                    if (variable != null) variable.Add(amount);
                    break;
                case DKActionType.VariableSet:
                    if (variable != null) variable.Set(amount);
                    break;
                case DKActionType.ShowObject:
                    if (target != null) target.SetActive(true);
                    break;
                case DKActionType.HideObject:
                    if (target != null) target.SetActive(false);
                    break;
                case DKActionType.ShowMessage:
                    if (!string.IsNullOrEmpty(text)) DKScreens.ShowMessage(text);
                    break;
                case DKActionType.PlayFeedback:
                    if (feedback != null)
                    {
                        if (source != null) feedback.Play(source.transform.position, source.transform, null);
                        else feedback.Play();
                    }
                    break;
                case DKActionType.LoadScene:
                    if (!string.IsNullOrEmpty(text)) DKGame.Instance.LoadScene(text.Trim());
                    break;
            }
        }

        public string Describe()
        {
            switch (type)
            {
                case DKActionType.SwitchOn: return "turn '" + Name(switchAsset) + "' ON";
                case DKActionType.SwitchOff: return "turn '" + Name(switchAsset) + "' OFF";
                case DKActionType.SwitchToggle: return "toggle '" + Name(switchAsset) + "'";
                case DKActionType.VariableAdd: return "add " + amount + " to '" + Name(variable) + "'";
                case DKActionType.VariableSet: return "set '" + Name(variable) + "' to " + amount;
                case DKActionType.ShowObject: return "show " + Name(target);
                case DKActionType.HideObject: return "hide " + Name(target);
                case DKActionType.ShowMessage: return "say \"" + Short(text) + "\"";
                case DKActionType.PlayFeedback: return "play feedback " + Name(feedback);
                case DKActionType.LoadScene: return "load scene '" + Short(text) + "'";
            }

            return "?";
        }

        private static string Name(UnityEngine.Object obj)
        {
            return obj != null ? obj.name : "(none)";
        }

        private static string Short(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            s = s.Replace('\n', ' ');
            return s.Length > 28 ? s.Substring(0, 28) + "…" : s;
        }
    }

    /// <summary>A list of actions run top to bottom, plus an optional UnityEvent for advanced wiring.</summary>
    [Serializable]
    public class DKActionList
    {
        public List<DKAction> actions = new List<DKAction>();

        [Tooltip("Advanced: call any public method on any object.")]
        public UnityEvent extra = new UnityEvent();

        public bool IsEmpty
        {
            get
            {
                bool noActions = actions == null || actions.Count == 0;
                bool noExtra = extra == null || extra.GetPersistentEventCount() == 0;
                return noActions && noExtra;
            }
        }

        public void Run(GameObject source)
        {
            if (actions != null)
            {
                // Copy so an action that changes the list (rare) cannot break the loop.
                DKAction[] copy = actions.ToArray();
                for (int i = 0; i < copy.Length; i++)
                {
                    if (copy[i] != null)
                    {
                        copy[i].Run(source);
                    }
                }
            }

            if (extra != null)
            {
                extra.Invoke();
            }
        }

        public void CollectWrites(List<DKStateAsset> into)
        {
            if (actions == null)
            {
                return;
            }

            for (int i = 0; i < actions.Count; i++)
            {
                if (actions[i] != null && actions[i].Writes != null)
                {
                    into.Add(actions[i].Writes);
                }
            }
        }

        public string Describe()
        {
            if (IsEmpty)
            {
                return "nothing";
            }

            StringBuilder sb = new StringBuilder();
            if (actions != null)
            {
                for (int i = 0; i < actions.Count; i++)
                {
                    if (actions[i] == null) continue;
                    if (sb.Length > 0) sb.Append(", then ");
                    sb.Append(actions[i].Describe());
                }
            }

            if (extra != null && extra.GetPersistentEventCount() > 0)
            {
                if (sb.Length > 0) sb.Append(", then ");
                sb.Append(extra.GetPersistentEventCount() + " extra call(s)");
            }

            return sb.ToString();
        }
    }
}
