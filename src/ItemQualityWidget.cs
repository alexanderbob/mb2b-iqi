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
            Color = ModifierId.ToLower() switch
            {
                ""           => new Color(128, 128, 128, 1),
                "crude"      => Color.FromUint(0xFF999999), // Grey
                "rough"      => Color.FromUint(0xFF66CC66), // Green
                "fine"       => Color.FromUint(0xFF9966CC), // Purple
                "masterwork" => Color.FromUint(0xFFFFD700), // Gold
                "legendary"  => Color.FromUint(0xFFFF6600), // Orange
                _            => new Color(0, 0, 0, 1)      // Transparent
            };
        }
    }
}
