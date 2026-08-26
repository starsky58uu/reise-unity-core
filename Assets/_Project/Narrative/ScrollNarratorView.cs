using System.Collections;
using Reise.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Reise.Narrative
{
    /// <summary>
    /// Overlay typewriter for the quest beat. Click mid-typewriter shows the full
    /// text. Click when done dismisses and continues the turn.
    /// </summary>
    public sealed class ScrollNarratorView : MonoBehaviour
    {
        [SerializeField] GameObject panelRoot;
        [SerializeField] Image backdrop;
        [SerializeField] CanvasGroup canvasGroup;
        [SerializeField] TMP_Text bodyLabel;
        [SerializeField] TMP_Text hintLabel;
        [SerializeField] Button advanceButton;
        [SerializeField] float secondsPerCharacter = 0.04f;

        string fullText = string.Empty;
        bool typing;
        bool open;
        System.Action onDismissed;
        Coroutine typeRoutine;

        public bool IsOpen => open;

        void Awake()
        {
            if (advanceButton != null)
            {
                advanceButton.onClick.AddListener(HandleAdvance);
            }

            Hide();
        }

        void OnDestroy()
        {
            if (advanceButton != null)
            {
                advanceButton.onClick.RemoveListener(HandleAdvance);
            }
        }

        void OnEnable()
        {
            GameEvents.EndingTriggered += HandleEndingTriggered;
        }

        void OnDisable()
        {
            GameEvents.EndingTriggered -= HandleEndingTriggered;
        }

        void HandleEndingTriggered(string endingId)
        {
            Hide();
        }

        public void Play(string body, System.Action dismissed)
        {
            StopTyping();
            onDismissed = dismissed;
            fullText = string.IsNullOrEmpty(body) ? "（此格沒有旁白）" : body;
            open = true;
            typing = true;

            SetVisible(true);

            if (hintLabel != null)
            {
                hintLabel.text = string.Empty;
            }

            if (bodyLabel != null)
            {
                bodyLabel.text = string.Empty;
            }

            typeRoutine = StartCoroutine(TypeRoutine());
        }

        public void Hide()
        {
            StopTyping();
            open = false;
            typing = false;
            onDismissed = null;
            SetVisible(false);
        }

        IEnumerator TypeRoutine()
        {
            for (var i = 0; i <= fullText.Length; i++)
            {
                if (bodyLabel != null)
                {
                    bodyLabel.text = fullText.Substring(0, i);
                }

                if (i < fullText.Length && secondsPerCharacter > 0f)
                {
                    yield return new WaitForSeconds(secondsPerCharacter);
                }
            }

            FinishTyping();
        }

        void HandleAdvance()
        {
            if (!open)
            {
                return;
            }

            if (typing)
            {
                SkipTyping();
                return;
            }

            var callback = onDismissed;
            Hide();
            callback?.Invoke();
        }

        void SkipTyping()
        {
            StopTyping();
            if (bodyLabel != null)
            {
                bodyLabel.text = fullText;
            }

            FinishTyping();
        }

        void FinishTyping()
        {
            typing = false;
            typeRoutine = null;
            if (hintLabel != null)
            {
                hintLabel.text = "點一下繼續";
            }
        }

        void StopTyping()
        {
            if (typeRoutine == null)
            {
                return;
            }

            StopCoroutine(typeRoutine);
            typeRoutine = null;
        }

        void SetVisible(bool visible)
        {
            if (panelRoot != null)
            {
                panelRoot.SetActive(visible);
            }

            if (backdrop != null)
            {
                backdrop.enabled = visible;
                backdrop.raycastTarget = visible;
            }

            if (advanceButton != null)
            {
                advanceButton.interactable = visible;
            }

            if (canvasGroup != null)
            {
                canvasGroup.alpha = visible ? 1f : 0f;
                canvasGroup.blocksRaycasts = visible;
                canvasGroup.interactable = visible;
            }
        }
    }
}
