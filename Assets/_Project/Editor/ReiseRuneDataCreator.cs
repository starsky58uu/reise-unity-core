using Reise.Core;
using Reise.Data;
using UnityEditor;
using UnityEngine;

namespace Reise.Editor
{
    public static class ReiseRuneDataCreator
    {
        const string DataRoot = "Assets/_Project/Data";

        struct Entry
        {
            public StoneResult Result;
            public string Name;
            public string Text;
            public string Emotion;
            public Vector2 Alignment;
        }

        [MenuItem("Reise/Runes/Create Stone Result Data")]
        public static void CreateStoneResultData()
        {
            EnsureFolder(DataRoot);

            var entries = new[]
            {
                new Entry { Result = StoneResult.Eternity, Name = "Eternity", Text = "[Eternity] I will drag everyone down with me.", Emotion = "doom", Alignment = new Vector2(-2f, -1f) },
                new Entry { Result = StoneResult.Madness, Name = "Madness", Text = "[Madness] Blood is the only truth.", Emotion = "rage", Alignment = new Vector2(-2f, 1f) },
                new Entry { Result = StoneResult.Calamity, Name = "Calamity", Text = "[Calamity] Let it all turn to dust.", Emotion = "ruin", Alignment = new Vector2(-1f, 1f) },
                new Entry { Result = StoneResult.Ruin, Name = "Ruin", Text = "[Ruin] I want nothing.", Emotion = "empty", Alignment = new Vector2(0f, -1f) },
                new Entry { Result = StoneResult.Martyrdom, Name = "Martyrdom", Text = "[Martyrdom] For them, I will pay the price.", Emotion = "sacrifice", Alignment = new Vector2(1f, 1f) },
                new Entry { Result = StoneResult.Obsession, Name = "Obsession", Text = "[Obsession] You are all mine.", Emotion = "possess", Alignment = new Vector2(-1f, 0f) },
                new Entry { Result = StoneResult.Bliss, Name = "Bliss", Text = "[Bliss] This moment is enough.", Emotion = "joy", Alignment = new Vector2(0f, 1f) },
                new Entry { Result = StoneResult.Downfall, Name = "Downfall", Text = "[Downfall] I cannot face this anymore.", Emotion = "sink", Alignment = new Vector2(-1f, -1f) },
                new Entry { Result = StoneResult.Mercy, Name = "Mercy", Text = "[Mercy] I forgive you.", Emotion = "mercy", Alignment = new Vector2(2f, 0f) },
                new Entry { Result = StoneResult.Redemption, Name = "Redemption", Text = "[Redemption] Go find your own path.", Emotion = "redemption", Alignment = new Vector2(2f, 2f) },
            };

            for (var i = 0; i < entries.Length; i++)
            {
                var e = entries[i];
                var index = (i + 1).ToString("00");
                var path = $"{DataRoot}/StoneResult_{index}.asset";
                var asset = LoadOrCreate<StoneResultDefinition>(path);
                asset.result = e.Result;
                asset.resultName = e.Name;
                asset.dialogueText = e.Text;
                asset.emotion = e.Emotion;
                asset.alignmentDelta = e.Alignment;
                asset.affinityCharacterId = string.Empty;
                asset.affinityDelta = 0;
                EditorUtility.SetDirty(asset);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Reise] Created 10 StoneResultDefinition assets.");
        }

        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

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
