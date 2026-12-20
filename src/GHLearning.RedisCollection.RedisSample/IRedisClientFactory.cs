using StackExchange.Redis;

namespace GHLearning.RedisCollection.RedisSample;

public interface IRedisClientFactory
{
	IDatabase GetDatabase();

	ConnectionMultiplexer GetConnectionMultiplexer();
}
