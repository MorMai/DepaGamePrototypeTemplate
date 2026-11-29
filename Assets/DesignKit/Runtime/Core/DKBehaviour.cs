using System;
using System.Collections.Generic;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// Shown at the top of every Design Kit component in the Inspector:
    /// which lesson it belongs to and one sentence about what it is for.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    public sealed class DKInfoAttribute : Attribute
    {
        public readonly string lesson;
        public readonly string summary;

        public DKInfoAttribute(string lesson, string summary)
        {
            this.lesson = lesson;
            this.summary = summary;
        }
    }

    /// <summary>
    /// Base class of every Design Kit component. It adds two things designers see in the Inspector:
    /// a plain-English sentence of what the component will do (<see cref="Explain"/>) and
    /// warnings about missing setup (<see cref="Validate"/>).
    /// </summary>
    public abstract class DKBehaviour : MonoBehaviour
    {
        /// <summary>One or two sentences describing what this component will do, using the current settings.</summary>
        public virtual string Explain()
        {
            return string.Empty;
        }

        /// <summary>Add a message for each setup problem.</summary>
        public virtual void Validate(List<string> warnings)
        {
        }

        /// <summary>Which switches/variables this component reads and writes (used to draw wiring lines).</summary>
        public virtual void CollectWiring(List<DKStateAsset> reads, List<DKStateAsset> writes)
        {
        }

        protected static bool IsPlayer(Component other)
        {
            return other != null && other.GetComponentInParent<DKPlayerController>() != null;
        }

        protected static DKPlayerController PlayerOf(Component other)
        {
            return other != null ? other.GetComponentInParent<DKPlayerController>() : null;
        }
    }

    /// <summary>Things the player can stand on and that want to know about it (falling platform, answer platform...).</summary>
    public interface IDKStandable
    {
        void OnPlayerLanded(DKPlayerController player);
        void OnPlayerLeft(DKPlayerController player);
    }
}
