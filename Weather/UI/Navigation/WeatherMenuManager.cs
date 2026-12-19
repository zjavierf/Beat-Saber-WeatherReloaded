using BeatSaberMarkupLanguage;
using BeatSaberMarkupLanguage.MenuButtons;
using BeatSaberMarkupLanguage.Util;

namespace Weather.UI.Navigation
{
    internal static class WeatherMenuManager
    {
        private static MenuButton _menuButton;
        private static WeatherFlowCoordinator _flowCoordinator;

        internal static void Initialize()
        {
            MainMenuAwaiter.MainMenuInitializing -= RegisterMenuButton;
            MainMenuAwaiter.MainMenuInitializing += RegisterMenuButton;
        }

        internal static void Uninitialize()
        {
            MainMenuAwaiter.MainMenuInitializing -= RegisterMenuButton;

            if (_menuButton != null && MenuButtons.Instance != null)
            {
                MenuButtons.Instance.UnregisterButton(_menuButton);
                _menuButton = null;
            }

            _flowCoordinator = null;
        }

        private static void RegisterMenuButton()
        {
            if (_menuButton != null)
            {
                return;
            }

            _menuButton = new MenuButton("Weather", "Configure weather effects", Present);
            MenuButtons.Instance.RegisterButton(_menuButton);
        }

        private static void Present()
        {
            if (BeatSaberUI.MainFlowCoordinator == null)
            {
                return;
            }

            _flowCoordinator ??= BeatSaberUI.CreateFlowCoordinator<WeatherFlowCoordinator>();
            BeatSaberUI.MainFlowCoordinator.PresentFlowCoordinator(_flowCoordinator);
        }
    }
}