using Reise.Characters;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Reise.UI
{
    /// <summary>
    /// Start menu in the TitleScreen scene. New Game loads CharacterSetup (point buy, then companion pick).
    /// </summary>
    public sealed class TitleScreenView : MonoBehaviour
    {
        const string CharacterSetupSceneName = "CharacterSetup";

        [SerializeField] Button newGameButton;
        [SerializeField] Button continueButton;
        [SerializeField] Button quitButton;

        void Awake()
        {
            if (newGameButton != null)
            {
                newGameButton.onClick.AddListener(StartNewGame);
            }

            if (continueButton != null)
            {
                // demo 還沒有存檔，先鎖住
                continueButton.interactable = false;
            }

            if (quitButton != null)
            {
                quitButton.onClick.AddListener(QuitGame);
            }
        }

        void OnDestroy()
        {
            if (newGameButton != null)
            {
                newGameButton.onClick.RemoveListener(StartNewGame);
            }

            if (quitButton != null)
            {
                quitButton.onClick.RemoveListener(QuitGame);
            }
        }

        public void StartNewGame()
        {
            PlayerStatMemory.Clear();
            CompanionMemory.Clear();
            SceneManager.LoadScene(CharacterSetupSceneName);
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
