using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace ItemQualityIndicator
{
    public class ItemQualityWidget : ImageWidget
    {
        public ItemQualityWidget(UIContext context) : base(context) { }

        private string _modifierId;

        [Editor(false)]
        public string ModifierId
        {
            get => _modifierId;
            set
            {
                if (_modifierId != value)
                {
                    _modifierId = value;
                    OnPropertyChanged(value, "ModifierId");
                    UpdateColor();
                }
            }
        }

        private void UpdateColor()
        {
            if (string.IsNullOrEmpty(ModifierId))
            {
                IsVisible = false;
                return;
            }

            IsVisible = true;
            Color = ItemQualityConfig.GetColorForModifier(ModifierId);
        }
    }
}
