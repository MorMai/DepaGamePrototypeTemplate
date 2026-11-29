using UnityEngine;

namespace DepaGame.DesignKit
{
    public enum DKChallengeMode
    {
        [InspectorName("Pick the correct platform")] PickCorrect,
        [InspectorName("Pick platforms whose numbers add up to the target")] SumToTarget
    }

    /// <summary>
    /// L5.3 The Learning Chain as data: Objective → Player Action → Feedback.
    /// The answers themselves (labels on the platforms) are placed in the scene; the rules, target and
    /// messages live here, so "sum to 10" becomes "sum to 12" without touching the level.
    /// </summary>
    [DKInfo("L5.3", "The Learning Chain: objective → player action → feedback, plus points and badges.")]
    [CreateAssetMenu(fileName = "Challenge_", menuName = "Design Kit/Learning/Challenge Data", order = 42)]
    public class DKChallengeData : DKDataAsset
    {
        [Header("Objective (L5.3)")]
        public DKLearningObjective objective;
        [Tooltip("Shown when the player walks up to the challenge.")]
        [TextArea(1, 3)] public string question = "Jump on two platforms that add up to {target}.";

        [Header("Player action")]
        public DKChallengeMode mode = DKChallengeMode.SumToTarget;
        [Tooltip("Target number for 'add up to the target'.")]
        public float target = 10f;
        [Tooltip("How many platforms make one answer (SumToTarget).")]
        [Range(1, 5)] public int picksPerAnswer = 2;
        [Tooltip("Timer starts when the player comes this close (metres).")]
        [Min(1f)] public float startDistance = 8f;

        [Header("Feedback for learning (L5.4: immediate · specific · helpful · encouraging)")]
        [Tooltip("{answer} = what they picked, {target} = the target.")]
        [TextArea(1, 2)] public string correctMessage = "Yes! {answer}. Great thinking!";
        [TextArea(1, 2)] public string wrongMessage = "Not quite: {answer}. Try again!";
        [TextArea(1, 2)] public string hint = "Hint: start with the biggest number, then find what is missing.";
        [Tooltip("Show the hint after this many wrong answers in a row.")]
        [Min(1)] public int hintAfterWrong = 2;
        public DKFeedbackData correctFeedback;
        public DKFeedbackData wrongFeedback;
        [Tooltip("Wrong platforms drop (L5.3 example: wrong = platform drops).")]
        public bool dropWrongPlatforms = true;
        [Tooltip("Seconds before a dropped platform comes back.")]
        [Min(0f)] public float wrongPlatformReturnSeconds = 3f;

        [Header("Gamification (L5.2)")]
        [Min(0)] public int pointsForCorrect = 10;
        [Tooltip("Awarded when solved on the first attempt.")]
        public DKBadge firstTryBadge;
        [Tooltip("Awarded when solved faster than 'Fast Seconds'.")]
        public DKBadge fastBadge;
        [Min(0f)] public float fastSeconds = 5f;

        public string Format(string template, string answer)
        {
            if (string.IsNullOrEmpty(template)) return string.Empty;
            return template.Replace("{answer}", answer ?? string.Empty).Replace("{target}", target.ToString("0.##"));
        }

        /// <summary>One row of the L5.3 Objective–Mechanic Mapping template.</summary>
        public string MappingRow()
        {
            string obj = objective != null ? objective.Sentence : "(no objective)";
            string action = mode == DKChallengeMode.SumToTarget
                ? "Jump on " + picksPerAnswer + " platforms that add up to " + target.ToString("0.##")
                : "Jump on the platform with the correct answer";
            string fb = "Correct = " + (correctFeedback != null ? correctFeedback.Describe() : "message") +
                        "; wrong = " + (dropWrongPlatforms ? "platform drops" : "message");
            return "Objective: " + obj + "\nMechanic: Jump · Player action: " + action + "\nFeedback: " + fb;
        }

        private static DKChallengeData s_Default;

        public static DKChallengeData Default
        {
            get
            {
                if (s_Default == null)
                {
                    s_Default = CreateInstance<DKChallengeData>();
                    s_Default.name = "Challenge (defaults)";
                }

                return s_Default;
            }
        }

        public override string Explain()
        {
            return MappingRow();
        }

        public override void Validate(System.Collections.Generic.List<string> warnings)
        {
            if (objective == null) warnings.Add("Assign a Learning Objective: learning first, mechanics second (L5.3).");
            if (correctFeedback == null || wrongFeedback == null) warnings.Add("Assign correct and wrong Feedback Data (L5.4 feedback for learning).");
        }
    }
}
