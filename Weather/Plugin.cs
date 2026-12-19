using System.Reflection;
using HarmonyLib;
using IPA;
using IPA.Config.Stores;
using IPA.Loader;
using UnityEngine;
using UnityEngine.SceneManagement;
using Weather.Components;
using Weather.Configuration;
using Weather.Core;
using Weather.UI.Navigation;
using IPALogger = IPA.Logging.Logger;

namespace Weather
{
    [Plugin(RuntimeOptions.DynamicInit)]
    internal class Plugin
    {
        private const string HarmonyId = "com.FutureMapper.Weather";

        private static bool _hasEmptyTransitioned;
        private static bool _patched;
        private static Harmony _harmony;

        internal static IPALogger Log { get; private set; }
        internal const string Menu = "MainMenu";
        internal const string Game = "GameCore";

        [Init]
        public Plugin(IPALogger logger, PluginMetadata pluginMetadata, IPA.Config.Config config)
        {
            Log = logger;
            PluginConfig.Instance = config.Generated<PluginConfig>();
            PluginConfig.Instance.AudioSfxVolume = Mathf.Clamp(PluginConfig.Instance.AudioSfxVolume, 0f, 1f);
            Log.Info($"{pluginMetadata.Name} {pluginMetadata.HVersion} initialized.");
        }

        [OnStart]
        public void OnApplicationStart()
        {
            _ = typeof(NoteController);
            _ = typeof(BeatSaberMarkupLanguage.Util.MainMenuAwaiter);
            _ = typeof(BeatSaberMarkupLanguage.MenuButtons.MenuButtons);
            _ = typeof(IPA.Config.Config);
            
            SceneManager.activeSceneChanged += SceneChanged;
            EffectConfig.Read();

            if (!_patched)
            {
                _harmony ??= new Harmony(HarmonyId);
                _harmony.PatchAll(Assembly.GetExecutingAssembly());
                _patched = true;
            }

            WeatherMenuManager.Initialize();
        }

        [OnExit]
        public void OnApplicationQuit()
        {
            SceneManager.activeSceneChanged -= SceneChanged;
            WeatherMenuManager.Uninitialize();

            if (_patched && _harmony != null)
            {
                _harmony.UnpatchSelf();
                _patched = false;
            }
        }

        private void SceneChanged(Scene scene, Scene arg2)
        {
            Log.Info(scene.name + " " + arg2.name);
            if (arg2.name == "HealthWarning" && !_hasEmptyTransitioned)
            {
                _hasEmptyTransitioned = true;
                BundleLoader.Load();
            }

            if (!_hasEmptyTransitioned && arg2.name == "EmptyTransition")
            {
                _hasEmptyTransitioned = true;
                BundleLoader.Load();
            }

            switch (arg2.name)
            {
                case Menu:
                    Log.Debug(Menu);
                    MenuSceneActive();
                    break;
                case Game:
                    GameSceneActive();
                    break;
            }
        }

        private void MenuSceneActive()
        {
            WeatherSceneInfo.CurrentScene = SceneManager.GetSceneByName(Menu);
            BundleLoader.WeatherPrefab.GetComponent<WeatherSceneInfo>().SetActiveRefs();
        }

        private static void GameSceneActive()
        {
            WeatherSceneInfo.CurrentScene = SceneManager.GetSceneByName(Game);
            BundleLoader.WeatherPrefab.GetComponent<WeatherSceneInfo>().SetActiveRefs();
        }
    }
}