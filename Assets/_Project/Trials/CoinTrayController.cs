using System.Collections.Generic;
using Reise.Core;
using TMPro;
using UnityEngine;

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

        readonly Dictionary<string, GameObject> coinsInPlay = new Dictionary<string, GameObject>();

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

            TMP_Text label = coin.GetComponentInChildren<TMP_Text>();

            if (label != null)
            {
                label.text = coinId;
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
            statusLabel.text = "GAME OVER";
        }
    }
}