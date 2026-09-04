using System;
using System.Collections.Generic;
using Reise.Data;
using UnityEngine;
using UnityEngine.UI;

namespace Reise.Characters
{
    public sealed class CompanionPickView : MonoBehaviour
    {
        [SerializeField] Transform cardRoot;
        [SerializeField] CompanionCardView cardPrefab;
        [SerializeField] Button confirmButton;

        readonly List<CompanionCardView> cards = new List<CompanionCardView>();

        public event Action<string> CardClicked;
        public event Action ConfirmClicked;

        public void Bind(CharacterDefinition[] companions)
        {
            ClearCards();

            if (cardPrefab == null || cardRoot == null || companions == null)
            {
                return;
            }

            foreach (var companion in companions)
            {
                if (companion == null)
                {
                    continue;
                }

                var card = Instantiate(cardPrefab, cardRoot);
                card.Bind(companion);
                card.SetSelected(false);
                card.Clicked += HandleCardClicked;
                cards.Add(card);
            }
        }

        public void Refresh(string selectedId, bool canConfirm)
        {
            foreach (var card in cards)
            {
                if (card == null)
                {
                    continue;
                }

                card.SetSelected(card.CharacterId == selectedId);
            }

            if (confirmButton != null)
            {
                confirmButton.interactable = canConfirm;
            }
        }

        void Awake()
        {
            if (confirmButton != null)
            {
                confirmButton.onClick.AddListener(HandleConfirm);
            }
        }

        void OnDestroy()
        {
            ClearCards();

            if (confirmButton != null)
            {
                confirmButton.onClick.RemoveListener(HandleConfirm);
            }
        }

        void ClearCards()
        {
            foreach (var card in cards)
            {
                if (card == null)
                {
                    continue;
                }

                card.Clicked -= HandleCardClicked;
                Destroy(card.gameObject);
            }

            cards.Clear();
        }

        void HandleCardClicked(string characterId) => CardClicked?.Invoke(characterId);

        void HandleConfirm() => ConfirmClicked?.Invoke();
    }
}
