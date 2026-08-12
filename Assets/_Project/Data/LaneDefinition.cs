using UnityEngine;

namespace Reise.Data
{
    [CreateAssetMenu(fileName = "Lane_", menuName = "Reise/Lane Definition")]
    public class LaneDefinition : ScriptableObject
    {
        public string laneId;
        public string displayName;
        public Color themeColor = Color.gray;
        public string guildAnalog;
        public int slotCount = 2;
        public string relatedCharacterId;
        public QuestDefinition[] quests;
    }
}
