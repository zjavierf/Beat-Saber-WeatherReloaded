using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Weather.Components;
using Weather.Core;

namespace Weather.Models
{
    public class Effect
    {
        public EffectDescriptor Desc { get; private set; }
        private GameObject GameObject { get; set; }
        public bool Enabled { get; set; }

        public bool ShowInMenu { get; set; } = true;
        public bool ShowInGame { get; set; } = true;

        public Effect(EffectDescriptor effectDescriptor, GameObject gameObject, bool enabled)
        {
            Desc = effectDescriptor;
            GameObject = gameObject;
            Enabled = enabled;
        }

        public void SetActiveRefs(bool force = false)
        {
            Plugin.Log.Info("Setting Active Refs " + Desc.effectName + " " + WeatherSceneInfo.CurrentScene.name);
            Enabled = EffectModel.GetEffectEnabledByName(Desc.effectName) || force;
            if (!Enabled)
            {
                GameObject.SetActive(false);
                return;
            }

            switch (WeatherSceneInfo.CurrentScene.name)
            {
                case Plugin.Menu:
                    Plugin.Log.Info(Desc.effectName + (Desc.worksInMenu && ShowInMenu));
                    GameObject.SetActive(Desc.worksInMenu && ShowInMenu);
                    break;
                case Plugin.Game:
                    Plugin.Log.Info(Desc.effectName + (Desc.worksInGame && ShowInGame));
                    GameObject.SetActive(Desc.worksInGame && ShowInGame);
                    break;
            }
        }

        private MeshRenderer GetNotesShaderRenderer()
        {
            if (GameObject == null || GameObject.transform.childCount == 0) return null;
            var grab = GameObject.transform.GetChild(0).Find("NotesShader");
            return grab != null ? grab.GetComponent<MeshRenderer>() : null;
        }

        private static bool IsTargetRenderer(MeshRenderer mr)
        {
            if (mr == null || mr.sharedMaterial == null) return false;
            var matName = mr.sharedMaterial.name;
            var goName = mr.gameObject.name;
            return matName.Contains("Note") || goName.Contains("building") || goName.Contains("speaker");
        }

        public void SetSceneMaterials(IEnumerable<MeshRenderer> renderers = null)
        {
            if (GetNotesShaderRenderer() == null) return;

            var mrs = renderers ?? Resources.FindObjectsOfTypeAll<MeshRenderer>();
            foreach (var mr in mrs)
            {
                if (!IsTargetRenderer(mr)) continue;
                TrySetNoteMaterial(mr);
            }
        }

        public void RemoveSceneMaterials(IEnumerable<MeshRenderer> renderers = null)
        {
            if (GetNotesShaderRenderer() == null) return;

            var mrs = renderers ?? Resources.FindObjectsOfTypeAll<MeshRenderer>();
            foreach (var mr in mrs)
            {
                if (!IsTargetRenderer(mr)) continue;

                var mats = mr.sharedMaterials;
                if (mats == null || mats.Length <= 1) continue;

                var updated = mats.ToList();
                updated.RemoveAt(1);
                mr.sharedMaterials = updated.ToArray();
            }
        }

        public void TrySetNoteMaterial(MeshRenderer mr)
        {
            if (!Enabled) return;
            var shaderRenderer = GetNotesShaderRenderer();
            if (shaderRenderer == null || mr == null) return;

            var noteMaterial = shaderRenderer.sharedMaterial;
            var mats = mr.sharedMaterials;
            if (mats == null || mats.Length != 1) return;

            mr.sharedMaterials = new[] { mats[0], noteMaterial };
        }
    }
}