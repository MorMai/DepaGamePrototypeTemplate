using System.Collections.Generic;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// Base class of every Design Kit data asset (Lesson 3.4: keep your game's numbers out of the code).
    /// Define the class → Create the asset (Project ▸ Create ▸ Design Kit) → Reference it from objects.
    /// The Inspector shows <see cref="Explain"/> and <see cref="Validate"/> like on components.
    /// </summary>
    public abstract class DKDataAsset : ScriptableObject
    {
        /// <summary>Plain-English summary of what these numbers mean in the game.</summary>
        public virtual string Explain()
        {
            return string.Empty;
        }

        /// <summary>Add a message for each setup problem.</summary>
        public virtual void Validate(List<string> warnings)
        {
        }
    }
}
