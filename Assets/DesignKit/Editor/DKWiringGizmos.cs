using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace DepaGame.DesignKit.Editor
{
    /// <summary>
    /// Draws the puzzle wiring in the Scene view: a coloured line from every SENSOR that changes a
    /// switch/variable to every REACTOR that checks it, labelled with the switch name.
    /// Toggle with Design Kit ▸ Show Wiring Lines.
    /// </summary>
    [InitializeOnLoad]
    public static class DKWiringGizmos
    {
        private const string k_Pref = "DK.ShowWiring";
        private const string k_Menu = "Design Kit/Show Wiring Lines";

        private struct Link
        {
            public DKBehaviour from;
            public DKBehaviour to;
            public DKStateAsset asset;
        }

        private static readonly List<Link> s_Links = new List<Link>();
        private static double s_LastBuild = -10.0;

        static DKWiringGizmos()
        {
            EditorApplication.hierarchyChanged += () => s_LastBuild = -10.0;
        }

        public static bool Enabled
        {
            get { return EditorPrefs.GetBool(k_Pref, true); }
            set { EditorPrefs.SetBool(k_Pref, value); }
        }

        [MenuItem(k_Menu, false, 100)]
        private static void Toggle()
        {
            Enabled = !Enabled;
            SceneView.RepaintAll();
        }

        [MenuItem(k_Menu, true)]
        private static bool ToggleValidate()
        {
            Menu.SetChecked(k_Menu, Enabled);
            return true;
        }

        private static void Rebuild()
        {
            s_Links.Clear();
            DKBehaviour[] all = DKEditorUI.SceneBehaviours();
            Dictionary<DKStateAsset, List<DKBehaviour>> writers = new Dictionary<DKStateAsset, List<DKBehaviour>>();
            Dictionary<DKStateAsset, List<DKBehaviour>> readers = new Dictionary<DKStateAsset, List<DKBehaviour>>();
            List<DKStateAsset> r = new List<DKStateAsset>();
            List<DKStateAsset> w = new List<DKStateAsset>();
            for (int i = 0; i < all.Length; i++)
            {
                r.Clear();
                w.Clear();
                all[i].CollectWiring(r, w);
                Add(writers, w, all[i]);
                Add(readers, r, all[i]);
            }

            foreach (KeyValuePair<DKStateAsset, List<DKBehaviour>> kv in writers)
            {
                List<DKBehaviour> to;
                if (!readers.TryGetValue(kv.Key, out to)) continue;
                for (int a = 0; a < kv.Value.Count; a++)
                {
                    for (int b = 0; b < to.Count; b++)
                    {
                        if (kv.Value[a] != to[b])
                        {
                            s_Links.Add(new Link { from = kv.Value[a], to = to[b], asset = kv.Key });
                        }
                    }
                }
            }

            s_LastBuild = EditorApplication.timeSinceStartup;
        }

        private static void Add(Dictionary<DKStateAsset, List<DKBehaviour>> map, List<DKStateAsset> assets, DKBehaviour b)
        {
            for (int i = 0; i < assets.Count; i++)
            {
                if (assets[i] == null) continue;
                List<DKBehaviour> list;
                if (!map.TryGetValue(assets[i], out list))
                {
                    list = new List<DKBehaviour>();
                    map[assets[i]] = list;
                }

                if (!list.Contains(b)) list.Add(b);
            }
        }

        public static Color ColorFor(Object asset)
        {
            Color[] colors = { DKPalette.Magenta, DKPalette.Cyan, DKPalette.Yellow, DKPalette.Green, DKPalette.Orange, DKPalette.Blue };
            int h = asset != null ? Mathf.Abs(asset.name.GetHashCode()) : 0;
            return colors[h % colors.Length];
        }

        // Called once per Design Kit component; we draw only the links that START at it.
        [DrawGizmo(GizmoType.NonSelected | GizmoType.Selected)]
        private static void Draw(DKBehaviour behaviour, GizmoType type)
        {
            if (!Enabled || behaviour == null) return;
            if (EditorApplication.timeSinceStartup - s_LastBuild > 1.0) Rebuild();

            bool anySelected = Selection.activeGameObject != null;
            for (int i = 0; i < s_Links.Count; i++)
            {
                Link link = s_Links[i];
                if (link.from != behaviour || link.to == null) continue;

                bool highlighted = anySelected && (Selection.activeGameObject == link.from.gameObject || Selection.activeGameObject == link.to.gameObject);
                Color c = ColorFor(link.asset);
                c.a = highlighted || !anySelected ? 1f : 0.35f;
                Vector3 a = link.from.transform.position + Vector3.up * 0.5f;
                Vector3 b = link.to.transform.position + Vector3.up * 0.5f;
                Vector3 mid = (a + b) * 0.5f + Vector3.up * (Vector3.Distance(a, b) * 0.15f);

                Handles.color = c;
                Handles.DrawBezier(a, b, mid, mid, c, null, highlighted ? 5f : 3f);
                Vector3 dir = (b - mid).normalized;
                Handles.ConeHandleCap(0, b - dir * 0.35f, Quaternion.LookRotation(dir), 0.35f, EventType.Repaint);
                if (highlighted || !anySelected)
                {
                    GUIStyle style = new GUIStyle(EditorStyles.miniBoldLabel);
                    style.normal.textColor = c;
                    Handles.Label(mid, link.asset.name, style);
                }
            }
        }
    }
}
