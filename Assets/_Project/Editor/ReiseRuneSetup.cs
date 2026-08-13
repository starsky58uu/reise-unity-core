using System.IO;
using Reise.Core;
using Reise.Data;
using Reise.Runes;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

namespace Reise.Editor
{
    public static class ReiseRuneSetup
    {
        const string RunePrefabDir = "Assets/_Project/Runes/Prefabs";
        const string ControlsPrefabDir = "Assets/_Project/UI/Controls";
        const string RuneTestScenePath = "Assets/Scenes/RuneTest.unity";
        const string BoardTestScenePath = "Assets/Scenes/BoardTest.unity";

        [MenuItem("Reise/Runes/Setup All (Data + Prefabs + RuneTest)")]
        public static void SetupAll()
        {
            ReiseRuneDataCreator.CreateStoneResultData();
            BuildPrefabs();
            SetupRuneTestScene();
        }

        [MenuItem("Reise/Runes/Build Prefabs")]
        public static void BuildPrefabs()
        {
            EnsureFolder(RunePrefabDir);
            EnsureFolder(ControlsPrefabDir);

            var choice = BuildChoiceButtonPrefab();
            BuildDialoguePopupPrefab(choice);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Reise] Rune prefabs built.");
        }

        [MenuItem("Reise/Runes/Setup RuneTest Scene")]
        public static void SetupRuneTestScene()
        {
            EnsureRuneTestSceneExists();
            var scene = EditorSceneManager.OpenScene(RuneTestScenePath);
            var canvas = EnsureCanvasAndEventSystem();
            WirePopupAndController(canvas.transform, includeDebugButton: true);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[Reise] RuneTest scene ready. Play and click Debug Throw, or open BoardTest after wiring.");
        }

        [MenuItem("Reise/Runes/Wire DialoguePopup into BoardTest")]
        public static void WireIntoBoardTest()
        {
            if (!File.Exists(BoardTestScenePath))
            {
                Debug.LogError($"[Reise] Missing {BoardTestScenePath}");
                return;
            }

            var scene = EditorSceneManager.OpenScene(BoardTestScenePath);
            var canvas = Object.FindFirstObjectByType<Canvas>();
            if (canvas == null)
            {
                Debug.LogError("[Reise] BoardTest has no Canvas. Run board setup first.");
                return;
            }

            WirePopupAndController(canvas.transform, includeDebugButton: false);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[Reise] DialoguePopup wired into BoardTest. Confirm a quest with a stat check to open runes.");
        }

        static ChoiceButtonView BuildChoiceButtonPrefab()
        {
            var root = new GameObject("ChoiceButton", typeof(RectTransform), typeof(Image), typeof(Button), typeof(ChoiceButtonView));
            var rect = root.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(520f, 56f);
            root.GetComponent<Image>().color = new Color(0.18f, 0.22f, 0.28f, 0.95f);

            var labelGo = new GameObject("Label", typeof(RectTransform), typeof(Text));
            labelGo.transform.SetParent(root.transform, false);
            Stretch(labelGo.GetComponent<RectTransform>(), 10f);
            var label = labelGo.GetComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontSize = 16;
            label.alignment = TextAnchor.MiddleLeft;
            label.color = Color.white;
            label.text = "Choice";

            var view = root.GetComponent<ChoiceButtonView>();
            Assign(view, "button", root.GetComponent<Button>());
            Assign(view, "label", label);

            PrefabUtility.SaveAsPrefabAsset(root, $"{ControlsPrefabDir}/ChoiceButton.prefab");
            Object.DestroyImmediate(root);
            return AssetDatabase.LoadAssetAtPath<GameObject>($"{ControlsPrefabDir}/ChoiceButton.prefab")
                .GetComponent<ChoiceButtonView>();
        }

        static void BuildDialoguePopupPrefab(ChoiceButtonView choicePrefab)
        {
            var root = new GameObject("DialoguePopup", typeof(RectTransform), typeof(Image), typeof(DialoguePopupView), typeof(RuneThrowController));
            Stretch(root.GetComponent<RectTransform>(), Vector2.zero, Vector2.zero);
            root.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.55f);

            var panel = new GameObject("Panel", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(root.transform, false);
            var panelRect = panel.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.5f, 0.5f);
            panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.sizeDelta = new Vector2(640f, 480f);
            panel.GetComponent<Image>().color = new Color(0.1f, 0.1f, 0.12f, 0.98f);

