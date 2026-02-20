using Bannerlord.UIExtenderEx;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace ItemQualityIndicator
{
    public class SubModule : MBSubModuleBase
    {
        private UIExtender _uiExtender;

        protected override void OnSubModuleLoad()
        {
            base.OnSubModuleLoad();

            _uiExtender = new UIExtender("ItemQualityIndicator");
            _uiExtender.Register(new [] { typeof(SPItemVMMixin), typeof(ItemSlotPatch) });
        }

        protected override void OnBeforeInitialModuleScreenSetAsRoot()
        {
            base.OnBeforeInitialModuleScreenSetAsRoot();
            // Enable here, when the game world is "ready" for UI patching
            _uiExtender.Enable();
        }
    }
}
