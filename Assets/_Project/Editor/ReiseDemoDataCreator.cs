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

            var qPlayerCrown = CreateQuest("player_crown_trial", "player", 0, "王權試煉", true, "crown",
                StatType.Attack, 5,
                "你走上王權試煉的格子。殿裡只剩一把空椅子和一枚還沒進場的硬幣。\n衛士盯著你的手。這不是旁觀的時刻。",
                "王冠試煉。通過才把那枚硬幣往前推。");
            var qPlayerMeet = CreateQuest("player_meet_dongri", "player", 1, "認識冬日", false, string.Empty,
                StatType.Wisdom, 3,
                "冬日站在陰影裡，像在等你先開口。\n他沒有笑。血緣和黑魔法從來不是一件輕鬆的事。",
                "哥哥在這條線上等你。沒有硬幣，只是見面。");
            var qDongriCurse = CreateQuest("dongri_break_curse", "dongri", 0, "破解禁咒", true, "redemption",
                StatType.Intelligence, 6,
                "禁咒寫在冬日的線上，字跡像還在長。\n你若解不開，銀盤只會更擠。",
                "冬日線上的禁咒。解不開，銀盤會更擠。");
            var qDongriMoon = CreateQuest("dongri_watch_moon", "dongri", 1, "看月亮", false, string.Empty,
                StatType.Attack, 0,
                "今晚沒有判定。月亮很高，冬日也不說話。\n有些親近，只是坐在旁邊就夠了。",
                "今晚沒有判定。坐在旁邊看月亮就夠了。");
            var qLisiBandits = CreateQuest("lisi_bandits", "lisi", 0, "邊境剿匪", true, "greed",
                StatType.Attack, 7,
                "邊境的風裡有金屬味。黎斯把刀橫在身前，等你一起上。\n這是貪婪那枚硬幣的試煉。",
                "黎斯的貪婪試煉。邊境有刀與風。");
            var qLisiSpar = CreateQuest("lisi_sparring", "lisi", 1, "練劍", false, string.Empty,
                StatType.Agility, 4,
                "黎斯丟來一柄練習劍，沒有客套。\n比過之後，他才肯把你當成能並肩的人。",
                "跟黎斯練一場。比過才算並肩。");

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
            int threshold,
            string narrationText,
            string previewText)
        {
            var path = $"{DataRoot}/Quest_{questId}.asset";
            var asset = LoadOrCreate<QuestDefinition>(path);
            asset.questId = questId;
            asset.laneId = laneId;
            asset.slotIndex = slotIndex;
            asset.title = title;
            asset.narrationText = narrationText;
            asset.previewText = previewText;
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
