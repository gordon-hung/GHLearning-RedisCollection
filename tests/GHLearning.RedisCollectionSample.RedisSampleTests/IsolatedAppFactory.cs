using GHLearning.RedisCollectionSample.RedisHash;
using GHLearning.RedisCollectionSample.RedisList;
using GHLearning.RedisCollectionSample.RedisSample;
using GHLearning.RedisCollectionSample.RedisSample.Controllers;
using GHLearning.RedisCollectionSample.RedisSet;
using GHLearning.RedisCollectionSample.RedisSortedSet;
using GHLearning.RedisCollectionSample.RedisString;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;

namespace GHLearning.RedisCollectionSample.RedisSampleTests;

/// <summary>
/// Hosts the real startup pipeline in memory. No connection to Redis is ever created.
/// </summary>
public sealed class IsolatedAppFactory(string environment = "Development") : WebApplicationFactory<InfoController>
{
	protected override void ConfigureWebHost(IWebHostBuilder builder)
		=> builder
			.UseEnvironment(environment)
			.UseSetting("ConnectionStrings:Redis", "redis.invalid:6379")
			.ConfigureTestServices(services =>
			{
				var redis = new InMemoryRedis();
				services.AddSingleton(Substitute.For<IRedisClientFactory>());
				services.AddSingleton<IRedisStringUtility>(redis);
				services.AddSingleton<IRedisHashUtility>(redis);
				services.AddSingleton<IRedisListUtility>(redis);
				services.AddSingleton<IRedisSetUtility>(redis);
				services.AddSingleton<IRedisSortedSetUtility>(redis);
			});
}
