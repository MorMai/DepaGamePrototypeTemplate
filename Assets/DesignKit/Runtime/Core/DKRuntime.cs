using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// Hidden helper object: runs coroutines for plain classes, plays 2D sounds from a small pool
    /// and handles controller rumble. Created automatically the first time it is needed.
    /// </summary>
    [AddComponentMenu("")]
    public class DKRuntime : MonoBehaviour
    {
        private const int k_Voices = 12;

        private static DKRuntime s_Instance;

        private readonly List<AudioSource> m_Voices = new List<AudioSource>();
        private int m_NextVoice;
        private Coroutine m_Rumble;

        public static DKRuntime Instance
        {
            get
            {
                if (s_Instance == null)
                {
                    GameObject go = new GameObject("[Design Kit Runtime]");
                    go.hideFlags = HideFlags.DontSave;
                    s_Instance = go.AddComponent<DKRuntime>();
                    DontDestroyOnLoad(go);
                }

                return s_Instance;
            }
        }

        private void Awake()
        {
            for (int i = 0; i < k_Voices; i++)
            {
                AudioSource source = gameObject.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.spatialBlend = 0f;
                m_Voices.Add(source);
            }
        }

        public static Coroutine Run(IEnumerator routine)
        {
            return Instance.StartCoroutine(routine);
        }

        public static void Stop(Coroutine routine)
        {
            if (routine != null && s_Instance != null)
            {
                s_Instance.StopCoroutine(routine);
            }
        }

        /// <summary>Plays a 2D sound. Pitch is randomised a little inside the given range so repeats sound natural.</summary>
        public static void PlaySound(AudioClip clip, float volume, float minPitch, float maxPitch)
        {
            if (clip == null)
            {
                return;
            }

            DKRuntime rt = Instance;
            AudioSource voice = rt.m_Voices[rt.m_NextVoice];
            rt.m_NextVoice = (rt.m_NextVoice + 1) % rt.m_Voices.Count;
            voice.pitch = Random.Range(minPitch, maxPitch);
            voice.PlayOneShot(clip, volume);
        }

        public static void PlaySound(AudioClip clip)
        {
            PlaySound(clip, 1f, 0.95f, 1.05f);
        }

        /// <summary>Controller rumble (haptic feedback). Low = big heavy motor, high = small buzzy motor.</summary>
        public static void Rumble(float low, float high, float seconds)
        {
            if (Gamepad.current == null || seconds <= 0f)
            {
                return;
            }

            DKRuntime rt = Instance;
            if (rt.m_Rumble != null)
            {
                rt.StopCoroutine(rt.m_Rumble);
            }

            rt.m_Rumble = rt.StartCoroutine(rt.RumbleRoutine(low, high, seconds));
        }

        private IEnumerator RumbleRoutine(float low, float high, float seconds)
        {
            Gamepad pad = Gamepad.current;
            if (pad == null)
            {
                yield break;
            }

            pad.SetMotorSpeeds(low, high);
            yield return new WaitForSecondsRealtime(seconds);
            pad.SetMotorSpeeds(0f, 0f);
            m_Rumble = null;
        }

        /// <summary>Freezes game time for a moment (hit-stop). Only resumes if nothing else paused the game meanwhile.</summary>
        public static void HitStop(float seconds)
        {
            if (Time.timeScale <= 0f)
            {
                return;
            }

            Instance.StartCoroutine(Instance.HitStopRoutine(seconds));
        }

        private IEnumerator HitStopRoutine(float seconds)
        {
            Time.timeScale = 0f;
            yield return new WaitForSecondsRealtime(seconds);
            DKGame game = DKGame.Current;
            if (game == null || game.IsPlaying)
            {
                Time.timeScale = 1f;
            }
        }

        private void OnDestroy()
        {
            if (Gamepad.current != null)
            {
                Gamepad.current.SetMotorSpeeds(0f, 0f);
            }
        }
    }
}
