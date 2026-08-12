using Reise.Data;
using UnityEngine;
using UnityEngine.UI;

namespace Reise.Board
{
    public class LaneTrackView : MonoBehaviour
    {
        [SerializeField] Text laneTitle;
        [SerializeField] Image laneBackground;
        [SerializeField] Transform slotRoot;
        [SerializeField] QuestSlotView slotPrefab;

        readonly System.Collections.Generic.List<QuestSlotView> slots = new();

        public void Bind(LaneDefinition lane, System.Action<QuestSlotView> onSlotSelected)
        {
            if (lane == null)
            {
                return;
            }

            if (laneTitle != null)
            {
                laneTitle.text = lane.displayName;
            }

            if (laneBackground != null)
            {
                laneBackground.color = lane.themeColor;
            }

            ClearSlots();

            if (lane.quests == null || slotPrefab == null || slotRoot == null)
            {
                return;
            }

            foreach (var quest in lane.quests)
            {
                if (quest == null)
                {
                    continue;
                }

                var slot = Instantiate(slotPrefab, slotRoot);
                slot.Bind(quest, onSlotSelected);
                slots.Add(slot);
            }
        }

        public void SetSelectedQuest(string questId)
        {
            foreach (var slot in slots)
            {
                slot.SetSelected(slot.QuestId == questId);
            }
        }

        public bool TryGetSlot(string questId, out QuestSlotView slotView)
        {
            foreach (var slot in slots)
            {
                if (slot.QuestId == questId)
                {
                    slotView = slot;
                    return true;
                }
            }

            slotView = null;
            return false;
        }

        void ClearSlots()
        {
            foreach (var slot in slots)
            {
                if (slot != null)
                {
                    Destroy(slot.gameObject);
                }
            }

            slots.Clear();
        }
    }
}
