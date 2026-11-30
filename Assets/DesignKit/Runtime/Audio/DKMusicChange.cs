using System.Collections.Generic;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// L1.3 BGM as a reactor: plays a music track while its condition is true.
    ///   Empty "When…"  → plays when the scene starts (title screen music).
    ///   "When [Switch] is ON" → e.g. a Trigger Zone turns a switch ON: boss music, a calm corner, a secret room.
    /// When the condition turns false it can go back to the music that played before.
    /// The level's own music comes from Level Data ▸ Music Track.
    /// </summary>
    [DKInfo("L1.3", "Changes the background music (BGM) while the condition is true, then can go back to the previous track.")]
    [AddComponentMenu("Design Kit/Reactors/Music Change (BGM)")]
    public class DKMusicChange : DKReactor
    {
        [Header("Music")]
        [Tooltip("The track to play (a Music Data asset: clip, volume, fade).")]
        public DKMusicData music;
        [Tooltip("When the condition turns false again, go back to the track that was playing before.")]
        public bool returnToPreviousMusic = true;

        private DKMusicData m_Previous;
        private bool m_Playing;

        protected override void OnActivate(bool instant)
        {
            if (music == null) return;
            if (!m_Playing) m_Previous = DKMusicPlayer.Current != music ? DKMusicPlayer.Current : m_Previous;
            m_Playing = true;
            DKMusicPlayer.Play(music);
        }

        protected override void OnDeactivate(bool instant)
        {
            if (!m_Playing) return; // never started: leave the music alone
            m_Playing = false;
            if (!returnToPreviousMusic || DKMusicPlayer.Current != music) return;
            if (m_Previous != null) DKMusicPlayer.Play(m_Previous);
            else DKMusicPlayer.Stop(music.fadeSeconds);
        }

        public override string Explain()
        {
            string track = music != null && music.clip != null ? "'" + music.clip.name + "'" : "(no Music Data yet)";
            string start = when.IsEmpty ? "When the scene starts" : "While " + when.Describe();
            return start + ": play " + track + (returnToPreviousMusic && !when.IsEmpty ? ", then go back to the previous music." : ".");
        }

        public override void Validate(List<string> warnings)
        {
            if (music == null) warnings.Add("Pick a Music Data asset (Project > Create > Design Kit > Data > Music Data).");
            else if (music.clip == null) warnings.Add("The Music Data '" + music.name + "' has no music file.");
        }
    }
}
