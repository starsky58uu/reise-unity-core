using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Reise.Narrative
{
    /// <summary>
    /// Persistent log beside the ebony box. Slot clicks show quest preview here.
    /// Quest narration after confirm uses ScrollNarrator.
    /// </summary>
    public sealed class ChatLogView : MonoBehaviour
    {
        [SerializeField] ScrollRect scrollRect;
        [SerializeField] RectTransform contentRoot;
        [SerializeField] ScrollEntryView entryPrefab;
        [SerializeField] TMP_Text emptyLabel;

        readonly List<ScrollEntryView> entries = new();

        public void Show(string title, string body)
        {
            ClearEntries();
            Append(title, body);
        }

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
            entry.SetBody(string.IsNullOrEmpty(body) ? "（此格沒有說明）" : body);
            SnapToBottom();
        }

        void ClearEntries()
        {
            foreach (var entry in entries)
            {
                if (entry != null)
                {
                    Destroy(entry.gameObject);
                }
            }

            entries.Clear();

            if (emptyLabel != null)
            {
                emptyLabel.gameObject.SetActive(true);
            }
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
