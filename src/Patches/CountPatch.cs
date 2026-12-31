using System.Reflection;
using EFT;
using EFT.Hideout;
using EFT.InventoryLogic;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace HideoutInProgress;

public class CountPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ItemRequirementPanel), nameof(ItemRequirementPanel.Show));
    }

    [PatchPostfix]
    public static void PatchPostfix(ItemRequirementPanel __instance, Requirement requirement, EAreaType areaType, bool ignoreFulfillment)
    {
        if (requirement is not ItemRequirement itemRequirement)
        {
            Plugin.Instance.Log.LogWarning("ItemRequirementPanel was passed a non ItemRequirement?");
            return;
        }

        // Skip money
        if (itemRequirement.Item is Money)
        {
            return;
        }

        // The game resets the text whenever the requirement changes, so bind to run after it each time
        __instance.UI.AddDisposable(itemRequirement.OnFulfillmentChange.Bind(() => UpdateCounterText(__instance, itemRequirement, areaType, ignoreFulfillment)));
    }

    private static void UpdateCounterText(ItemRequirementPanel panel, ItemRequirement itemRequirement, EAreaType areaType, bool ignoreFulfillment)
    {
        // The game already shows the reduced count
        if (Settings.DisplayStyle.Value == ContributionDisplay.ReduceRequired)
        {
            return;
        }

        int contributed = GetContributed(itemRequirement, areaType);

        // If contributions are 0, render as normal
        if (contributed <= 0)
        {
            return;
        }

        // Because the required count was decreased by contributions, add it back for display purposes
        int remaining = itemRequirement.IntCount;
        int total = remaining + contributed;

        // Already under construction, the game just shows everything as provided
        if (ignoreFulfillment)
        {
            panel._itemIconViewFactory.SetCounterText(string.Format("<color=#{1}><b>{0}</b></color>/{0}", total, "C5C3B2"));
            return;
        }

        int owned = Mathf.Clamp(itemRequirement.UserItemsCount, 0, remaining);
        panel._itemIconViewFactory.SetCounterText(string.Format("<color=#{3}><b>{0}</b></color>+{1}/{2}", owned, contributed, total, "C5C3B2"));
    }

    private static int GetContributed(ItemRequirement itemRequirement, EAreaType areaType)
    {
        // Contributions is null if loading failed
        if (HipServer.Contributions == null ||
            !HipServer.Contributions.TryGetValue(areaType, out var contributions) ||
            contributions == null ||
            !contributions.TryGetValue(itemRequirement.TemplateId, out int contributed))
        {
            return 0;
        }

        return contributed;
    }
}
