using Reise.Core;
using UnityEngine;

namespace Reise.Characters
{
    /// <summary>
    /// Owns the setup-time PointBuy session. The view never mutates the spend itself.
    /// </summary>
    public sealed class PointBuyController : MonoBehaviour
    {
        [SerializeField] PointBuyView view;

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

            GameEvents.RaisePointBuyConfirmed(buy.ToBlock());
            gameObject.SetActive(false);
        }
    }
}
