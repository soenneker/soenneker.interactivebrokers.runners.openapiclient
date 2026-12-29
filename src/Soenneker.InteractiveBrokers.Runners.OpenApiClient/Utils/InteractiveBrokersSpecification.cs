using System.Text.Json.Nodes;

namespace Soenneker.InteractiveBrokers.Runners.OpenApiClient.Utils;

internal static class InteractiveBrokersSpecification
{
    public static JsonObject Parse(string source)
    {
        JsonObject document = JsonNode.Parse(source)!.AsObject();
        // Keep the gateway and sandbox available while making the hosted Web API the default.
        JsonArray servers = document["servers"]!.AsArray();
        for (int i = 0; i < servers.Count; i++)
        {
            if (servers[i]?["url"]?.GetValue<string>() != "https://api.ibkr.com")
                continue;

            JsonNode? production = servers[i];
            servers.RemoveAt(i);
            servers.Insert(0, production);
            break;
        }
        return document;
    }
}
