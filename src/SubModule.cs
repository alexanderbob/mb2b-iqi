using System;
using Bannerlord.UIExtenderEx;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace ItemQualityIndicator
{
    public class SubModule : MBSubModuleBase
    {
        private UIExtender _uiExtender;

        protected override void OnSubModuleLoad()
        {
            base.OnSubModuleLoad();

            try
            {
                _uiExtender = new UIExtender("ItemQualityIndicator");
                _uiExtender.Register(new[] { typeof(SPItemVMMixin), typeof(ItemSlotPatch) });
            }
            catch (Exception ex)
            {
                InformationManager.DisplayMessage(
                    new InformationMessage($"[ItemQualityIndicator] Failed to load: {ex.Message}", Colors.Red));
            }
        }

        protected override void OnBeforeInitialModuleScreenSetAsRoot()
        {
            base.OnBeforeInitialModuleScreenSetAsRoot();
            // Enable here, when the game world is "ready" for UI patching
            _uiExtender.Enable();
        }

        protected override void OnSubModuleUnloaded()
        {
            base.OnSubModuleUnloaded();
            _uiExtender?.Disable();
        }
    }
}
