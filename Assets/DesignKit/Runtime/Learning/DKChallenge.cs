using System.Collections.Generic;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// L5.3 + L5.4: an educational mechanic with built-in stealth assessment.
    /// The Learning Chain (Objective → Player Action → Feedback) comes from a Challenge Data asset;
    /// the answer platforms are its children in the scene. Every answer is recorded by the Learning Tracker
    /// (accuracy, time, attempts) for the Teacher View.
    /// Example from the slide: "Jump on two platforms whose numbers sum to 10. Correct = bridge appears, wrong = platform drops."
    /// </summary>
    [DKInfo("L5.3", "Educational mechanic: jump on answer platforms. Rules, target and messages come from Challenge Data; answers are tracked.")]
    [AddComponentMenu("Design Kit/Learning/Challenge")]
    public class DKChallenge : DKBehaviour
    {
        [Tooltip("Objective, rules, target, messages, feedback, points & badges (Create ▸ Design Kit ▸ Learning ▸ Challenge Data).")]
        public DKChallengeData data;

        [Tooltip("Wiring: the answers. Empty = Answer Platforms among the children.")]
        public List<DKAnswerBase> answers = new List<DKAnswerBase>();

        [Header("Wiring: what happens in the level")]
        [Tooltip("e.g. turn Switch 'Bridge' ON (the bridge appears).")]
        public DKActionList onCorrect = new DKActionList();
        public DKActionList onWrong = new DKActionList();

        private readonly List<DKAnswerBase> m_Picks = new List<DKAnswerBase>();
        private Transform m_Player;
        private bool m_Started;
        private bool m_Solved;
        private bool m_QuestionShown;
        private float m_StartTime;
        private int m_Attempts;
        private int m_WrongInARow;

        private DKChallengeData D
        {
            get { return data != null ? data : DKChallengeData.Default; }
        }

        public bool IsSolved
        {
            get { return m_Solved; }
        }

        private void Awake()
        {
            if (answers.Count == 0)
            {
                answers.AddRange(GetComponentsInChildren<DKAnswerBase>());
            }

            for (int i = 0; i < answers.Count; i++)
            {
                if (answers[i] != null && answers[i].challenge == null)
                {
                    answers[i].challenge = this;
                }
            }
        }

        private void Update()
        {
            if (m_Solved || m_Started)
            {
                return;
            }

            if (m_Player == null)
            {
                DKPlayerController p = FindFirstObjectByType<DKPlayerController>();
                m_Player = p != null ? p.transform : null;
                if (m_Player == null) return;
            }

            if (Vector3.Distance(m_Player.position, Center()) <= D.startDistance)
            {
                StartAttempt();
            }
        }

        private Vector3 Center()
        {
            if (answers.Count == 0) return transform.position;
            Vector3 sum = Vector3.zero;
            int n = 0;
            for (int i = 0; i < answers.Count; i++)
            {
                if (answers[i] == null) continue;
                sum += answers[i].transform.position;
                n++;
            }

            return n > 0 ? sum / n : transform.position;
        }

        private void StartAttempt()
        {
            m_Started = true;
            m_StartTime = Time.time;
            if (!m_QuestionShown && !string.IsNullOrEmpty(D.question))
            {
                m_QuestionShown = true;
                DKScreens.ShowMessage(D.Format(D.question, null));
            }
        }

        /// <summary>Called by an answer when the player gives it (lands on a platform, pulls a lever, plugs a rope…).</summary>
        public void OnAnswerStepped(DKAnswerBase platform)
        {
            if (m_Solved)
            {
                return;
            }

            if (!m_Started)
            {
                StartAttempt();
            }

            DKChallengeData d = D;
            if (d.mode == DKChallengeMode.PickCorrect)
            {
                m_Picks.Clear();
                m_Picks.Add(platform);
                Resolve(platform.isCorrect, platform.label);
                return;
            }

            if (m_Picks.Contains(platform))
            {
                return;
            }

            m_Picks.Add(platform);
            platform.SetLook(DKAnswerLook.Selected);
            if (m_Picks.Count < d.picksPerAnswer)
            {
                return;
            }

            float sum = 0f;
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            for (int i = 0; i < m_Picks.Count; i++)
            {
                sum += m_Picks[i].value;
                if (i > 0) sb.Append(" + ");
                sb.Append(m_Picks[i].label);
            }

            sb.Append(" = ").Append(sum.ToString("0.##"));
            Resolve(Mathf.Abs(sum - d.target) < 0.0001f, sb.ToString());
        }

        private void Resolve(bool correct, string answer)
        {
            DKChallengeData d = D;
            float seconds = Time.time - m_StartTime;
            m_Attempts++;
            bool firstTry = m_Attempts == 1;

            DKLearningTracker tracker = DKLearningTracker.Instance;
            tracker.RecordAttempt(d.objective, name, correct, seconds, answer, firstTry);

            if (correct)
            {
                m_Solved = true;
                m_WrongInARow = 0;
                for (int i = 0; i < m_Picks.Count; i++) m_Picks[i].SetLook(DKAnswerLook.Correct);
                DKScreens.ShowMessage(d.Format(d.correctMessage, answer));
                if (d.correctFeedback != null) d.correctFeedback.Play(m_Picks[m_Picks.Count - 1].transform.position);
                if (d.pointsForCorrect != 0) tracker.AddPoints(d.pointsForCorrect);
                if (firstTry && d.firstTryBadge != null) tracker.AwardBadge(d.firstTryBadge);
                if (d.fastBadge != null && seconds <= d.fastSeconds) tracker.AwardBadge(d.fastBadge);
                onCorrect.Run(gameObject);
                return;
            }

            m_WrongInARow++;
            string message = d.Format(d.wrongMessage, answer);
            if (m_WrongInARow >= d.hintAfterWrong && !string.IsNullOrEmpty(d.hint))
            {
                message += "\n" + d.Format(d.hint, answer);
            }

            DKScreens.ShowMessage(message);
            for (int i = 0; i < m_Picks.Count; i++)
            {
                DKAnswerBase p = m_Picks[i];
                p.SetLook(DKAnswerLook.Wrong);
                if (d.dropWrongPlatforms)
                {
                    // In 'sum' mode only the last pick drops, so the player keeps their footing on the first.
                    bool drop = d.mode == DKChallengeMode.PickCorrect || i == m_Picks.Count - 1;
                    if (drop) p.DropAndReturn(d.wrongPlatformReturnSeconds);
                }
            }

            if (d.wrongFeedback != null && m_Picks.Count > 0) d.wrongFeedback.Play(m_Picks[m_Picks.Count - 1].transform.position);
            onWrong.Run(gameObject);

            // Next attempt starts now.
            DKRuntime.Run(ResetLooksLater(new List<DKAnswerBase>(m_Picks)));
            m_Picks.Clear();
            m_StartTime = Time.time;
        }

        private System.Collections.IEnumerator ResetLooksLater(List<DKAnswerBase> picks)
        {
            yield return new WaitForSeconds(0.6f);
            for (int i = 0; i < picks.Count; i++)
            {
                if (picks[i] == null) continue;
                if (!picks[i].IsDropped) picks[i].SetLook(DKAnswerLook.Idle);
                picks[i].ResetAfterWrong();
            }
        }

        public override string Explain()
        {
            if (data == null)
            {
                return "No Challenge Data assigned. Create one with Create > Design Kit > Learning > Challenge Data.";
            }

            return data.MappingRow().Replace("\n", "  ") +
                   (onCorrect.IsEmpty ? "" : "  In the level, when correct: " + onCorrect.Describe() + ".");
        }

        public override void CollectWiring(List<DKStateAsset> reads, List<DKStateAsset> writes)
        {
            onCorrect.CollectWrites(writes);
            onWrong.CollectWrites(writes);
        }

        public override void Validate(List<string> warnings)
        {
            if (data == null)
            {
                warnings.Add("Assign Challenge Data (the learning chain lives in an asset, L3.4 + L5.3).");
                return;
            }

            if (data.objective == null) warnings.Add("Challenge Data has no Learning Objective (L5.3: learning first, mechanics second).");
            int count = answers.Count > 0 ? answers.Count : GetComponentsInChildren<DKAnswerBase>().Length;
            if (count == 0) warnings.Add("No answers: add Answer Platforms or objects with an Answer component as children.");
            if (onCorrect.IsEmpty) warnings.Add("'On Correct' is empty: what changes in the level when the player is right?");
        }
    }
}
