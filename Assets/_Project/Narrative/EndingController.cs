using System.Collections.Generic;
using Reise.Core;
using UnityEngine;

namespace Reise.Narrative
{
    /// <summary>
    /// Watches the shared events, keeps just enough state to ask EndingRules, and fires once.
    /// </summary>
    public sealed class EndingController : MonoBehaviour
    {
        [SerializeField] string crowningCoinId = "crown";

        readonly HashSet<string> completedCoins = new HashSet<string>();

        EndingRules rules;
        AlignmentVector alignment = AlignmentVector.Origin;
        bool silverOverflowed;
        bool endingFired;

        void Awake()
        {
            rules = new EndingRules(crowningCoinId);
        }

        void OnEnable()
        {
            GameEvents.TrialCompleted += HandleTrialCompleted;
            GameEvents.TrialOverflowGameOver += HandleOverflow;
            GameEvents.AlignmentChanged += HandleAlignmentChanged;
        }

        void OnDisable()
        {
            GameEvents.TrialCompleted -= HandleTrialCompleted;
            GameEvents.TrialOverflowGameOver -= HandleOverflow;
            GameEvents.AlignmentChanged -= HandleAlignmentChanged;
        }

        void HandleTrialCompleted(string coinId)
        {
            completedCoins.Add(coinId);
            Check();
        }

        void HandleOverflow()
        {
            silverOverflowed = true;
            Check();
        }

        void HandleAlignmentChanged(float x, float y)
        {
            alignment = new AlignmentVector(x, y);
            Check();
        }

        void Check()
        {
            if (endingFired)
            {
                return;
            }

            string endingId = rules.Evaluate(completedCoins, alignment, silverOverflowed);

            if (string.IsNullOrEmpty(endingId))
            {
                return;
            }

            endingFired = true;
            GameEvents.RaiseEndingTriggered(endingId);
            Debug.Log($"[結局] {endingId}");
        }
    }
}