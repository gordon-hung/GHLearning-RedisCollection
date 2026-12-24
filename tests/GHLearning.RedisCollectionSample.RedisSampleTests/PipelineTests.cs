using System.Net;

namespace GHLearning.RedisCollectionSample.RedisSampleTests;

public sealed class PipelineTests
{
	[Theory]
	[InlineData("Development", "/live", HttpStatusCode.OK)]
	[InlineData("Development", "/healthz", HttpStatusCode.ServiceUnavailable)] // Redis is not reachable in tests.
	[InlineData("Development", "/api/info", HttpStatusCode.OK)]
	[InlineData("Development", "/openapi/v1.json", HttpStatusCode.OK)]
	[InlineData("Production", "/openapi/v1.json", HttpStatusCode.NotFound)]
	public async Task Endpoint_Responds(string environment, string path, HttpStatusCode expected)
	{
		using var factory = new IsolatedAppFactory(environment);
		using var client = factory.CreateClient();

		using var response = await client.GetAsync(path);

		Assert.Equal(expected, response.StatusCode);
	}

	[Fact]
	public async Task Info_Does_Not_Expose_Connection_Strings()
	{
		using var factory = new IsolatedAppFactory();
		using var client = factory.CreateClient();

		var info = await client.GetStringAsync("/api/info");

		Assert.DoesNotContain("connectionStrings", info, StringComparison.OrdinalIgnoreCase);
	}
}
