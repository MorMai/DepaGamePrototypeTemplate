using System.Collections.Generic;
using UnityEngine;

namespace DepaGame.DesignKit
{
    /// <summary>L1.3 "Goal": touching it finishes the level and shows the Result screen.</summary>
    [DKInfo("L1.3", "Finish point. Touch it to win. Can be locked until a condition is true (e.g. coins ≥ target).")]
    [AddComponentMenu("Design Kit/Level/Goal")]
    public class DKGoal : DKBehaviour
    {
        [Header("Locked until…")]
        [Tooltip("Leave empty for always open.")]
        public DKConditionList requires = new DKConditionList();

        [Tooltip("Also require the Level Data coin target.")]
        public bool requireCoinTarget = true;

        public string lockedMessage = "Not yet! Finish the objective first.";

        [Header("On reach")]
        public DKFeedbackData feedback;
        public DKActionList onReached = new DKActionList();

        private bool m_Done;
        private float m_NextMessage;

        private void Reset()
        {
            DKUtil.EnsureTrigger(gameObject, new Vector3(1.5f, 3f, 1.5f), new Vector3(0f, 1.5f, 0f));
        }

        private void Awake()
        {
            DKUtil.EnsureTrigger(gameObject, new Vector3(1.5f, 3f, 1.5f), new Vector3(0f, 1.5f, 0f));
        }

        private void OnTriggerEnter(Collider other)
        {
            if (m_Done || !IsPlayer(other))
            {
                return;
            }

            DKGame game = DKGame.Instance;
            bool coinsOk = !requireCoinTarget || game.CoinTarget <= 0 || game.coins.Value >= game.CoinTarget;
            if (!coinsOk || !requires.Evaluate())
            {
                if (Time.time >= m_NextMessage)
                {
                    string msg = lockedMessage;
                    if (!coinsOk)
                    {
                        msg += "\nCoins: " + game.coins.Value + " / " + game.CoinTarget;
                    }

                    DKScreens.ShowMessage(msg);
                    m_NextMessage = Time.time + 2f;
                }

                return;
            }

            m_Done = true;
            if (feedback != null)
            {
                feedback.Play(transform.position, transform, null);
            }

            onReached.Run(gameObject);
            game.CompleteLevel();
        }

        public override string Explain()
        {
            string s = "Touch to finish the level and show the Result screen.";
            if (!requires.IsEmpty) s += " Locked until " + requires.Describe() + ".";
            if (requireCoinTarget) s += " Also waits for the Level Data coin target (if any).";
            return s;
        }

        public override void CollectWiring(List<DKStateAsset> reads, List<DKStateAsset> writes)
        {
            requires.CollectSources(reads);
            onReached.CollectWrites(writes);
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = DKPalette.Yellow;
            Gizmos.DrawWireCube(transform.position + Vector3.up * 1.5f, new Vector3(1.5f, 3f, 1.5f));
#if UNITY_EDITOR
            DKUtil.Label(transform.position + Vector3.up * 3.4f, "GOAL", DKPalette.Yellow);
#endif
        }
    }
}
