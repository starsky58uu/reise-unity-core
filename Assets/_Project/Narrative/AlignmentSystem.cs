using System.Collections.Generic;
using Reise.Core;
using Reise.Data;
using UnityEngine;

namespace Reise.Narrative
{
    /// <summary>
    /// Moves the player across the star chart when a dialogue line is picked.
    /// Converts Unity's Vector2 into the engine-free AlignmentVector the rules use.
    /// </summary>
    public sealed class AlignmentSystem : MonoBehaviour
    {
        [SerializeField] StoneResultDefinition[] stoneResults = new StoneResultDefinition[0];

        readonly Dictionary<StoneResult, StoneResultDefinition> resultLookup =
            new Dictionary<StoneResult, StoneResultDefinition>();

        readonly AlignmentTrack track = new AlignmentTrack();

        public AlignmentTrack Track => track;

        void Awake()
        {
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

        void HandleChoicePicked(string questId, StoneResult result)
        {
            if (!resultLookup.TryGetValue(result, out StoneResultDefinition definition))
            {
                return;
            }

            Vector2 delta = definition.alignmentDelta;

            if (delta == Vector2.zero)
            {
                return;
            }

            AlignmentVector current = track.Apply(new AlignmentVector(delta.x, delta.y));
            GameEvents.RaiseAlignmentChanged(current.X, current.Y);
            Debug.Log($"[星盤] {delta.x:+#;-#;0}, {delta.y:+#;-#;0} → ({current.X}, {current.Y}) {current.Quadrant}");
        }
    }
}