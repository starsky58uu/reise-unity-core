using System.IO;
using Reise.Board;
using Reise.Characters;
using Reise.Data;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

namespace Reise.Editor
{
    public static class ReiseBoardPrefabBuilder
    {
        const string BoardPrefabDir = "Assets/_Project/Board/Prefabs";
        const string CharacterPrefabDir = "Assets/_Project/Characters/Prefabs";

        [MenuItem("Reise/Board/Setup All (Data + Prefabs + BoardTest)")]
        public static void SetupAll()
        {
            ReiseDemoDataCreator.CreateDemoData();
            BuildPrefabs();
            ReiseBoardTestSceneSetup.SetupBoardTestScene();
        }

        [MenuItem("Reise/Board/Build Prefabs")]
        public static void BuildPrefabs()
        {
            EnsureFolder(BoardPrefabDir);
            EnsureFolder(CharacterPrefabDir);

            var questSlot = BuildQuestSlotPrefab();
            var laneTrack = BuildLaneTrackPrefab(questSlot);
            var playerPiece = BuildPlayerPiecePrefab();
            BuildBoardPanelPrefab(laneTrack, playerPiece);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Reise] Board prefabs built.");
        }

        static QuestSlotView BuildQuestSlotPrefab()
        {
            var root = CreateUiObject("QuestSlot", typeof(RectTransform), typeof(Image), typeof(Button), typeof(QuestSlotView));
            var rect = root.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(140f, 90f);

            var image = root.GetComponent<Image>();
            image.color = new Color(0.2f, 0.2f, 0.2f, 0.85f);

            var labelGo = CreateUiObject("Label", typeof(RectTransform), typeof(Text));
            labelGo.transform.SetParent(root.transform, false);
            Stretch(labelGo.GetComponent<RectTransform>(), 8f);
            var label = labelGo.GetComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontSize = 14;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = Color.white;
            label.text = "Quest";

            var view = root.GetComponent<QuestSlotView>();
            AssignPrivateField(view, "button", root.GetComponent<Button>());
            AssignPrivateField(view, "background", image);
            AssignPrivateField(view, "label", label);

            return SavePrefab<QuestSlotView>(root, $"{BoardPrefabDir}/QuestSlot.prefab");
        }

        static LaneTrackView BuildLaneTrackPrefab(QuestSlotView slotPrefab)
        {
            var root = CreateUiObject("LaneTrack", typeof(RectTransform), typeof(Image), typeof(LaneTrackView));
            var rect = root.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(180f, 320f);

            var bg = root.GetComponent<Image>();
            bg.color = new Color(0.15f, 0.15f, 0.15f, 0.5f);

            var titleGo = CreateUiObject("Title", typeof(RectTransform), typeof(Text));
            titleGo.transform.SetParent(root.transform, false);
            var titleRect = titleGo.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0f, 1f);
            titleRect.anchorMax = new Vector2(1f, 1f);
            titleRect.pivot = new Vector2(0.5f, 1f);
            titleRect.sizeDelta = new Vector2(0f, 36f);
            titleRect.anchoredPosition = Vector2.zero;
            var title = titleGo.GetComponent<Text>();
            title.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            title.fontSize = 18;
            title.alignment = TextAnchor.MiddleCenter;
            title.color = Color.white;
            title.text = "Lane";

            var slotRootGo = CreateUiObject("Slots", typeof(RectTransform), typeof(VerticalLayoutGroup));
            slotRootGo.transform.SetParent(root.transform, false);
            var slotRootRect = slotRootGo.GetComponent<RectTransform>();
            Stretch(slotRootRect, new Vector2(8f, 44f), new Vector2(-8f, -8f));
            var layout = slotRootGo.GetComponent<VerticalLayoutGroup>();
            layout.spacing = 8f;
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            var view = root.GetComponent<LaneTrackView>();
            AssignPrivateField(view, "laneTitle", title);
            AssignPrivateField(view, "laneBackground", bg);
            AssignPrivateField(view, "slotRoot", slotRootGo.transform);
            AssignPrivateField(view, "slotPrefab", slotPrefab);

