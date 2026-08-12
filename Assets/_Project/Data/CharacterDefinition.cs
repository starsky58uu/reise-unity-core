using Reise.Core;
using UnityEngine;

namespace Reise.Data
{
    [CreateAssetMenu(fileName = "Character_", menuName = "Reise/Character Definition")]
    public class CharacterDefinition : ScriptableObject
    {
        public string characterId;
        public string displayName;
        public Color portraitColor = Color.white;
        public string themeSongId;
        public int initialAffinity;
        public AffinityLevel initialAffinityLevel;
        public string preferredLaneId;
    }
}
