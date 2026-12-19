using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Weather.Configuration
{
    internal class EffectConfigEntry
    {
        public readonly string Name;
        public bool ShowInMenu;
        public bool ShowInGame;

        public EffectConfigEntry(string name, bool showInMenu, bool showInGame)
        {
            Name = name;
            ShowInMenu = showInMenu;
            ShowInGame = showInGame;
        }
    }

    internal static class EffectConfig
    {
        private static readonly Dictionary<string, EffectConfigEntry> Entries = new();
        private static readonly string Path = System.IO.Path.GetFullPath(
            System.IO.Path.Combine(IPA.Utilities.UnityGame.UserDataPath, "WeatherMisConfig.txt"));

        private static string Serialize(EffectConfigEntry entry)
        {
            return $"{entry.Name}_{entry.ShowInMenu}_{entry.ShowInGame}";
        }

        private static bool TryDeserialize(string line, out EffectConfigEntry entry)
        {
            entry = null;
            if (string.IsNullOrWhiteSpace(line)) return false;

            var parts = line.Split('_');
            if (parts.Length < 3) return false;
            if (!bool.TryParse(parts[1], out var showInMenu)) return false;
            if (!bool.TryParse(parts[2], out var showInGame)) return false;

            entry = new EffectConfigEntry(parts[0], showInMenu, showInGame);
            return true;
        }

        public static void Write()
        {
            Plugin.Log.Info(Path);
            var lines = Entries.Values.Select(Serialize).ToList();
            foreach (var line in lines)
            {
                Plugin.Log.Info(line);
            }

            File.WriteAllLines(Path, lines);
        }

        public static void Add(EffectConfigEntry entry)
        {
            Entries[entry.Name] = entry;
        }

        public static void Read()
        {
            Entries.Clear();
            if (!File.Exists(Path))
            {
                File.WriteAllText(Path, string.Empty);
                return;
            }

            foreach (var line in File.ReadAllLines(Path))
            {
                if (TryDeserialize(line, out var entry))
                {
                    Entries[entry.Name] = entry;
                }
            }
        }

        public static void WriteToObject(EffectConfigEntry entry)
        {
            Entries[entry.Name] = entry;
            Write();
        }

        public static EffectConfigEntry ReadObject(string name)
        {
            if (Entries.TryGetValue(name, out var entry))
            {
                return entry;
            }

            return new EffectConfigEntry(name, true, true);
        }

        public static bool HasObject(string name)
        {
            return Entries.ContainsKey(name);
        }
    }
}