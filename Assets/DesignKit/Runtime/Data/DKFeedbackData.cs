using System.Collections;
using UnityEngine;

namespace DepaGame.DesignKit
{
    public enum DKFeedbackKind
    {
        [InspectorName("Positive (rewards success)")] Positive,
        [InspectorName("Negative (warns / punishes)")] Negative,
        [InspectorName("Neutral (information)")] Neutral
    }

    /// <summary>
    /// L2.3 Feedback Design as a data asset: one row of the slide template
    /// (Event · +/− · Visual · Audio · Haptic · Player learns).
    /// Make one per event ("Feedback_Coin", "Feedback_Damage", "Feedback_Checkpoint") and reference it
    /// from every object that uses it. Tune the asset once, every coin changes (L3.4).
    /// </summary>
    [DKInfo("L2.3", "One row of the Feedback Design template: event, +/−, visual, audio, haptic, player learns.")]
    [CreateAssetMenu(fileName = "Feedback_", menuName = "Design Kit/Data/Feedback Data", order = 24)]
    public class DKFeedbackData : DKDataAsset
    {
        [Tooltip("Which event is this for? (L2.3 template column 'Event')")]
        public string eventName = "Coin collected";
        [Tooltip("Positive rewards success, negative warns. Sets the default colour.")]
        public DKFeedbackKind kind = DKFeedbackKind.Positive;
        [Tooltip("What the player should learn from this (L2.3 template column).")]
        [TextArea(1, 3)] public string playerLearns = "That worked!";

        [Header("Visual")]
        [Tooltip("Particle effect spawned at the event position.")]
        public GameObject particles;
        [Tooltip("Text that pops up, e.g. '+{value}'. {value} is replaced by the caller's number. Empty = none.")]
        public string popText;
        [Tooltip("Squash & stretch on the object that triggered it (if it passes one).")]
        [Range(0f, 1f)] public float punchAmount = 0.3f;
        [Tooltip("Tint the whole screen for a moment.")]
        public bool screenFlash;
        [Tooltip("Colour for pop text and screen flash. Alpha 0 = use the kind colour.")]
        public Color color = new Color(0f, 0f, 0f, 0f);

        [Header("Audio")]
        public AudioClip sound;
        [Tooltip("Optional: more clips. Each time one of Sound + these is picked at random, so repeats sound natural (footsteps, hits).")]
        public AudioClip[] variations = new AudioClip[0];
        [Range(0f, 1f)] public float volume = 0.9f;
        public Vector2 pitchRange = new Vector2(0.95f, 1.05f);

        [Header("Haptic (gamepad)")]
        [Range(0f, 1f)] public float rumbleLow;
        [Range(0f, 1f)] public float rumbleHigh;
        [Min(0f)] public float rumbleSeconds = 0.15f;

        [Header("Camera & time")]
        [Range(0f, 1f)] public float cameraShake;
        [Tooltip("Hit-stop: freeze the game for a split second (L1.3: 'Damage = low hit + short pause'). 0 = none.")]
        [Range(0f, 0.3f)] public float hitStopSeconds;

        public Color EffectiveColor
        {
            get { return color.a > 0f ? color : DKPalette.ForKind(kind); }
        }

        /// <summary>How many of the three channels (visual / audio / haptic) are used.</summary>
        public int ChannelCount
        {
            get
            {
                int n = 0;
                if (particles != null || !string.IsNullOrEmpty(popText) || screenFlash || cameraShake > 0f) n++;
                if (sound != null || HasVariations) n++;
                if (rumbleLow > 0f || rumbleHigh > 0f) n++;
                return n;
            }
        }

        /// <summary>For UnityEvents: plays at the player (or the camera).</summary>
        public void Play()
        {
            DKGame game = DKGame.Current;
            Vector3 at = game != null && game.player != null
                ? game.player.transform.position
                : (Camera.main != null ? Camera.main.transform.position + Camera.main.transform.forward * 3f : Vector3.zero);
            Play(at, null, null);
        }

        public void Play(Vector3 position)
        {
            Play(position, null, null);
        }

