using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using UnityEngine;
using Weather.Components;
using Weather.Models;
using Weather.Utils;
using Object = UnityEngine.Object;

namespace Weather.Core
{
    public static class BundleLoader
    {
        public static GameObject WeatherPrefab;
        public static List<Effect> Effects = new();
        public static Sprite DefaultTex;

        private static int _pendingBundles;
        private static int _loadedBundles;

        public static void LoadDefaultCover()
        {
            DefaultTex = ResourceLoader.LoadSpriteFromResources("Weather.Resources.WeatherIcon.png");
        }

        private static void LoadFromFileAsync(string path, Action<AsyncOperation, string> callback)
        {
            if (!File.Exists(path)) return;

            Interlocked.Increment(ref _pendingBundles);
            var bundleAsync = AssetBundle.LoadFromFileAsync(path);
            bundleAsync.allowSceneActivation = true;
            Action<AsyncOperation> action = async => { callback(async, path); };
            bundleAsync.completed += action;
        }

        public static void Load()
        {
            LoadDefaultCover();
            _pendingBundles = 0;
            _loadedBundles = 0;

            WeatherPrefab = new GameObject("Weather", typeof(WeatherSceneInfo));
            Object.DontDestroyOnLoad(WeatherPrefab);
            var effectsPath = Path.Combine(IPA.Utilities.UnityGame.UserDataPath, "Weather", "Effects");

            if (!Directory.Exists(effectsPath))
            {
                Directory.CreateDirectory(effectsPath);
            }

            var paths = Directory.GetFiles(effectsPath, "*.effect");
            foreach (var path in paths)
            {
                LoadFromFileAsync(path, LoadFromBundle);
            }

            if (_pendingBundles == 0)
            {
                Plugin.Log.Info("Loaded 0 effects");
            }
        }

        private static void CompleteBundleLoad()
        {
            var remaining = Interlocked.Decrement(ref _pendingBundles);
            if (remaining <= 0)
            {
                Plugin.Log.Info($"Loaded {_loadedBundles} effects");
            }
        }

        private static void LoadFromBundle(AsyncOperation bundleRequest, string filePath)
        {
            try
            {
                var request = bundleRequest as AssetBundleCreateRequest;
                var bundle = request?.assetBundle;
                if (bundle == null)
                {
                    Plugin.Log.Error($"{Path.GetFileNameWithoutExtension(filePath)} Failed To Load! Bundle was null.");
                    return;
                }

                var json = bundle.LoadAsset<TextAsset>("assets/effectJson.asset");
                var prefabAsset = bundle.LoadAsset<GameObject>("assets/Effect.prefab");
                if (json == null || prefabAsset == null)
                {
                    Plugin.Log.Error($"{Path.GetFileNameWithoutExtension(filePath)} Failed To Load! Missing json or Effect.prefab.");
                    return;
                }

                Sprite cover = DefaultTex;
                var coverPath = "";

                foreach (var path in bundle.GetAllAssetNames())
                {
                    if (path.StartsWith("assets/covers/")) coverPath = path;
                }

                if (coverPath != "")
                {
                    try
                    {
                        var coverTex = bundle.LoadAsset<Texture2D>(coverPath);
                        if (coverTex != null)
                        {
                            cover = Sprite.Create(coverTex, new Rect(0, 0, coverTex.width, coverTex.height), new Vector2(0, 0), 100f);
                        }
                    }
                    catch
                    {
                        cover = DefaultTex;
                    }
                }

                var eff = Object.Instantiate(prefabAsset, WeatherPrefab.transform);
                eff.SetActive(false);
                TempDesc012 efdTemp = null;

                try
                {
                    if (json.text.Contains("WorksInGame"))
                    {
                        efdTemp = JsonUtility.FromJson<TempDesc012>(json.text);
                    }
                    else
                    {
                        var efdOld1 = JsonUtility.FromJson<TempDesc011>(json.text);
                        if (efdOld1 != null)
                        {
                            efdTemp = new TempDesc012(efdOld1.Author, efdOld1.EffectName, efdOld1.WorksInMenu, true);
                        }
                    }
                }
                catch
                {
                    var fileName = Path.GetFileNameWithoutExtension(filePath);
                    Plugin.Log.Error($"{fileName} Failed To Load! Json: {json.text}");
                }

                if (efdTemp == null) return;

                var efd = eff.AddComponent<EffectDescriptor>();
                efd.author = efdTemp.Author;
                efd.effectName = efdTemp.EffectName;
                efd.worksInMenu = efdTemp.WorksInMenu;
                efd.worksInGame = efdTemp.WorksInGame;
                efd.coverImage = cover;

                Interlocked.Increment(ref _loadedBundles);
            }
            finally
            {
                CompleteBundleLoad();
            }
        }
    }
}
