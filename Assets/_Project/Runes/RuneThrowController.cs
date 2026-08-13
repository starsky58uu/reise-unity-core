using System.Collections;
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

        [Header("Throw presentation")]
        [Tooltip("Seconds between throws. 0 shows the result immediately.")]
        [SerializeField] float secondsPerThrow = 0.35f;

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

            if (popup == null)
            {
                Debug.LogWarning("[RuneThrowController] No DialoguePopupView assigned.");
                busy = false;
                return;
            }

            StartCoroutine(ThrowSequence(questId, stat, throwCount));
        }

        /// <summary>
        /// Plays the throws one at a time so the player sees each draw land,
        /// including the repeats that unlock nothing.
        /// </summary>
        IEnumerator ThrowSequence(string questId, StatType stat, int throwCount)
        {
            if (throwCount < 1)
            {
                throwCount = 1;
            }

            popup.ShowThrowing(questId, stat, throwCount);

            var unique = new List<StoneResult>();
            var seen = new HashSet<StoneResult>();

            for (var i = 0; i < throwCount; i++)
            {
                StoneResult result = thrower.DrawOnce();
                bool isNew = seen.Add(result);

                if (isNew)
                {
                    unique.Add(result);
                }

                popup.SetThrowProgress(questId, stat, i + 1, throwCount, result, isNew);

                if (secondsPerThrow > 0f)
                {
                    yield return new WaitForSeconds(secondsPerThrow);
                }
            }

            GameEvents.RaiseRuneThrowFinished(questId, unique);

            if (logToConsole)
            {
                Debug.Log($"[Runes] Throw for {questId}: {stat} x{throwCount} → {string.Join(", ", unique)}");
            }

            popup.Show(questId, stat, throwCount, unique, byResult, HandleChoicePicked);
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
