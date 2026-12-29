using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using EFT;
using EFT.Communications;
using EFT.Hideout;
using SPTushonka.Common.Http;

namespace HideoutInProgress;

using LoadPayload = Dictionary<EAreaType, Dictionary<string, int>>;

public static class HipServer
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static async Task<LoadPayload> Load()
    {
        try
        {
            string jsonPayload = await RequestHandler.GetJsonAsync("/hip/load");
            return JsonSerializer.Deserialize<LoadPayload>(jsonPayload, JsonOptions) ?? [];
        }
        catch (Exception ex)
        {
            Plugin.Instance.Logger.LogError("Failed to load: " + ex.ToString());
            NotificationManager.DisplayWarningNotification("Hideout In Progress failed to load - check the server", ENotificationDurationType.Default);
            return [];
        }
    }

    public static async Task<bool> Contribute(EAreaType areaType, HideoutItemReference[] items)
    {
        try
        {
            var requestItems = new List<ContributionItem>(items.Length);
            foreach (var item in items)
            {
                requestItems.Add(new ContributionItem
                {
                    Id = item.Id,
                    Count = item.Count
                });
            }

            var request = new ContributionRequest
            {
                Area = areaType,
                Items = requestItems.ToArray()
            };

            await RequestHandler.PutJsonAsync("/hip/contribute", JsonSerializer.Serialize(request, JsonOptions));
            return true;
        }
        catch (Exception ex)
        {
            Plugin.Instance.Logger.LogError("Failed to contribute: " + ex.ToString());
            NotificationManager.DisplayWarningNotification("Hideout contribution failed - check the server", ENotificationDurationType.Default);
            return false;
        }
    }

    public struct ContributionRequest
    {
        [JsonPropertyName("area")]
        public EAreaType Area { get; set; }

        [JsonPropertyName("items")]
        public ContributionItem[] Items { get; set; }
    }

    public struct ContributionItem
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("count")]
        public int Count { get; set; }
    }
}
