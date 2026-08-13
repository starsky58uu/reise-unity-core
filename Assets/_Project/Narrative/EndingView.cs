using Reise.Core;
using TMPro;
using UnityEngine;

namespace Reise.Narrative
{
    /// <summary>
    /// Drops a banner over the table when the run ends. Listens only; it decides nothing.
    /// </summary>
    public sealed class EndingView : MonoBehaviour
    {
        [SerializeField] GameObject panelRoot;
        [SerializeField] TMP_Text label;

        void Awake()
        {
            if (panelRoot != null)
            {
                panelRoot.SetActive(false);
            }
        }

        void OnEnable()
        {
            GameEvents.EndingTriggered += HandleEndingTriggered;
        }

        void OnDisable()
        {
            GameEvents.EndingTriggered -= HandleEndingTriggered;
        }

        void HandleEndingTriggered(string endingId)
        {
            if (label != null)
            {
                label.text = TextFor(endingId);
            }

            if (panelRoot != null)
            {
                panelRoot.SetActive(true);
            }
        }

        /// <summary>Placeholder copy. Move it into Ending_&lt;id&gt;.asset once the designer owns the text.</summary>
        static string TextFor(string endingId)
        {
            switch (endingId)
            {
                case EndingRules.Coronation:
                    return "加　冕\n\n你通過了試煉。\n寶劍與王位歸你。";

                case EndingRules.Collapse:
                    return "崩　潰\n\n銀盤滿了。\n未竟的試煉將你壓垮。";

                default:
                    return endingId;
            }
        }
    }
}
