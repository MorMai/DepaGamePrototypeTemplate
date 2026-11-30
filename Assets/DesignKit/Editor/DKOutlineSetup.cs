using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace DepaGame.DesignKit.Editor
{
    /// <summary>
    /// Sets up Linework Lite's Free Outline for the kit (run by Build Everything):
    /// one outline settings asset (DK_OutlineSettings) drawing rendering layer "DK Outline",
    /// and the Free Outline renderer feature on every URP renderer in Assets/Settings.
    /// DKOutline / DKInteractable switch that rendering layer on a mesh to outline it.
    /// Never overwrites a settings asset you already tuned.
    /// Linework Lite is a free Asset Store package; it is looked up by name, so the kit still compiles and runs without it
    /// (no outlines then).
    /// </summary>
    public static class DKOutlineSetup
    {
        public const string SettingsPath = "Assets/DesignKit/Rendering/DK_OutlineSettings.asset";
        private const string LayerName = "DK Outline";
        private const string SettingsType = "LineworkLite.FreeOutline.FreeOutlineSettings, LineworkLite";
        private const string OutlineType = "LineworkLite.FreeOutline.Outline, LineworkLite";
        private const string FeatureType = "LineworkLite.FreeOutline.FreeOutline, LineworkLite";

        /// <summary>True when the Linework Lite package is in the project.</summary>
        public static bool Available
        {
            get { return Type.GetType(SettingsType) != null && Type.GetType(FeatureType) != null; }
        }

        [MenuItem("Design Kit/Tools/Set Up Outlines", false, 60)]
        public static void SetUpFromMenu()
        {
            if (!Available)
            {
                EditorUtility.DisplayDialog("Design Kit", "Outlines need the free 'Linework Lite' package (Asset Store, by Alexander Ameye).\n" +
                                                          "Add it with Window > Package Manager > My Assets, then run this again.", "OK");
                return;
            }

            Ensure();
            Selection.activeObject = AssetDatabase.LoadAssetAtPath<ScriptableObject>(SettingsPath);
        }

        public static void Ensure()
        {
            if (!Available) return;
            ScriptableObject settings = EnsureSettings();
            NameRenderingLayer();
            if (settings != null)
            {
                string[] guids = AssetDatabase.FindAssets("t:UniversalRendererData", new[] { "Assets/Settings" });
                for (int i = 0; i < guids.Length; i++)
                {
                    UniversalRendererData data = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(AssetDatabase.GUIDToAssetPath(guids[i]));
                    if (data != null) AddFeature(data, settings);
                }
            }
        }

        private static ScriptableObject EnsureSettings()
        {
            ScriptableObject settings = AssetDatabase.LoadAssetAtPath<ScriptableObject>(SettingsPath);
            if (settings != null) return settings;

            if (!AssetDatabase.IsValidFolder("Assets/DesignKit/Rendering")) AssetDatabase.CreateFolder("Assets/DesignKit", "Rendering");
            settings = ScriptableObject.CreateInstance(Type.GetType(SettingsType));
            AssetDatabase.CreateAsset(settings, SettingsPath);

            ScriptableObject outline = ScriptableObject.CreateInstance(Type.GetType(OutlineType));
            outline.name = "Interactable outline (signifier yellow)";
            AssetDatabase.AddObjectToAsset(outline, settings);

            SerializedObject so = new SerializedObject(outline);
            SetBits(so.FindProperty("RenderingLayer"), DKOutline.Bit);
            SerializedProperty color = so.FindProperty("color");
            if (color != null) color.colorValue = new Color(1f, 0.84f, 0.25f, 1f);
            SerializedProperty width = so.FindProperty("width");
            if (width != null) width.floatValue = 9f;
            so.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject sso = new SerializedObject(settings);
            SerializedProperty list = sso.FindProperty("outlines");
            list.arraySize = 1;
            list.GetArrayElementAtIndex(0).objectReferenceValue = outline;
            sso.ApplyModifiedPropertiesWithoutUndo();

            EditorUtility.SetDirty(settings);
            AssetDatabase.SaveAssets();
            AssetDatabase.ImportAsset(SettingsPath);
            return AssetDatabase.LoadAssetAtPath<ScriptableObject>(SettingsPath);
        }

        private static void SetBits(SerializedProperty mask, uint bits)
        {
            if (mask == null) return;
            SerializedProperty b = mask.FindPropertyRelative("m_Bits");
            if (b != null) b.longValue = bits;
        }

        private static void AddFeature(UniversalRendererData data, ScriptableObject settings)
        {
            Type featureType = Type.GetType(FeatureType);
            List<ScriptableRendererFeature> features = data.rendererFeatures;
            for (int i = 0; i < features.Count; i++)
            {
                if (features[i] != null && featureType.IsInstanceOfType(features[i])) return; // already there (maybe tuned by hand)
            }

            ScriptableRendererFeature feature = (ScriptableRendererFeature)ScriptableObject.CreateInstance(featureType);
            feature.name = "Free Outline (Design Kit)";
            SerializedObject fso = new SerializedObject(feature);
            SerializedProperty sp = fso.FindProperty("settings");
            if (sp != null) sp.objectReferenceValue = settings;
            fso.ApplyModifiedPropertiesWithoutUndo();

            AssetDatabase.AddObjectToAsset(feature, data);
            long localId;
            string guid;
            AssetDatabase.TryGetGUIDAndLocalFileIdentifier(feature, out guid, out localId);

            SerializedObject so = new SerializedObject(data);
            SerializedProperty list = so.FindProperty("m_RendererFeatures");
            SerializedProperty map = so.FindProperty("m_RendererFeatureMap");
            list.arraySize++;
            list.GetArrayElementAtIndex(list.arraySize - 1).objectReferenceValue = feature;
            if (map != null)
            {
                map.arraySize++;
                map.GetArrayElementAtIndex(map.arraySize - 1).longValue = localId;
            }

            so.ApplyModifiedPropertiesWithoutUndo();
            feature.Create();
            EditorUtility.SetDirty(data);
            AssetDatabase.SaveAssets();
        }

        /// <summary>Gives the rendering layer a name so it reads "DK Outline" in every Rendering Layer Mask field.</summary>
        private static void NameRenderingLayer()
        {
            UnityEngine.Object[] tm = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
            if (tm == null || tm.Length == 0) return;
            SerializedObject so = new SerializedObject(tm[0]);
            SerializedProperty layers = so.FindProperty("m_RenderingLayers");
            if (layers == null || !layers.isArray) return;
            int index = DKOutline.RenderingLayer;
            if (layers.arraySize > index && layers.GetArrayElementAtIndex(index).stringValue == LayerName) return;
            if (layers.arraySize > index && !string.IsNullOrEmpty(layers.GetArrayElementAtIndex(index).stringValue)) return; // in use: keep the user's name
            while (layers.arraySize <= index)
            {
                layers.arraySize++;
                layers.GetArrayElementAtIndex(layers.arraySize - 1).stringValue = "";
            }

            layers.GetArrayElementAtIndex(index).stringValue = LayerName;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
