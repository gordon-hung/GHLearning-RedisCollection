using StackExchange.Redis;

namespace GHLearning.RedisCollectionSample.RedisSample;

public interface IRedisClientFactory
{
	IDatabase GetDatabase();

	ConnectionMultiplexer GetConnectionMultiplexer();
}
