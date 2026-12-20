namespace GHLearning.RedisCollection.RedisSample;

public record RedisClientOptions
{
	public string ConnectionString { get; set; } = "localhost";
}
