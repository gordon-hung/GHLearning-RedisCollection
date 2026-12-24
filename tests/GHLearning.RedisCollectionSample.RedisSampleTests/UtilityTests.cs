using GHLearning.RedisCollectionSample.RedisHash;
using GHLearning.RedisCollectionSample.RedisList;
using GHLearning.RedisCollectionSample.RedisSet;
using GHLearning.RedisCollectionSample.RedisSortedSet;
using GHLearning.RedisCollectionSample.RedisString;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using StackExchange.Redis;

namespace GHLearning.RedisCollectionSample.RedisSampleTests;

/// <summary>
/// Checks that each utility sends the matching command with its arguments to a substituted <see cref="IDatabase"/>.
/// </summary>
public sealed class UtilityTests : IDisposable
{
	private const string Key = "key";
	private const string Value = "value";

	private readonly IDatabase _database = Substitute.For<IDatabase>();
	private readonly ServiceProvider _services;

	public UtilityTests()
		=> _services = new ServiceCollection()
			.AddRedisString(_ => _database)
			.AddRedisHash(_ => _database)
			.AddRedisList(_ => _database)
			.AddRedisSet(_ => _database)
			.AddRedisSortedSet(_ => _database)
			.BuildServiceProvider();

	public void Dispose() => _services.Dispose();

	[Fact]
	public async Task String_Commands()
	{
		var sut = _services.GetRequiredService<IRedisStringUtility>();

		await sut.StringSetAsync(Key, Value);
		await sut.StringGetAsync(Key);
		await sut.KeyExistsAsync(Key);
		await sut.KeyDeleteAsync(Key);

		AssertCommands((nameof(IDatabase.StringSetAsync), [Value]), (nameof(IDatabase.StringGetAsync), []), (nameof(IDatabase.KeyExistsAsync), []), (nameof(IDatabase.KeyDeleteAsync), []));
	}

	[Fact]
	public async Task Hash_Commands()
	{
		var sut = _services.GetRequiredService<IRedisHashUtility>();
		HashEntry[] entries = [new("name", Value)];
		_database.HashGetAllAsync(Key).Returns(entries);
		_database.ClearReceivedCalls();

		await sut.HashSetAsync(Key, entries);
		Assert.Same(entries, await sut.HashGetAllAsync(Key));
		await sut.KeyExistsAsync(Key);
		await sut.KeyDeleteAsync(Key);

		AssertCommands((nameof(IDatabase.HashSetAsync), []), (nameof(IDatabase.HashGetAllAsync), []), (nameof(IDatabase.KeyExistsAsync), []), (nameof(IDatabase.KeyDeleteAsync), []));
	}

	[Fact]
	public async Task List_Commands()
	{
		var sut = _services.GetRequiredService<IRedisListUtility>();

		await sut.ListRightPushAsync(Key, Value);
		await sut.ListRangeAsync(Key, 1, 2);
		await sut.ListSetByIndexAsync(Key, 3, Value);
		await sut.ListRemoveAsync(Key, Value);

		AssertCommands((nameof(IDatabase.ListRightPushAsync), [Value]), (nameof(IDatabase.ListRangeAsync), ["1", "2"]), (nameof(IDatabase.ListSetByIndexAsync), ["3", Value]), (nameof(IDatabase.ListRemoveAsync), [Value]));
	}

	[Fact]
	public async Task Set_Commands()
	{
		var sut = _services.GetRequiredService<IRedisSetUtility>();

		await sut.SetAddAsync(Key, Value);
		await sut.SetMembersAsync(Key);
		await sut.SetRemoveAsync(Key, Value);

		AssertCommands((nameof(IDatabase.SetAddAsync), [Value]), (nameof(IDatabase.SetMembersAsync), []), (nameof(IDatabase.SetRemoveAsync), [Value]));
	}

	[Fact]
	public async Task Sorted_Set_Commands()
	{
		var sut = _services.GetRequiredService<IRedisSortedSetUtility>();

		await sut.SortedSetAddAsync(Key, Value, 5);
		await sut.SortedSetRangeByRankAsync(Key, 1, 2);
		await sut.SortedSetScoreAsync(Key, Value);
		await sut.SortedSetRemoveAsync(Key, Value);

		AssertCommands((nameof(IDatabase.SortedSetAddAsync), [Value, "5"]), (nameof(IDatabase.SortedSetRangeByRankAsync), ["1", "2"]), (nameof(IDatabase.SortedSetScoreAsync), [Value]), (nameof(IDatabase.SortedSetRemoveAsync), [Value]));
	}

	private void AssertCommands(params (string Name, string[] Arguments)[] expected)
	{
		var calls = _database.ReceivedCalls().ToArray();

		Assert.Equal(expected.Select(x => x.Name), calls.Select(x => x.GetMethodInfo().Name));
		Assert.All(calls.Zip(expected), x =>
		{
			var arguments = x.First.GetArguments().Select(a => a?.ToString()).ToArray();
			Assert.Equal(Key, arguments[0]);
			Assert.Equal(x.Second.Arguments, arguments.Skip(1).Take(x.Second.Arguments.Length));
		});
	}
}
