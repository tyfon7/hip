using System.Collections.Generic;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace HideoutInProgress;

internal static class Il2CppHelpers
{
    public static Il2CppReferenceArray<T> ToIl2CppReferenceArray<T>(this IEnumerable<T> source)
        where T : Il2CppSystem.Object
    {
        return new Il2CppReferenceArray<T>(source == null ? [] : [.. source]);
    }

    public static void RollBackAll(this IEnumerable<IItemOperationResult> operations)
    {
        if (operations == null)
        {
            return;
        }

        foreach (var operation in operations)
        {
            operation?.RollBack();
        }
    }

    public static void HandleExceptions(this Task task)
    {
        task.ContinueWith(
            t =>
            {
                if (t.Exception != null)
                {
                    Plugin.Instance.Logger.LogError(t.Exception);
                }
            },
            TaskContinuationOptions.OnlyOnFaulted
        );
    }
}
