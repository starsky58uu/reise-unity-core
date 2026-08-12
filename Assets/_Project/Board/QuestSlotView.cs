using Reise.Core;
using Reise.Data;
using UnityEngine;
using UnityEngine.UI;

namespace Reise.Board
{
    public class QuestSlotView : MonoBehaviour
    {
        [SerializeField] Button button;
        [SerializeField] Image background;
        [SerializeField] Text label;

        QuestDefinition quest;
        System.Action<QuestSlotView> onSelected;

        public QuestDefinition Quest => quest;
        public string QuestId => quest != null ? quest.questId : string.Empty;

        public void Bind(QuestDefinition definition, System.Action<QuestSlotView> selectedCallback)
        {
            quest = definition;
            onSelected = selectedCallback;
            Refresh();
        }

        void Awake()
        {
            if (button == null)
            {
                button = GetComponent<Button>();
            }

            if (button != null)
            {
                button.onClick.AddListener(HandleClick);
            }
        }

        void OnDestroy()
        {
            if (button != null)
            {
                button.onClick.RemoveListener(HandleClick);
            }
        }

        public void SetSelected(bool selected)
        {
            if (background == null)
            {
                return;
            }

            var color = background.color;
            color.a = selected ? 1f : 0.65f;
            background.color = color;
        }

        void HandleClick()
        {
            if (quest == null)
            {
                return;
            }

            onSelected?.Invoke(this);
            GameEvents.RaiseQuestSlotSelected(quest.questId);
        }

        void Refresh()
        {
            if (quest == null)
            {
                return;
            }

            if (label != null)
            {
                if (quest.statThreshold > 0)
                {
                    label.text = $"{quest.title}\n{quest.requiredStat} {quest.statThreshold}";
                }
                else
                {
                    label.text = quest.title;
                }
            }
        }
    }
}
