using Reise.Core;
using Reise.Data;
using UnityEngine;
using UnityEngine.UI;

namespace Reise.Runes
{
    public class ChoiceButtonView : MonoBehaviour
    {
        [SerializeField] Button button;
        [SerializeField] Text label;

        StoneResult result;
        System.Action<StoneResult> onPicked;

        public void Bind(StoneResultDefinition definition, System.Action<StoneResult> picked)
        {
            result = definition != null ? definition.result : default;
            onPicked = picked;

            if (label != null && definition != null)
            {
                label.text = string.IsNullOrEmpty(definition.dialogueText)
                    ? definition.resultName
                    : definition.dialogueText;
            }
        }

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
            onPicked?.Invoke(result);
        }
    }
}
