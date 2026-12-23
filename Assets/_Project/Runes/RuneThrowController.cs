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
        [Tooltip("可留空。只用來把 questId 對到 QuestDefinition.dialogueGroupId，讓同一個 StoneResult 能依任務換一份文字。")]
        [SerializeField] QuestDefinition[] quests;
        [SerializeField] bool logToConsole = true;

        [Header("Throw presentation")]
        [Tooltip("Seconds between throws. 0 shows the result immediately.")]
        [SerializeField] float secondsPerThrow = 0.35f;

        RuneThrower thrower;
        Dictionary<(string groupId, StoneResult result), StoneResultDefinition> byGroupAndResult;
        Dictionary<string, string> groupByQuestId;
        string activeQuestId;
        bool busy;

        void Awake()
        {
            thrower = new RuneThrower();

            byGroupAndResult = new Dictionary<(string, StoneResult), StoneResultDefinition>();
            if (stoneResults != null)
            {
                foreach (var def in stoneResults)
                {
                    if (def != null)
                    {
                        byGroupAndResult[(def.dialogueGroupId ?? string.Empty, def.result)] = def;
                    }
                }
            }

            groupByQuestId = new Dictionary<string, string>();
            if (quests != null)
            {
                foreach (var quest in quests)
                {
                    if (quest != null && !string.IsNullOrEmpty(quest.questId))
                    {
                        groupByQuestId[quest.questId] = quest.dialogueGroupId;
                    }
                }
            }

            popup?.Hide();
        }

        /// <summary>Quest-specific text (matched by dialogueGroupId) wins; otherwise the global default.</summary>
        StoneResultDefinition ResolveDefinition(string questId, StoneResult result)
        {
            string group = null;
            if (!string.IsNullOrEmpty(questId))
            {
                groupByQuestId.TryGetValue(questId, out group);
            }

            if (!string.IsNullOrEmpty(group) &&
                byGroupAndResult.TryGetValue((group, result), out var scoped))
            {
                return scoped;
            }

            byGroupAndResult.TryGetValue((string.Empty, result), out var fallback);
            return fallback;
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

            var resolved = new Dictionary<StoneResult, StoneResultDefinition>();
            foreach (var result in unique)
            {
                var definition = ResolveDefinition(questId, result);
                if (definition != null)
                {
                    resolved[result] = definition;
                }
            }

            popup.Show(questId, stat, throwCount, unique, resolved, HandleChoicePicked);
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
