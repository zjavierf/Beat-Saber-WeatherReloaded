using Weather.Configuration;
using Weather.Models;

namespace Weather.Core
{
    internal static class EffectModel
    {
        public static Effect GetEffectByName(string name)
        {
            foreach (var e in BundleLoader.Effects)
            {
                if (e.Desc.effectName == name) return e;
            }

            return null;
        }

        public static bool GetEffectEnabledByName(string name)
        {
            return PluginConfig.Instance.EnabledEffects.Contains(GetNameWithoutSceneName(name));
        }

        private static bool IsEffectSeparateType(string name)
        {
            if (name == null) return false;
            Plugin.Log.Debug("{IsEffectSeparateType} " + name + (name.EndsWith("Menu") || name.EndsWith("Game")));
            return name.EndsWith("Menu") || name.EndsWith("Game");
        }

        public static bool IsEffectSeparateType(this Effect eff) => IsEffectSeparateType(eff.Desc.effectName);

        public static string GetNameWithoutSceneName(string name)
        {
            if (!IsEffectSeparateType(name)) return name;
            return name.Substring(0, name.Length - 4);
        }

        public static string GetNameWithoutSceneName(this Effect eff) => GetNameWithoutSceneName(eff.Desc.effectName);

        private static void SetConfigEnabled(string name, bool value)
        {
            if (value)
            {
                PluginConfig.Instance.AddEffect(name);
            }
            else
            {
                PluginConfig.Instance.EnabledEffects.Remove(name);
            }
        }

        public static void EnableEffect(string name, bool value)
        {
            var baseName = GetNameWithoutSceneName(name);
            SetConfigEnabled(baseName, value);

            if (IsEffectSeparateType(name))
            {
                Plugin.Log.Info(baseName + " Is Independent " + name);
                var effGame = GetEffectByName(baseName + "Game");
                var effMenu = GetEffectByName(baseName + "Menu");

                if (effGame != null)
                {
                    effGame.Enabled = value;
                    effGame.SetActiveRefs();
                }

                if (effMenu != null)
                {
                    effMenu.Enabled = value;
                    effMenu.SetActiveRefs();
                }

                return;
            }

            var eff = GetEffectByName(name);
            if (eff == null) return;
            eff.Enabled = value;
            eff.SetActiveRefs();
        }
    }
}