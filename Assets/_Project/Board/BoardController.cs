using System.Collections;
using Reise.Characters;
using Reise.Core;
using Reise.Data;
using UnityEngine;
using UnityEngine.UI;

namespace Reise.Board
{
    public class BoardController : MonoBehaviour
    {
        [SerializeField] LaneDefinition[] lanes;
        [SerializeField] LaneTrackView laneTrackPrefab;
        [SerializeField] Transform laneRoot;
        [SerializeField] Button confirmButton;
        [SerializeField] PlayerPieceView playerPiece;

        readonly System.Collections.Generic.List<LaneTrackView> laneTracks = new();
        QuestSlotView selectedSlot;
        bool isBusy;
        string waitingQuestId;
        bool waitScrollDone;
        bool waitChoiceDone;

        void Awake()
        {
            if (confirmButton != null)
            {
                confirmButton.onClick.AddListener(HandleConfirmClicked);
                confirmButton.interactable = false;
            }
        }

        void Start()
        {
            BuildLanes();
        }

        void OnEnable()
        {
            GameEvents.ScrollNarrationFinished += HandleScrollFinished;
            GameEvents.DialogueChoicePicked += HandleChoicePicked;
        }

        void OnDisable()
        {
            GameEvents.ScrollNarrationFinished -= HandleScrollFinished;
            GameEvents.DialogueChoicePicked -= HandleChoicePicked;
        }

        void OnDestroy()
        {
            if (confirmButton != null)
            {
                confirmButton.onClick.RemoveListener(HandleConfirmClicked);
            }
        }

        void BuildLanes()
        {
            if (lanes == null || laneTrackPrefab == null || laneRoot == null)
            {
                Debug.LogWarning("[BoardController] Missing lane setup references.");
                return;
            }

            foreach (var lane in lanes)
            {
                if (lane == null)
                {
                    continue;
                }

                var track = Instantiate(laneTrackPrefab, laneRoot);
                track.Bind(lane, HandleSlotSelected);
                laneTracks.Add(track);
            }
        }

        void HandleSlotSelected(QuestSlotView slot)
        {
            if (isBusy || slot == null)
            {
                return;
            }

            selectedSlot = slot;

            foreach (var track in laneTracks)
            {
                track.SetSelectedQuest(slot.QuestId);
            }

            if (confirmButton != null)
            {
                confirmButton.interactable = true;
            }
        }

        void HandleConfirmClicked()
        {
            if (isBusy || selectedSlot == null)
            {
                return;
            }

            StartCoroutine(ConfirmRoutine(selectedSlot));
        }

        IEnumerator ConfirmRoutine(QuestSlotView slot)
        {
            isBusy = true;

            if (confirmButton != null)
            {
                confirmButton.interactable = false;
            }

            var questId = slot.QuestId;
            GameEvents.RaiseQuestConfirmed(questId);
            GameEvents.RaisePieceMoveStarted(questId);

            RectTransform target = slot.GetComponent<RectTransform>();

            if (playerPiece != null && target != null)
            {
                yield return playerPiece.PlayMoveTo(target);
            }
            else
            {
                yield return new WaitForSeconds(0.25f);
            }

            GameEvents.RaisePieceMoveFinished(questId);

            waitingQuestId = questId;
            waitScrollDone = false;
            waitChoiceDone = false;
            GameEvents.RaiseScrollNarrationStarted(questId);
            yield return new WaitUntil(() => waitScrollDone);

            var needsCheck = slot.Quest != null && slot.Quest.statThreshold > 0;
            if (needsCheck)
            {
                yield return new WaitUntil(() => waitChoiceDone);
            }

            waitingQuestId = null;
            selectedSlot = null;
            foreach (var track in laneTracks)
            {
                track.SetSelectedQuest(string.Empty);
            }

            isBusy = false;
        }

        void HandleScrollFinished(string questId)
        {
            if (questId == waitingQuestId)
            {
                waitScrollDone = true;
            }
        }

        void HandleChoicePicked(string questId, StoneResult result)
        {
            if (questId == waitingQuestId)
            {
                waitChoiceDone = true;
            }
        }
    }
}
