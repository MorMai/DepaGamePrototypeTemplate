using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// L1.3 BGM: one music track and how it plays. Level Data and the Music Change component use it,
    /// so the same track sounds the same everywhere it is used.
    /// </summary>
    [DKInfo("L1.3", "A music track (BGM): the clip, its volume and how long it fades in and out.")]
    [CreateAssetMenu(fileName = "Music_", menuName = "Design Kit/Data/Music Data (BGM)", order = 40)]
    public class DKMusicData : DKDataAsset
    {
        [Tooltip("The music file (mp3, ogg or wav). Import tip: Load Type = Streaming for long tracks.")]
        public AudioClip clip;
        [Tooltip("Loudness of this track. Keep music under the sound effects (about 0.3–0.5) so feedback stays clear (L1.3).")]
        [Range(0f, 1f)] public float volume = 0.4f;
        [Tooltip("Seconds to fade from the previous track into this one.")]
        [Min(0f)] public float fadeSeconds = 1.5f;
        [Tooltip("Start again from the beginning when it ends.")]
        public bool loop = true;
        [Tooltip("Credit line for this track (composer, source). Copy it into your Credits screen.")]
        public string credit = "";

        private static DKMusicData s_Default;

        public static DKMusicData Default
        {
            get
            {
                if (s_Default == null)
                {
                    s_Default = CreateInstance<DKMusicData>();
                    s_Default.name = "Music (defaults)";
                }

                return s_Default;
            }
        }

        public override string Explain()
        {
            if (clip == null) return "No music file yet: drag one into Clip.";
            return "Plays '" + clip.name + "' at volume " + volume.ToString("0.00") + (loop ? ", looping" : ", once") +
                   ", fading in over " + fadeSeconds.ToString("0.#") + " s.";
        }

        public override void Validate(System.Collections.Generic.List<string> warnings)
        {
            if (clip == null) warnings.Add("Pick a music file (Clip).");
            if (volume > 0.7f) warnings.Add("Music this loud can hide the sound effects. Feedback must stay audible (L1.3).");
            if (clip != null && string.IsNullOrEmpty(credit)) warnings.Add("Add a credit line, and credit the composer in your game.");
        }
    }
}
