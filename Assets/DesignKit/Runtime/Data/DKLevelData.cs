using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>Lesson 3.4 "Level Parameters": time limit, coin target, what comes next.</summary>
    [DKInfo("L3.4", "Level Parameters: objective, time limit, coin target, lives, next level, music.")]
    [CreateAssetMenu(fileName = "Level_", menuName = "Design Kit/Data/Level Data", order = 23)]
    public class DKLevelData : DKDataAsset
    {
        public string levelName = "Stage 1";
        [Tooltip("Shown at the top of the HUD: what should the player do right now?")]
        [TextArea(1, 3)] public string objective = "Reach the flag";

        [Tooltip("Seconds. 0 = no time limit.")]
        [Min(0f)] public float timeLimit;
        [Tooltip("Coins needed before the Goal opens. 0 = no target.")]
        [Min(0)] public int coinTarget;
        [Tooltip("How many times the player can fall/lose all health. 0 = unlimited (forgiving).")]
        [Min(0)] public int lives;
        [Tooltip("Falling below this height counts as a fall.")]
        public float killHeight = -10f;
        [Tooltip("Falling off costs 1 health (otherwise a fall only sends you back to the checkpoint).")]
        public bool fallCostsHealth = true;

        [Header("Flow")]
        [Tooltip("Scene loaded by the Result screen's Next button. Empty = back to the hub.")]
        public string nextScene;
        [Tooltip("Scene used by 'Quit' buttons.")]
        public string hubScene = "00_StartHere";

        [Header("Mood (L1.3)")]
        [Tooltip("This level's background music (a Music Data asset: clip, volume, fade). The same track keeps playing " +
                 "from one scene to the next; a different one cross-fades. Empty = use Music below, or silence.")]
        public DKMusicData musicTrack;
        [Tooltip("Simple version: just a music file (used when Music Track is empty).")]
        public AudioClip music;
        [Range(0f, 1f)] public float musicVolume = 0.5f;

        private static DKLevelData s_Default;

        public static DKLevelData Default
        {
            get
            {
                if (s_Default == null)
                {
                    s_Default = CreateInstance<DKLevelData>();
                    s_Default.name = "Level (defaults)";
                }

                return s_Default;
            }
        }

        public override string Explain()
        {
            return "'" + levelName + "': " + objective + ". Time limit " + (timeLimit > 0f ? timeLimit + " s" : "none") +
                   ", coin target " + (coinTarget > 0 ? coinTarget.ToString() : "none") + ", lives " + (lives > 0 ? lives.ToString() : "unlimited") +
                   ", next: " + (string.IsNullOrEmpty(nextScene) ? hubScene : nextScene) + ".";
        }
    }
}
