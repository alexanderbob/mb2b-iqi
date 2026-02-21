using TaleWorlds.Library;

namespace ItemQualityIndicator
{
    public static class ItemQualityConfig
    {
        // Colors use ARGB hex format: 0xAARRGGBB
        public static readonly Color Crude      = Color.FromUint(0xFF999999); // Grey
        public static readonly Color Rough      = Color.FromUint(0xFF66CC66); // Green
        public static readonly Color Fine       = Color.FromUint(0xFF9966CC); // Purple
        public static readonly Color Masterwork = Color.FromUint(0xFFFFD700); // Gold
        public static readonly Color Legendary  = Color.FromUint(0xFFFF6600); // Orange

        public static Color GetColorForModifier(string modifierId)
        {
            return modifierId?.ToLower() switch
            {
                "crude"      => Crude,
                "rough"      => Rough,
                "fine"       => Fine,
                "masterwork" => Masterwork,
                "legendary"  => Legendary,
                _            => Color.FromUint(0x00000000)
            };
        }
    }
}
