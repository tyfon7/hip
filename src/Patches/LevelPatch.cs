using System.Reflection;
using EFT.Hideout;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace HideoutInProgress;

// Contributions are for the next level only, so forget them once the area levels up
public class LevelPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(AreaData), nameof(AreaData.SetCurrentLevel));
    }

    [PatchPrefix]
    public static void Prefix(AreaData __instance, int level)
    {
        // Sometimes this gets called on the current level, do nothing in that case
        if (level == __instance.CurrentLevel)
        {
            return;
        }

        HipServer.Contributions?.Remove(__instance.Template.Type);
    }
}
