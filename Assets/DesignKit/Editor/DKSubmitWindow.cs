using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace DepaGame.DesignKit.Editor
{
    /// <summary>
    /// Design Kit ▸ Prepare My Game for Submission…  The last step of the course assignment (Room 9 · Build Your Game).
    /// 1. Checks the learner's game in Assets/MyGame (concept filled in, title screen, levels with a goal, a checkpoint,
    ///    a switch puzzle, own data) and lists the things only a person can tick (playtest, feedback…).
    /// 2. Puts MyGame_Title first in the build list with the learner's levels; the kit scenes are unticked (not removed).
    /// 3. Builds the game into Builds/&lt;Title&gt;/, writes SUBMISSION.txt next to it and zips the folder: the file to hand in.
    /// </summary>
    public class DKSubmitWindow : EditorWindow
    {
        private const string k_StudentKey = "DK.Submit.Student";
        private const string k_ManualKey = "DK.Submit.Manual.";
        private const string BuildsRoot = "Builds";

        private static readonly string[] Manual =
        {
            "Someone else playtested it; I watched without explaining",
            "Pain points from the playtest are fixed",
            "Positive and negative feedback on the key events (sound, particles, text)",
            "Every hazard is easy to see before it hurts",
            "(Educational game) learning objective, challenge and Teacher View report",
        };

        private struct Check
        {
            public string label;
            public bool ok;
            public string fix;
        }

        private readonly List<Check> m_Checks = new List<Check>();
        private Vector2 m_Scroll;
        private string m_LastZip;

        [MenuItem("Design Kit/Prepare My Game for Submission…", false, 4)]
        public static void Open()
        {
            DKSubmitWindow w = GetWindow<DKSubmitWindow>(false, "Submit My Game", true);
            w.minSize = new Vector2(520f, 560f);
            w.RunChecks();
            w.Show();
        }

        private void OnFocus()
        {
            RunChecks();
        }

        private void OnGUI()
        {
            m_Scroll = EditorGUILayout.BeginScrollView(m_Scroll);
            EditorGUILayout.HelpBox("Hand in ONE .zip: your game build plus SUBMISSION.txt. This window checks your game, " +
                                    "sets the build list (MyGame_Title first), builds and zips it into the Builds folder.", MessageType.Info);

            string student = EditorPrefs.GetString(k_StudentKey, "");
            string edited = EditorGUILayout.TextField("Your name / student ID", student);
            if (edited != student) EditorPrefs.SetString(k_StudentKey, edited);

            DKGameConcept concept = AssetDatabase.LoadAssetAtPath<DKGameConcept>(DKSceneBuilder.MyGameRoot + "/Data/MyGame_Concept.asset");
            EditorGUILayout.LabelField("Game", concept != null ? concept.title : "(no concept yet)");

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Checked for you", EditorStyles.boldLabel);
            for (int i = 0; i < m_Checks.Count; i++)
            {
                Check c = m_Checks[i];
                EditorGUILayout.LabelField((c.ok ? "[x]  " : "[  ]  ") + c.label, c.ok ? EditorStyles.label : EditorStyles.boldLabel);
                if (!c.ok && !string.IsNullOrEmpty(c.fix))
                {
                    EditorGUILayout.LabelField("      " + c.fix, EditorStyles.wordWrappedMiniLabel);
                }
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Tick these yourself", EditorStyles.boldLabel);
            for (int i = 0; i < Manual.Length; i++)
            {
                bool on = EditorPrefs.GetBool(k_ManualKey + i, false);
                bool now = EditorGUILayout.ToggleLeft(Manual[i], on);
                if (now != on) EditorPrefs.SetBool(k_ManualKey + i, now);
            }

            EditorGUILayout.Space();
            if (GUILayout.Button("Check again")) RunChecks();
            if (GUILayout.Button("1 · Use my game's build list (MyGame_Title first)", GUILayout.Height(26f)))
            {
                int n = UseMyGameBuildList();
                ShowNotification(new GUIContent(n > 0 ? n + " scenes in the build list" : "No MyGame scenes yet"));
            }

            GUI.enabled = AllRequiredOk();
            if (GUILayout.Button("2 · Build and zip for hand-in", GUILayout.Height(34f)))
            {
                EditorApplication.delayCall += BuildAndZip;
            }

            GUI.enabled = true;
            if (!AllRequiredOk())
            {
                EditorGUILayout.HelpBox("You need your title screen and at least one level before you can build. Items still open are listed in SUBMISSION.txt.", MessageType.Warning);
            }

            if (!string.IsNullOrEmpty(m_LastZip))
            {
                EditorGUILayout.HelpBox("Ready to hand in:\n" + m_LastZip, MessageType.None);
                if (GUILayout.Button("Show the .zip")) EditorUtility.RevealInFinder(m_LastZip);
            }

            EditorGUILayout.EndScrollView();
        }

        // ---------------------------------------------------------------- checks

        private void RunChecks()
        {
            m_Checks.Clear();
            string root = DKSceneBuilder.MyGameRoot;
            DKGameConcept concept = AssetDatabase.LoadAssetAtPath<DKGameConcept>(root + "/Data/MyGame_Concept.asset");
            bool conceptOk = concept != null && concept.title != "My Game" && Filled(concept.title) && Filled(concept.targetPlayer) &&
                             Filled(concept.goal) && Filled(concept.loopAction) && Filled(concept.loopFeedback) &&
                             Filled(concept.loopReward) && Filled(concept.loopProgression);
            Add("One-page concept filled in (title, player, goal, core loop)", conceptOk,
                "Design Kit > Select My Game Concept, then replace every placeholder (fields ending in '?').");

            Add("Your title screen exists (MyGame_Title)", File.Exists(TitlePath()),
                "Design Kit > New Level for My Game… makes it with your first level.");

            List<string> levels = MyLevels();
            Add("At least one level of your own (" + levels.Count + " found)", levels.Count > 0,
                "Design Kit > New Level for My Game…");

            string goalGuid = ScriptGuid("DKGoal");
            string cpGuid = ScriptGuid("DKCheckpoint");
            int withGoal = 0, withCheckpoint = 0;
            for (int i = 0; i < levels.Count; i++)
            {
                string yaml = File.ReadAllText(levels[i]);
                if (goalGuid != null && yaml.Contains(goalGuid)) withGoal++;
                if (cpGuid != null && yaml.Contains(cpGuid)) withCheckpoint++;
            }

            Add("Every level has a Goal Flag", levels.Count > 0 && withGoal == levels.Count,
                "Add GameObject > Design Kit > Goal Flag to each level.");
            Add("A checkpoint before a hard part", withCheckpoint > 0, "GameObject > Design Kit > Checkpoint (L2.2 forgiveness).");
            Add("A switch puzzle of your own (a Switch in Assets/MyGame)", AssetDatabase.FindAssets("t:DKSwitch", new[] { root }).Length > 0,
                "Project > Create > Design Kit > Switch, saved in Assets/MyGame/Data (Room 3, Room 9 station 5).");

            int own = 0;
            string[] data = AssetDatabase.FindAssets("t:DKDataAsset", new[] { root });
            for (int i = 0; i < data.Length; i++)
            {
                Object a = AssetDatabase.LoadAssetAtPath<Object>(AssetDatabase.GUIDToAssetPath(data[i]));
                if (a is DKDataAsset && !(a is DKGameConcept) && !(a is DKLevelData) && !(a is DKStateAsset)) own++;
            }

            Add("Numbers tuned in your own data assets (" + own + " found)", own > 0,
                "Duplicate a kit data asset (Ctrl+D), move it to Assets/MyGame/Data, use it (Room 9 station 6).");
            Repaint();
        }

        private static bool Filled(string s)
        {
            return !string.IsNullOrEmpty(s) && !s.Trim().EndsWith("?");
        }

        private void Add(string label, bool ok, string fix)
        {
            m_Checks.Add(new Check { label = label, ok = ok, fix = fix });
        }

        private bool AllRequiredOk()
        {
            // Only the things the build needs block it; the rest are reported in SUBMISSION.txt.
            return File.Exists(TitlePath()) && MyLevels().Count > 0;
        }

        private static string TitlePath()
        {
            return DKSceneBuilder.MyGameRoot + "/Scenes/" + DKSceneBuilder.MyGameTitle + ".unity";
        }

        /// <summary>The learner's level scenes: build-list order first, then any others in Assets/MyGame/Scenes.</summary>
        private static List<string> MyLevels()
        {
            List<string> result = new List<string>();
            string prefix = DKSceneBuilder.MyGameRoot + "/";
            EditorBuildSettingsScene[] list = EditorBuildSettings.scenes;
            for (int i = 0; list != null && i < list.Length; i++)
            {
                string p = list[i] != null ? list[i].path : null;
                if (IsLevel(p, prefix) && !result.Contains(p)) result.Add(p);
            }

            string[] guids = AssetDatabase.FindAssets("t:Scene", new[] { DKSceneBuilder.MyGameRoot });
            List<string> rest = new List<string>();
            for (int i = 0; i < guids.Length; i++)
            {
                string p = AssetDatabase.GUIDToAssetPath(guids[i]);
                if (IsLevel(p, prefix) && !result.Contains(p)) rest.Add(p);
            }

            rest.Sort();
            result.AddRange(rest);
            return result;
        }

        private static bool IsLevel(string path, string prefix)
        {
            return !string.IsNullOrEmpty(path) && path.StartsWith(prefix) && path.EndsWith(".unity") && File.Exists(path) &&
                   Path.GetFileNameWithoutExtension(path) != DKSceneBuilder.MyGameTitle;
        }

        private static string ScriptGuid(string className)
        {
            string[] guids = AssetDatabase.FindAssets(className + " t:MonoScript", new[] { "Assets/DesignKit" });
            for (int i = 0; i < guids.Length; i++)
            {
                if (Path.GetFileNameWithoutExtension(AssetDatabase.GUIDToAssetPath(guids[i])) == className) return guids[i];
            }

            return null;
        }

        // ---------------------------------------------------------------- build

        /// <summary>
        /// Release check for teachers and maintainers: builds every ticked scene in the build list (the kit, normally)
        /// into Builds/KitTest without asking for a folder, and reports the result. Nothing is zipped.
        /// </summary>
        [MenuItem("Design Kit/Tools/Test Build (ticked scenes)", false, 61)]
        public static void TestBuild()
        {
            List<string> enabled = new List<string>();
            foreach (EditorBuildSettingsScene s in EditorBuildSettings.scenes)
            {
                if (s.enabled && File.Exists(s.path)) enabled.Add(s.path);
            }

            if (enabled.Count == 0)
            {
                EditorUtility.DisplayDialog("Design Kit", "No ticked scenes in the build list. Run Build Everything first.", "OK");
                return;
            }

            BuildTarget target = EditorUserBuildSettings.activeBuildTarget;
            string folder = Path.Combine(BuildsRoot, "KitTest");
            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = enabled.ToArray(),
                locationPathName = Path.Combine(folder, "DesignKitTest" + Extension(target)),
                target = target,
                options = BuildOptions.None,
            });
            string msg = "Test build: " + report.summary.result + " · " + enabled.Count + " scenes · " + target +
                         " · errors " + report.summary.totalErrors + " · warnings " + report.summary.totalWarnings;
            if (report.summary.result == BuildResult.Succeeded) Debug.Log("[Design Kit] " + msg + " → " + Path.GetFullPath(folder));
            else Debug.LogError("[Design Kit] " + msg);
            EditorUtility.DisplayDialog("Design Kit", msg, "OK");
        }

        /// <summary>MyGame_Title first, then the learner's levels. Kit scenes stay in the list, unticked.</summary>
        public static int UseMyGameBuildList()
        {
            List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>();
            if (!File.Exists(TitlePath())) return 0;
            scenes.Add(new EditorBuildSettingsScene(TitlePath(), true));
            List<string> levels = MyLevels();
            for (int i = 0; i < levels.Count; i++) scenes.Add(new EditorBuildSettingsScene(levels[i], true));

            EditorBuildSettingsScene[] old = EditorBuildSettings.scenes;
            for (int i = 0; old != null && i < old.Length; i++)
            {
                if (old[i] == null || string.IsNullOrEmpty(old[i].path) || !File.Exists(old[i].path)) continue;
                bool listed = false;
                for (int j = 0; j < scenes.Count; j++) listed |= scenes[j].path == old[i].path;
                if (!listed) scenes.Add(new EditorBuildSettingsScene(old[i].path, false));
            }

            EditorBuildSettings.scenes = scenes.ToArray();
            return levels.Count + 1;
        }

        private void BuildAndZip()
        {
            if (UseMyGameBuildList() == 0) return;
            DKGameConcept concept = AssetDatabase.LoadAssetAtPath<DKGameConcept>(DKSceneBuilder.MyGameRoot + "/Data/MyGame_Concept.asset");
            string title = Safe(concept != null ? concept.title : "MyGame");
            string student = Safe(EditorPrefs.GetString(k_StudentKey, ""));
            BuildTarget target = EditorUserBuildSettings.activeBuildTarget;

            string folder = Path.Combine(BuildsRoot, title);
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
            Directory.CreateDirectory(folder);

            List<string> enabled = new List<string>();
            foreach (EditorBuildSettingsScene s in EditorBuildSettings.scenes)
            {
                if (s.enabled) enabled.Add(s.path);
            }

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = enabled.ToArray(),
                locationPathName = Path.Combine(folder, title + Extension(target)),
                target = target,
                options = BuildOptions.None,
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                EditorUtility.DisplayDialog("Submit My Game", "The build did not finish (" + report.summary.result + ").\n" +
                                                              "Open the Console, fix the first red error, then try again.", "OK");
                return;
            }

            File.WriteAllText(Path.Combine(folder, "SUBMISSION.txt"), Summary(concept, student, target, enabled), Encoding.UTF8);

            string zip = Path.Combine(BuildsRoot, (string.IsNullOrEmpty(student) ? "" : student + "_") + title + ".zip");
            if (File.Exists(zip)) File.Delete(zip);
            System.IO.Compression.ZipFile.CreateFromDirectory(folder, zip);
            m_LastZip = Path.GetFullPath(zip);
            Repaint();
            EditorUtility.RevealInFinder(m_LastZip);
            Debug.Log("[Design Kit] Ready to hand in: " + m_LastZip);
        }

        private string Summary(DKGameConcept concept, string student, BuildTarget target, List<string> scenes)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("GAME DESIGNER COURSE · ASSIGNMENT SUBMISSION");
            sb.AppendLine("Student: " + EditorPrefs.GetString(k_StudentKey, "(fill in your name)"));
            sb.AppendLine("Date: " + System.DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
            sb.AppendLine("Unity: " + Application.unityVersion + " · Platform: " + target);
            sb.AppendLine();
            if (concept != null)
            {
                sb.AppendLine("Title: " + concept.title);
                sb.AppendLine("Genre: " + concept.genre);
                sb.AppendLine("For: " + concept.targetPlayer);
                sb.AppendLine("Goal: " + concept.goal);
                sb.AppendLine("Core loop: " + concept.CoreLoopText);
                if (!string.IsNullOrEmpty(concept.objective)) sb.AppendLine("Learning objective: " + concept.objective);
                sb.AppendLine();
            }

            sb.AppendLine("Scenes in the build:");
            for (int i = 0; i < scenes.Count; i++) sb.AppendLine("  " + (i + 1) + ". " + Path.GetFileNameWithoutExtension(scenes[i]));
            sb.AppendLine();
            sb.AppendLine("Checks:");
            for (int i = 0; i < m_Checks.Count; i++) sb.AppendLine("  [" + (m_Checks[i].ok ? "x" : " ") + "] " + m_Checks[i].label);
            for (int i = 0; i < Manual.Length; i++) sb.AppendLine("  [" + (EditorPrefs.GetBool(k_ManualKey + i, false) ? "x" : " ") + "] " + Manual[i]);
            sb.AppendLine();
            sb.AppendLine("How to play: run the game file in this folder. Credits are on the title screen.");
            sb.AppendLine("Made with the DepaGame Design Kit. Assets by Kenney (kenney.nl, CC0).");
            return sb.ToString();
        }

        private static string Extension(BuildTarget target)
        {
            switch (target)
            {
                case BuildTarget.StandaloneWindows:
                case BuildTarget.StandaloneWindows64: return ".exe";
                case BuildTarget.StandaloneOSX: return ".app";
                case BuildTarget.StandaloneLinux64: return ".x86_64";
                default: return "";
            }
        }

        private static string Safe(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            StringBuilder sb = new StringBuilder();
            foreach (char ch in s.Trim())
            {
                sb.Append(char.IsLetterOrDigit(ch) || ch == '-' || ch == '_' ? ch : '_');
            }

            return sb.ToString().Trim('_');
        }
    }
}
