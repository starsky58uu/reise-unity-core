using System;
using System.Collections.Generic;

namespace Reise.Core
{
    public static class GameEvents
    {
        // Board
        public static event Action<string> QuestSlotSelected;
        public static event Action<string> QuestConfirmed;
        public static event Action<string> PieceMoveStarted;
        public static event Action<string> PieceMoveFinished;

        // Trials
        public static event Action<int> TurnAdvanced;
        public static event Action<int> HourglassTicked;
        public static event Action<string> TrialCoinEnteredPlay;
        public static event Action<string> TrialCompleted;
        public static event Action TrialOverflowGameOver;

        // Character setup
        public static event Action<StatBlock> PointBuyConfirmed;
        public static event Action<string> CompanionPicked;

        // Characters / alignment
        public static event Action<string, int, AffinityLevel> AffinityChanged;
        public static event Action<float, float> AlignmentChanged;

        // Runes / narrative
        public static event Action<string, StatType, int> RuneThrowStarted;
        public static event Action<string, IReadOnlyList<StoneResult>> RuneThrowFinished;
        public static event Action<string, StoneResult> DialogueChoicePicked;
        public static event Action<string> ScrollNarrationStarted;
        public static event Action<string> ScrollNarrationFinished;
        public static event Action<string> EndingTriggered;

        public static void RaiseQuestSlotSelected(string questId) => QuestSlotSelected?.Invoke(questId);
        public static void RaiseQuestConfirmed(string questId) => QuestConfirmed?.Invoke(questId);
        public static void RaisePieceMoveStarted(string questId) => PieceMoveStarted?.Invoke(questId);
        public static void RaisePieceMoveFinished(string questId) => PieceMoveFinished?.Invoke(questId);

        public static void RaiseTurnAdvanced(int turnNumber) => TurnAdvanced?.Invoke(turnNumber);
        public static void RaiseHourglassTicked(int turnsUntilCoin) => HourglassTicked?.Invoke(turnsUntilCoin);
        public static void RaiseTrialCoinEnteredPlay(string coinId) => TrialCoinEnteredPlay?.Invoke(coinId);
        public static void RaiseTrialCompleted(string coinId) => TrialCompleted?.Invoke(coinId);
        public static void RaiseTrialOverflowGameOver() => TrialOverflowGameOver?.Invoke();

        public static void RaisePointBuyConfirmed(StatBlock stats) => PointBuyConfirmed?.Invoke(stats);
        public static void RaiseCompanionPicked(string characterId) => CompanionPicked?.Invoke(characterId);

        public static void RaiseAffinityChanged(string characterId, int value, AffinityLevel level) =>
            AffinityChanged?.Invoke(characterId, value, level);

        public static void RaiseAlignmentChanged(float x, float y) => AlignmentChanged?.Invoke(x, y);

        public static void RaiseRuneThrowStarted(string questId, StatType stat, int statValue) =>
            RuneThrowStarted?.Invoke(questId, stat, statValue);

        public static void RaiseRuneThrowFinished(string questId, IReadOnlyList<StoneResult> results) =>
            RuneThrowFinished?.Invoke(questId, results);

        public static void RaiseDialogueChoicePicked(string questId, StoneResult result) =>
            DialogueChoicePicked?.Invoke(questId, result);

        public static void RaiseScrollNarrationStarted(string questId) => ScrollNarrationStarted?.Invoke(questId);
        public static void RaiseScrollNarrationFinished(string questId) => ScrollNarrationFinished?.Invoke(questId);
        public static void RaiseEndingTriggered(string endingId) => EndingTriggered?.Invoke(endingId);
    }
}
