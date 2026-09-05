using Reise.Core;
using UnityEngine;

namespace Reise.Data
{
    [CreateAssetMenu(fileName = "Quest_", menuName = "Reise/Quest Definition")]
    public class QuestDefinition : ScriptableObject
    {
        public string questId;
        public string laneId;
        public int slotIndex;
        public string title;
        [TextArea(3, 8)]
        public string narrationText;
        [TextArea(2, 6)]
        public string previewText;
        public bool isTrial;
        public string linkedCoinId;
        public StatType requiredStat;
        public int statThreshold;
        public int duration;
        public string dialogueGroupId;
    }
}
