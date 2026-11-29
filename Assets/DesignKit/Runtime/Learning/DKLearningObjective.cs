using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// L5.3 Learning Objective Design: an action verb + the content + a measure.
    /// Weak: "understand fractions". Strong: "choose the platform that equals ½ in under 5 seconds".
    /// </summary>
    [DKInfo("L5.3", "A learning objective: action verb + content + measure.")]
    [CreateAssetMenu(fileName = "Objective", menuName = "Design Kit/Learning/Learning Objective", order = 40)]
    public class DKLearningObjective : DKDataAsset
    {
        [Tooltip("Identify, solve, compare, choose, build…")]
        public string actionVerb = "Choose";
        [Tooltip("What they learn.")]
        public string content = "the two numbers that add up to 10";
        [Tooltip("How you can see it happened.")]
        public string measure = "in under 10 seconds";

        [Header("Targets used by the Teacher View")]
        [Tooltip("Accuracy (%) that counts as 'learned'.")]
        [Range(0, 100)] public int targetAccuracy = 80;
        [Tooltip("Average seconds for a correct answer that counts as fluent. 0 = no time target.")]
        [Min(0f)] public float targetSeconds = 10f;

        public string Sentence
        {
            get { return (actionVerb + " " + content + " " + measure).Trim(); }
        }

        public override string Explain()
        {
            return "\"" + Sentence + "\". Learned when accuracy ≥ " + targetAccuracy + "%" + (targetSeconds > 0f ? " and average time ≤ " + targetSeconds + " s." : ".");
        }

        public override void Validate(System.Collections.Generic.List<string> warnings)
        {
            string verb = (actionVerb ?? "").Trim().ToLowerInvariant();
            if (verb == "understand" || verb == "know" || verb == "learn" || verb == "appreciate")
                warnings.Add("'" + actionVerb + "' cannot be observed. Use an action verb: identify, solve, compare, choose, build (L5.3).");
            if (string.IsNullOrEmpty(measure)) warnings.Add("Add a measure (e.g. 'in under 5 seconds') so you can see if it happened (L5.3).");
        }
    }
}
