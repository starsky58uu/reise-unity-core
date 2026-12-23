using Reise.Core;
using UnityEngine;

namespace Reise.Data
{
    [CreateAssetMenu(fileName = "StoneResult_", menuName = "Reise/Stone Result Definition")]
    public class StoneResultDefinition : ScriptableObject
    {
        public StoneResult result;
        public string resultName;
        [Tooltip("留空＝任何任務都能用（現有 10 份全域預設）。填了＝只有 dialogueGroupId 對得上的任務會用這份，蓋過全域預設。")]
        public string dialogueGroupId;
        [TextArea(2, 4)]
        public string dialogueText;
        public string emotion;
        public Vector2 alignmentDelta;
        public string affinityCharacterId;
        public int affinityDelta;
    }
}
