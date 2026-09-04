using Reise.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Reise.Characters
{
    /// <summary>
    /// Owns the setup-time PointBuy session. The view never mutates the spend itself.
    /// Confirm remembers the spend and opens companion pick when that panel is wired.
    /// </summary>
    public sealed class PointBuyController : MonoBehaviour
    {
        const string MainGameSceneName = "MainGame";

        [SerializeField] PointBuyView view;
        [SerializeField] GameObject companionPickPanel;

        readonly PointBuy buy = new PointBuy();

        void OnEnable()
        {
            if (view == null)
            {
                return;
            }

            view.PlusClicked += HandlePlus;
            view.MinusClicked += HandleMinus;
            view.ConfirmClicked += HandleConfirm;
            view.ResetClicked += HandleReset;
            view.Refresh(buy);
        }

        void OnDisable()
        {
            if (view == null)
            {
                return;
            }

            view.PlusClicked -= HandlePlus;
            view.MinusClicked -= HandleMinus;
            view.ConfirmClicked -= HandleConfirm;
            view.ResetClicked -= HandleReset;
        }

        void HandlePlus(StatType stat)
        {
            if (buy.TryIncrease(stat))
            {
                view.Refresh(buy);
            }
        }

        void HandleMinus(StatType stat)
        {
            if (buy.TryDecrease(stat))
            {
                view.Refresh(buy);
            }
        }

        void HandleReset()
        {
            buy.Reset();
            view.Refresh(buy);
        }

        void HandleConfirm()
        {
            if (!buy.CanConfirm)
            {
                return;
            }

            var block = buy.ToBlock();
            PlayerStatMemory.Remember(block);
            GameEvents.RaisePointBuyConfirmed(block);

            if (companionPickPanel != null)
            {
                companionPickPanel.SetActive(true);
                gameObject.SetActive(false);
                return;
            }

            SceneManager.LoadScene(MainGameSceneName);
        }
    }
}