            var titleGo = new GameObject("Title", typeof(RectTransform), typeof(Text));
            titleGo.transform.SetParent(panel.transform, false);
            var titleRect = titleGo.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0f, 1f);
            titleRect.anchorMax = new Vector2(1f, 1f);
            titleRect.pivot = new Vector2(0.5f, 1f);
            titleRect.sizeDelta = new Vector2(-24f, 72f);
            titleRect.anchoredPosition = new Vector2(0f, -12f);
            var title = titleGo.GetComponent<Text>();
            title.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            title.fontSize = 18;
            title.alignment = TextAnchor.UpperLeft;
            title.color = Color.white;
            title.text = "Fate Runes";

            var choiceRootGo = new GameObject("Choices", typeof(RectTransform), typeof(VerticalLayoutGroup));
            choiceRootGo.transform.SetParent(panel.transform, false);
            Stretch(choiceRootGo.GetComponent<RectTransform>(), new Vector2(16f, 16f), new Vector2(-16f, -90f));
            var layout = choiceRootGo.GetComponent<VerticalLayoutGroup>();
            layout.spacing = 8f;
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            var popup = root.GetComponent<DialoguePopupView>();
            Assign(popup, "panelRoot", panel);
            Assign(popup, "backdrop", root.GetComponent<Image>());
            Assign(popup, "titleLabel", title);
            Assign(popup, "choiceRoot", choiceRootGo.transform);
            Assign(popup, "choiceButtonPrefab", choicePrefab);

            var controller = root.GetComponent<RuneThrowController>();
            Assign(controller, "popup", popup);
            AssignStoneResults(controller);

            PrefabUtility.SaveAsPrefabAsset(root, $"{RunePrefabDir}/DialoguePopup.prefab");
            Object.DestroyImmediate(root);
        }

        static void WirePopupAndController(Transform canvas, bool includeDebugButton)
        {
            var existing = canvas.Find("DialoguePopup");
            if (existing != null)
            {
                Object.DestroyImmediate(existing.gameObject);
            }

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{RunePrefabDir}/DialoguePopup.prefab");
            if (prefab == null)
            {
                Debug.LogError("[Reise] DialoguePopup.prefab missing. Run Reise/Runes/Build Prefabs first.");
                return;
            }

            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, canvas);
            instance.name = "DialoguePopup";
            Stretch(instance.GetComponent<RectTransform>(), Vector2.zero, Vector2.zero);
            instance.GetComponent<DialoguePopupView>()?.Hide();

            var debugExisting = canvas.Find("DebugThrowButton");
            if (debugExisting != null)
            {
                Object.DestroyImmediate(debugExisting.gameObject);
            }

            if (!includeDebugButton)
            {
                return;
            }

            var debugGo = new GameObject("DebugThrowButton", typeof(RectTransform), typeof(Image), typeof(Button), typeof(RuneDebugThrowButton));
            debugGo.transform.SetParent(canvas, false);
            var debugRect = debugGo.GetComponent<RectTransform>();
            debugRect.anchorMin = new Vector2(1f, 1f);
            debugRect.anchorMax = new Vector2(1f, 1f);
            debugRect.pivot = new Vector2(1f, 1f);
            debugRect.sizeDelta = new Vector2(180f, 48f);
            debugRect.anchoredPosition = new Vector2(-24f, -24f);
            debugGo.GetComponent<Image>().color = new Color(0.55f, 0.25f, 0.45f, 1f);

            var debugLabelGo = new GameObject("Text", typeof(RectTransform), typeof(Text));
            debugLabelGo.transform.SetParent(debugGo.transform, false);
            Stretch(debugLabelGo.GetComponent<RectTransform>(), Vector2.zero, Vector2.zero);
            var debugLabel = debugLabelGo.GetComponent<Text>();
            debugLabel.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            debugLabel.fontSize = 16;
            debugLabel.alignment = TextAnchor.MiddleCenter;
            debugLabel.color = Color.white;
            debugLabel.text = "Debug Throw";

            var debug = debugGo.GetComponent<RuneDebugThrowButton>();
            Assign(debug, "controller", instance.GetComponent<RuneThrowController>());
            Assign(debug, "button", debugGo.GetComponent<Button>());
        }

        static void EnsureRuneTestSceneExists()
        {
            if (File.Exists(RuneTestScenePath))
            {
                return;
            }

            if (File.Exists(BoardTestScenePath))
            {
                AssetDatabase.CopyAsset(BoardTestScenePath, RuneTestScenePath);
            }
            else if (File.Exists("Assets/Scenes/MainGame.unity"))
            {
                AssetDatabase.CopyAsset("Assets/Scenes/MainGame.unity", RuneTestScenePath);
            }

            AssetDatabase.Refresh();
        }

        static Canvas EnsureCanvasAndEventSystem()
        {
            if (Object.FindFirstObjectByType<EventSystem>() == null)
            {
                new GameObject("EventSystem", typeof(EventSystem),
#if ENABLE_INPUT_SYSTEM
                    typeof(InputSystemUIInputModule));
#else
                    typeof(StandaloneInputModule));
#endif
            }

            var canvas = Object.FindFirstObjectByType<Canvas>();
            if (canvas != null)
            {
                return canvas;
            }

            var canvasGo = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            return canvas;
        }

        static void AssignStoneResults(RuneThrowController controller)
        {
            var assets = new StoneResultDefinition[10];
            for (var i = 0; i < 10; i++)
            {
                var index = (i + 1).ToString("00");
                assets[i] = AssetDatabase.LoadAssetAtPath<StoneResultDefinition>(
                    $"Assets/_Project/Data/StoneResult_{index}.asset");
            }

            var so = new SerializedObject(controller);
            var prop = so.FindProperty("stoneResults");
            prop.arraySize = assets.Length;
            for (var i = 0; i < assets.Length; i++)
            {
                prop.GetArrayElementAtIndex(i).objectReferenceValue = assets[i];
            }

            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void Assign(Object target, string field, Object value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(field).objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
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
}
