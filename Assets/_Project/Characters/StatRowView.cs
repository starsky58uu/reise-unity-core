using System;
using Reise.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Reise.Characters
{
    public sealed class StatRowView : MonoBehaviour
    {
        [SerializeField] TMP_Text nameLabel;
        [SerializeField] TMP_Text valueLabel;
        [SerializeField] Button minusButton;
        [SerializeField] Button plusButton;

        public StatType Stat { get; private set; }

        public event Action<StatType> MinusClicked;
        public event Action<StatType> PlusClicked;

        public void Bind(StatType stat, string displayName)
        {
            Stat = stat;
            if (nameLabel != null)
            {
                nameLabel.text = displayName;
            }
        }

        void Awake()
        {
            if (minusButton != null)
            {
                minusButton.onClick.AddListener(HandleMinus);
            }

            if (plusButton != null)
            {
                plusButton.onClick.AddListener(HandlePlus);
            }
        }

        void OnDestroy()
        {
            if (minusButton != null)
            {
                minusButton.onClick.RemoveListener(HandleMinus);
            }

            if (plusButton != null)
            {
                plusButton.onClick.RemoveListener(HandlePlus);
            }
        }

        public void SetValue(int value, bool canDecrease, bool canIncrease)
        {
            if (valueLabel != null)
            {
                valueLabel.text = value.ToString();
            }

            if (minusButton != null)
            {
                minusButton.interactable = canDecrease;
            }

            if (plusButton != null)
            {
                plusButton.interactable = canIncrease;
            }
        }

        void HandleMinus() => MinusClicked?.Invoke(Stat);

        void HandlePlus() => PlusClicked?.Invoke(Stat);
    }
}
