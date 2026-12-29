using System.Linq;
using System.Reflection;
using EFT;
using EFT.Hideout;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using SPTushonka.Reflection.Patching;

namespace HideoutInProgress;

// Specifically when called from WishlistManager, remove items with required count of 0 from the enumeration.
// This way they won't be tagged as hideout wishlist
public static class WishlistPatches
{
    private static bool InPatch = false;

    public static void Enable()
    {
        new GetWishlistPatch().Enable();
        new GetHideoutQolItemsPatch().Enable();
        new IsInHideoutQolWishlistPatch().Enable();
        new RequirementsPatch().Enable();
    }

    public class GetWishlistPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(WishlistManager), nameof(WishlistManager.GetWishlist));
        }

        [PatchPrefix]
        public static void Prefix()
        {
            InPatch = true;
        }

        [PatchPostfix]
        public static void Postfix()
        {
            InPatch = false;
        }
    }

    public class GetHideoutQolItemsPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(WishlistManager), nameof(WishlistManager.GetHideoutQolItems));
        }

        [PatchPrefix]
        public static void Prefix()
        {
            InPatch = true;
        }

        [PatchPostfix]
        public static void Postfix()
        {
            InPatch = false;
        }
    }

    public class IsInHideoutQolWishlistPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(WishlistManager), nameof(WishlistManager.IsInHideoutQolWishlist));
        }

        [PatchPrefix]
        public static void Prefix()
        {
            InPatch = true;
        }

        [PatchPostfix]
        public static void Postfix()
        {
            InPatch = false;
        }
    }

    public class RequirementsPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(RelatedRequirements), nameof(RelatedRequirements.GetEnumerator));
        }

        [PatchPrefix]
        public static bool Prefix(RelatedRequirements __instance, ref IEnumerator<Requirement> __result)
        {
            if (!InPatch)
            {
                return true;
            }

            // Normally this function just returns the entire Data. I remove item requirements with count = 0
            var requirements = __instance.Data.Where(r => r is not ItemRequirement itemRequirement || itemRequirement.BaseCount > 0);
            var filtered = new List<Requirement>();
            foreach (var requirement in requirements)
            {
                filtered.Add(requirement);
            }

            __result = filtered.GetEnumerator();
            return false;
        }
    }
}
