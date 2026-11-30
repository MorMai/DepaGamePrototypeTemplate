using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>Spins this object forever (saw blades, fans, cogs). Visual only: put it on the model child.</summary>
    [DKInfo("L4.4", "Spins this object forever (saw blades, fans, cogs). Visual only.")]
    [AddComponentMenu("Design Kit/Feedback/Spin")]
    public class DKSpin : DKBehaviour
    {
        [Tooltip("Local axis to spin around.")]
        public Vector3 axis = Vector3.forward;
        [Tooltip("Degrees per second. Negative = the other way.")]
        public float degreesPerSecond = 540f;

        private void Update()
        {
            transform.Rotate(axis, degreesPerSecond * Time.deltaTime, Space.Self);
        }

        public override string Explain()
        {
            return "Spins " + degreesPerSecond + "°/s around its local " + axis + ". Visual only.";
        }
    }
}
