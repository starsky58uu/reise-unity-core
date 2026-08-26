using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Reise.Narrative
{
    /// <summary>
    /// One line in the story log. Spawned; the narrator types into the body.
    /// </summary>
    public sealed class ScrollEntryView : MonoBehaviour
    {
        [SerializeField] TMP_Text titleLabel;
        [SerializeField] TMP_Text bodyLabel;

        public void BindTitle(string title)
        {
            if (titleLabel == null)
            {
                return;
            }

            titleLabel.text = title ?? string.Empty;
            titleLabel.gameObject.SetActive(!string.IsNullOrEmpty(title));
        }

        public void SetBody(string body)
        {
            if (bodyLabel != null)
            {
                bodyLabel.text = body ?? string.Empty;
            }
        }
    }
}
