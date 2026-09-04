using System.Collections.Generic;
using System.IO;
using Reise.Characters;
using Reise.Core;
using Reise.Data;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Reise.Editor
{
    /// <summary>
    /// Builds CompanionPickPanel + CompanionCard and companion Character_*.asset rows.
    /// </summary>
    public static class ReiseCompanionSetup
    {
        const string PrefabDir = "Assets/_Project/Characters/Prefabs";
        const string ControlsDir = "Assets/_Project/UI/Controls";
        const string DataRoot = "Assets/_Project/Data";
        const string PanelPath = PrefabDir + "/CompanionPickPanel.prefab";
        const string CardPath = ControlsDir + "/CompanionCard.prefab";
        const string FontAssetPath = "Assets/_Project/UI/Fonts/NotoSansTC-VariableFont_wght SDF.asset";

        static readonly Color OverlayBackdrop = new Color(0f, 0f, 0f, 0.62f);
        static readonly Color OverlayPanel = new Color(0.18f, 0.14f, 0.10f, 0.97f);
        static readonly Color CardColor = new Color(0.18f, 0.14f, 0.10f, 0.97f);
        static readonly Color ButtonColor = new Color(0.06f, 0.08f, 0.09f, 0.85f);
        static readonly Color TitleColor = new Color(0.78f, 0.70f, 0.52f, 1f);
        static readonly Color BodyColor = new Color(0.96f, 0.90f, 0.78f, 1f);
        static readonly Color HintColor = new Color(0.78f, 0.70f, 0.52f, 1f);

        [MenuItem("Reise/Characters/Build Companion Pick Prefabs")]
        public static void BuildPrefabs()
        {
            EnsureFolder(PrefabDir);
            EnsureFolder(ControlsDir);

            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath);
            if (font == null)
            {
                Debug.LogWarning($"[Reise] 找不到中文字型：{FontAssetPath}，選夥伴畫面會用 TMP 預設字型（中文會變豆腐）。");
            }

            var card = BuildCardPrefab(font);
            BuildPanelPrefab(font, card);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Reise] CompanionPickPanel + CompanionCard prefabs built.");
        }

        [MenuItem("Reise/Characters/Create Companion Assets")]
        public static void CreateAssets()
        {
            EnsureFolder(DataRoot);

            foreach (var info in CompanionRoster.All)
            {
                var path = $"{DataRoot}/Character_{info.CharacterId}.asset";
                var asset = LoadOrCreate<CharacterDefinition>(path);
                asset.characterId = info.CharacterId;
                asset.displayName = info.DisplayName;
                asset.race = info.Race;
                asset.attack = info.Stats.Get(StatType.Attack);
                asset.stamina = info.Stats.Get(StatType.Stamina);
                asset.agility = info.Stats.Get(StatType.Agility);
                asset.wisdom = info.Stats.Get(StatType.Wisdom);
                asset.intelligence = info.Stats.Get(StatType.Intelligence);
                asset.availableAtStart = info.AvailableAtStart;
                asset.themeSongId = string.Empty;
                asset.preferredLaneId = string.Empty;
                if (info.CharacterId == "reia")
                {
                    asset.initialAffinity = 40;
                    asset.initialAffinityLevel = AffinityLevel.Neutral;
                }
                else
                {
                    asset.initialAffinity = 0;
                    asset.initialAffinityLevel = AffinityLevel.Stranger;
                }

                asset.portraitColor = Color.HSVToRGB(
                    (info.CharacterId.GetHashCode() & 0xFF) / 255f, 0.4f, 0.85f);
                EditorUtility.SetDirty(asset);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Reise] Companion Character_*.asset rows written from CompanionRoster.");
        }

        public static GameObject WireIntoCanvas(Canvas canvas, GameObject pointBuyPanel)
        {
            var panelPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PanelPath);
            if (panelPrefab == null)
            {
                Debug.LogError("[Reise] Missing CompanionPickPanel. Run Reise/Characters/Build Companion Pick Prefabs first.");
                return null;
            }

            var existing = canvas.transform.Find("CompanionPickPanel");
            if (existing != null)
            {
                Object.DestroyImmediate(existing.gameObject);
            }

            var panel = (GameObject)PrefabUtility.InstantiatePrefab(panelPrefab, canvas.transform);
            panel.name = "CompanionPickPanel";
            Stretch(panel.GetComponent<RectTransform>(), Vector2.zero, Vector2.zero);
            panel.transform.SetAsLastSibling();
            panel.SetActive(false);

            var starting = LoadStartingCompanions();
            var controller = panel.GetComponent<CompanionPickController>();
            if (controller != null)
            {
                AssignArray(controller, "startingCompanions", starting);
            }

            if (pointBuyPanel != null)
            {
                var pointBuy = pointBuyPanel.GetComponent<PointBuyController>();
                if (pointBuy != null)
                {
                    Assign(pointBuy, "companionPickPanel", panel);
                }
            }

            return panel;
        }

        static CharacterDefinition[] LoadStartingCompanions()
        {
            var list = new List<CharacterDefinition>();
            foreach (var info in CompanionRoster.All)
            {
                if (!info.AvailableAtStart)
                {
                    continue;
                }

                var asset = AssetDatabase.LoadAssetAtPath<CharacterDefinition>(
                    $"{DataRoot}/Character_{info.CharacterId}.asset");
                if (asset != null)
                {
                    list.Add(asset);
                }
            }

            return list.ToArray();
        }

        static CompanionCardView BuildCardPrefab(TMP_FontAsset font)
        {
            var root = new GameObject("CompanionCard", typeof(RectTransform), typeof(Image), typeof(Button),
                typeof(VerticalLayoutGroup), typeof(LayoutElement), typeof(CompanionCardView));
            var image = root.GetComponent<Image>();
            image.color = CardColor;
            root.GetComponent<Button>().targetGraphic = image;

            var layout = root.GetComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(16, 16, 20, 20);
            layout.spacing = 8f;
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            var element = root.GetComponent<LayoutElement>();
            element.preferredWidth = 280f;
            element.minWidth = 240f;
            element.preferredHeight = 430f;
            element.flexibleWidth = 1f;

            var name = CreateTmp(root.transform, "Name", font, 28f, TitleColor, TextAlignmentOptions.Center);
            name.gameObject.AddComponent<LayoutElement>().preferredHeight = 40f;

            var race = CreateTmp(root.transform, "Race", font, 20f, HintColor, TextAlignmentOptions.Center);
            race.gameObject.AddComponent<LayoutElement>().preferredHeight = 28f;

            var stats = CreateTmp(root.transform, "Stats", font, 22f, BodyColor, TextAlignmentOptions.MidlineLeft);
            var statsElement = stats.gameObject.AddComponent<LayoutElement>();
            statsElement.preferredHeight = 180f;
            statsElement.flexibleHeight = 1f;

            var view = root.GetComponent<CompanionCardView>();
            Assign(view, "nameLabel", name);
            Assign(view, "raceLabel", race);
            Assign(view, "statsLabel", stats);
            Assign(view, "button", root.GetComponent<Button>());
            Assign(view, "background", image);

            PrefabUtility.SaveAsPrefabAsset(root, CardPath);
            Object.DestroyImmediate(root);
            return AssetDatabase.LoadAssetAtPath<GameObject>(CardPath).GetComponent<CompanionCardView>();
        }

        static void BuildPanelPrefab(TMP_FontAsset font, CompanionCardView cardPrefab)
        {
            var root = new GameObject("CompanionPickPanel", typeof(RectTransform), typeof(Image),
                typeof(CompanionPickView), typeof(CompanionPickController));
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
            panelRect.sizeDelta = new Vector2(1680f, 760f);
            panelRect.anchoredPosition = Vector2.zero;
            panel.GetComponent<Image>().color = OverlayPanel;
            panel.GetComponent<Image>().raycastTarget = true;

            var panelLayout = panel.GetComponent<VerticalLayoutGroup>();
            panelLayout.padding = new RectOffset(36, 36, 24, 24);
            panelLayout.spacing = 12f;
            panelLayout.childAlignment = TextAnchor.UpperCenter;
            panelLayout.childControlWidth = true;
            panelLayout.childControlHeight = true;
            panelLayout.childForceExpandWidth = true;
            panelLayout.childForceExpandHeight = false;

            var title = CreateTmp(panel.transform, "Title", font, 36f, TitleColor, TextAlignmentOptions.Center);
            title.text = "選擇夥伴";
            title.gameObject.AddComponent<LayoutElement>().preferredHeight = 48f;

            var hint = CreateTmp(panel.transform, "Hint", font, 20f, HintColor, TextAlignmentOptions.Center);
            hint.text = "選一位開局同伴。沒選到的之後還會遇見。";
            hint.gameObject.AddComponent<LayoutElement>().preferredHeight = 32f;

            var cards = new GameObject("Cards", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            cards.transform.SetParent(panel.transform, false);
            var cardsLayout = cards.GetComponent<HorizontalLayoutGroup>();
            cardsLayout.spacing = 16f;
            cardsLayout.childAlignment = TextAnchor.MiddleCenter;
            cardsLayout.childControlWidth = true;
            cardsLayout.childControlHeight = true;
            cardsLayout.childForceExpandWidth = false;
            cardsLayout.childForceExpandHeight = true;
            var cardsElement = cards.AddComponent<LayoutElement>();
            cardsElement.flexibleHeight = 1f;
            cardsElement.minHeight = 440f;

            var confirm = BuildWideButton(panel.transform, "Confirm", "確認", font);
            confirm.interactable = false;
            confirm.gameObject.GetComponent<LayoutElement>().preferredHeight = 64f;

            var view = root.GetComponent<CompanionPickView>();
            Assign(view, "cardRoot", cards.GetComponent<RectTransform>());
            Assign(view, "cardPrefab", cardPrefab);
            Assign(view, "confirmButton", confirm);
            Assign(root.GetComponent<CompanionPickController>(), "view", view);

            PrefabUtility.SaveAsPrefabAsset(root, PanelPath);
            Object.DestroyImmediate(root);
        }

        static Button BuildWideButton(Transform parent, string name, string text, TMP_FontAsset font)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.color = ButtonColor;
            var button = go.GetComponent<Button>();
            button.targetGraphic = image;
            go.GetComponent<LayoutElement>().flexibleWidth = 1f;

            var label = CreateTmp(go.transform, "Label", font, 30f, TitleColor, TextAlignmentOptions.Center);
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

        static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null)
            {
                return existing;
            }

            var asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        static void Assign(Object target, string field, Object value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(field).objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void AssignArray(Object target, string field, Object[] values)
        {
            var so = new SerializedObject(target);
            var prop = so.FindProperty(field);
            prop.arraySize = values.Length;
            for (var i = 0; i < values.Length; i++)
            {
                prop.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            }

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
