using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs2;

namespace ItemQualityIndicator
{
    [PrefabExtension("InventoryItemTuple", "//BrushListPanel//Widget[@Id='Body']//InventoryImageIdentifierWidget")]
    public class ItemSlotPatch : PrefabExtensionInsertPatch
    {
        public override InsertType Type => InsertType.Replace;

        [PrefabExtensionFileName]
        public string GetPatchFilename() => "Patches/ItemSlotPatch.xml";
    }
}

