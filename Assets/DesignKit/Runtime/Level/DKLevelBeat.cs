using UnityEngine;

namespace DepaGame.DesignKit
{
    public enum DKBeat
    {
        Start,
        Challenge,
        Reward,
        Goal,
        Teach,
        Test,
        Twist,
        Checkpoint,
        Note
    }

    /// <summary>L2.1 Player Journey stages.</summary>
    public enum DKJourneyStage
    {
        [InspectorName("—")] None,
        [InspectorName("Start (curiosity)")] Start,
        [InspectorName("Game Play (focus)")] GamePlay,
        [InspectorName("Challenge (tension)")] Challenge,
        [InspectorName("Reward (relief)")] Reward,
        [InspectorName("Finish (pride)")] Finish
    }

    /// <summary>
    /// L1.3 Level Sketch in 3D: a label you drop in the Scene view to mark the level's beats
    /// (Start → Challenge → Reward → Goal, Teach → Test → Twist). Invisible in the game.
    /// Number them to draw the path like the "Example Level Map" slide.
    /// </summary>
    [DKInfo("L1.3", "Scene-view label for your level sketch: Start/Challenge/Reward/Goal and Teach/Test/Twist. Invisible in play.")]
    [AddComponentMenu("Design Kit/Level/Level Beat (Sketch Label)")]
    public class DKLevelBeat : DKBehaviour
    {
        public DKBeat beat = DKBeat.Challenge;
        [Tooltip("Order along the path. Beats with numbers are joined by a dotted line.")]
        public int order = 1;
        [TextArea(1, 3)] public string note;

        [Header("Player Journey (L2.1)")]
        public DKJourneyStage journeyStage = DKJourneyStage.None;
        [Tooltip("Mark the moment a player might quit (L2.1 pain point).")]
        public bool painPoint;
        [TextArea(1, 2)] public string painPointNote;

        public Color BeatColor
        {
            get
            {
                switch (beat)
                {
                    case DKBeat.Start: return DKPalette.Cyan;
                    case DKBeat.Challenge: return DKPalette.Red;
                    case DKBeat.Reward: return DKPalette.Yellow;
                    case DKBeat.Goal: return DKPalette.Green;
                    case DKBeat.Teach: return DKPalette.Blue;
                    case DKBeat.Test: return DKPalette.Orange;
                    case DKBeat.Twist: return DKPalette.Magenta;
                    case DKBeat.Checkpoint: return DKPalette.Green;
                }

                return DKPalette.Muted;
            }
        }

        public override string Explain()
        {
            string s = "Beat " + order + ": " + beat.ToString().ToUpper() + (string.IsNullOrEmpty(note) ? "" : " – " + note) + ".";
            if (journeyStage != DKJourneyStage.None) s += " Journey: " + journeyStage + ".";
            if (painPoint) s += " PAIN POINT" + (string.IsNullOrEmpty(painPointNote) ? "" : ": " + painPointNote) + ".";
            return s + " Only visible in the Scene view.";
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = BeatColor;
            Gizmos.DrawSphere(transform.position, 0.25f);
            Gizmos.DrawLine(transform.position, transform.position + Vector3.up * 1.5f);

            DKLevelBeat next = FindNext();
            if (next != null)
            {
                Vector3 a = transform.position;
                Vector3 b = next.transform.position;
                int dashes = Mathf.Max(2, Mathf.RoundToInt(Vector3.Distance(a, b) / 0.6f));
                for (int i = 0; i < dashes; i += 2)
                {
                    Gizmos.DrawLine(Vector3.Lerp(a, b, i / (float)dashes), Vector3.Lerp(a, b, (i + 1) / (float)dashes));
                }
            }

#if UNITY_EDITOR
            string text = order + "  " + beat.ToString().ToUpper();
            if (journeyStage != DKJourneyStage.None) text += "  ·  " + journeyStage;
            if (!string.IsNullOrEmpty(note)) text += "\n" + note;
            if (painPoint) text += "\n⚠ PAIN POINT" + (string.IsNullOrEmpty(painPointNote) ? "" : ": " + painPointNote);
            DKUtil.Label(transform.position + Vector3.up * 1.9f, text, painPoint ? DKPalette.Red : BeatColor);
#endif
        }

        private DKLevelBeat FindNext()
        {
            DKLevelBeat best = null;
            DKLevelBeat[] all = FindObjectsByType<DKLevelBeat>(FindObjectsSortMode.None);
            for (int i = 0; i < all.Length; i++)
            {
                if (all[i].order > order && (best == null || all[i].order < best.order))
                {
                    best = all[i];
                }
            }

            return best;
        }
    }
}
