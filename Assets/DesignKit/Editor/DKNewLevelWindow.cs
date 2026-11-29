using UnityEditor;
using UnityEngine;

namespace DepaGame.DesignKit.Editor
{
    /// <summary>
    /// Design Kit ▸ New Level for My Game…  The course outcome is that learners build their own game
    /// with this kit. This window starts a new playable level for it in Assets/MyGame.
    /// </summary>
    public class DKNewLevelWindow : EditorWindow
    {
        private string m_Name = "Level 1";

        [MenuItem("Design Kit/New Level for My Game…", false, 3)]
        public static void Open()
        {
            DKNewLevelWindow window = GetWindow<DKNewLevelWindow>(true, "New Level for My Game", true);
            window.minSize = new Vector2(440f, 210f);
            window.Show();
        }

        private void OnGUI()
        {
            EditorGUILayout.HelpBox(
                "Course goal: build YOUR game with this kit.\n" +
                "This makes a playable level (start, goal, player, camera, HUD, screens) in Assets/MyGame " +
                "with its own Level Data. Your first level also gets your own title screen and a blank Game Concept. " +
                "The gallery scenes stay untouched.", MessageType.Info);
            EditorGUILayout.Space();
            m_Name = EditorGUILayout.TextField("Level name", m_Name);

            string previous = DKSceneBuilder.LastMyGameScene();
            EditorGUILayout.LabelField(previous == null
                ? "This will be the first level of your game."
                : "Reaching the flag in '" + previous + "' will load this level.", EditorStyles.wordWrappedLabel);
            EditorGUILayout.Space();

            if (GUILayout.Button("Create level", GUILayout.Height(30f)))
            {
                if (DKSceneBuilder.CreateMyGameLevel(m_Name) != null)
                {
                    Close();
                }
            }

            if (GUILayout.Button("Open the step-by-step guide (docs/BUILD_YOUR_GAME.md)"))
            {
                string path = System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath, "../docs/BUILD_YOUR_GAME.md"));
                EditorUtility.OpenWithDefaultApp(path);
            }
        }
    }
}
