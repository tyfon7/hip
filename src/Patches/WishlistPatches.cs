using System.Linq;
using System.Reflection;
using EFT;
using EFT.Hideout;
using HarmonyLib;
using SPTushonka.Reflection.Il2Cpp;
using SPTushonka.Reflection.Patching;

namespace HideoutInProgress;

// Specifically when called from WishlistManager, remove items with required count of 0 from the enumeration. 
// This way they won't be tagged as hideout wishlist
public static class WishlistPatches
{
    private static bool InPatch = false;

    public static void Enable()
    {
        new IsInHideoutWishlistPatch().Enable();
        new GetWishlistPatch().Enable();
        new RequirementsPatch().Enable();
    }

    public class IsInHideoutWishlistPatch : ModulePatch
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

    public class RequirementsPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(RelatedRequirements), nameof(RelatedRequirements.GetEnumerator));
        }

        [PatchPrefix]
        public static bool Prefix(RelatedRequirements __instance, ref Il2CppCollections.IEnumerator<Requirement> __result)
        {
            if (!InPatch)
            {
                return true;
            }

            // Normally this function just returns the entire Data. I remove item requirements with count = 0
            var requirements = __instance.Data.Where(r => r is not ItemRequirement itemRequirement || itemRequirement.BaseCount > 0);

            __result = requirements.ToIl2CppList().Cast<Il2CppCollections.IEnumerable<Requirement>>().GetEnumerator();
            return false;
        }
    }
}