using UnityEngine;
using UnityEngine.UI;

namespace Reise.UI
{
    /// <summary>
    /// 開始頁面。蓋在 Canvas 最上層，按「開始遊戲」就把自己關掉，露出後面的遊戲。
    /// </summary>
    public sealed class TitleScreenView : MonoBehaviour
    {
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
            gameObject.SetActive(false);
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