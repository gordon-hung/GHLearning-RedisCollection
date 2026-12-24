using System.Collections.Concurrent;
using GHLearning.RedisCollectionSample.RedisHash;
using GHLearning.RedisCollectionSample.RedisList;
using GHLearning.RedisCollectionSample.RedisSet;
using GHLearning.RedisCollectionSample.RedisSortedSet;
using GHLearning.RedisCollectionSample.RedisString;
using StackExchange.Redis;

namespace GHLearning.RedisCollectionSample.RedisSampleTests;

/// <summary>
/// Keeps the data of every Redis type inside this process, so the API can run without a Redis server.
/// </summary>
internal sealed class InMemoryRedis : IRedisStringUtility, IRedisHashUtility, IRedisListUtility, IRedisSetUtility, IRedisSortedSetUtility
{
	private readonly ConcurrentDictionary<string, object> _data = new();

	private T Get<T>(RedisKey key) where T : new() => (T)_data.GetOrAdd(key.ToString(), _ => new T());

	public Task KeyDeleteAsync(RedisKey key, CommandFlags flags = CommandFlags.None, CancellationToken cancellationToken = default)
		=> Task.FromResult(_data.TryRemove(key.ToString(), out _));

	public Task<bool> KeyExistsAsync(RedisKey key, CancellationToken cancellationToken = default)
		=> Task.FromResult(_data.ContainsKey(key.ToString()));

	public Task StringSetAsync(RedisKey key, RedisValue value, TimeSpan? expiry = null, bool keepTtl = false, When when = When.Always, CommandFlags flags = CommandFlags.None, CancellationToken cancellationToken = default)
		=> Task.FromResult(_data[key.ToString()] = value);

	public Task<RedisValue> StringGetAsync(RedisKey key, CancellationToken cancellationToken = default)
		=> Task.FromResult(_data.TryGetValue(key.ToString(), out var value) ? (RedisValue)value : RedisValue.Null);

	public Task HashSetAsync(RedisKey key, HashEntry[] hashFields, CommandFlags flags = CommandFlags.None, CancellationToken cancellationToken = default)
	{
		foreach (var field in hashFields)
		{
			Get<Dictionary<RedisValue, RedisValue>>(key)[field.Name] = field.Value;
		}

		return Task.CompletedTask;
	}

	public Task<HashEntry[]> HashGetAllAsync(RedisKey key, CommandFlags flags = CommandFlags.None, CancellationToken cancellationToken = default)
		=> Task.FromResult(_data.TryGetValue(key.ToString(), out var value)
			? ((Dictionary<RedisValue, RedisValue>)value).Select(x => new HashEntry(x.Key, x.Value)).ToArray()
			: []);

	public Task<long> ListRightPushAsync(RedisKey key, RedisValue value, When when = When.Always, CommandFlags flags = CommandFlags.None, CancellationToken cancellationToken = default)
	{
		var list = Get<List<RedisValue>>(key);
		list.Add(value);
		return Task.FromResult((long)list.Count);
	}

	public Task<long> ListRemoveAsync(RedisKey key, RedisValue value, long count = 0, CommandFlags flags = CommandFlags.None, CancellationToken cancellationToken = default)
		=> Task.FromResult((long)Get<List<RedisValue>>(key).RemoveAll(x => x == value));

	public Task<RedisValue[]> ListRangeAsync(RedisKey key, long start = 0, long stop = -1, CommandFlags flags = CommandFlags.None, CancellationToken cancellationToken = default)
		=> Task.FromResult(Get<List<RedisValue>>(key).ToArray());

	public Task ListSetByIndexAsync(RedisKey key, long index, RedisValue value, CommandFlags flags = CommandFlags.None, CancellationToken cancellationToken = default)
		=> Task.FromResult(Get<List<RedisValue>>(key)[(int)index] = value);

	public Task<bool> SetAddAsync(RedisKey key, RedisValue value, CommandFlags flags = CommandFlags.None, CancellationToken cancellationToken = default)
		=> Task.FromResult(Get<HashSet<RedisValue>>(key).Add(value));

	public Task<bool> SetRemoveAsync(RedisKey key, RedisValue value, CommandFlags flags = CommandFlags.None, CancellationToken cancellationToken = default)
		=> Task.FromResult(Get<HashSet<RedisValue>>(key).Remove(value));

	public Task<RedisValue[]> SetMembersAsync(RedisKey key, CommandFlags flags = CommandFlags.None, CancellationToken cancellationToken = default)
		=> Task.FromResult(Get<HashSet<RedisValue>>(key).ToArray());

	public Task<bool> SortedSetAddAsync(RedisKey key, RedisValue member, double score, SortedSetWhen when = SortedSetWhen.Always, CommandFlags flags = CommandFlags.None, CancellationToken cancellationToken = default)
		=> Task.FromResult(Get<Dictionary<RedisValue, double>>(key).TryAdd(member, score));

	public Task<bool> SortedSetRemoveAsync(RedisKey key, RedisValue value, CommandFlags flags = CommandFlags.None, CancellationToken cancellationToken = default)
		=> Task.FromResult(Get<Dictionary<RedisValue, double>>(key).Remove(value));

	public Task<RedisValue[]> SortedSetRangeByRankAsync(RedisKey key, long start = 0, long stop = -1, Order order = Order.Ascending, CommandFlags flags = CommandFlags.None, CancellationToken cancellationToken = default)
		=> Task.FromResult(Get<Dictionary<RedisValue, double>>(key).OrderBy(x => x.Value).Select(x => x.Key).ToArray());

	public Task<double?> SortedSetScoreAsync(RedisKey key, RedisValue member, CommandFlags flags = CommandFlags.None, CancellationToken cancellationToken = default)
		=> Task.FromResult(Get<Dictionary<RedisValue, double>>(key).TryGetValue(member, out var score) ? score : (double?)null);
}
