using Reise.Core;
using UnityEngine;

namespace Reise.Data
{
    [CreateAssetMenu(fileName = "Character_", menuName = "Reise/Character Definition")]
    public class CharacterDefinition : ScriptableObject
    {
        public string characterId;
        public string displayName;
        public string race;
        public Color portraitColor = Color.white;
        public string themeSongId;
        public int initialAffinity;
        public AffinityLevel initialAffinityLevel;
        public string preferredLaneId;
        public bool availableAtStart;
        public int attack;
        public int stamina;
        public int agility;
        public int wisdom;
        public int intelligence;

        public StatBlock Stats => new StatBlock(attack, stamina, agility, wisdom, intelligence);
    }
}
