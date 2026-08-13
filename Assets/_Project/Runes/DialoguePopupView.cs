using System.Collections.Generic;
using Reise.Core;
using Reise.Data;
using UnityEngine;
using UnityEngine.UI;

namespace Reise.Runes
{
    public class DialoguePopupView : MonoBehaviour
    {
        [SerializeField] GameObject panelRoot;
        [SerializeField] Image backdrop;
        [SerializeField] Text titleLabel;
        [SerializeField] Transform choiceRoot;
        [SerializeField] ChoiceButtonView choiceButtonPrefab;

        readonly List<ChoiceButtonView> spawned = new();
        System.Action<StoneResult> onChoicePicked;

        public bool IsVisible => panelRoot != null && panelRoot.activeSelf;

        public void Hide()
        {
            ClearChoices();
            if (panelRoot != null)
            {
                panelRoot.SetActive(false);
            }

            SetBackdropVisible(false);
        }

        /// <summary>Opens the popup with no choices yet, while the stones are still being thrown.</summary>
        public void ShowThrowing(string questId, StatType stat, int throwCount)
        {
            ClearChoices();
            SetBackdropVisible(true);

            if (panelRoot != null)
            {
                panelRoot.SetActive(true);
            }

            if (titleLabel != null)
            {
                titleLabel.text = $"{questId}\n{stat} × {throwCount} throws — throwing...";
            }
        }

        /// <summary>Reports one throw while the sequence plays.</summary>
        public void SetThrowProgress(string questId, StatType stat, int throwIndex, int throwCount, StoneResult result, bool isNew)
        {
            if (titleLabel == null)
            {
                return;
            }

            string outcome = isNew ? $"{result} unlocked" : $"{result} — already have it";
            titleLabel.text = $"{questId}\n{stat} × {throwCount} throws — throw {throwIndex}: {outcome}";
        }

        public void Show(
            string questId,
            StatType stat,
            int throwCount,
            IReadOnlyList<StoneResult> results,
            IReadOnlyDictionary<StoneResult, StoneResultDefinition> definitions,
            System.Action<StoneResult> onPicked)
        {
            onChoicePicked = onPicked;
            ClearChoices();

            SetBackdropVisible(true);

            if (panelRoot != null)
            {
                panelRoot.SetActive(true);
            }

            if (titleLabel != null)
            {
                titleLabel.text = $"{questId}\n{stat} × {throwCount} throws → {results.Count} choices";
            }

            if (choiceButtonPrefab == null || choiceRoot == null)
            {
                Debug.LogWarning("[DialoguePopupView] Missing choice prefab or root.");
                return;
            }

            foreach (var result in results)
            {
                definitions.TryGetValue(result, out var definition);
                if (definition == null)
                {
                    definition = ScriptableObject.CreateInstance<StoneResultDefinition>();
                    definition.result = result;
                    definition.resultName = result.ToString();
                    definition.dialogueText = $"[{result}] (missing asset)";
                }

                var button = Instantiate(choiceButtonPrefab, choiceRoot);
                button.gameObject.SetActive(true);
                button.Bind(definition, HandlePicked);
                spawned.Add(button);
            }
        }

        void HandlePicked(StoneResult result)
        {
            var callback = onChoicePicked;
            Hide();
            callback?.Invoke(result);
        }

        void ClearChoices()
        {
            foreach (var button in spawned)
            {
                if (button != null)
                {
                    Destroy(button.gameObject);
                }
            }

            spawned.Clear();
        }

        void SetBackdropVisible(bool visible)
        {
            if (backdrop == null)
            {
                return;
            }

            backdrop.enabled = visible;
            backdrop.raycastTarget = visible;
        }
    }
}
