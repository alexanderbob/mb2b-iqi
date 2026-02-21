using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.ViewModels;
using TaleWorlds.CampaignSystem.ViewModelCollection.Inventory;
using TaleWorlds.Library;

namespace ItemQualityIndicator
{
    [ViewModelMixin("RefreshValues")]
    public class SPItemVMMixin : BaseViewModelMixin<SPItemVM>
    {
        public SPItemVMMixin(SPItemVM vm) : base(vm) { }

        [DataSourceProperty]
        public string IQI_ModifierId => ViewModel?.ItemRosterElement?.EquipmentElement.ItemModifier?.StringId ?? "";

        [DataSourceProperty]
        public bool IQI_IsItemNotNull => ViewModel?.ItemRosterElement.EquipmentElement.Item != null;
    }
}
