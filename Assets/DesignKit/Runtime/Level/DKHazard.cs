using System.Collections.Generic;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>
    /// L1.2 / L3.2 "Avoid": spikes, lava, saws. Box Collider with Is Trigger, no Rigidbody (L3.2 setup table).
    /// WHAT it does (damage, respawn, feedback) comes from a Hazard Data asset, so every spike in the game
    /// is tuned in one place (L3.4).
    /// </summary>
    [DKInfo("L3.2", "Spikes, lava, saws… Trigger collider that hurts and/or respawns the player. Behaviour comes from Hazard Data.")]
    [AddComponentMenu("Design Kit/Level/Hazard")]
    public class DKHazard : DKBehaviour
    {
        [Tooltip("Spikes, Lava, Water… (Create ▸ Design Kit ▸ Data ▸ Hazard Data)")]
        public DKHazardData data;

        [Tooltip("Optional wiring: only dangerous while this is true (e.g. lava that turns off with a switch).")]
        public DKConditionList activeWhen = new DKConditionList();

        private DKHazardData D
        {
            get { return data != null ? data : DKHazardData.Default; }
        }

        private void Reset()
        {
            DKUtil.EnsureTrigger(gameObject, Vector3.one, Vector3.zero);
        }

        protected virtual void Awake()
        {
            DKUtil.EnsureTrigger(gameObject, Vector3.one, Vector3.zero);
        }

        private void OnTriggerEnter(Collider other)
        {
            Hit(other);
        }

        private void OnTriggerStay(Collider other)
        {
            if (D.hurtWhileInside)
            {
                Hit(other);
            }
        }

        /// <summary>True while it hurts. Timed traps override this (spikes down = safe).</summary>
        public virtual bool IsDangerousNow()
        {
            return activeWhen.Evaluate();
        }

        private void Hit(Collider other)
        {
            DKPlayerController player = PlayerOf(other);
            if (player == null || !IsDangerousNow())
            {
                return;
            }

            DKHazardData d = D;
            bool counted = true;
            if (d.effect != DKHazardEffect.Respawn)
            {
                counted = player.Damage(d.damage, transform.position);
            }

            if (!counted)
            {
                return;
            }

            if (d.feedback != null)
            {
                d.feedback.Play(player.transform.position);
            }

            if (d.effect != DKHazardEffect.Damage && player.Health > 0)
            {
                DKGame.Instance.RespawnPlayer(player, false);
            }
        }

        public override string Explain()
        {
            DKHazardData d = D;
            string name = data != null ? "'" + data.displayName + "': t" : "(No Hazard Data: class defaults.) T";
            string when = activeWhen.IsEmpty ? "" : " while " + activeWhen.Describe();
            switch (d.effect)
            {
                case DKHazardEffect.Respawn:
                    return name + "ouching it" + when + " sends the player back to the last checkpoint.";
                case DKHazardEffect.DamageAndRespawn:
                    return name + "ouching it" + when + " costs " + d.damage + " health and sends the player back to the last checkpoint.";
            }

            return name + "ouching it" + when + " costs " + d.damage + " health and knocks the player back.";
        }

        public override void CollectWiring(List<DKStateAsset> reads, List<DKStateAsset> writes)
        {
            activeWhen.CollectSources(reads);
        }

        public override void Validate(List<string> warnings)
        {
            if (data == null)
            {
                warnings.Add("Assign Hazard Data (e.g. Hazard_Spikes) so all hazards of this kind are tuned in one place (L3.4).");
            }
            else if (data.feedback == null)
            {
                warnings.Add("'" + data.name + "' has no feedback. Negative feedback should teach (L2.3): red flash + hit sound.");
            }
        }
    }
}
