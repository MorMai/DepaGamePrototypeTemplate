using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// L5.4 Stealth assessment: records what players DO (correct choices, attempts, time) without stopping the game.
    /// Keeps data for the whole play session (survives scene loads), builds the Teacher View and exports CSV.
    /// </summary>
    [DKInfo("L5.4", "Records accuracy, time and attempts for each learning objective. Shows the Teacher View (Tab) and exports CSV.")]
    [AddComponentMenu("Design Kit/Learning/Learning Tracker")]
    public class DKLearningTracker : DKBehaviour
    {
        [Header("Optional counters (use them in conditions, e.g. badges)")]
        public DKVariable correctAnswers;
        public DKVariable wrongAnswers;
        public DKVariable points;

        [Tooltip("Keep data when changing scenes (whole session report).")]
        public bool keepBetweenScenes = true;

        public class Attempt
        {
            public DateTime time;
            public string scene;
            public string objective;
            public string challenge;
            public int number;
            public bool correct;
            public float seconds;
            public string answer;
        }

        public class Stats
        {
            public DKLearningObjective objective;
            public string name;
            public int attempts;
            public int correct;
            public int solvedFirstTry;
            public float correctSeconds;
            public readonly List<bool> history = new List<bool>();

            public float Accuracy { get { return attempts > 0 ? correct * 100f / attempts : 0f; } }
            public float AverageCorrectSeconds { get { return correct > 0 ? correctSeconds / correct : 0f; } }
        }

        public event Action<Attempt> AttemptRecorded;
        public event Action<DKBadge> BadgeAwarded;

        private static DKLearningTracker s_Instance;

        private readonly List<Attempt> m_Attempts = new List<Attempt>();
        private readonly List<Stats> m_Stats = new List<Stats>();
        private readonly List<DKBadge> m_Badges = new List<DKBadge>();
        private int m_Points;

        public static DKLearningTracker Current
        {
            get
            {
                if (s_Instance == null)
                {
                    s_Instance = FindFirstObjectByType<DKLearningTracker>();
                }

                return s_Instance;
            }
        }

        public static DKLearningTracker Instance
        {
            get
            {
                DKLearningTracker t = Current;
                if (t == null)
                {
                    GameObject go = new GameObject("Learning Tracker (auto)");
                    t = go.AddComponent<DKLearningTracker>();
                    s_Instance = t;
                }

                return t;
            }
        }

        public bool HasData
        {
            get { return m_Attempts.Count > 0 || m_Badges.Count > 0; }
        }

        public IList<Attempt> Attempts
        {
            get { return m_Attempts; }
        }

        public IList<DKBadge> Badges
        {
            get { return m_Badges; }
        }

        public int Points
        {
            get { return points != null ? points.Value : m_Points; }
        }

        private void Awake()
        {
            if (s_Instance != null && s_Instance != this)
            {
                // A tracker from the previous scene is still alive: keep the session data, use this scene's counters.
                if (correctAnswers != null) s_Instance.correctAnswers = correctAnswers;
                if (wrongAnswers != null) s_Instance.wrongAnswers = wrongAnswers;
                if (points != null) s_Instance.points = points;
                Destroy(gameObject);
                return;
            }

            s_Instance = this;
            if (keepBetweenScenes)
            {
                transform.SetParent(null);
                DontDestroyOnLoad(gameObject);
            }
        }

        private void OnDestroy()
        {
            if (s_Instance == this) s_Instance = null;
        }

        public void RecordAttempt(DKLearningObjective objective, string challenge, bool correct, float seconds, string answer, bool firstTry)
        {
            Stats stats = StatsFor(objective, challenge);
            stats.attempts++;
            stats.history.Add(correct);
            if (correct)
            {
                stats.correct++;
                stats.correctSeconds += seconds;
                if (firstTry) stats.solvedFirstTry++;
                if (correctAnswers != null) correctAnswers.Add(1);
            }
            else if (wrongAnswers != null)
            {
                wrongAnswers.Add(1);
            }

            Attempt a = new Attempt
            {
                time = DateTime.Now,
                scene = SceneManager.GetActiveScene().name,
                objective = stats.name,
                challenge = challenge,
                number = stats.attempts,
                correct = correct,
                seconds = seconds,
                answer = answer
            };
            m_Attempts.Add(a);

            Action<Attempt> handler = AttemptRecorded;
            if (handler != null) handler(a);
        }

        public void AddPoints(int amount)
        {
            if (points != null) points.Add(amount);
            else m_Points += amount;
        }

        public bool HasBadge(DKBadge badge)
        {
            return m_Badges.Contains(badge);
        }

        public void AwardBadge(DKBadge badge)
        {
            if (badge == null || m_Badges.Contains(badge))
            {
                return;
            }

            m_Badges.Add(badge);
            AddPoints(badge.points);
            DKScreens.Toast("BADGE: " + badge.title, DKPalette.Magenta);
            Action<DKBadge> handler = BadgeAwarded;
            if (handler != null) handler(badge);
        }

        private Stats StatsFor(DKLearningObjective objective, string challenge)
        {
            string name = objective != null ? objective.Sentence : challenge;
            for (int i = 0; i < m_Stats.Count; i++)
            {
                if (m_Stats[i].name == name) return m_Stats[i];
            }

            Stats s = new Stats { objective = objective, name = name };
            m_Stats.Add(s);
            return s;
        }

        // ---------------------------------------------------------------- reports

        public string BuildSummaryLine()
        {
            int attempts = 0, correct = 0;
            for (int i = 0; i < m_Stats.Count; i++)
            {
                attempts += m_Stats[i].attempts;
                correct += m_Stats[i].correct;
            }

            string cyan = DKPalette.ToHtml(DKPalette.Cyan);
            string acc = attempts > 0 ? Mathf.RoundToInt(correct * 100f / attempts) + "%" : "–";
            return "<color=" + cyan + ">ACCURACY</color>  " + acc + "  (" + correct + "/" + attempts + ")" +
                   "    <color=" + cyan + ">BADGES</color>  " + m_Badges.Count +
                   "    <color=" + cyan + ">POINTS</color>  " + Points;
        }

        /// <summary>The Teacher View text (L5.4: "how a teacher would see the result").</summary>
        public string BuildReport()
        {
            StringBuilder sb = new StringBuilder();
            string cyan = DKPalette.ToHtml(DKPalette.Cyan);
            string green = DKPalette.ToHtml(DKPalette.Green);
            string red = DKPalette.ToHtml(DKPalette.Red);
            string muted = DKPalette.ToHtml(DKPalette.Muted);

            if (m_Stats.Count == 0)
            {
                sb.AppendLine("No answers recorded yet.");
            }

            for (int i = 0; i < m_Stats.Count; i++)
            {
                Stats s = m_Stats[i];
                sb.AppendLine("<b>" + s.name + "</b>");
                sb.Append("<color=" + cyan + ">ACCURACY</color> " + Mathf.RoundToInt(s.Accuracy) + "%  ");
                sb.Append("<color=" + cyan + ">ATTEMPTS</color> " + s.attempts + "  ");
                sb.Append("<color=" + cyan + ">AVG TIME</color> " + (s.correct > 0 ? s.AverageCorrectSeconds.ToString("0.0") + " s" : "–") + "  ");
                sb.AppendLine("<color=" + cyan + ">FIRST TRY</color> " + s.solvedFirstTry);

                sb.Append("<color=" + muted + ">History:</color> ");
                for (int h = 0; h < s.history.Count; h++)
                {
                    sb.Append(s.history[h] ? "<color=" + green + ">●</color> " : "<color=" + red + ">●</color> ");
                }

                sb.AppendLine();
                if (s.objective != null)
                {
                    bool accOk = s.Accuracy >= s.objective.targetAccuracy;
                    bool timeOk = s.objective.targetSeconds <= 0f || (s.correct > 0 && s.AverageCorrectSeconds <= s.objective.targetSeconds);
                    string verdict = accOk && timeOk
                        ? "<color=" + green + ">Objective met</color>"
                        : "<color=" + red + ">Needs practice</color>";
                    sb.AppendLine(verdict + "  <color=" + muted + ">(target " + s.objective.targetAccuracy + "%" +
                                  (s.objective.targetSeconds > 0f ? ", ≤ " + s.objective.targetSeconds + " s" : "") + ")</color>");
                }

                sb.AppendLine();
            }

            // L5.4 Progress over time: accuracy per level, in the order they were played.
            List<string> order = new List<string>();
            Dictionary<string, int[]> perScene = new Dictionary<string, int[]>();
            for (int i = 0; i < m_Attempts.Count; i++)
            {
                Attempt a = m_Attempts[i];
                int[] c;
                if (!perScene.TryGetValue(a.scene, out c))
                {
                    c = new int[2];
                    perScene[a.scene] = c;
                    order.Add(a.scene);
                }

                c[0]++;
                if (a.correct) c[1]++;
            }

            if (order.Count > 0)
            {
                sb.Append("<color=" + cyan + ">LEARNING CURVE</color> ");
                for (int i = 0; i < order.Count; i++)
                {
                    int[] c = perScene[order[i]];
                    if (i > 0) sb.Append("  →  ");
                    sb.Append(order[i] + " " + Mathf.RoundToInt(c[1] * 100f / c[0]) + "%");
                }

                sb.AppendLine();
            }

            sb.Append("<color=" + cyan + ">BADGES</color> ");
            if (m_Badges.Count == 0) sb.Append("none");
            for (int i = 0; i < m_Badges.Count; i++)
            {
                if (i > 0) sb.Append(", ");
                sb.Append(m_Badges[i].title);
            }

            sb.AppendLine("    <color=" + cyan + ">POINTS</color> " + Points);
            return sb.ToString();
        }

        /// <summary>Writes every attempt to a CSV file and returns its path.</summary>
        public string ExportCsv()
        {
            string folder = Path.Combine(Application.persistentDataPath, "DesignKit");
            Directory.CreateDirectory(folder);
            string path = Path.Combine(folder, "learning_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv");

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("time,scene,objective,challenge,attempt,correct,seconds,answer");
            for (int i = 0; i < m_Attempts.Count; i++)
            {
                Attempt a = m_Attempts[i];
                sb.Append(a.time.ToString("s")).Append(',')
                    .Append(Csv(a.scene)).Append(',')
                    .Append(Csv(a.objective)).Append(',')
                    .Append(Csv(a.challenge)).Append(',')
                    .Append(a.number).Append(',')
                    .Append(a.correct ? 1 : 0).Append(',')
                    .Append(a.seconds.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)).Append(',')
                    .Append(Csv(a.answer)).AppendLine();
            }

            File.WriteAllText(path, sb.ToString(), new UTF8Encoding(true));
            return path;
        }

        private static string Csv(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return "\"" + s.Replace("\"", "\"\"") + "\"";
        }

        public override string Explain()
        {
            return "Records every answer from Challenges in this session. Tab (gamepad Select) opens the Teacher View; " +
                   "the Result screen shows a summary; Export CSV saves to " + Application.persistentDataPath + "/DesignKit.";
        }

        public override void CollectWiring(List<DKStateAsset> reads, List<DKStateAsset> writes)
        {
            if (correctAnswers != null) writes.Add(correctAnswers);
            if (wrongAnswers != null) writes.Add(wrongAnswers);
            if (points != null) writes.Add(points);
        }
    }
}
