using System.Collections;
using UnityEngine;

namespace Reise.Characters
{
    public class PlayerPieceView : MonoBehaviour
    {
        [SerializeField] RectTransform rectTransform;
        [SerializeField] CanvasGroup canvasGroup;
        [SerializeField] float moveDuration = 0.35f;

        Vector2 homeAnchoredPosition;

        void Awake()
        {
            if (rectTransform == null)
            {
                rectTransform = transform as RectTransform;
            }

            if (canvasGroup == null)
            {
                canvasGroup = GetComponent<CanvasGroup>();
            }

            if (rectTransform != null)
            {
                homeAnchoredPosition = rectTransform.anchoredPosition;
            }
        }

        public IEnumerator PlayMoveTo(RectTransform target)
        {
            if (rectTransform == null || target == null)
            {
                yield break;
            }

            var start = rectTransform.anchoredPosition;
            var end = target.anchoredPosition;

            yield return Fade(1f, 0.35f);
            yield return Move(start, end, moveDuration);
            yield return new WaitForSeconds(0.15f);
            yield return Move(end, homeAnchoredPosition, moveDuration);
            yield return Fade(0.35f, 1f);
        }

        IEnumerator Move(Vector2 from, Vector2 to, float duration)
        {
            var elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                var t = Mathf.Clamp01(elapsed / duration);
                rectTransform.anchoredPosition = Vector2.Lerp(from, to, t);
                yield return null;
            }

            rectTransform.anchoredPosition = to;
        }

        IEnumerator Fade(float from, float to)
        {
            if (canvasGroup == null)
            {
                yield break;
            }

            var elapsed = 0f;
            const float duration = 0.15f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                var t = Mathf.Clamp01(elapsed / duration);
                canvasGroup.alpha = Mathf.Lerp(from, to, t);
                yield return null;
            }

            canvasGroup.alpha = to;
        }
    }
}
