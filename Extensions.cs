using System.Linq;
using EFT.InventoryLogic;

namespace HideoutInProgress;

public static class Extensions
{
    public static Item GetRootItemNotEquipment(this Item item)
    {
        var current = item;
        while (current?.Parent?.Container?.ParentItem != null)
        {
            var parent = current.Parent.Container.ParentItem;
            if (parent is InventoryEquipment)
            {
                return current;
            }

            current = parent;
        }

        return current ?? item;
    }

    public static Item GetRootItemNotEquipment(this ItemAddress itemAddress)
    {
        if (itemAddress.Container == null || itemAddress.Container.ParentItem == null)
        {
            return null;
        }

        return itemAddress.Container.ParentItem.GetRootItemNotEquipment();
    }
}
