using System;
using System.Collections.Generic;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// The paper templates from Lessons 1 and 5, kept inside the Unity project next to the game:
    /// One-Page Game Concept (L1.1), Goal & Mechanics Mapping (L1.2), Mini GDD requirements (L1.4)
    /// and the Educational Purpose (L5.1). The Start Here scene shows it on a signpost.
    /// </summary>
    [DKInfo("L1.1", "One-Page Concept, Core Loop, Mechanics Mapping, Mini GDD requirements and Educational Purpose.")]
    [CreateAssetMenu(fileName = "GameConcept", menuName = "Design Kit/Game Concept (One-Page + Mini GDD)", order = 2)]
    public class DKGameConcept : DKDataAsset
    {
        [Serializable]
        public class MechanicRow
        {
            public string mechanic = "Jump";
            [Tooltip("How it serves the goal.")]
            public string servesGoal = "Cross gaps to reach the flag";
            [Tooltip("Story reason (avoid ludonarrative dissonance).")]
            public string storyReason = "The hero is a light, springy creature";
        }

        [Serializable]
        public class Requirement
        {
            public string feature = "Double jump";
            [Tooltip("Testable: numbers, not feelings. 'Jump peak 2.5 m, 0.4 s to peak'.")]
            public string requirement = "Second jump in the air, 70% height";
            [Tooltip("How the team checks it is finished.")]
            public string doneWhen = "Works on keyboard and gamepad";
        }

        [Header("One-Page Game Concept (L1.1)")]
        public string title = "My 3D Platformer";
        public string genre = "3D platformer + a twist";
        public string targetPlayer = "Who is it for?";
        [Tooltip("What must the player reach?")]
        public string goal = "Reach the castle";
        [Tooltip("The main verb.")]
        public string coreMechanic = "Jump";
        [Tooltip("Hook: the twist no other game has.")]
        public string hook = "";

        [Header("Core Loop (L1.1): Action → Feedback → Reward → Progression")]
        public string loopAction = "Jump across platforms";
        public string loopFeedback = "Landing sound and a dust puff";
        public string loopReward = "Coin +1";
        public string loopProgression = "Unlock the next area";

        [Header("Goal & Mechanics Mapping (L1.2)")]
        [TextArea(1, 2)] public string objective = "";
        public List<MechanicRow> mechanics = new List<MechanicRow>();

        [Header("Mini GDD: production requirements (L1.4)")]
        public List<Requirement> requirements = new List<Requirement>();

        [Header("Educational Purpose (L5.1)")]
        public string subject = "Math";
        public string educationalType = "Puzzle";
        [TextArea(1, 2)] public string educationalPurpose = "Players practise number bonds to 10 by choosing platforms.";
        public string levelElementThatTeaches = "Number platforms that drop when wrong";

        public string CoreLoopText
        {
            get { return loopAction + " → " + loopFeedback + " → " + loopReward + " → " + loopProgression; }
        }

        /// <summary>Requirements that are not testable yet (missing numbers or 'done when').</summary>
        public List<string> RequirementWarnings()
        {
            List<string> warnings = new List<string>();
            for (int i = 0; i < requirements.Count; i++)
            {
                Requirement r = requirements[i];
                if (string.IsNullOrEmpty(r.doneWhen))
                {
                    warnings.Add("Requirement '" + r.feature + "' has no 'Done when'.");
                }

                bool hasNumber = false;
                foreach (char c in r.requirement ?? string.Empty)
                {
                    if (char.IsDigit(c)) { hasNumber = true; break; }
                }

                if (!hasNumber)
                {
                    warnings.Add("Requirement '" + r.feature + "' has no number: if you can't test it, it isn't a requirement (L1.4).");
                }
            }

            return warnings;
        }

        public override string Explain()
        {
            return "'" + title + "' · " + genre + " · for " + targetPlayer + ". Goal: " + goal + ". Core loop: " + CoreLoopText + ".";
        }

        public override void Validate(System.Collections.Generic.List<string> warnings)
        {
            warnings.AddRange(RequirementWarnings());
            if (requirements.Count < 5) warnings.Add("Mini GDD asks for 5 production requirements (L1.4). You have " + requirements.Count + ".");
        }
    }
}
