using Reise.Characters;
using Reise.Core;
using Reise.Data;
using UnityEngine;

namespace Reise.Narrative
{
    /// <summary>
    /// Looks up quest copy and tells the overlay to play. If the quest has a check,
    /// starts the rune throw before announcing that the narrator is done.
    /// </summary>
    public sealed class ScrollNarratorController : MonoBehaviour
    {
        [SerializeField] ScrollNarratorView view;
        [SerializeField] QuestDefinition[] quests;
        [SerializeField] PlayerStats playerStats;

        bool busy;

        void OnEnable()
        {
            GameEvents.ScrollNarrationStarted += HandleStarted;
        }

        void OnDisable()
        {
            GameEvents.ScrollNarrationStarted -= HandleStarted;
        }

        void HandleStarted(string questId)
        {
            if (busy)
            {
                return;
            }

            busy = true;
            var quest = FindQuest(questId);
            var text = quest != null ? quest.narrationText : string.Empty;

            if (view == null)
            {
                Debug.LogWarning("[ScrollNarratorController] No view assigned.");
                Finish(quest, questId);
                return;
            }

            view.Play(text, () => Finish(quest, questId));
        }

        void Finish(QuestDefinition quest, string questId)
        {
            if (quest != null && quest.statThreshold > 0)
            {
                GameEvents.RaiseRuneThrowStarted(questId, quest.requiredStat, ResolveThrowCount(quest));
            }

            GameEvents.RaiseScrollNarrationFinished(questId);
            busy = false;
        }

        int ResolveThrowCount(QuestDefinition quest)
        {
            var stats = playerStats != null ? playerStats : FindFirstObjectByType<PlayerStats>();
            if (stats != null && stats.HasConfirmed)
            {
                return stats.Get(quest.requiredStat);
            }

            return quest.statThreshold;
        }

        QuestDefinition FindQuest(string questId)
        {
            if (quests == null || string.IsNullOrEmpty(questId))
            {
                return null;
            }

            foreach (var quest in quests)
            {
                if (quest != null && quest.questId == questId)
                {
                    return quest;
                }
            }

            return null;
        }
    }
}
