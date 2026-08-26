using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Reise.Narrative
{
    /// <summary>
    /// Persistent log beside the ebony box. Empty in the demo; later messages
    /// (lane preview and so on) append here. Quest narration uses ScrollNarrator.
    /// </summary>
    public sealed class ChatLogView : MonoBehaviour
    {
        [SerializeField] ScrollRect scrollRect;
        [SerializeField] RectTransform contentRoot;
        [SerializeField] ScrollEntryView entryPrefab;
        [SerializeField] TMP_Text emptyLabel;

        readonly List<ScrollEntryView> entries = new();

        public void Append(string title, string body)
        {
            if (emptyLabel != null)
            {
                emptyLabel.gameObject.SetActive(false);
            }

            var entry = SpawnEntry();
            if (entry == null)
            {
                return;
            }

            entry.BindTitle(title);
            entry.SetBody(string.IsNullOrEmpty(body) ? "（此格沒有旁白）" : body);
            SnapToBottom();
        }

        ScrollEntryView SpawnEntry()
        {
            if (entryPrefab == null || contentRoot == null)
            {
                Debug.LogWarning("[ChatLogView] Missing entry prefab or content root.");
                return null;
            }

            var entry = Instantiate(entryPrefab, contentRoot);
            entry.gameObject.SetActive(true);
            entries.Add(entry);
            return entry;
        }

        void SnapToBottom()
        {
            if (contentRoot != null)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(contentRoot);
            }

            Canvas.ForceUpdateCanvases();
            if (scrollRect != null)
            {
                scrollRect.verticalNormalizedPosition = 0f;
            }
        }
    }
}
