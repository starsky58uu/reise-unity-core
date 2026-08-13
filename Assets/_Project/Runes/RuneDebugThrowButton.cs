using Reise.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Reise.Runes
{
    /// <summary>Scene-only helper for RuneTest. Not used in MainGame.</summary>
    public class RuneDebugThrowButton : MonoBehaviour
    {
        [SerializeField] RuneThrowController controller;
        [SerializeField] string questId = "debug_quest";
        [SerializeField] StatType stat = StatType.Attack;
        [SerializeField] int throwCount = 5;
        [SerializeField] Button button;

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

        void HandleClick()
        {
            if (controller == null)
            {
                controller = FindFirstObjectByType<RuneThrowController>();
            }

            controller?.DebugThrow(questId, stat, throwCount);
        }
    }
}
