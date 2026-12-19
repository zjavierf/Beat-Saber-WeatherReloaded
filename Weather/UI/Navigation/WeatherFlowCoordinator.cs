using System;
using BeatSaberMarkupLanguage;
using HMUI;
using Weather.UI.ViewControllers;

namespace Weather.UI.Navigation
{
    internal class WeatherFlowCoordinator : FlowCoordinator
    {
        private EffectListViewController _effectListViewController;
        internal EffectSettingsViewController EffectSettingsViewController;

        protected override void DidActivate(bool firstActivation, bool addedToHierarchy, bool screenSystemEnabling)
        {
            _effectListViewController = BeatSaberUI.CreateViewController<EffectListViewController>();
            EffectSettingsViewController = BeatSaberUI.CreateViewController<EffectSettingsViewController>();

            try
            {
                if (!firstActivation) return;

                SetTitle("Weather");
                showBackButton = true;
                _effectListViewController.FlowCoordinator = this;
                ProvideInitialViewControllers(_effectListViewController);
            }
            catch (Exception ex)
            {
                Plugin.Log.Error(ex);
            }
        }

        public void DismissSelf() => BeatSaberUI.MainFlowCoordinator.DismissFlowCoordinator(this);

        protected override void BackButtonWasPressed(ViewController _) => DismissSelf();

        public void ShowEffectSettings()
        {
            SetRightScreenViewController(EffectSettingsViewController, ViewController.AnimationType.In);
        }
    }
}