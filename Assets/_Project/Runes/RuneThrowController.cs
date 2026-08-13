using System.Collections.Generic;
using Reise.Core;
using Reise.Data;
using UnityEngine;

namespace Reise.Runes
{
    /// <summary>
    /// Listens for RuneThrowStarted, runs scheme C, shows DialoguePopup, raises finished/choice events.
    /// </summary>
    public class RuneThrowController : MonoBehaviour
    {
        [SerializeField] DialoguePopupView popup;
        [SerializeField] StoneResultDefinition[] stoneResults;
        [SerializeField] bool logToConsole = true;

        RuneThrower thrower;
        Dictionary<StoneResult, StoneResultDefinition> byResult;
        string activeQuestId;
        bool busy;

        void Awake()
        {
            thrower = new RuneThrower();
            byResult = new Dictionary<StoneResult, StoneResultDefinition>();
            if (stoneResults != null)
            {
                foreach (var def in stoneResults)
                {
                    if (def != null)
                    {
                        byResult[def.result] = def;
                    }
                }
            }

            popup?.Hide();
        }

        void OnEnable()
        {
            GameEvents.RuneThrowStarted += HandleRuneThrowStarted;
        }

        void OnDisable()
        {
            GameEvents.RuneThrowStarted -= HandleRuneThrowStarted;
        }

        void HandleRuneThrowStarted(string questId, StatType stat, int throwCount)
        {
            if (busy)
            {
                return;
            }

            busy = true;
            activeQuestId = questId;

            var results = thrower.ThrowUnique(throwCount);
            GameEvents.RaiseRuneThrowFinished(questId, results);

            if (logToConsole)
            {
                Debug.Log($"[Runes] Throw for {questId}: {stat} x{throwCount} → {string.Join(", ", results)}");
            }

            if (popup == null)
            {
                Debug.LogWarning("[RuneThrowController] No DialoguePopupView assigned.");
                busy = false;
                return;
            }

            popup.Show(questId, stat, throwCount, results, byResult, HandleChoicePicked);
        }

        void HandleChoicePicked(StoneResult result)
        {
            if (logToConsole)
            {
                Debug.Log($"[Runes] Choice picked for {activeQuestId}: {result}");
            }

            GameEvents.RaiseDialogueChoicePicked(activeQuestId, result);
            activeQuestId = null;
            busy = false;
        }

        /// <summary>Editor / RuneTest debug helper.</summary>
        public void DebugThrow(string questId, StatType stat, int throwCount)
        {
            GameEvents.RaiseRuneThrowStarted(questId, stat, throwCount);
        }
    }
}
