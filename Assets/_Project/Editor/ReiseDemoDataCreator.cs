using System.IO;
using Reise.Core;
using Reise.Data;
using UnityEditor;
using UnityEngine;

namespace Reise.Editor
{
    public static class ReiseDemoDataCreator
    {
        const string DataRoot = "Assets/_Project/Data";

        [MenuItem("Reise/Create Demo Data")]
        public static void CreateDemoData()
        {
            EnsureFolder(DataRoot);

            var crown = CreateCoin("crown", "Crown", new Color(0.85f, 0.7f, 0.2f));
            var greed = CreateCoin("greed", "Greed", new Color(0.55f, 0.15f, 0.15f));
            var redemption = CreateCoin("redemption", "Redemption", new Color(0.2f, 0.55f, 0.75f));

            CreateCharacter("dongri", "Dongri", 40, AffinityLevel.Neutral, "dongri");
            CreateCharacter("lisi", "Lisi", 40, AffinityLevel.Neutral, "lisi");
            CreateCharacter("yvelin", "Yvelin", 60, AffinityLevel.Familiar, "player");
            CreateCharacter("kalia", "Kalia", 20, AffinityLevel.Acquaintance, "player");
            CreateCharacter("masked_demon", "Masked Demon", 0, AffinityLevel.Stranger, string.Empty);

            var qPlayerCrown = CreateQuest("player_crown_trial", "player", 0, "Crown Trial", true, "crown",
                StatType.Attack, 5);
            var qPlayerMeet = CreateQuest("player_meet_dongri", "player", 1, "Meet Dongri", false, string.Empty,
                StatType.Wisdom, 3);
            var qDongriCurse = CreateQuest("dongri_break_curse", "dongri", 0, "Break Curse", true, "redemption",
                StatType.Intelligence, 6);
            var qDongriMoon = CreateQuest("dongri_watch_moon", "dongri", 1, "Watch Moon", false, string.Empty,
                StatType.Attack, 0);
            var qLisiBandits = CreateQuest("lisi_bandits", "lisi", 0, "Frontier Bandits", true, "greed",
                StatType.Attack, 7);
            var qLisiSpar = CreateQuest("lisi_sparring", "lisi", 1, "Sparring", false, string.Empty,
                StatType.Agility, 4);

            CreateLane("player", "Player", new Color(0.25f, 0.45f, 0.85f), "player", qPlayerCrown, qPlayerMeet);
            CreateLane("dongri", "Dongri", new Color(0.55f, 0.25f, 0.75f), "dongri", qDongriCurse, qDongriMoon);
            CreateLane("lisi", "Lisi", new Color(0.75f, 0.35f, 0.25f), "lisi", qLisiBandits, qLisiSpar);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Reise] Demo data created under Assets/_Project/Data/");
        }

        static void EnsureFolder(string path)
        {
            if (!AssetDatabase.IsValidFolder(path))
            {
                var parts = path.Split('/');
                var current = parts[0];
                for (var i = 1; i < parts.Length; i++)
                {
                    var next = $"{current}/{parts[i]}";
                    if (!AssetDatabase.IsValidFolder(next))
                    {
                        AssetDatabase.CreateFolder(current, parts[i]);
                    }

                    current = next;
                }
            }
        }

        static CoinDefinition CreateCoin(string coinId, string displayName, Color color)
        {
            var path = $"{DataRoot}/Coin_{coinId}.asset";
            var asset = LoadOrCreate<CoinDefinition>(path);
            asset.coinId = coinId;
            asset.displayName = displayName;
            asset.iconColor = color;
            EditorUtility.SetDirty(asset);
            return asset;
        }

        static CharacterDefinition CreateCharacter(
            string characterId,
            string displayName,
            int affinity,
            AffinityLevel level,
            string preferredLaneId)
        {
            var path = $"{DataRoot}/Character_{characterId}.asset";
            var asset = LoadOrCreate<CharacterDefinition>(path);
            asset.characterId = characterId;
            asset.displayName = displayName;
            asset.initialAffinity = affinity;
            asset.initialAffinityLevel = level;
            asset.preferredLaneId = preferredLaneId;
            asset.portraitColor = Color.HSVToRGB((characterId.GetHashCode() & 0xFF) / 255f, 0.35f, 0.9f);
            EditorUtility.SetDirty(asset);
            return asset;
        }

        static QuestDefinition CreateQuest(
            string questId,
            string laneId,
            int slotIndex,
            string title,
            bool isTrial,
            string linkedCoinId,
            StatType stat,
            int threshold)
        {
            var path = $"{DataRoot}/Quest_{questId}.asset";
            var asset = LoadOrCreate<QuestDefinition>(path);
            asset.questId = questId;
            asset.laneId = laneId;
            asset.slotIndex = slotIndex;
            asset.title = title;
            asset.isTrial = isTrial;
            asset.linkedCoinId = linkedCoinId;
            asset.requiredStat = stat;
            asset.statThreshold = threshold;
            asset.duration = 1;
            asset.dialogueGroupId = questId;
            EditorUtility.SetDirty(asset);
            return asset;
        }

        static void CreateLane(
            string laneId,
            string displayName,
            Color color,
            string relatedCharacterId,
            params QuestDefinition[] quests)
        {
            var path = $"{DataRoot}/Lane_{laneId}.asset";
            var asset = LoadOrCreate<LaneDefinition>(path);
            asset.laneId = laneId;
            asset.displayName = displayName;
            asset.themeColor = color;
            asset.slotCount = quests.Length;
            asset.relatedCharacterId = relatedCharacterId;
            asset.quests = quests;
            EditorUtility.SetDirty(asset);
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
