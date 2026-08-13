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

        void OnEnable()
        {
            GameEvents.EndingTriggered += HandleEndingTriggered;
        }

        void OnDisable()
        {
            GameEvents.EndingTriggered -= HandleEndingTriggered;
        }

        /// <summary>The run is over, so nothing here is worth answering any more.</summary>
        void HandleEndingTriggered(string endingId)
        {
            Hide();
        }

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
                titleLabel.text = $"{questId}\n{stat} × {throwCount} 擲　投擲中…";
            }
        }

        /// <summary>Reports one throw while the sequence plays.</summary>
        public void SetThrowProgress(string questId, StatType stat, int throwIndex, int throwCount, StoneResult result, bool isNew)
        {
            if (titleLabel == null)
            {
                return;
            }

            string outcome = isNew ? $"{result} 解鎖" : $"{result}　已經有了";
            titleLabel.text = $"{questId}\n{stat} × {throwCount} 擲　第 {throwIndex} 擲：{outcome}";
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
                titleLabel.text = $"{questId}\n{stat} × {throwCount} 擲 → {results.Count} 個選項";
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
