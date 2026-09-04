using Reise.Core;
using Reise.Data;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Reise.Characters
{
    /// <summary>
    /// Owns the setup-time companion pick. The view never mutates the selection itself.
    /// Confirm remembers the pick and loads MainGame.
    /// </summary>
    public sealed class CompanionPickController : MonoBehaviour
    {
        const string MainGameSceneName = "MainGame";

        [SerializeField] CompanionPickView view;
        [SerializeField] CharacterDefinition[] startingCompanions;

        readonly CompanionPick pick = new CompanionPick();

        void OnEnable()
        {
            if (view == null)
            {
                return;
            }

            view.CardClicked += HandleCard;
            view.ConfirmClicked += HandleConfirm;
            view.Bind(startingCompanions);
            view.Refresh(pick.SelectedId, pick.CanConfirm);
        }

        void OnDisable()
        {
            if (view == null)
            {
                return;
            }

            view.CardClicked -= HandleCard;
            view.ConfirmClicked -= HandleConfirm;
        }

        void HandleCard(string characterId)
        {
            if (pick.TrySelect(characterId))
            {
                view.Refresh(pick.SelectedId, pick.CanConfirm);
            }
        }

        void HandleConfirm()
        {
            if (!pick.CanConfirm)
            {
                return;
            }

            CompanionMemory.Remember(pick.SelectedId);
            GameEvents.RaiseCompanionPicked(pick.SelectedId);
            SceneManager.LoadScene(MainGameSceneName);
        }
    }
}
