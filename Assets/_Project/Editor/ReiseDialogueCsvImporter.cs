using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Reise.Core;
using Reise.Data;
using UnityEditor;
using UnityEngine;

namespace Reise.Editor
{
    /// <summary>
    /// Reads a CSV of StoneResultDefinition content and creates/updates the matching assets
    /// under Assets/_Project/Data/. Columns (header row required):
    /// questId,result,dialogueText,emotion,affinityCharacterId,affinityDelta,alignmentDeltaX,alignmentDeltaY
    /// questId blank  -> updates the existing global StoneResult_01..10 asset for that result.
    /// questId filled -> creates/updates a quest-only override, StoneResult_&lt;questId&gt;_&lt;result&gt;.asset.
    /// </summary>
    public static class ReiseDialogueCsvImporter
    {
        const string DataRoot = "Assets/_Project/Data";

        static readonly Dictionary<StoneResult, string> GlobalIndex = new Dictionary<StoneResult, string>
        {
            { StoneResult.Eternity, "01" },
            { StoneResult.Madness, "02" },
            { StoneResult.Calamity, "03" },
            { StoneResult.Ruin, "04" },
            { StoneResult.Martyrdom, "05" },
            { StoneResult.Obsession, "06" },
            { StoneResult.Bliss, "07" },
            { StoneResult.Downfall, "08" },
            { StoneResult.Mercy, "09" },
            { StoneResult.Redemption, "10" },
        };

        [MenuItem("Reise/Runes/Import Dialogue CSV")]
        public static void Import()
        {
            string path = EditorUtility.OpenFilePanel("選擇對話 CSV", "docs/narrative-drafts", "csv");
            if (string.IsNullOrEmpty(path))
            {
                return;
            }

            string content = File.ReadAllText(path, Encoding.UTF8);
            List<List<string>> rows = ParseCsv(content);

            if (rows.Count < 2)
            {
                Debug.LogWarning("[Reise] CSV 沒有資料列（只有表頭或是空檔）。");
                return;
            }

            int created = 0;
            int updated = 0;
            int skipped = 0;

            for (int i = 1; i < rows.Count; i++)
            {
                List<string> cells = rows[i];
                if (cells.Count == 1 && cells[0].Trim().Length == 0)
                {
                    continue;
                }

                if (cells.Count < 8)
                {
                    Debug.LogWarning($"[Reise] 第 {i + 1} 行欄位不足 8 欄，跳過。");
                    skipped++;
                    continue;
                }

                string questId = cells[0].Trim();
                string resultRaw = cells[1].Trim();

                if (!Enum.TryParse(resultRaw, true, out StoneResult result))
                {
                    Debug.LogWarning($"[Reise] 第 {i + 1} 行的 result「{resultRaw}」不是有效的 StoneResult，跳過。");
                    skipped++;
                    continue;
                }

                string assetPath = string.IsNullOrEmpty(questId)
                    ? $"{DataRoot}/StoneResult_{GlobalIndex[result]}.asset"
                    : $"{DataRoot}/StoneResult_{questId}_{result}.asset";

                bool existedBefore = AssetDatabase.LoadAssetAtPath<StoneResultDefinition>(assetPath) != null;
                var asset = LoadOrCreate<StoneResultDefinition>(assetPath);
                asset.result = result;
                asset.resultName = result.ToString();
                asset.dialogueText = cells[2];
                asset.emotion = cells[3];
                asset.dialogueGroupId = questId;
                asset.affinityCharacterId = cells[4].Trim();
                asset.affinityDelta = ParseIntOrZero(cells[5]);
                asset.alignmentDelta = new Vector2(ParseFloatOrZero(cells[6]), ParseFloatOrZero(cells[7]));
                EditorUtility.SetDirty(asset);

                if (existedBefore)
                {
                    updated++;
                }
                else
                {
                    created++;
                }
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[Reise] 對話 CSV 匯入完成：新增 {created} 份、更新 {updated} 份、跳過 {skipped} 行。");
        }

        static int ParseIntOrZero(string raw)
        {
            return int.TryParse(raw.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value) ? value : 0;
        }

        static float ParseFloatOrZero(string raw)
        {
            return float.TryParse(raw.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float value) ? value : 0f;
        }

        /// <summary>
        /// Minimal RFC-4180 parse: quoted fields, "" as an escaped quote, commas/newlines inside quotes
        /// kept literal, CRLF or LF line endings.
        /// </summary>
        static List<List<string>> ParseCsv(string content)
        {
            var rows = new List<List<string>>();
            var row = new List<string>();
            var current = new StringBuilder();
            bool inQuotes = false;
            int i = 0;
            int length = content.Length;

            while (i < length)
            {
                char c = content[i];

                if (inQuotes)
                {
                    if (c == '"')
                    {
                        if (i + 1 < length && content[i + 1] == '"')
                        {
                            current.Append('"');
                            i += 2;
                            continue;
                        }

                        inQuotes = false;
                        i++;
                        continue;
                    }

                    current.Append(c);
                    i++;
                    continue;
                }

                switch (c)
                {
                    case '"':
                        inQuotes = true;
                        i++;
                        continue;
                    case ',':
                        row.Add(current.ToString());
                        current.Clear();
                        i++;
                        continue;
                    case '\r':
                        i++;
                        continue;
                    case '\n':
                        row.Add(current.ToString());
                        current.Clear();
                        rows.Add(row);
                        row = new List<string>();
                        i++;
                        continue;
                    default:
                        current.Append(c);
                        i++;
                        continue;
                }
            }

            if (current.Length > 0 || row.Count > 0)
            {
                row.Add(current.ToString());
                rows.Add(row);
            }

            return rows;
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
    }
}
