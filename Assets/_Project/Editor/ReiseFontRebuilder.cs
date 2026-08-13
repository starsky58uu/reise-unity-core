using TMPro;
using UnityEditor;
using UnityEngine;

namespace Reise.Editor
{
    /// <summary>
    /// Rebuilds the Traditional Chinese atlas from characters.txt without opening Font Asset Creator.
    /// Add missing glyphs to that file and run this again.
    /// </summary>
    public static class ReiseFontRebuilder
    {
        const string FontAssetPath = "Assets/_Project/UI/Fonts/NotoSansTC-VariableFont_wght SDF.asset";
        const string CharacterFilePath = "Assets/_Project/UI/Fonts/characters.txt";

        [MenuItem("Reise/Fonts/Rebuild Chinese Atlas")]
        public static void RebuildChineseAtlas()
        {
            TMP_FontAsset fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath);

            if (fontAsset == null)
            {
                Debug.LogError($"[字型] 找不到字型資產：{FontAssetPath}");
                return;
            }

            TextAsset characterFile = AssetDatabase.LoadAssetAtPath<TextAsset>(CharacterFilePath);

            if (characterFile == null)
            {
                Debug.LogError($"[字型] 找不到字元清單：{CharacterFilePath}");
                return;
            }

            string characters = characterFile.text.Replace("\r", string.Empty).Replace("\n", string.Empty);

            if (string.IsNullOrEmpty(characters))
            {
                Debug.LogError("[字型] 字元清單是空的。");
                return;
            }

            // TryAddCharacters only renders new glyphs while the atlas is dynamic.
            fontAsset.atlasPopulationMode = AtlasPopulationMode.Dynamic;
            fontAsset.isMultiAtlasTexturesEnabled = true;
            fontAsset.ClearFontAssetData(true);

            bool added = fontAsset.TryAddCharacters(characters, out string missing);

            EditorUtility.SetDirty(fontAsset);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            int count = fontAsset.characterTable != null ? fontAsset.characterTable.Count : 0;

            if (!added)
            {
                Debug.LogError($"[字型] 重建失敗，目前 {count} 字。");
                return;
            }

            if (string.IsNullOrEmpty(missing))
            {
                Debug.Log($"[字型] 重建完成，共 {count} 字，沒有缺字。");
                return;
            }

            Debug.LogWarning($"[字型] 重建完成，共 {count} 字。字型檔本身缺少這些字：{missing}");
        }
    }
}
