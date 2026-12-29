using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using Comfort.Common;
using EFT;
using EFT.Hideout;
using EFT.UI;
using SPTushonka.Reflection.Il2Cpp;
using SPTushonka.Reflection.Patching;

namespace HideoutInProgress;

[BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
[BepInDependency("com.sptushonka.core")]
public class Plugin : BasePlugin
{
    public static Plugin Instance;

    public ManualLogSource Logger => Log;

    public override void Load()
    {
        Instance = this;

        Il2CppInjection.RegisterAll(typeof(Plugin).Assembly, Log);

        new LoadPatch().Enable();
        new ButtonPatch().Enable();
        new CountPatch().Enable();
        new UpgradePatch().Enable();

        WishlistPatches.Enable();

        ModulePatch.Summarise("Hideout In Progress");
    }

    public static bool InRaid()
    {
        var instance = Singleton<AbstractGame>.Instance;
        return instance != null && instance.InRaid;
    }

    public static void WishlistExtendedForceRebuild()
    {
        if (IL2CPPChainloader.Instance.Plugins.ContainsKey("com.zgfuedkx.wishlistextended"))
        {
            Singleton<HideoutRepresentation>.Instance.FireUpdateArea(); // Will invalidate their cache

            // Due to how I patch RelatedRequirements.GetEnumerator and how he patches IsInWishlist/GetWishlist, I need to force
            // WishlistExtended to not just clear its cache but to rebuild it. I need their cache rebuilt from a call to GetWishlist,
            // since that will trigger my logic removing requirements with 0 left
            var _ = ItemUiContext.Instance.WishlistManager.GetWishlist();
        }
    }
}
