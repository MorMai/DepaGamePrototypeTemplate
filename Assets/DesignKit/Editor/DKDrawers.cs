using UnityEditor;
using UnityEngine;

namespace DepaGame.DesignKit.Editor
{
    /// <summary>
    /// Draws one condition as a readable one-line sentence:
    ///   [Switch ▾] [Gate      ] is [ON ▾]
    ///   [Variable ▾] [Coins   ] [≥ ▾] [5]
    /// </summary>
    [CustomPropertyDrawer(typeof(DKCondition))]
    public class DKConditionDrawer : PropertyDrawer
    {
        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return EditorGUIUtility.singleLineHeight + 2f;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.BeginProperty(position, label, property);
            int indent = EditorGUI.indentLevel;
            EditorGUI.indentLevel = 0;
            Rect r = new Rect(position.x, position.y + 1f, position.width, EditorGUIUtility.singleLineHeight);

            SerializedProperty type = property.FindPropertyRelative("type");
            float typeW = 78f;
            EditorGUI.PropertyField(new Rect(r.x, r.y, typeW, r.height), type, GUIContent.none);
            float x = r.x + typeW + 4f;
            float rest = r.xMax - x;

            if (type.enumValueIndex == (int)DKConditionType.Switch)
            {
                float stateW = 62f;
                float isW = 18f;
                EditorGUI.PropertyField(new Rect(x, r.y, rest - stateW - isW - 8f, r.height), property.FindPropertyRelative("switchAsset"), GUIContent.none);
                EditorGUI.LabelField(new Rect(r.xMax - stateW - isW - 2f, r.y, isW, r.height), "is");
                SerializedProperty on = property.FindPropertyRelative("switchIsOn");
                int choice = EditorGUI.Popup(new Rect(r.xMax - stateW, r.y, stateW, r.height), on.boolValue ? 0 : 1, new[] { "ON", "OFF" });
                on.boolValue = choice == 0;
            }
            else
            {
                float opW = 44f;
                float valW = 48f;
                EditorGUI.PropertyField(new Rect(x, r.y, rest - opW - valW - 8f, r.height), property.FindPropertyRelative("variable"), GUIContent.none);
                SerializedProperty compare = property.FindPropertyRelative("compare");
                string[] symbols = { "=", "≠", ">", "≥", "<", "≤" };
                compare.enumValueIndex = EditorGUI.Popup(new Rect(r.xMax - opW - valW - 4f, r.y, opW, r.height), compare.enumValueIndex, symbols);
                EditorGUI.PropertyField(new Rect(r.xMax - valW, r.y, valW, r.height), property.FindPropertyRelative("value"), GUIContent.none);
            }

            EditorGUI.indentLevel = indent;
            EditorGUI.EndProperty();
        }
    }

    /// <summary>
    /// Draws one action as a readable line, like an RPG Maker event command:
    ///   [Switch ▸ Turn ON ▾] [Gate]
    ///   [Variable ▸ Add ▾] [Keys] [1]
    ///   [Show Message ▾] [Hello!]
    /// </summary>
    [CustomPropertyDrawer(typeof(DKAction))]
    public class DKActionDrawer : PropertyDrawer
    {
        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return EditorGUIUtility.singleLineHeight + 2f;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.BeginProperty(position, label, property);
            int indent = EditorGUI.indentLevel;
            EditorGUI.indentLevel = 0;
            Rect r = new Rect(position.x, position.y + 1f, position.width, EditorGUIUtility.singleLineHeight);

            SerializedProperty type = property.FindPropertyRelative("type");
            float typeW = Mathf.Min(150f, r.width * 0.45f);
            EditorGUI.PropertyField(new Rect(r.x, r.y, typeW, r.height), type, GUIContent.none);
            Rect rest = new Rect(r.x + typeW + 4f, r.y, r.width - typeW - 4f, r.height);
            DKActionType t = (DKActionType)type.enumValueIndex;

            switch (t)
            {
                case DKActionType.SwitchOn:
                case DKActionType.SwitchOff:
                case DKActionType.SwitchToggle:
                    EditorGUI.PropertyField(rest, property.FindPropertyRelative("switchAsset"), GUIContent.none);
                    break;
                case DKActionType.VariableAdd:
                case DKActionType.VariableSet:
                    EditorGUI.PropertyField(new Rect(rest.x, rest.y, rest.width - 52f, rest.height), property.FindPropertyRelative("variable"), GUIContent.none);
                    EditorGUI.PropertyField(new Rect(rest.xMax - 48f, rest.y, 48f, rest.height), property.FindPropertyRelative("amount"), GUIContent.none);
                    break;
                case DKActionType.ShowObject:
                case DKActionType.HideObject:
                    EditorGUI.PropertyField(rest, property.FindPropertyRelative("target"), GUIContent.none);
                    break;
                case DKActionType.PlayFeedback:
                    EditorGUI.PropertyField(rest, property.FindPropertyRelative("feedback"), GUIContent.none);
                    break;
                case DKActionType.ShowMessage:
                case DKActionType.LoadScene:
                    SerializedProperty text = property.FindPropertyRelative("text");
                    text.stringValue = EditorGUI.TextField(rest, text.stringValue);
                    break;
            }

            EditorGUI.indentLevel = indent;
            EditorGUI.EndProperty();
        }
    }
}
