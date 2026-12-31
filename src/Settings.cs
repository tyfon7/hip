using System.Collections.Generic;
using System.ComponentModel;
using BepInEx.Configuration;

namespace HideoutInProgress;

internal enum ContributionDisplay
{
    [Description("Owned + Contributed / Total")]
    ShowContributed,
    [Description("Owned / Remaining")]
    ReduceRequired
}

internal class Settings
{
    private const string GeneralSection = "General";

    public static ConfigEntry<ContributionDisplay> DisplayStyle { get; private set; }

    public static void Init(ConfigFile config)
    {
        var configEntries = new List<ConfigEntryBase>();

        configEntries.Add(DisplayStyle = config.Bind(
            GeneralSection,
            "Display Style",
            ContributionDisplay.ShowContributed,
            new ConfigDescription(
                "How to display item requirements that have been contributed to",
                null,
                new ConfigurationManagerAttributes())));

        RecalcOrder(configEntries);
    }

    private static void RecalcOrder(List<ConfigEntryBase> configEntries)
    {
        // Set the Order field for all settings, to avoid unnecessary changes when adding new settings
        int settingOrder = configEntries.Count;
        foreach (var entry in configEntries)
        {
            if (entry.Description.Tags[0] is ConfigurationManagerAttributes attributes)
            {
                attributes.Order = settingOrder;
            }

            settingOrder--;
        }
    }
}