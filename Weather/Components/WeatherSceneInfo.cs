using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using Weather.Configuration;
using Weather.Core;
using Weather.Models;

namespace Weather.Components
{
    public class WeatherSceneInfo : MonoBehaviour
    {
        public static Scene CurrentScene;
        private static bool _hasFullSetRefs;

        private static void SyncEffectConfig(Effect eff, bool writeIfMissing)
        {
            var nameToUse = EffectModel.GetNameWithoutSceneName(eff.Desc.effectName);
            if (EffectConfig.HasObject(nameToUse))
            {
                var entry = EffectConfig.ReadObject(nameToUse);
                eff.ShowInMenu = entry.ShowInMenu;
                eff.ShowInGame = entry.ShowInGame;
            }
            else
            {
                EffectConfig.Add(new EffectConfigEntry(nameToUse, eff.ShowInMenu, eff.ShowInGame));
                if (writeIfMissing)
                {
                    EffectConfig.Write();
                }
            }
        }

        public void SetRefs()
        {
            _hasFullSetRefs = true;
            Plugin.Log.Info("SetRefs " + CurrentScene.name);
            var mrs = Resources.FindObjectsOfTypeAll<MeshRenderer>();

            switch (CurrentScene.name)
            {
                case Plugin.Menu:
                    BundleLoader.WeatherPrefab.SetActive(PluginConfig.Instance.EnabledInMenu);
                    break;
                case Plugin.Game:
                    BundleLoader.WeatherPrefab.SetActive(PluginConfig.Instance.EnabledInGameplay);
                    break;
            }

            BundleLoader.Effects.Clear();
            for (var i = 0; i < gameObject.transform.childCount; i++)
            {
                var child = gameObject.transform.GetChild(i);
                child.gameObject.SetActive(true);

                var efd = child.gameObject.GetComponent<EffectDescriptor>();
                if (efd == null) continue;

                foreach (var audioSource in child.gameObject.GetComponentsInChildren<AudioSource>())
                {
                    audioSource.volume = PluginConfig.Instance.AudioSfxVolume;
                }

                efd.gameObject.SetActive(true);
                if (efd.transform.childCount > 0)
                {
                    efd.transform.GetChild(0).gameObject.SetActive(true);
                }

                var eff = new Effect(efd, child.gameObject, PluginConfig.Instance.EnabledEffects.Any(str => str == efd.effectName));
                SyncEffectConfig(eff, writeIfMissing: true);
                eff.SetActiveRefs();
                BundleLoader.Effects.Add(eff);
                eff.SetSceneMaterials(mrs);
            }
        }

        public void SetActiveRefs()
        {
            if (!_hasFullSetRefs)
            {
                SetRefs();
                return;
            }

            var mrs = Resources.FindObjectsOfTypeAll<MeshRenderer>();
            foreach (var eff in BundleLoader.Effects)
            {
                SyncEffectConfig(eff, writeIfMissing: false);
                eff.SetSceneMaterials(mrs);
                eff.SetActiveRefs();
            }
        }
    }
}