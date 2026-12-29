using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Soenneker.InteractiveBrokers.Runners.OpenApiClient.Utils;

namespace Soenneker.InteractiveBrokers.Runners.OpenApiClient.Tests;

public sealed class InteractiveBrokersOpenApiClientRunnerTests
{
    [Test]
    public async Task PrioritizesHostedApiAndKeepsGateway()
    {
        JsonObject document = InteractiveBrokersSpecification.Parse("""
            {"servers":[{"url":"https://localhost:5000"},{"url":"https://api.ibkr.com"}]}
            """);
        await Assert.That(document["servers"]![0]!["url"]!.GetValue<string>()).IsEqualTo("https://api.ibkr.com");
        await Assert.That(document["servers"]![1]!["url"]!.GetValue<string>()).IsEqualTo("https://localhost:5000");
    }
}
