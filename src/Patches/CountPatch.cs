using System.Reflection;
using EFT.Hideout;
using EFT.InventoryLogic;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace HideoutInProgress;

public class CountPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ItemRequirementPanel), nameof(ItemRequirementPanel.Show));
    }

    [PatchPostfix]
    public static void Postfix(ItemRequirementPanel __instance, Requirement requirement, bool ignoreFulfillment)
    {
        if (requirement is not ItemRequirement itemRequirement)
        {
            return;
        }

        void HideZeroCount()
        {
            if (!ignoreFulfillment && itemRequirement.IntCount > 0)
            {
                return;
            }

            __instance._itemIconViewFactory.SetCounterText(" ");
        }

        HideZeroCount();
        __instance.UI.AddDisposable(itemRequirement.OnFulfillmentChange.Subscribe((Il2CppSystem.Action)HideZeroCount));
    }
}
