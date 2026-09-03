using System.Collections.Generic;
using System.IO;
using Reise.UI;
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
    /// Builds TitleScreen.prefab from Start.png and places it in its own TitleScreen scene.
    /// New Game loads MainGame. The menu sits inside the yellow circle painted in the art.
    /// </summary>
    public static class ReiseTitleSetup
    {
        const string PrefabDir = "Assets/_Project/UI/Prefabs";
        const string PrefabPath = PrefabDir + "/TitleScreen.prefab";
        const string StartArtPath = "Assets/_Project/UI/Art/Start.png";
        const string FontAssetPath = "Assets/_Project/UI/Fonts/NotoSansTC-VariableFont_wght SDF.asset";
        const string TitleScenePath = "Assets/Scenes/TitleScreen.unity";
        const string MainGameScenePath = "Assets/Scenes/MainGame.unity";

        /// <summary>Centre of the yellow circle, in 1920x1080 canvas units from the screen centre.</summary>
        static readonly Vector2 MenuCenter = new Vector2(-25f, -20f);

        static readonly Color PanelColor = new Color(0.05f, 0.07f, 0.08f, 0.55f);
        static readonly Color ButtonColor = new Color(0.06f, 0.08f, 0.09f, 0.85f);
        static readonly Color LabelColor = new Color(0.98f, 0.78f, 0.30f, 1f);
        static readonly Color DisabledLabelColor = new Color(0.65f, 0.65f, 0.62f, 1f);

        [MenuItem("Reise/UI/Setup Title Screen")]
        public static void SetupTitleScreen()
        {
            BuildPrefab();
            RemoveTitleFromMainGame();
            WireIntoTitleScene();
            EnsureBuildSettings();
        }

        [MenuItem("Reise/UI/Build Title Screen Prefab")]
        public static void BuildPrefab()
        {
            EnsureFolder(PrefabDir);

            var background = AssetDatabase.LoadAssetAtPath<Sprite>(StartArtPath);
            if (background == null)
            {
                Debug.LogError($"[Reise] 找不到開始頁背景：{StartArtPath}（確認 Texture Type 是 Sprite）");
                return;
            }

            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath);
            if (font == null)
            {
                Debug.LogWarning($"[Reise] 找不到中文字型：{FontAssetPath}，按鈕會用 TMP 預設字型（中文會變豆腐）。");
            }

            var root = new GameObject("TitleScreen", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(TitleScreenView));
            Stretch(root.GetComponent<RectTransform>(), Vector2.zero, Vector2.zero);

            var backdrop = root.GetComponent<Image>();
            backdrop.sprite = background;
            backdrop.type = Image.Type.Simple;
            backdrop.preserveAspect = false;
            backdrop.raycastTarget = true; // 擋住後面的遊戲 UI

            // 黃圈裡的選單
            var menu = new GameObject("Menu", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(VerticalLayoutGroup));
            menu.transform.SetParent(root.transform, false);
            var menuRect = menu.GetComponent<RectTransform>();
            menuRect.anchorMin = new Vector2(0.5f, 0.5f);
            menuRect.anchorMax = new Vector2(0.5f, 0.5f);
            menuRect.pivot = new Vector2(0.5f, 0.5f);
            menuRect.sizeDelta = new Vector2(320f, 256f);
            menuRect.anchoredPosition = MenuCenter;

            var menuImage = menu.GetComponent<Image>();
            menuImage.color = PanelColor;
            menuImage.raycastTarget = false;

            var layout = menu.GetComponent<VerticalLayoutGroup>();
            layout.spacing = 16f;
            layout.padding = new RectOffset(10, 10, 10, 10);
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            Button newGame = BuildMenuButton(menu.transform, "Btn_NewGame", "開始遊戲", font, LabelColor);
            Button continueGame = BuildMenuButton(menu.transform, "Btn_Continue", "繼續遊戲", font, DisabledLabelColor);
            Button quit = BuildMenuButton(menu.transform, "Btn_Quit", "離開遊戲", font, LabelColor);

            var view = root.GetComponent<TitleScreenView>();
            Assign(view, "newGameButton", newGame);
            Assign(view, "continueButton", continueGame);
            Assign(view, "quitButton", quit);

            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            Object.DestroyImmediate(root);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[Reise] 開始頁 prefab 建好了：{PrefabPath}");
        }

        [MenuItem("Reise/UI/Wire Title Screen into TitleScene")]
        public static void WireIntoTitleScene()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            if (prefab == null)
            {
                Debug.LogError("[Reise] TitleScreen.prefab 還沒建。先跑 Reise/UI/Build Title Screen Prefab。");
                return;
            }

            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[Reise] 先離開 Play Mode 再接開始畫面。");
                return;
            }

            var scene = OpenOrCreateTitleScene();
            var canvas = EnsureCanvasAndEventSystem();
            canvas.additionalShaderChannels |= AdditionalCanvasShaderChannels.TexCoord1;
            EnsureMainCamera();

            var existing = canvas.transform.Find("TitleScreen");
            if (existing != null)
            {
                Object.DestroyImmediate(existing.gameObject);
            }

            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, canvas.transform);
            instance.name = "TitleScreen";
            Stretch(instance.GetComponent<RectTransform>(), Vector2.zero, Vector2.zero);
            instance.transform.SetAsLastSibling();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, TitleScenePath);
            EnsureBuildSettings();
            Debug.Log($"[Reise] 開始頁已放進 {TitleScenePath}。Play 這個場景，開始遊戲會載入 MainGame。");
        }

        [MenuItem("Reise/UI/Remove Title Screen from MainGame")]
        public static void RemoveTitleFromMainGame()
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

            var existing = canvas.transform.Find("TitleScreen");
            if (existing == null)
            {
                return;
            }

            Object.DestroyImmediate(existing.gameObject);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[Reise] 已從 MainGame 拿掉 TitleScreen。直接 Play MainGame 會從點數分配開始。");
        }

        static UnityEngine.SceneManagement.Scene OpenOrCreateTitleScene()
        {
            if (File.Exists(TitleScenePath))
            {
                return EditorSceneManager.OpenScene(TitleScenePath);
            }

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, TitleScenePath);
            return EditorSceneManager.OpenScene(TitleScenePath);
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

        static void EnsureBuildSettings()
        {
            var ordered = new List<EditorBuildSettingsScene>
            {
                new EditorBuildSettingsScene(TitleScenePath, true),
                new EditorBuildSettingsScene(MainGameScenePath, true),
            };

            foreach (var existing in EditorBuildSettings.scenes)
            {
                if (existing.path == TitleScenePath || existing.path == MainGameScenePath)
                {
                    continue;
                }

                ordered.Add(existing);
            }

            EditorBuildSettings.scenes = ordered.ToArray();
            Debug.Log("[Reise] Build Settings：TitleScreen → MainGame。");
        }

        static Button BuildMenuButton(Transform parent, string name, string text, TMP_FontAsset font, Color labelColor)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);

            var rect = go.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(300f, 68f);

            var image = go.GetComponent<Image>();
            image.color = ButtonColor;

            var button = go.GetComponent<Button>();
            button.targetGraphic = image;

            var labelGo = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            labelGo.transform.SetParent(go.transform, false);
            Stretch(labelGo.GetComponent<RectTransform>(), Vector2.zero, Vector2.zero);

            var label = labelGo.GetComponent<TextMeshProUGUI>();
            if (font != null)
            {
                label.font = font;
            }

            label.text = text;
            label.fontSize = 32f;
            label.color = labelColor;
            label.alignment = TextAlignmentOptions.Center;
            label.raycastTarget = false;

            var element = go.AddComponent<LayoutElement>();
            element.minHeight = 68f;
            element.preferredHeight = 68f;

            return button;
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
