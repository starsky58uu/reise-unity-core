using Reise.Core;
using UnityEngine;

namespace Reise.Board
{
    /// <summary>
    /// Logs shared GameEvents to the console during demo development.
    /// </summary>
    public class BoardEventLogger : MonoBehaviour
    {
        void OnEnable()
        {
            GameEvents.QuestSlotSelected += OnQuestSlotSelected;
            GameEvents.QuestConfirmed += OnQuestConfirmed;
            GameEvents.PieceMoveStarted += OnPieceMoveStarted;
            GameEvents.PieceMoveFinished += OnPieceMoveFinished;
            GameEvents.RuneThrowStarted += OnRuneThrowStarted;
        }

        void OnDisable()
        {
            GameEvents.QuestSlotSelected -= OnQuestSlotSelected;
            GameEvents.QuestConfirmed -= OnQuestConfirmed;
            GameEvents.PieceMoveStarted -= OnPieceMoveStarted;
            GameEvents.PieceMoveFinished -= OnPieceMoveFinished;
            GameEvents.RuneThrowStarted -= OnRuneThrowStarted;
        }

        static void OnQuestSlotSelected(string questId) =>
            Debug.Log($"[GameEvents] QuestSlotSelected: {questId}");

        static void OnQuestConfirmed(string questId) =>
            Debug.Log($"[GameEvents] QuestConfirmed: {questId}");

        static void OnPieceMoveStarted(string questId) =>
            Debug.Log($"[GameEvents] PieceMoveStarted: {questId}");

        static void OnPieceMoveFinished(string questId) =>
            Debug.Log($"[GameEvents] PieceMoveFinished: {questId}");

        static void OnRuneThrowStarted(string questId, StatType stat, int value) =>
            Debug.Log($"[GameEvents] RuneThrowStarted: {questId}, {stat} {value}");
    }
}
