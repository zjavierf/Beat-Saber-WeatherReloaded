using System.Collections.Generic;
using BeatSaberMarkupLanguage.Attributes;
using BeatSaberMarkupLanguage.Components;
using BeatSaberMarkupLanguage.ViewControllers;
using HMUI;
using Weather.Core;
using Weather.Models;
using Weather.UI.Navigation;

namespace Weather.UI.ViewControllers
{
    internal class EffectListViewController : BSMLResourceViewController
    {
        public override string ResourceName => "Weather.UI.BSML.EffectList.bsml";
        public WeatherFlowCoordinator FlowCoordinator;

        [UIComponent("effectList")]
        public CustomListTableData customListTableData;

        private readonly List<Effect> _effsInTable = new();
        private readonly HashSet<string> _multiTypeAdded = new();

        [UIAction("effectSelect")]
        public void Select(TableView table, int row)
        {
            FlowCoordinator.ShowEffectSettings();
            FlowCoordinator.EffectSettingsViewController.SetData(_effsInTable[row]);
        }

        [UIAction("#post-parse")]
        public void SetupList()
        {
            _effsInTable.Clear();
            _multiTypeAdded.Clear();
            customListTableData.TableView.ClearSelection();
            customListTableData.Data.Clear();

            foreach (var effect in BundleLoader.Effects)
            {
                var displayName = effect.GetNameWithoutSceneName();
                if (effect.IsEffectSeparateType() && !_multiTypeAdded.Add(displayName))
                {
                    continue;
                }

                _effsInTable.Add(effect);
                var customCellInfo = new CustomListTableData.CustomCellInfo(
                    displayName,
                    effect.Desc.author,
                    effect.Desc.coverImage);
                customListTableData.Data.Add(customCellInfo);
            }

            customListTableData.TableView.ReloadData();
            customListTableData.TableView.selectionType = TableViewSelectionType.Single;
        }

        protected override void DidActivate(bool firstActivation, bool addedToHierarchy, bool screenSystemEnabling)
        {
            base.DidActivate(firstActivation, addedToHierarchy, screenSystemEnabling);
            customListTableData.TableView.ClearSelection();
            customListTableData.TableView.selectionType = TableViewSelectionType.Single;
        }
    }
}