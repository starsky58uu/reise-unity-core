using System;
using Reise.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Reise.Characters
{
    public sealed class CompanionCardView : MonoBehaviour
    {
        static readonly Color IdleColor = new Color(0.18f, 0.14f, 0.10f, 0.97f);
        static readonly Color SelectedColor = new Color(0.42f, 0.32f, 0.16f, 0.97f);

        [SerializeField] TMP_Text nameLabel;
        [SerializeField] TMP_Text raceLabel;
        [SerializeField] TMP_Text statsLabel;
        [SerializeField] Button button;
        [SerializeField] Image background;

        public string CharacterId { get; private set; }

        public event Action<string> Clicked;

        public void Bind(CharacterDefinition definition)
        {
            if (definition == null)
            {
                return;
            }

            CharacterId = definition.characterId;

            if (nameLabel != null)
            {
                nameLabel.text = definition.displayName;
            }

            if (raceLabel != null)
            {
                raceLabel.text = definition.race;
            }

            if (statsLabel != null)
            {
                statsLabel.text =
                    $"攻擊 {definition.attack}\n體力 {definition.stamina}\n敏捷 {definition.agility}\n智慧 {definition.wisdom}\n智力 {definition.intelligence}";
            }
        }

        public void SetSelected(bool selected)
        {
            if (background != null)
            {
                background.color = selected ? SelectedColor : IdleColor;
            }
        }

        void Awake()
        {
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
            if (!string.IsNullOrEmpty(CharacterId))
            {
                Clicked?.Invoke(CharacterId);
            }
        }
    }
}
