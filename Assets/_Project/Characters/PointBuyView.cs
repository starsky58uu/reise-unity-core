using System;
using System.Collections.Generic;
using Reise.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Reise.Characters
{
    public sealed class PointBuyView : MonoBehaviour
    {
        static readonly (StatType stat, string label)[] Stats =
        {
            (StatType.Attack, "攻擊"),
            (StatType.Stamina, "體力"),
            (StatType.Agility, "敏捷"),
            (StatType.Wisdom, "智慧"),
            (StatType.Intelligence, "智力"),
        };

        [SerializeField] Transform rowRoot;
        [SerializeField] StatRowView rowPrefab;
        [SerializeField] TMP_Text remainingLabel;
        [SerializeField] Button confirmButton;
        [SerializeField] Button resetButton;

        readonly List<StatRowView> rows = new List<StatRowView>();

        public event Action<StatType> PlusClicked;
        public event Action<StatType> MinusClicked;
        public event Action ConfirmClicked;
        public event Action ResetClicked;

        void Awake()
        {
            if (rowPrefab != null && rowRoot != null)
            {
                foreach (var entry in Stats)
                {
                    var row = Instantiate(rowPrefab, rowRoot);
                    row.Bind(entry.stat, entry.label);
                    row.PlusClicked += HandleRowPlus;
                    row.MinusClicked += HandleRowMinus;
                    rows.Add(row);
                }
            }

            if (confirmButton != null)
            {
                confirmButton.onClick.AddListener(HandleConfirm);
            }

            if (resetButton != null)
            {
                resetButton.onClick.AddListener(HandleReset);
            }
        }

        void OnDestroy()
        {
            foreach (var row in rows)
            {
                if (row == null)
                {
                    continue;
                }

                row.PlusClicked -= HandleRowPlus;
                row.MinusClicked -= HandleRowMinus;
            }

            if (confirmButton != null)
            {
                confirmButton.onClick.RemoveListener(HandleConfirm);
            }

            if (resetButton != null)
            {
                resetButton.onClick.RemoveListener(HandleReset);
            }
        }

        public void Refresh(PointBuy buy)
        {
            if (buy == null)
            {
                return;
            }

            if (remainingLabel != null)
            {
                remainingLabel.text = $"剩餘 {buy.Remaining} 點";
            }

            var canIncrease = buy.Remaining > 0;
            foreach (var row in rows)
            {
                var value = buy.Get(row.Stat);
                row.SetValue(value, value > PointBuy.MinPerStat, canIncrease);
            }

            if (confirmButton != null)
            {
                confirmButton.interactable = buy.CanConfirm;
            }
        }

        void HandleRowPlus(StatType stat) => PlusClicked?.Invoke(stat);

        void HandleRowMinus(StatType stat) => MinusClicked?.Invoke(stat);

        void HandleConfirm() => ConfirmClicked?.Invoke();

        void HandleReset() => ResetClicked?.Invoke();
    }
}