            return SavePrefab<LaneTrackView>(root, $"{BoardPrefabDir}/LaneTrack.prefab");
        }

        static PlayerPieceView BuildPlayerPiecePrefab()
        {
            var root = CreateUiObject("PlayerPiece", typeof(RectTransform), typeof(Image), typeof(CanvasGroup), typeof(PlayerPieceView));
            var rect = root.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(48f, 48f);

            var image = root.GetComponent<Image>();
            image.color = new Color(0.95f, 0.85f, 0.2f, 1f);

            var view = root.GetComponent<PlayerPieceView>();
            AssignPrivateField(view, "rectTransform", rect);
            AssignPrivateField(view, "canvasGroup", root.GetComponent<CanvasGroup>());

            return SavePrefab<PlayerPieceView>(root, $"{CharacterPrefabDir}/PlayerPiece.prefab");
        }

        static void BuildBoardPanelPrefab(LaneTrackView lanePrefab, PlayerPieceView playerPiecePrefab)
        {
            var root = CreateUiObject("BoardPanel", typeof(RectTransform), typeof(Image), typeof(BoardController));
            Stretch(root.GetComponent<RectTransform>(), Vector2.zero, Vector2.zero);

            var panelBg = root.GetComponent<Image>();
            panelBg.color = new Color(0.08f, 0.08f, 0.1f, 0.35f);

            var laneRootGo = CreateUiObject("LaneRoot", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            laneRootGo.transform.SetParent(root.transform, false);
            var laneRootRect = laneRootGo.GetComponent<RectTransform>();
            Stretch(laneRootRect, new Vector2(24f, 80f), new Vector2(-24f, -100f));
            var laneLayout = laneRootGo.GetComponent<HorizontalLayoutGroup>();
            laneLayout.spacing = 16f;
            laneLayout.childAlignment = TextAnchor.MiddleCenter;
            laneLayout.childControlWidth = false;
            laneLayout.childControlHeight = true;
            laneLayout.childForceExpandWidth = false;
            laneLayout.childForceExpandHeight = true;

            var piece = (PlayerPieceView)PrefabUtility.InstantiatePrefab(playerPiecePrefab);
            piece.transform.SetParent(root.transform, false);
            var pieceRect = piece.GetComponent<RectTransform>();
            pieceRect.anchorMin = new Vector2(0f, 0f);
            pieceRect.anchorMax = new Vector2(0f, 0f);
            pieceRect.pivot = new Vector2(0.5f, 0.5f);
            pieceRect.anchoredPosition = new Vector2(80f, 40f);

            var confirmGo = CreateUiObject("Confirm", typeof(RectTransform), typeof(Image), typeof(Button));
            confirmGo.transform.SetParent(root.transform, false);
            var confirmRect = confirmGo.GetComponent<RectTransform>();
            confirmRect.anchorMin = new Vector2(0.5f, 0f);
            confirmRect.anchorMax = new Vector2(0.5f, 0f);
            confirmRect.pivot = new Vector2(0.5f, 0f);
            confirmRect.sizeDelta = new Vector2(180f, 48f);
            confirmRect.anchoredPosition = new Vector2(0f, 24f);
            confirmGo.GetComponent<Image>().color = new Color(0.2f, 0.55f, 0.3f, 1f);

            var confirmLabelGo = CreateUiObject("Text", typeof(RectTransform), typeof(Text));
            confirmLabelGo.transform.SetParent(confirmGo.transform, false);
            Stretch(confirmLabelGo.GetComponent<RectTransform>(), Vector2.zero, Vector2.zero);
            var confirmLabel = confirmLabelGo.GetComponent<Text>();
            confirmLabel.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            confirmLabel.fontSize = 18;
            confirmLabel.alignment = TextAnchor.MiddleCenter;
            confirmLabel.color = Color.white;
            confirmLabel.text = "Confirm";

            var lanes = new[]
            {
                LoadLane("player"),
                LoadLane("dongri"),
                LoadLane("lisi")
            };

            var controller = root.GetComponent<BoardController>();
            AssignPrivateField(controller, "lanes", lanes);
            AssignPrivateField(controller, "laneTrackPrefab", lanePrefab);
            AssignPrivateField(controller, "laneRoot", laneRootGo.transform);
            AssignPrivateField(controller, "confirmButton", confirmGo.GetComponent<Button>());
            AssignPrivateField(controller, "playerPiece", piece);

            SavePrefab(root, $"{BoardPrefabDir}/BoardPanel.prefab");
        }

        static LaneDefinition LoadLane(string laneId)
        {
            return AssetDatabase.LoadAssetAtPath<LaneDefinition>($"Assets/_Project/Data/Lane_{laneId}.asset");
        }

        static T SavePrefab<T>(GameObject root, string path) where T : Component
        {
            SavePrefab(root, path);
            Object.DestroyImmediate(root);
            return AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponent<T>();
        }

        static void SavePrefab(GameObject root, string path)
        {
            PrefabUtility.SaveAsPrefabAsset(root, path);
        }

        static GameObject CreateUiObject(string name, params System.Type[] components)
        {
            return new GameObject(name, components);
        }

        static void Stretch(RectTransform rect, float padding)
        {
            Stretch(rect, new Vector2(padding, padding), new Vector2(-padding, -padding));
        }

        static void Stretch(RectTransform rect, Vector2 offsetMin, Vector2 offsetMax)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
        }

        static void AssignPrivateField(Object target, string fieldName, Object value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(fieldName).objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void AssignPrivateField(Object target, string fieldName, Transform value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(fieldName).objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void AssignPrivateField<T>(Object target, string fieldName, T[] value) where T : Object
        {
            var so = new SerializedObject(target);
            var prop = so.FindProperty(fieldName);
            prop.arraySize = value.Length;
            for (var i = 0; i < value.Length; i++)
            {
                prop.GetArrayElementAtIndex(i).objectReferenceValue = value[i];
            }

            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            var parent = Path.GetDirectoryName(path)?.Replace('\\', '/');
            var folderName = Path.GetFileName(path);
            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
            {
                EnsureFolder(parent);
            }

            AssetDatabase.CreateFolder(parent, folderName);
        }
    }

    /// <summary>
    /// Board playtest scene. Prefer this over MainGame while iterating on the board slice.
    /// </summary>
    public static class ReiseBoardTestSceneSetup
    {
        const string BoardTestScenePath = "Assets/Scenes/BoardTest.unity";

        [MenuItem("Reise/Board/Setup BoardTest Scene")]
        public static void SetupBoardTestScene()
        {
            if (!System.IO.File.Exists(BoardTestScenePath))
            {
                Debug.LogError($"[Reise] Missing {BoardTestScenePath}. Create or restore the BoardTest scene first.");
                return;
            }

            var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene(BoardTestScenePath);
            WireBoardIntoOpenScene(scene, "[Reise] BoardTest scene updated with BoardPanel.");
        }

        [MenuItem("Reise/Board/Wire BoardPanel into MainGame (integration only)")]
        public static void WireIntoMainGame()
        {
            var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/MainGame.unity");
            WireBoardIntoOpenScene(scene, "[Reise] MainGame scene updated with BoardPanel. Coordinate with the other dev before merging.");
        }

        static void WireBoardIntoOpenScene(UnityEngine.SceneManagement.Scene scene, string successMessage)
        {
            EnsureEventSystem();

            var canvas = Object.FindFirstObjectByType<Canvas>();
            if (canvas == null)
            {
                var canvasGo = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
                canvas = canvasGo.GetComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;

                var scaler = canvasGo.GetComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920f, 1080f);
                scaler.matchWidthOrHeight = 0.5f;
            }

            var boardPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Board/Prefabs/BoardPanel.prefab");
            if (boardPrefab == null)
            {
                Debug.LogError("[Reise] BoardPanel.prefab missing. Run Reise/Board/Build Prefabs first.");
                return;
            }

            var existing = canvas.transform.Find("BoardPanel");
            if (existing != null)
            {
                Object.DestroyImmediate(existing.gameObject);
            }

            var board = (GameObject)PrefabUtility.InstantiatePrefab(boardPrefab, canvas.transform);
            board.name = "BoardPanel";
            Stretch(board.GetComponent<RectTransform>());

            if (board.GetComponent<BoardEventLogger>() == null)
            {
                board.AddComponent<BoardEventLogger>();
            }

            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene);
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene);
            Debug.Log(successMessage);
        }

        static void EnsureEventSystem()
        {
            if (Object.FindFirstObjectByType<EventSystem>() != null)
            {
                return;
            }

            new GameObject("EventSystem", typeof(EventSystem),
#if ENABLE_INPUT_SYSTEM
                typeof(InputSystemUIInputModule));
#else
                typeof(StandaloneInputModule));
#endif
        }

        static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}
