using System.Collections;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// The one music player for the whole game. It survives scene loads, so a track keeps playing when the next
    /// scene asks for the same one (start room → room → room), and it cross-fades when the track changes.
    /// Use it through Level Data ▸ Music Track or the Music Change component; you never add it yourself.
    /// </summary>
    [AddComponentMenu("")]
    public class DKMusicPlayer : MonoBehaviour
    {
        private static DKMusicPlayer s_Instance;

        private AudioSource m_A;
        private AudioSource m_B;
        private AudioSource m_Current;
        private DKMusicData m_Track;
        private Coroutine m_Fade;

        /// <summary>The track playing now (null = silence).</summary>
        public static DKMusicData Current
        {
            get { return s_Instance != null ? s_Instance.m_Track : null; }
        }

        private static DKMusicPlayer Instance
        {
            get
            {
                if (s_Instance == null)
                {
                    GameObject go = new GameObject("[Design Kit Music]");
                    go.hideFlags = HideFlags.DontSave;
                    s_Instance = go.AddComponent<DKMusicPlayer>();
                    DontDestroyOnLoad(go);
                }

                return s_Instance;
            }
        }

        private void Awake()
        {
            m_A = MakeSource();
            m_B = MakeSource();
            m_Current = m_A;
        }

        private AudioSource MakeSource()
        {
            AudioSource s = gameObject.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.spatialBlend = 0f;
            s.ignoreListenerPause = true; // music keeps playing on the Pause screen
            s.priority = 0;
            return s;
        }

        /// <summary>Plays a track. The same track keeps playing (no restart); another one cross-fades in.</summary>
        public static void Play(DKMusicData track)
        {
            if (track == null || track.clip == null)
            {
                Stop(track != null ? track.fadeSeconds : 1f);
                return;
            }

            DKMusicPlayer p = Instance;
            if (p.m_Track != null && p.m_Track.clip == track.clip && p.m_Current.isPlaying)
            {
                p.m_Track = track;
                p.StartFade(p.m_Current, null, track.volume, track.fadeSeconds);
                return;
            }

            AudioSource from = p.m_Current;
            AudioSource to = from == p.m_A ? p.m_B : p.m_A;
            to.clip = track.clip;
            to.loop = track.loop;
            to.volume = 0f;
            to.Play();
            p.m_Current = to;
            p.m_Track = track;
            p.StartFade(to, from, track.volume, track.fadeSeconds);
        }

        /// <summary>Fades the music out.</summary>
        public static void Stop(float fadeSeconds)
        {
            if (s_Instance == null || s_Instance.m_Track == null) return;
            DKMusicPlayer p = s_Instance;
            p.m_Track = null;
            p.StartFade(null, p.m_Current, 0f, fadeSeconds);
        }

        private void StartFade(AudioSource fadeIn, AudioSource fadeOut, float target, float seconds)
        {
            if (m_Fade != null) StopCoroutine(m_Fade);
            AudioSource other = fadeIn == m_A ? m_B : m_A;
            if (fadeOut == null && fadeIn != null && other.isPlaying) fadeOut = other;
            m_Fade = StartCoroutine(Fade(fadeIn, fadeOut, target, seconds));
        }

        private IEnumerator Fade(AudioSource fadeIn, AudioSource fadeOut, float target, float seconds)
        {
            float startIn = fadeIn != null ? fadeIn.volume : 0f;
            float startOut = fadeOut != null ? fadeOut.volume : 0f;
            float t = 0f;
            while (t < seconds)
            {
                t += Time.unscaledDeltaTime; // fades also run while the game is paused
                float k = Mathf.Clamp01(t / seconds);
                if (fadeIn != null) fadeIn.volume = Mathf.Lerp(startIn, target, k);
                if (fadeOut != null) fadeOut.volume = Mathf.Lerp(startOut, 0f, k);
                yield return null;
            }

            if (fadeIn != null) fadeIn.volume = target;
            if (fadeOut != null)
            {
                fadeOut.volume = 0f;
                fadeOut.Stop();
            }

            m_Fade = null;
        }
    }
}
