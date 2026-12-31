using EFT.Hideout;

namespace HideoutInProgress;

public static class HideoutExtensions
{
    public static void FireUpdateArea(this HideoutRepresentation hideout)
    {
        hideout.OnAreaUpdatedField?.Invoke();
    }
}
