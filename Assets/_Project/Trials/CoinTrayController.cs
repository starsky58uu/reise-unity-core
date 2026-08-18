using System.Collections.Generic;
using Reise.Core;
using Reise.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Reise.Trials
{
    /// <summary>
    /// Spawns a coin when one enters play and moves it to the gold tray when its trial is done.
    /// Listens only; the trays themselves live in the rules layer.
    /// </summary>
    public sealed class CoinTrayController : MonoBehaviour
    {
        [SerializeField] GameObject coinPrefab;
        [SerializeField] Transform silverTray;
        [SerializeField] Transform goldTray;
        [SerializeField] TMP_Text statusLabel;
        [SerializeField] CoinDefinition[] coins = new CoinDefinition[0];

        readonly Dictionary<string, GameObject> coinsInPlay = new Dictionary<string, GameObject>();
        readonly Dictionary<string, CoinDefinition> coinById = new Dictionary<string, CoinDefinition>();

        void Awake()
        {
            foreach (CoinDefinition coin in coins)
            {
                if (coin != null && !string.IsNullOrEmpty(coin.coinId))
                {
                    coinById[coin.coinId] = coin;
                }
            }
        }

        void OnEnable()
        {
            GameEvents.TrialCoinEnteredPlay += HandleCoinEnteredPlay;
            GameEvents.TrialCompleted += HandleTrialCompleted;
            GameEvents.TrialOverflowGameOver += HandleOverflow;
        }

        void OnDisable()
        {
            GameEvents.TrialCoinEnteredPlay -= HandleCoinEnteredPlay;
            GameEvents.TrialCompleted -= HandleTrialCompleted;
            GameEvents.TrialOverflowGameOver -= HandleOverflow;
        }

        void HandleCoinEnteredPlay(string coinId)
        {
            GameObject coin = Instantiate(coinPrefab, silverTray);
            coin.name = $"Coin_{coinId}";

            coinById.TryGetValue(coinId, out CoinDefinition definition);

            bool hasArtwork = definition != null && definition.icon != null;

            TMP_Text label = coin.GetComponentInChildren<TMP_Text>();

            if (label != null)
            {
                // Artwork carries its own identity, so the name would just cover it.
                label.gameObject.SetActive(!hasArtwork);
                label.text = definition != null ? definition.displayName : coinId;
            }

            Image face = coin.GetComponent<Image>();

            if (face != null && definition != null)
            {
                if (hasArtwork)
                {
                    face.sprite = definition.icon;
                    face.color = Color.white;
                    face.preserveAspect = true;
                }
                else
                {
                    face.color = definition.iconColor;
                }
            }

            coinsInPlay[coinId] = coin;
        }

        void HandleTrialCompleted(string coinId)
        {
            if (!coinsInPlay.TryGetValue(coinId, out GameObject coin))
            {
                return;
            }

            coin.transform.SetParent(goldTray, false);
            coinsInPlay.Remove(coinId);
        }

        void HandleOverflow()
        {
            // The ending banner announces the run is over; this line only reports the tray.
            statusLabel.text = "銀盤滿了";
        }
    }
}