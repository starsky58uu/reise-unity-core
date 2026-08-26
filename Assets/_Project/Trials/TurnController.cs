using System.Collections.Generic;
using Reise.Core;
using Reise.Data;
using UnityEngine;

namespace Reise.Trials
{
    /// <summary>
    /// Drives the turn loop: ticks the hourglass, releases coins, raises trial events.
    /// Rules live in Rules/; this class only wires them to the rest of the game.
    /// </summary>
    public sealed class TurnController : MonoBehaviour
    {
        [SerializeField] string[] coinIds = { "crown", "greed", "redemption" };
        [SerializeField] int silverCapacity = CoinTrays.DemoSilverCapacity;
        [SerializeField] QuestDefinition[] trialQuests = new QuestDefinition[0];

        readonly Hourglass hourglass = new Hourglass();
        readonly Dictionary<string, string> coinIdByQuestId = new Dictionary<string, string>();

        CoinTrays trays;
        bool runePending;

        public int CurrentTurn { get; private set; }

        public bool IsGameOver { get; private set; }

        void Awake()
        {
            trays = new CoinTrays(coinIds, silverCapacity);

            foreach (QuestDefinition quest in trialQuests)
            {
                if (quest != null && quest.isTrial && !string.IsNullOrEmpty(quest.linkedCoinId))
                {
                    coinIdByQuestId[quest.questId] = quest.linkedCoinId;
                }
            }
        }

        void OnEnable()
        {
            GameEvents.QuestConfirmed += HandleQuestConfirmed;
            GameEvents.RuneThrowStarted += HandleRuneThrowStarted;
            GameEvents.ScrollNarrationFinished += HandleScrollFinished;
            GameEvents.DialogueChoicePicked += HandleChoicePicked;
        }

        void OnDisable()
        {
            GameEvents.QuestConfirmed -= HandleQuestConfirmed;
            GameEvents.RuneThrowStarted -= HandleRuneThrowStarted;
            GameEvents.ScrollNarrationFinished -= HandleScrollFinished;
            GameEvents.DialogueChoicePicked -= HandleChoicePicked;
        }

        [ContextMenu("End Turn")]
        public void EndTurn()
        {
            if (IsGameOver)
            {
                return;
            }

            CurrentTurn++;
            GameEvents.RaiseTurnAdvanced(CurrentTurn);

            bool coinIsDue = hourglass.Tick();
            GameEvents.RaiseHourglassTicked(hourglass.TurnsUntilCoin);
            Debug.Log($"Turn {CurrentTurn} — {hourglass.TurnsUntilCoin} turns until the next coin.");

            if (!coinIsDue)
            {
                return;
            }

            string coinId = trays.ReleaseNextCoin();

            if (trays.IsOverflowed)
            {
                IsGameOver = true;
                GameEvents.RaiseTrialOverflowGameOver();
                Debug.Log("Silver tray overflowed — game over.");
                return;
            }

            if (coinId != null)
            {
                GameEvents.RaiseTrialCoinEnteredPlay(coinId);
                Debug.Log($"Coin '{coinId}' entered play.");
            }
        }

        public void CompleteTrial(string coinId)
        {
            if (!trays.CompleteTrial(coinId))
            {
                return;
            }

            GameEvents.RaiseTrialCompleted(coinId);
            Debug.Log($"Trial '{coinId}' completed.");
        }

        [ContextMenu("Debug — Complete First Silver Coin")]
        void CompleteFirstSilverCoin()
        {
            if (trays.Silver.Count > 0)
            {
                CompleteTrial(trays.Silver[0]);
            }
        }

        void HandleQuestConfirmed(string questId)
        {
            if (coinIdByQuestId.TryGetValue(questId, out string coinId))
            {
                CompleteTrial(coinId);
            }
        }

        void HandleRuneThrowStarted(string questId, StatType stat, int throwCount)
        {
            runePending = true;
        }

        /// <summary>No check on this quest, so the hourglass ticks when the scroll closes.</summary>
        void HandleScrollFinished(string questId)
        {
            if (!runePending)
            {
                EndTurn();
            }
        }

        void HandleChoicePicked(string questId, StoneResult result)
        {
            runePending = false;
            EndTurn();
        }
    }
}