using System.IO;
using Reise.Characters;
using Reise.Data;
using Reise.Narrative;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Reise.Editor
{
    /// <summary>
    /// Builds the quest overlay (ScrollNarrator) and the HUD chat log beside the ebony box.
    /// </summary>
    public static class ReiseNarrativeSetup
    {
        const string PrefabDir = "Assets/_Project/Narrative/Prefabs";
        const string ControlsDir = "Assets/_Project/UI/Controls";
        const string OverlayPath = PrefabDir + "/ScrollNarrator.prefab";
        const string ChatLogPath = PrefabDir + "/ChatLog.prefab";
        const string EntryPrefabPath = ControlsDir + "/ScrollEntry.prefab";
        const string FontAssetPath = "Assets/_Project/UI/Fonts/NotoSansTC-VariableFont_wght SDF.asset";
        const string MainGameScenePath = "Assets/Scenes/MainGame.unity";
        const string BoardTestScenePath = "Assets/Scenes/BoardTest.unity";

        /// <summary>Beside Placeholder_EbonyBox, under BoardPanel and CoinTraysPanel.</summary>
        static readonly Vector2 HudAnchorMin = new Vector2(0.52f, 0.02f);
        static readonly Vector2 HudAnchorMax = new Vector2(0.98f, 0.22f);

        static readonly Color OverlayBackdrop = new Color(0f, 0f, 0f, 0.55f);
        static readonly Color OverlayPanel = new Color(0.18f, 0.14f, 0.10f, 0.97f);
        static readonly Color LogPanel = new Color(0.14f, 0.11f, 0.08f, 0.92f);
        static readonly Color TitleColor = new Color(0.78f, 0.70f, 0.52f, 1f);
        static readonly Color BodyColor = new Color(0.96f, 0.90f, 0.78f, 1f);
        static readonly Color HintColor = new Color(0.78f, 0.70f, 0.52f, 1f);
        static readonly Color LogTextColor = Color.black;

        [MenuItem("Reise/Narrative/Setup All (Prefabs + MainGame)")]
        public static void SetupAll()
        {
            BuildPrefabs();
            WireIntoMainGame();
        }

        [MenuItem("Reise/Narrative/Build Prefabs")]
        public static void BuildPrefabs()
        {
            EnsureFolder(PrefabDir);
            EnsureFolder(ControlsDir);

            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath);
            if (font == null)
            {
                Debug.LogWarning($"[Reise] 找不到中文字型：{FontAssetPath}，卷軸會用 TMP 預設字型（中文會變豆腐）。");
            }

            var entry = BuildEntryPrefab(font);
            BuildChatLogPrefab(font, entry);
            BuildOverlayPrefab(font);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Reise] ScrollNarrator + ChatLog prefabs built.");
        }

        [MenuItem("Reise/Narrative/Wire into MainGame")]
        public static void WireIntoMainGame()
        {
            WireIntoScene(MainGameScenePath);
        }

        [MenuItem("Reise/Narrative/Wire into BoardTest")]
        public static void WireIntoBoardTest()
        {
            WireIntoScene(BoardTestScenePath);
        }

        static ScrollEntryView BuildEntryPrefab(TMP_FontAsset font)
        {
            var root = new GameObject("ScrollEntry", typeof(RectTransform), typeof(VerticalLayoutGroup),
                typeof(ContentSizeFitter), typeof(LayoutElement), typeof(ScrollEntryView));
            var vlg = root.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(16, 8, 8, 12);
            vlg.spacing = 2f;
            vlg.childAlignment = TextAnchor.UpperLeft;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var fitter = root.GetComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var title = CreateTmp(root.transform, "Title", font, 22f, LogTextColor, TextAlignmentOptions.TopLeft);
            var body = CreateTmp(root.transform, "Body", font, 26f, LogTextColor, TextAlignmentOptions.TopLeft);

            var view = root.GetComponent<ScrollEntryView>();
            Assign(view, "titleLabel", title);
            Assign(view, "bodyLabel", body);

            PrefabUtility.SaveAsPrefabAsset(root, EntryPrefabPath);
            Object.DestroyImmediate(root);
            return AssetDatabase.LoadAssetAtPath<GameObject>(EntryPrefabPath).GetComponent<ScrollEntryView>();
        }

        static void BuildChatLogPrefab(TMP_FontAsset font, ScrollEntryView entryPrefab)
        {
            var root = new GameObject("ChatLog", typeof(RectTransform), typeof(Image),
                typeof(ChatLogView), typeof(ChatLogController));
            var rootRect = root.GetComponent<RectTransform>();
            rootRect.anchorMin = HudAnchorMin;
            rootRect.anchorMax = HudAnchorMax;
            rootRect.offsetMin = Vector2.zero;
            rootRect.offsetMax = Vector2.zero;
            root.GetComponent<Image>().color = LogPanel;

            var logGo = new GameObject("Log", typeof(RectTransform), typeof(ScrollRect));
            logGo.transform.SetParent(root.transform, false);
            Stretch(logGo.GetComponent<RectTransform>(), new Vector2(16f, 16f), new Vector2(-16f, -16f));
            var scroll = logGo.GetComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 28f;

            var viewport = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(RectMask2D));
            viewport.transform.SetParent(logGo.transform, false);
            Stretch(viewport.GetComponent<RectTransform>(), Vector2.zero, Vector2.zero);
            var viewportImage = viewport.GetComponent<Image>();
            viewportImage.color = new Color(1f, 1f, 1f, 0.01f);
            viewportImage.raycastTarget = true;

            var content = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup),
                typeof(ContentSizeFitter));
            content.transform.SetParent(viewport.transform, false);
            var contentRect = content.GetComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0f, 1f);
            contentRect.anchorMax = new Vector2(1f, 1f);
            contentRect.pivot = new Vector2(0.5f, 1f);
            contentRect.anchoredPosition = Vector2.zero;
            contentRect.sizeDelta = Vector2.zero;
            var contentLayout = content.GetComponent<VerticalLayoutGroup>();
            contentLayout.padding = new RectOffset(40, 16, 16, 16);
            contentLayout.spacing = 10f;
            contentLayout.childAlignment = TextAnchor.UpperLeft;
            contentLayout.childControlWidth = true;
            contentLayout.childControlHeight = true;
            contentLayout.childForceExpandWidth = true;
            contentLayout.childForceExpandHeight = false;
            var contentFitter = content.GetComponent<ContentSizeFitter>();
            contentFitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            contentFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            scroll.viewport = viewport.GetComponent<RectTransform>();
            scroll.content = contentRect;

            var empty = CreateTmp(content.transform, "Empty", font, 24f, LogTextColor, TextAlignmentOptions.TopLeft);
            empty.text = "（尚無紀錄）";

            var view = root.GetComponent<ChatLogView>();
            Assign(view, "scrollRect", scroll);
            Assign(view, "contentRoot", contentRect);
            Assign(view, "entryPrefab", entryPrefab);
            Assign(view, "emptyLabel", empty);

            var controller = root.GetComponent<ChatLogController>();
            Assign(controller, "view", view);
            AssignQuests(controller);

            PrefabUtility.SaveAsPrefabAsset(root, ChatLogPath);
            Object.DestroyImmediate(root);
        }

        static void BuildOverlayPrefab(TMP_FontAsset font)
        {
            var root = new GameObject("ScrollNarrator", typeof(RectTransform), typeof(Image), typeof(Button),
                typeof(CanvasGroup), typeof(ScrollNarratorView), typeof(ScrollNarratorController));
            Stretch(root.GetComponent<RectTransform>(), Vector2.zero, Vector2.zero);

            var backdrop = root.GetComponent<Image>();
            backdrop.color = OverlayBackdrop;
            backdrop.raycastTarget = true;

            var canvasGroup = root.GetComponent<CanvasGroup>();
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;

            var panel = new GameObject("Panel", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(root.transform, false);
            var panelRect = panel.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.5f, 0.5f);
            panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.pivot = new Vector2(0.5f, 0.5f);
            panelRect.sizeDelta = new Vector2(880f, 360f);
            panelRect.anchoredPosition = new Vector2(0f, -40f);
            var panelImage = panel.GetComponent<Image>();
            panelImage.color = OverlayPanel;
            panelImage.raycastTarget = false;

            var body = CreateTmp(panel.transform, "Body", font, 28f, BodyColor, TextAlignmentOptions.TopLeft);
            var bodyRect = body.rectTransform;
            bodyRect.anchorMin = new Vector2(0f, 0f);
            bodyRect.anchorMax = new Vector2(1f, 1f);
            bodyRect.offsetMin = new Vector2(36f, 56f);
            bodyRect.offsetMax = new Vector2(-36f, -28f);

            var hint = CreateTmp(panel.transform, "Hint", font, 20f, HintColor, TextAlignmentOptions.Center);
            var hintRect = hint.rectTransform;
            hintRect.anchorMin = new Vector2(0f, 0f);
            hintRect.anchorMax = new Vector2(1f, 0f);
            hintRect.pivot = new Vector2(0.5f, 0f);
            hintRect.sizeDelta = new Vector2(-36f, 44f);
            hintRect.anchoredPosition = new Vector2(0f, 8f);

            var view = root.GetComponent<ScrollNarratorView>();
            Assign(view, "panelRoot", panel);
            Assign(view, "backdrop", backdrop);
            Assign(view, "canvasGroup", canvasGroup);
            Assign(view, "bodyLabel", body);
            Assign(view, "hintLabel", hint);
            Assign(view, "advanceButton", root.GetComponent<Button>());

            var controller = root.GetComponent<ScrollNarratorController>();
            Assign(controller, "view", view);
            AssignQuests(controller);

            PrefabUtility.SaveAsPrefabAsset(root, OverlayPath);
            Object.DestroyImmediate(root);
        }

        static void WireIntoScene(string scenePath)
        {
            if (!File.Exists(scenePath))
            {
                Debug.LogError($"[Reise] 找不到場景：{scenePath}");
                return;
            }

            var overlayPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(OverlayPath);
            var logPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(ChatLogPath);
            if (overlayPrefab == null || logPrefab == null)
            {
                Debug.LogError("[Reise] Missing prefabs. Run Reise/Narrative/Build Prefabs first.");
                return;
            }

            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[Reise] 先離開 Play Mode 再接卷軸。");
                return;
            }

            var scene = EditorSceneManager.OpenScene(scenePath);
            var canvas = Object.FindFirstObjectByType<Canvas>();
            if (canvas == null)
            {
                Debug.LogError($"[Reise] {scenePath} has no Canvas.");
                return;
            }

            canvas.additionalShaderChannels |= AdditionalCanvasShaderChannels.TexCoord1;

            DestroyChild(canvas.transform, "Placeholder_ScrollNarrator");
            DestroyChild(canvas.transform, "ScrollNarrator");
            DestroyChild(canvas.transform, "ChatLog");

            var log = (GameObject)PrefabUtility.InstantiatePrefab(logPrefab, canvas.transform);
            log.name = "ChatLog";
            PlaceOnHud(log.GetComponent<RectTransform>());
            AssignQuests(log.GetComponent<ChatLogController>());

            var overlay = (GameObject)PrefabUtility.InstantiatePrefab(overlayPrefab, canvas.transform);
            overlay.name = "ScrollNarrator";
            Stretch(overlay.GetComponent<RectTransform>(), Vector2.zero, Vector2.zero);
            overlay.GetComponent<ScrollNarratorView>()?.Hide();
            var controller = overlay.GetComponent<ScrollNarratorController>();
            AssignQuests(controller);
            AssignPlayerStats(controller);

            var popup = canvas.transform.Find("DialoguePopup");
            if (popup != null)
            {
                overlay.transform.SetSiblingIndex(popup.GetSiblingIndex());
                log.transform.SetSiblingIndex(overlay.transform.GetSiblingIndex());
            }
            else
            {
                var ending = canvas.transform.Find("EndingBanner");
                if (ending != null)
                {
                    overlay.transform.SetSiblingIndex(ending.GetSiblingIndex());
                    log.transform.SetSiblingIndex(overlay.transform.GetSiblingIndex());
                }
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log($"[Reise] ScrollNarrator + ChatLog wired into {scenePath}.");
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

        static void AssignQuests(Object target)
        {
            if (target == null)
            {
                return;
            }

            var so = new SerializedObject(target);
            var prop = so.FindProperty("quests");
            if (prop == null)
            {
                return;
            }

            var guids = AssetDatabase.FindAssets("t:QuestDefinition", new[] { "Assets/_Project/Data" });
            prop.arraySize = 0;
            var index = 0;
            for (var i = 0; i < guids.Length; i++)
            {
                var path = AssetDatabase.GUIDToAssetPath(guids[i]);
                var quest = AssetDatabase.LoadAssetAtPath<QuestDefinition>(path);
                if (quest == null)
                {
                    continue;
                }

                prop.arraySize = index + 1;
                prop.GetArrayElementAtIndex(index).objectReferenceValue = quest;
                index++;
            }

            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void AssignPlayerStats(ScrollNarratorController controller)
        {
            if (controller == null)
            {
                return;
            }

            Assign(controller, "playerStats", Object.FindFirstObjectByType<PlayerStats>());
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

        static void PlaceOnHud(RectTransform rect)
        {
            if (rect == null)
            {
                return;
            }

            rect.anchorMin = HudAnchorMin;
            rect.anchorMax = HudAnchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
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
