using System;
using System.Collections.Generic;
using System.Linq;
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
    public static LoadPayload Contributions = [];

    public static async Task<LoadPayload> Load()
    {
        try
        {
            string jsonPayload = await RequestHandler.GetJsonAsync("/hip/load");
            var result = JsonSerializer.Deserialize<LoadPayload>(jsonPayload);
            Contributions = result;
            return result;
        }
        catch (Exception ex)
        {
            Plugin.Instance.Log.LogError("Failed to load: " + ex.ToString());
            NotificationManager.DisplayWarningNotification("Hideout In Progress failed to load - check the server");
            return [];
        }
    }

    public static async Task<bool> Contribute(EAreaType areaType, IEnumerable<HideoutItemReference> items)
    {
        try
        {
            var request = new ContributionRequest()
            {
                Area = areaType,
                Items = items.Select(i => new ContributionItem { Id = i.Id, Count = i.Count }).ToArray()
            };

            await RequestHandler.PutJsonAsync("/hip/contribute", JsonSerializer.Serialize(request));

            foreach (var item in items)
            {
                if (!Contributions.TryGetValue(areaType, out var areaContributions))
                {
                    areaContributions = Contributions[areaType] = [];
                }

                if (!areaContributions.TryGetValue(item.TemplateId, out int currentCount))
                {
                    currentCount = areaContributions[item.TemplateId] = 0;
                }

                areaContributions[item.TemplateId] = currentCount + item.Count;
            }

            return true;
        }
        catch (Exception ex)
        {
            Plugin.Instance.Log.LogError("Failed to contribute: " + ex.ToString());
            NotificationManager.DisplayWarningNotification("Hideout contribution failed - check the server");
            return false;
        }
    }

    public struct ContributionItem
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("count")]
        public int Count { get; set; }
    }

    public struct ContributionRequest
    {
        [JsonPropertyName("area")]
        public EAreaType Area { get; set; }

        [JsonPropertyName("items")]
        public ContributionItem[] Items { get; set; }
    }
}
