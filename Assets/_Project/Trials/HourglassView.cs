using Reise.Core;
using TMPro;
using UnityEngine;

namespace Reise.Trials
{
    /// <summary>
    /// Shows the turn number and the countdown to the next coin.
    /// Listens only; it never touches turn state.
    /// </summary>
    public sealed class HourglassView : MonoBehaviour
    {
        [SerializeField] TMP_Text turnLabel;
        [SerializeField] TMP_Text countdownLabel;

        void OnEnable()
        {
            GameEvents.TurnAdvanced += HandleTurnAdvanced;
            GameEvents.HourglassTicked += HandleHourglassTicked;
        }

        void OnDisable()
        {
            GameEvents.TurnAdvanced -= HandleTurnAdvanced;
            GameEvents.HourglassTicked -= HandleHourglassTicked;
        }

        void HandleTurnAdvanced(int turnNumber)
        {
            turnLabel.text = $"Turn {turnNumber}";
        }

        void HandleHourglassTicked(int turnsUntilCoin)
        {
            countdownLabel.text = $"Next coin in {turnsUntilCoin}";
        }
    }
}