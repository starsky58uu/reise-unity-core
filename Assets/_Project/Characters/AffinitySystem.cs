using System.Collections.Generic;
using Reise.Core;
using Reise.Data;
using UnityEngine;

namespace Reise.Characters
{
    /// <summary>
    /// Applies a picked dialogue line to whoever owns the lane that quest sits on.
    /// Rules live in Rules/; this class only wires them to the event bus.
    /// </summary>
    public sealed class AffinitySystem : MonoBehaviour
    {
        [SerializeField] CharacterDefinition[] characters = new CharacterDefinition[0];
        [SerializeField] QuestDefinition[] quests = new QuestDefinition[0];
        [SerializeField] StoneResultDefinition[] stoneResults = new StoneResultDefinition[0];

        readonly Dictionary<string, AffinityTrack> tracks = new Dictionary<string, AffinityTrack>();
        readonly Dictionary<string, string> laneByQuestId = new Dictionary<string, string>();
        readonly Dictionary<StoneResult, StoneResultDefinition> resultLookup =
            new Dictionary<StoneResult, StoneResultDefinition>();

        void Awake()
        {
            AffinityLadder ladder = AffinityLadder.Default();

            foreach (CharacterDefinition character in characters)
            {
                if (character != null && !string.IsNullOrEmpty(character.characterId))
                {
                    tracks[character.characterId] =
                        new AffinityTrack(character.characterId, character.initialAffinity, ladder);
                }
            }

            foreach (QuestDefinition quest in quests)
            {
                if (quest != null && !string.IsNullOrEmpty(quest.questId))
                {
                    laneByQuestId[quest.questId] = quest.laneId;
                }
            }

            foreach (StoneResultDefinition definition in stoneResults)
            {
                if (definition != null)
                {
                    resultLookup[definition.result] = definition;
                }
            }
        }

        void OnEnable()
        {
            GameEvents.DialogueChoicePicked += HandleChoicePicked;
        }

        void OnDisable()
        {
            GameEvents.DialogueChoicePicked -= HandleChoicePicked;
        }

        public AffinityTrack TrackFor(string characterId)
        {
            return tracks.TryGetValue(characterId, out AffinityTrack track) ? track : null;
        }

        void HandleChoicePicked(string questId, StoneResult result)
        {
            if (!resultLookup.TryGetValue(result, out StoneResultDefinition definition))
            {
                return;
            }

            if (definition.affinityDelta == 0)
            {
                return;
            }

            string characterId = ResolveTarget(questId, definition);

            if (string.IsNullOrEmpty(characterId) || !tracks.TryGetValue(characterId, out AffinityTrack track))
            {
                return;
            }

            int value = track.Add(definition.affinityDelta);
            GameEvents.RaiseAffinityChanged(characterId, value, track.Level);
            Debug.Log($"[好感] {characterId} {definition.affinityDelta:+#;-#;0} → {value}（{track.Level}）");
        }

        /// <summary>An explicit target wins; otherwise the lane the quest belongs to.</summary>
        string ResolveTarget(string questId, StoneResultDefinition definition)
        {
            if (!string.IsNullOrEmpty(definition.affinityCharacterId))
            {
                return definition.affinityCharacterId;
            }

            return laneByQuestId.TryGetValue(questId, out string laneId) ? laneId : null;
        }
    }
}