        /// <summary>Plays every channel. punchTarget (optional) gets squashed; valueText replaces {value} in the pop text.</summary>
        public void Play(Vector3 position, Transform punchTarget, string valueText)
        {
            if (particles != null)
            {
                GameObject fx = Instantiate(particles, position, Quaternion.identity);
                ParticleSystem ps = fx.GetComponent<ParticleSystem>();
                if (ps != null) ps.Play(true);
                Destroy(fx, 4f);
            }

            if (!string.IsNullOrEmpty(popText))
            {
                string text = popText.Replace("{value}", valueText ?? string.Empty);
                DKNumberPop.Spawn(position + Vector3.up * 1.2f, text, EffectiveColor);
            }

            if (punchTarget != null && punchAmount > 0f)
            {
                DKRuntime.Run(Punch(punchTarget, punchAmount));
            }

            if (screenFlash) DKScreens.Flash(EffectiveColor);
            AudioClip clip = PickClip();
            if (clip != null) DKRuntime.PlaySound(clip, volume, pitchRange.x, pitchRange.y);
            if (rumbleLow > 0f || rumbleHigh > 0f) DKRuntime.Rumble(rumbleLow, rumbleHigh, rumbleSeconds);
            if (cameraShake > 0f) DKCameraShake.Shake(cameraShake);
            if (hitStopSeconds > 0f) DKRuntime.HitStop(hitStopSeconds);
        }

        private bool HasVariations
        {
            get
            {
                if (variations == null) return false;
                for (int i = 0; i < variations.Length; i++) if (variations[i] != null) return true;
                return false;
            }
        }

        /// <summary>Sound or one of the variations, at random.</summary>
        public AudioClip PickClip()
        {
            if (!HasVariations) return sound;
            int extra = 0;
            for (int i = 0; i < variations.Length; i++) if (variations[i] != null) extra++;
            int pick = Random.Range(sound != null ? -1 : 0, extra);
            if (pick < 0) return sound;
            for (int i = 0; i < variations.Length; i++)
            {
                if (variations[i] == null) continue;
                if (pick == 0) return variations[i];
                pick--;
            }

            return sound;
        }

        private static IEnumerator Punch(Transform target, float amount)
        {
            Vector3 baseScale = target.localScale;
            float duration = DKGameFeelData.Active.punchSeconds;
            float t = 0f;
            while (t < duration && target != null)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Sin(t / duration * Mathf.PI) * amount * (1f - t / duration);
                target.localScale = Vector3.Scale(baseScale, new Vector3(1f + k, 1f - k, 1f + k));
                yield return null;
            }

            if (target != null) target.localScale = baseScale;
        }

        public string Describe()
        {
            System.Collections.Generic.List<string> parts = new System.Collections.Generic.List<string>();
            if (particles != null) parts.Add("particles");
            if (!string.IsNullOrEmpty(popText)) parts.Add("pop '" + popText + "'");
            if (punchAmount > 0f) parts.Add("squash");
            if (screenFlash) parts.Add("screen flash");
            if (cameraShake > 0f) parts.Add("shake");
            if (hitStopSeconds > 0f) parts.Add("hit-stop");
            if (sound != null || HasVariations) parts.Add(HasVariations ? "sound (random from several)" : "sound");
            if (rumbleLow > 0f || rumbleHigh > 0f) parts.Add("rumble");
            return parts.Count == 0 ? "nothing" : string.Join(" + ", parts.ToArray());
        }

        public override string Explain()
        {
            return eventName + " (" + (kind == DKFeedbackKind.Positive ? "+" : kind == DKFeedbackKind.Negative ? "−" : "·") + "): " + Describe() +
                   ". Player learns: \"" + playerLearns + "\". Channels: " + ChannelCount + "/3.";
        }

        public override void Validate(System.Collections.Generic.List<string> warnings)
        {
            if (ChannelCount == 0) warnings.Add("No channel set: no feedback = the player guesses (L2.3).");
            else if (ChannelCount == 1) warnings.Add("Tip: use at least two channels for important events (L2.3).");
        }
    }
}
