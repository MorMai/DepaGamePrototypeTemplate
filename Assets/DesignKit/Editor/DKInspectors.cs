using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace DepaGame.DesignKit.Editor
{
    /// <summary>
    /// Inspector for every Design Kit component:
    ///   header (lesson + summary) → "What it does now" → warnings → fields.
    /// Data asset fields get a "New" button (L3.4: Create the asset) and an inline editor
    /// so designers can tune the shared asset without leaving the object.
    /// </summary>
    [CustomEditor(typeof(DKBehaviour), true)]
    [CanEditMultipleObjects]
    public class DKBehaviourEditor : UnityEditor.Editor
    {
        private readonly Dictionary<string, UnityEditor.Editor> m_Inline = new Dictionary<string, UnityEditor.Editor>();
        private readonly Dictionary<string, bool> m_Fold = new Dictionary<string, bool>();

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            DKEditorUI.Header(target.GetType(), "Component");

            if (!serializedObject.isEditingMultipleObjects)
            {
                DKBehaviour b = (DKBehaviour)target;
                DKEditorUI.ExplainBox(b.Explain());
                List<string> warnings = new List<string>();
                b.Validate(warnings);
                DKEditorUI.Warnings(warnings);
            }

            SerializedProperty it = serializedObject.GetIterator();
            bool enter = true;
            while (it.NextVisible(enter))
            {
                enter = false;
                if (it.propertyPath == "m_Script") continue;
                DrawProperty(it.Copy());
            }

            serializedObject.ApplyModifiedProperties();
        }

        private void DrawProperty(SerializedProperty p)
        {
            FieldInfo field = p.depth == 0 ? DKEditorUI.FieldOf(target.GetType(), p.name) : null;
            Type type = field != null ? field.FieldType : null;
            if (p.propertyType == SerializedPropertyType.ObjectReference && DKEditorUI.IsDesignKitAsset(type))
            {
                DataField(p, type);
                return;
            }

            EditorGUILayout.PropertyField(p, true);
        }

        private void DataField(SerializedProperty p, Type type)
        {
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.PropertyField(p, true);
            if (p.objectReferenceValue == null && !p.hasMultipleDifferentValues)
            {
                if (GUILayout.Button(new GUIContent("New", "Create a new " + DKEditorUI.NiceName(type) + " asset and assign it"),
                        EditorStyles.miniButton, GUILayout.Width(42f)))
                {
                    string suggested = DKAssetFactory.PrefixFor(type) + DKEditorUI.SafeFileName(((Component)target).gameObject.name);
                    ScriptableObject created = DKEditorUI.CreateAssetInteractive(type, suggested);
                    if (created != null) p.objectReferenceValue = created;
                }
            }

            EditorGUILayout.EndHorizontal();

            if (p.objectReferenceValue == null || serializedObject.isEditingMultipleObjects || !typeof(DKDataAsset).IsAssignableFrom(type))
            {
                return;
            }

            bool open;
            m_Fold.TryGetValue(p.propertyPath, out open);
            EditorGUI.indentLevel++;
            open = EditorGUILayout.Foldout(open, "Edit '" + p.objectReferenceValue.name + "' (shared: changes affect every object using it)", true);
            m_Fold[p.propertyPath] = open;
            if (open)
            {
                UnityEditor.Editor ed;
                m_Inline.TryGetValue(p.propertyPath, out ed);
                CreateCachedEditor(p.objectReferenceValue, null, ref ed);
                m_Inline[p.propertyPath] = ed;
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                ed.OnInspectorGUI();
                EditorGUILayout.EndVertical();
            }

            EditorGUI.indentLevel--;
        }

        private void OnDisable()
        {
            foreach (KeyValuePair<string, UnityEditor.Editor> kv in m_Inline)
            {
                if (kv.Value != null) DestroyImmediate(kv.Value);
            }

            m_Inline.Clear();
        }
    }

    /// <summary>Inspector for data assets: header, what it means, warnings, fields, and which scene objects use it.</summary>
    [CustomEditor(typeof(DKDataAsset), true)]
    [CanEditMultipleObjects]
    public class DKDataAssetEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            DKEditorUI.Header(target.GetType(), "Data asset");
            if (!serializedObject.isEditingMultipleObjects)
            {
                DKDataAsset d = (DKDataAsset)target;
                DKEditorUI.ExplainBox(d.Explain());
                List<string> warnings = new List<string>();
                d.Validate(warnings);
                DKEditorUI.Warnings(warnings);
            }

            DrawPropertiesExcluding(serializedObject, "m_Script");
            serializedObject.ApplyModifiedProperties();

            if (!serializedObject.isEditingMultipleObjects && EditorUtility.IsPersistent(target))
            {
                DKEditorUI.UsedByList(target);
            }
        }
    }

    /// <summary>Switch / Variable inspector: live value while playing, test buttons, readers and writers.</summary>
    [CustomEditor(typeof(DKStateAsset), true)]
    public class DKStateAssetEditor : UnityEditor.Editor
    {
        public override bool RequiresConstantRepaint()
        {
            return Application.isPlaying;
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            DKEditorUI.Header(target.GetType(), target is DKSwitch ? "Switch" : "Variable");
            DrawPropertiesExcluding(serializedObject, "m_Script");
            serializedObject.ApplyModifiedProperties();

            DKStateAsset state = (DKStateAsset)target;
            DKEditorUI.SectionLabel(Application.isPlaying ? "Live value (playing)" : "Value");
            EditorGUILayout.BeginHorizontal();
            GUIStyle big = new GUIStyle(EditorStyles.boldLabel);
            big.fontSize = 18;
            GUILayout.Label(state.ValueText, big, GUILayout.Width(90f));
            using (new EditorGUI.DisabledScope(!Application.isPlaying))
            {
                DKSwitch sw = state as DKSwitch;
                DKVariable v = state as DKVariable;
                if (sw != null)
                {
                    if (GUILayout.Button("Turn ON")) sw.Set(true);
                    if (GUILayout.Button("Turn OFF")) sw.Set(false);
                    if (GUILayout.Button("Toggle")) sw.Toggle();
                }
                else if (v != null)
                {
                    if (GUILayout.Button("−1")) v.Add(-1);
                    if (GUILayout.Button("+1")) v.Add(1);
                    if (GUILayout.Button("Reset")) v.ResetToStart();
                }
            }

            EditorGUILayout.EndHorizontal();
            if (!Application.isPlaying)
            {
                EditorGUILayout.HelpBox("Press Play to see the live value and test the puzzle with these buttons.", MessageType.None);
            }

            // Readers and writers in the open scene.
            List<string> readers = new List<string>();
            List<string> writers = new List<string>();
            List<DKStateAsset> r = new List<DKStateAsset>();
            List<DKStateAsset> w = new List<DKStateAsset>();
            DKBehaviour[] all = DKEditorUI.SceneBehaviours();
            for (int i = 0; i < all.Length; i++)
            {
                r.Clear();
                w.Clear();
                all[i].CollectWiring(r, w);
                string label = all[i].gameObject.name + " (" + DKEditorUI.NiceName(all[i].GetType()) + ")";
                if (w.Contains(state)) writers.Add(label);
                if (r.Contains(state)) readers.Add(label);
            }

            DKEditorUI.SectionLabel("Changed by (sensors)");
            GUILayout.Label(writers.Count == 0 ? "nothing in the open scene" : "• " + string.Join("\n• ", writers.ToArray()), EditorStyles.wordWrappedMiniLabel);
            DKEditorUI.SectionLabel("Checked by (reactors)");
            GUILayout.Label(readers.Count == 0 ? "nothing in the open scene" : "• " + string.Join("\n• ", readers.ToArray()), EditorStyles.wordWrappedMiniLabel);
        }
    }
}
