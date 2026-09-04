using System.IO;
using Reise.Characters;
using Reise.Narrative;
using TMPro;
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
    /// <summary>
    /// Builds PointBuyPanel + StatRow and places them in CharacterSetup.
    /// Also wires CompanionPickPanel (inactive until point buy confirms).
    /// </summary>
    public static class ReisePointBuySetup
    {
        const string PrefabDir = "Assets/_Project/Characters/Prefabs";
        const string ControlsDir = "Assets/_Project/UI/Controls";
        const string PanelPath = PrefabDir + "/PointBuyPanel.prefab";
        const string RowPath = ControlsDir + "/StatRow.prefab";
        const string FontAssetPath = "Assets/_Project/UI/Fonts/NotoSansTC-VariableFont_wght SDF.asset";
        const string CharacterSetupScenePath = "Assets/Scenes/CharacterSetup.unity";
        const string MainGameScenePath = "Assets/Scenes/MainGame.unity";

        static readonly Color OverlayBackdrop = new Color(0f, 0f, 0f, 0.62f);
        static readonly Color OverlayPanel = new Color(0.18f, 0.14f, 0.10f, 0.97f);
        static readonly Color ButtonColor = new Color(0.06f, 0.08f, 0.09f, 0.85f);
        static readonly Color TitleColor = new Color(0.78f, 0.70f, 0.52f, 1f);
        static readonly Color BodyColor = new Color(0.96f, 0.90f, 0.78f, 1f);
        static readonly Color HintColor = new Color(0.78f, 0.70f, 0.52f, 1f);

        [MenuItem("Reise/Characters/Setup All")]
        public static void SetupAll()
        {
            BuildPrefabs();
            ReiseCompanionSetup.BuildPrefabs();
            ReiseCompanionSetup.CreateAssets();
            RemoveFromMainGame();
            EnsurePlayerStatsOnMainGame();
            WireIntoCharacterSetup();
            ReiseBuildSettings.EnsureProductScenes();
        }

        [MenuItem("Reise/Characters/Build Point Buy Prefabs")]
        public static void BuildPrefabs()
        {
            EnsureFolder(PrefabDir);
            EnsureFolder(ControlsDir);

            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath);
            if (font == null)
            {
                Debug.LogWarning($"[Reise] 找不到中文字型：{FontAssetPath}，點數畫面會用 TMP 預設字型（中文會變豆腐）。");
            }

            var row = BuildRowPrefab(font);
            BuildPanelPrefab(font, row);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Reise] PointBuyPanel + StatRow prefabs built.");
        }

        [MenuItem("Reise/Characters/Wire into CharacterSetup")]
        public static void WireIntoCharacterSetup()
        {
            var panelPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PanelPath);
            if (panelPrefab == null)
            {
                Debug.LogError("[Reise] Missing PointBuyPanel. Run Reise/Characters/Build Point Buy Prefabs first.");
                return;
            }

            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[Reise] 先離開 Play Mode 再接點數畫面。");
                return;
            }

            var scene = OpenOrCreateCharacterSetupScene();
            var canvas = EnsureCanvasAndEventSystem();
            canvas.additionalShaderChannels |= AdditionalCanvasShaderChannels.TexCoord1;
            EnsureMainCamera();

            DestroyChild(canvas.transform, "PointBuyPanel");

            var panel = (GameObject)PrefabUtility.InstantiatePrefab(panelPrefab, canvas.transform);
            panel.name = "PointBuyPanel";
            Stretch(panel.GetComponent<RectTransform>(), Vector2.zero, Vector2.zero);
            panel.transform.SetAsLastSibling();

            ReiseCompanionSetup.BuildPrefabs();
            ReiseCompanionSetup.CreateAssets();
            ReiseCompanionSetup.WireIntoCanvas(canvas, panel);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, CharacterSetupScenePath);
            ReiseBuildSettings.EnsureProductScenes();
            Debug.Log($"[Reise] PointBuyPanel + CompanionPickPanel 已放進 {CharacterSetupScenePath}。確認夥伴後會載入 MainGame。");
        }

        [MenuItem("Reise/Characters/Remove Point Buy from MainGame")]
        public static void RemoveFromMainGame()
        {
            if (!File.Exists(MainGameScenePath))
            {
                return;
            }

            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[Reise] 先離開 Play Mode 再改 MainGame。");
                return;
            }

            var scene = EditorSceneManager.OpenScene(MainGameScenePath);
            var canvas = Object.FindFirstObjectByType<Canvas>();
            if (canvas == null)
            {
                return;
            }

            var existing = canvas.transform.Find("PointBuyPanel");
            if (existing == null)
            {
                return;
            }

            Object.DestroyImmediate(existing.gameObject);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[Reise] 已從 MainGame 拿掉 PointBuyPanel。直接 Play MainGame 會跳過開局設定。");
        }

        static void EnsurePlayerStatsOnMainGame()
        {
            if (!File.Exists(MainGameScenePath) || EditorApplication.isPlaying)
            {
                return;
            }

            var scene = EditorSceneManager.OpenScene(MainGameScenePath);
            var systems = GameObject.Find("Systems");
            if (systems == null)
            {
                Debug.LogError("[Reise] MainGame has no Systems object.");
                return;
            }

            if (systems.GetComponent<PlayerStats>() == null)
            {
                systems.AddComponent<PlayerStats>();
            }

            var narrator = Object.FindFirstObjectByType<ScrollNarratorController>();
            if (narrator != null)
            {
                Assign(narrator, "playerStats", systems.GetComponent<PlayerStats>());
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        static UnityEngine.SceneManagement.Scene OpenOrCreateCharacterSetupScene()
        {
            if (File.Exists(CharacterSetupScenePath))
            {
                return EditorSceneManager.OpenScene(CharacterSetupScenePath);
            }

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, CharacterSetupScenePath);
            return EditorSceneManager.OpenScene(CharacterSetupScenePath);
        }

        static void EnsureMainCamera()
        {
            if (Object.FindFirstObjectByType<Camera>() != null)
            {
                return;
            }

            var cameraGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            cameraGo.tag = "MainCamera";
            cameraGo.transform.position = new Vector3(0f, 0f, -10f);
            var camera = cameraGo.GetComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 5f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.05f, 0.07f, 0.08f, 1f);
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

        static StatRowView BuildRowPrefab(TMP_FontAsset font)
        {
            var root = new GameObject("StatRow", typeof(RectTransform), typeof(HorizontalLayoutGroup),
                typeof(LayoutElement), typeof(StatRowView));
            var layout = root.GetComponent<HorizontalLayoutGroup>();
            layout.padding = new RectOffset(8, 8, 4, 4);
            layout.spacing = 12f;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = true;

            var rowElement = root.GetComponent<LayoutElement>();
            rowElement.minHeight = 56f;
            rowElement.preferredHeight = 56f;
            rowElement.flexibleWidth = 1f;

            var name = CreateTmp(root.transform, "Name", font, 26f, BodyColor, TextAlignmentOptions.MidlineLeft);
            var nameElement = name.gameObject.AddComponent<LayoutElement>();
            nameElement.flexibleWidth = 1f;
            nameElement.minWidth = 120f;

            var minus = BuildSquareButton(root.transform, "Minus", "−", font);
            var value = CreateTmp(root.transform, "Value", font, 30f, TitleColor, TextAlignmentOptions.Center);
            var valueElement = value.gameObject.AddComponent<LayoutElement>();
            valueElement.preferredWidth = 72f;
            valueElement.minWidth = 72f;
            value.text = "0";

            var plus = BuildSquareButton(root.transform, "Plus", "+", font);

            var view = root.GetComponent<StatRowView>();
            Assign(view, "nameLabel", name);
            Assign(view, "valueLabel", value);
            Assign(view, "minusButton", minus);
            Assign(view, "plusButton", plus);

            PrefabUtility.SaveAsPrefabAsset(root, RowPath);
            Object.DestroyImmediate(root);
            return AssetDatabase.LoadAssetAtPath<GameObject>(RowPath).GetComponent<StatRowView>();
        }

        static void BuildPanelPrefab(TMP_FontAsset font, StatRowView rowPrefab)
        {
            var root = new GameObject("PointBuyPanel", typeof(RectTransform), typeof(Image),
                typeof(PointBuyView), typeof(PointBuyController));
            Stretch(root.GetComponent<RectTransform>(), Vector2.zero, Vector2.zero);
            var backdrop = root.GetComponent<Image>();
            backdrop.color = OverlayBackdrop;
            backdrop.raycastTarget = true;

            var panel = new GameObject("Panel", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup));
            panel.transform.SetParent(root.transform, false);
            var panelRect = panel.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.5f, 0.5f);
            panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.pivot = new Vector2(0.5f, 0.5f);
            panelRect.sizeDelta = new Vector2(720f, 680f);
            panelRect.anchoredPosition = Vector2.zero;
            panel.GetComponent<Image>().color = OverlayPanel;
            panel.GetComponent<Image>().raycastTarget = true;

            var panelLayout = panel.GetComponent<VerticalLayoutGroup>();
            panelLayout.padding = new RectOffset(36, 36, 28, 28);
            panelLayout.spacing = 12f;
            panelLayout.childAlignment = TextAnchor.UpperCenter;
            panelLayout.childControlWidth = true;
            panelLayout.childControlHeight = true;
            panelLayout.childForceExpandWidth = true;
            panelLayout.childForceExpandHeight = false;

            var title = CreateTmp(panel.transform, "Title", font, 36f, TitleColor, TextAlignmentOptions.Center);
            title.text = "分配屬性";
            title.gameObject.AddComponent<LayoutElement>().preferredHeight = 48f;

            var remaining = CreateTmp(panel.transform, "Remaining", font, 26f, BodyColor, TextAlignmentOptions.Center);
            remaining.text = "剩餘 20 點";
            remaining.gameObject.AddComponent<LayoutElement>().preferredHeight = 36f;

            var hint = CreateTmp(panel.transform, "Hint", font, 20f, HintColor, TextAlignmentOptions.Center);
            hint.text = "把 20 點分配完才能選夥伴。確認後不能重配。";
            hint.gameObject.AddComponent<LayoutElement>().preferredHeight = 32f;

            var rows = new GameObject("Rows", typeof(RectTransform), typeof(VerticalLayoutGroup));
            rows.transform.SetParent(panel.transform, false);
            var rowsLayout = rows.GetComponent<VerticalLayoutGroup>();
            rowsLayout.spacing = 8f;
            rowsLayout.childAlignment = TextAnchor.UpperCenter;
            rowsLayout.childControlWidth = true;
            rowsLayout.childControlHeight = true;
            rowsLayout.childForceExpandWidth = true;
            rowsLayout.childForceExpandHeight = false;
            var rowsElement = rows.AddComponent<LayoutElement>();
            rowsElement.flexibleHeight = 1f;
            rowsElement.minHeight = 300f;

            var buttons = new GameObject("Buttons", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            buttons.transform.SetParent(panel.transform, false);
            var buttonsLayout = buttons.GetComponent<HorizontalLayoutGroup>();
            buttonsLayout.spacing = 24f;
            buttonsLayout.childAlignment = TextAnchor.MiddleCenter;
            buttonsLayout.childControlWidth = true;
            buttonsLayout.childControlHeight = true;
            buttonsLayout.childForceExpandWidth = true;
            buttonsLayout.childForceExpandHeight = false;
            buttons.AddComponent<LayoutElement>().preferredHeight = 68f;

            var reset = BuildWideButton(buttons.transform, "Reset", "重配", font);
            var confirm = BuildWideButton(buttons.transform, "Confirm", "確認", font);
            confirm.interactable = false;

            var view = root.GetComponent<PointBuyView>();
            Assign(view, "rowRoot", rows.GetComponent<RectTransform>());
            Assign(view, "rowPrefab", rowPrefab);
            Assign(view, "remainingLabel", remaining);
            Assign(view, "confirmButton", confirm);
            Assign(view, "resetButton", reset);

            Assign(root.GetComponent<PointBuyController>(), "view", view);

            PrefabUtility.SaveAsPrefabAsset(root, PanelPath);
            Object.DestroyImmediate(root);
        }

        static Button BuildSquareButton(Transform parent, string name, string text, TMP_FontAsset font)
        {
            var button = BuildButton(parent, name, text, font, 36f);
            var element = button.gameObject.AddComponent<LayoutElement>();
            element.preferredWidth = 56f;
            element.minWidth = 56f;
            element.preferredHeight = 48f;
            return button;
        }

        static Button BuildWideButton(Transform parent, string name, string text, TMP_FontAsset font)
        {
            var button = BuildButton(parent, name, text, font, 30f);
            var element = button.gameObject.AddComponent<LayoutElement>();
            element.preferredHeight = 64f;
            element.flexibleWidth = 1f;
            return button;
        }

        static Button BuildButton(Transform parent, string name, string text, TMP_FontAsset font, float fontSize)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.color = ButtonColor;
            var button = go.GetComponent<Button>();
            button.targetGraphic = image;

            var label = CreateTmp(go.transform, "Label", font, fontSize, TitleColor, TextAlignmentOptions.Center);
            Stretch(label.rectTransform, Vector2.zero, Vector2.zero);
            label.text = text;
            label.raycastTarget = false;
            return button;
        }

        static TMP_Text CreateTmp(Transform parent, string name, TMP_FontAsset font, float size, Color color,
            TextAlignmentOptions align)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            var tmp = go.GetComponent<TextMeshProUGUI>();
            if (font != null)
            {
                tmp.font = font;
            }

            tmp.fontSize = size;
            tmp.color = color;
            tmp.alignment = align;
            tmp.enableWordWrapping = true;
            tmp.raycastTarget = false;
            tmp.text = string.Empty;
            return tmp;
        }

        static void DestroyChild(Transform parent, string childName)
        {
            var existing = parent.Find(childName);
            if (existing != null)
            {
                Object.DestroyImmediate(existing.gameObject);
            }
        }

        static void Assign(Object target, string field, Object value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(field).objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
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
