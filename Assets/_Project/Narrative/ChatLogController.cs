using Reise.Core;
using Reise.Data;
using UnityEngine;

namespace Reise.Narrative
{
    /// <summary>
    /// Shows the selected quest's preview in ChatLog. Does not drive the turn.
    /// </summary>
    public sealed class ChatLogController : MonoBehaviour
    {
        [SerializeField] ChatLogView view;
        [SerializeField] QuestDefinition[] quests;

        void OnEnable()
        {
            GameEvents.QuestSlotSelected += HandleSelected;
        }

        void OnDisable()
        {
            GameEvents.QuestSlotSelected -= HandleSelected;
        }

        void HandleSelected(string questId)
        {
            if (view == null)
            {
                return;
            }

            var quest = FindQuest(questId);
            var title = quest != null ? quest.title : questId;
            var body = quest != null ? quest.previewText : string.Empty;
            view.Show(title, body);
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
