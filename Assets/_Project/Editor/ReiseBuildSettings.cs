using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Reise.Editor
{
    /// <summary>
    /// Product scene order in Build Settings: TitleScreen → CharacterSetup → MainGame.
    /// </summary>
    public static class ReiseBuildSettings
    {
        public const string TitleScreenPath = "Assets/Scenes/TitleScreen.unity";
        public const string CharacterSetupPath = "Assets/Scenes/CharacterSetup.unity";
        public const string MainGamePath = "Assets/Scenes/MainGame.unity";

        public static void EnsureProductScenes()
        {
            var ordered = new List<EditorBuildSettingsScene>();
            AddIfPresent(ordered, TitleScreenPath);
            AddIfPresent(ordered, CharacterSetupPath);
            AddIfPresent(ordered, MainGamePath);

            foreach (var existing in EditorBuildSettings.scenes)
            {
                if (existing.path == TitleScreenPath ||
                    existing.path == CharacterSetupPath ||
                    existing.path == MainGamePath)
                {
                    continue;
                }

                ordered.Add(existing);
            }

            EditorBuildSettings.scenes = ordered.ToArray();
            Debug.Log("[Reise] Build Settings：TitleScreen → CharacterSetup → MainGame。");
        }

        static void AddIfPresent(List<EditorBuildSettingsScene> ordered, string path)
        {
            if (File.Exists(path))
            {
                ordered.Add(new EditorBuildSettingsScene(path, true));
            }
        }
    }
}
