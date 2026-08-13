using Reise.Core;
using UnityEngine;

namespace Reise.Data
{
    [CreateAssetMenu(fileName = "StoneResult_", menuName = "Reise/Stone Result Definition")]
    public class StoneResultDefinition : ScriptableObject
    {
        public StoneResult result;
        public string resultName;
        [TextArea(2, 4)]
        public string dialogueText;
        public string emotion;
        public Vector2 alignmentDelta;
        public string affinityCharacterId;
        public int affinityDelta;
    }
}
