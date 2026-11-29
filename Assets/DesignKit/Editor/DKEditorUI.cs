using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace DepaGame.DesignKit.Editor
{
    /// <summary>Shared drawing helpers so every Design Kit inspector looks like the course slides.</summary>
    public static class DKEditorUI
    {
        private static GUIStyle s_Lesson;
        private static GUIStyle s_Title;
        private static GUIStyle s_Summary;
        private static GUIStyle s_BoxText;
        private static GUIStyle s_BoxHeader;

        private static void Init()
        {
            if (s_Title != null) return;
            s_Lesson = new GUIStyle(EditorStyles.miniBoldLabel);
            s_Lesson.normal.textColor = DKPalette.Cyan;
            s_Title = new GUIStyle(EditorStyles.boldLabel);
            s_Title.fontSize = 15;
            s_Title.normal.textColor = Color.white;
            s_Summary = new GUIStyle(EditorStyles.wordWrappedMiniLabel);
            s_Summary.normal.textColor = DKPalette.Muted;
            s_BoxText = new GUIStyle(EditorStyles.wordWrappedLabel);
            s_BoxText.richText = true;
            s_BoxHeader = new GUIStyle(EditorStyles.miniBoldLabel);
            s_BoxHeader.normal.textColor = DKPalette.Magenta;
        }

        public static DKInfoAttribute InfoOf(Type type)
        {
            object[] attributes = type.GetCustomAttributes(typeof(DKInfoAttribute), false);
            return attributes.Length > 0 ? (DKInfoAttribute)attributes[0] : null;
        }

        public static string NiceName(Type type)
        {
            string n = type.Name.StartsWith("DK") ? type.Name.Substring(2) : type.Name;
            return ObjectNames.NicifyVariableName(n);
        }

        /// <summary>Navy header card: "L3.3 · DESIGN KIT", component name, one-line summary.</summary>
        public static void Header(Type type, string subtitle)
        {
            Init();
            DKInfoAttribute info = InfoOf(type);
            string lesson = info != null ? info.lesson : "";
            string summary = info != null ? info.summary : "";

            float width = EditorGUIUtility.currentViewWidth - 30f;
            float summaryHeight = string.IsNullOrEmpty(summary) ? 0f : s_Summary.CalcHeight(new GUIContent(summary), width - 20f);
            Rect rect = GUILayoutUtility.GetRect(width, 46f + summaryHeight);
            EditorGUI.DrawRect(rect, DKPalette.Navy);
            EditorGUI.DrawRect(new Rect(rect.x, rect.y, 4f, rect.height), DKPalette.Magenta);
            string chip = (string.IsNullOrEmpty(lesson) ? "" : lesson.ToUpper() + "  ·  ") + "DESIGN KIT" +
                          (string.IsNullOrEmpty(subtitle) ? "" : "  ·  " + subtitle.ToUpper());
            GUI.Label(new Rect(rect.x + 12f, rect.y + 4f, rect.width - 16f, 16f), chip, s_Lesson);
            GUI.Label(new Rect(rect.x + 12f, rect.y + 19f, rect.width - 16f, 22f), NiceName(type), s_Title);
            if (summaryHeight > 0f)
            {
                GUI.Label(new Rect(rect.x + 12f, rect.y + 42f, rect.width - 20f, summaryHeight), summary, s_Summary);
            }

            EditorGUILayout.Space(4f);
        }

        /// <summary>The "what it does now" sentence, recomputed from the current settings.</summary>
        public static void ExplainBox(string text)
        {
            if (string.IsNullOrEmpty(text)) return;
            Init();
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            GUILayout.Label("WHAT IT DOES NOW", s_BoxHeader);
            GUILayout.Label(text, s_BoxText);
            EditorGUILayout.EndVertical();
        }

        public static void Warnings(List<string> warnings)
        {
            for (int i = 0; i < warnings.Count; i++)
            {
                EditorGUILayout.HelpBox(warnings[i], MessageType.Warning);
            }
        }

        public static void SectionLabel(string text)
        {
            Init();
            EditorGUILayout.Space(6f);
            GUILayout.Label(text.ToUpper(), s_BoxHeader);
        }

        /// <summary>Finds the C# field behind a top-level serialized property (to know its type).</summary>
        public static FieldInfo FieldOf(Type type, string name)
        {
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            while (type != null)
            {
                FieldInfo f = type.GetField(name, flags);
                if (f != null) return f;
                type = type.BaseType;
            }

            return null;
        }

        public static bool IsDesignKitAsset(Type t)
        {
            return t != null && (typeof(DKDataAsset).IsAssignableFrom(t) || typeof(DKStateAsset).IsAssignableFrom(t));
        }

        /// <summary>Lesson 3.4 step 2 "Create the asset": asks where to save, creates it, returns it.</summary>
        public static ScriptableObject CreateAssetInteractive(Type type, string suggestedName)
        {
            string folder = DKAssetFactory.DefaultFolderFor(type);
            DKAssetFactory.EnsureFolder(folder);
            string path = EditorUtility.SaveFilePanelInProject("New " + NiceName(type), suggestedName, "asset",
                "Where should the new " + NiceName(type) + " asset be saved?", folder);
            if (string.IsNullOrEmpty(path)) return null;
            ScriptableObject asset = ScriptableObject.CreateInstance(type);
            AssetDatabase.CreateAsset(asset, path);
            AssetDatabase.SaveAssets();
            EditorGUIUtility.PingObject(asset);
            return asset;
        }

        /// <summary>Every Design Kit component in the open scenes.</summary>
        public static DKBehaviour[] SceneBehaviours()
        {
            return UnityEngine.Object.FindObjectsByType<DKBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        }

        /// <summary>Scene objects that reference this asset in any serialized field (for "Used by").</summary>
        public static List<Component> UsersOf(UnityEngine.Object asset)
        {
            List<Component> users = new List<Component>();
            if (asset == null) return users;
            DKBehaviour[] all = SceneBehaviours();
            for (int i = 0; i < all.Length; i++)
            {
                SerializedObject so = new SerializedObject(all[i]);
                SerializedProperty it = so.GetIterator();
                while (it.Next(true))
                {
                    if (it.propertyType == SerializedPropertyType.ObjectReference && it.objectReferenceValue == asset)
                    {
                        users.Add(all[i]);
                        break;
                    }
                }
            }

            return users;
        }

        public static void UsedByList(UnityEngine.Object asset)
        {
            List<Component> users = UsersOf(asset);
            SectionLabel("Used in the open scene by " + users.Count + " object(s)");
            for (int i = 0; i < users.Count && i < 30; i++)
            {
                EditorGUILayout.BeginHorizontal();
                GUILayout.Label("• " + users[i].gameObject.name + "  (" + NiceName(users[i].GetType()) + ")", EditorStyles.miniLabel);
                if (GUILayout.Button("Select", EditorStyles.miniButton, GUILayout.Width(52f)))
                {
                    Selection.activeObject = users[i].gameObject;
                    EditorGUIUtility.PingObject(users[i].gameObject);
                }

                EditorGUILayout.EndHorizontal();
            }
        }

        public static string SafeFileName(string s)
        {
            foreach (char c in Path.GetInvalidFileNameChars()) s = s.Replace(c, '_');
            return s;
        }
    }
}
