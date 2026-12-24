using System.Text.Json;
using GHLearning.RedisCollectionSample.RedisList;

using GHLearning.RedisCollectionSample.RedisSample.Models;
using GHLearning.RedisCollectionSample.RedisSample.ViewModels;

using Microsoft.AspNetCore.Mvc;

namespace GHLearning.RedisCollectionSample.RedisSample.Controllers;

[Route("api/Redis-List")]
[ApiController]
public class RedisListController : ControllerBase
{
	[HttpGet("{account}")]
	public async Task<UserViewModel?> GetAsync(
		[FromServices] IRedisListUtility utility,
		string account)
	{
		var key = string.Concat(typeof(RedisListController).Name);
		var redisValues = await utility.ListRangeAsync(
			key: key,
			cancellationToken: HttpContext.RequestAborted)
			.ConfigureAwait(false);

		if (redisValues.Length == 0)
		{
			return null; // 如果找不到該用戶，則返回 null
		}

		UserModel? user = default;
		if (redisValues.Length > 0)
		{
			foreach (var value in redisValues.Select((redisValue, index) => new
			{
				RedisValue = redisValue,
				Index = index
			}))
			{
				var candidate = JsonSerializer.Deserialize<UserModel>(value.RedisValue!.ToString()!);

				if (candidate is null)
				{
					continue;
				}

				if (candidate.Account.Equals(account, StringComparison.OrdinalIgnoreCase))
				{
					user = candidate;
					break;
				}
			}
		}

		return user is null
			? null
			: new UserViewModel(
				Account: user.Account,
				Name: user.Name);
	}

	[HttpPost()]
	public async Task AddAsync(
		[FromServices] IRedisListUtility utility,
		[FromBody] UserAddViewModel source)
	{
		var key = string.Concat(typeof(RedisListController).Name);

		var redisValues = await utility.ListRangeAsync(
			key: key,
			cancellationToken: HttpContext.RequestAborted)
			.ConfigureAwait(false);

		if (redisValues.Length > 0)
		{
			foreach (var value in redisValues.Select((redisValue, index) => new
			{
				RedisValue = redisValue,
				Index = index
			}))
			{
				var user = JsonSerializer.Deserialize<UserModel>(value.RedisValue!.ToString()!);

				if (user is null)
				{
					continue;
				}

				if (user.Account.Equals(source.Account, StringComparison.OrdinalIgnoreCase))
				{
					throw new ArgumentException(source.Account);
				}
			}
		}

		await utility.ListRightPushAsync(key,
			JsonSerializer.Serialize(new UserModel
			{
				Account = source.Account,
				Name = source.Name
			}),
			cancellationToken: HttpContext.RequestAborted)
			.ConfigureAwait(false);
	}

	[HttpDelete("{account}")]
	public async Task DeleteAsync(
		[FromServices] IRedisListUtility utility,
		string account)
	{
		var key = string.Concat(typeof(RedisListController).Name);

		var redisValues = await utility.ListRangeAsync(
			key: key,
			cancellationToken: HttpContext.RequestAborted)
			.ConfigureAwait(false);

		if (redisValues.Length > 0)
		{
			foreach (var redisValue in redisValues)
			{
				var user = JsonSerializer.Deserialize<UserModel>(redisValue!.ToString()!);

				if (user is null)
				{
					continue;
				}

				if (user.Account.Equals(account, StringComparison.OrdinalIgnoreCase))
				{
					await utility.ListRemoveAsync(key, redisValue).ConfigureAwait(false);
					break;
				}
			}
		}
	}

	[HttpPatch("{account}")]
	public async Task UpdateAsync(
		[FromServices] IRedisListUtility utility,
		string account,
		[FromBody] UserUpdateViewModel source)
	{
		var key = string.Concat(typeof(RedisListController).Name);

		var redisValues = await utility.ListRangeAsync(
			key: key,
			cancellationToken: HttpContext.RequestAborted)
			.ConfigureAwait(false);

		UserModel? user = default;
		int index = 0;
		if (redisValues.Length > 0)
		{
			foreach (var value in redisValues.Select((redisValue, index) => new
			{
				RedisValue = redisValue,
				Index = index
			}))
			{
				var candidate = JsonSerializer.Deserialize<UserModel>(value.RedisValue!.ToString()!);

				if (candidate is null)
				{
					continue;
				}

				if (candidate.Account.Equals(account, StringComparison.OrdinalIgnoreCase))
				{
					index = value.Index;
					user = candidate;
					break;
				}
			}
		}

		if (user is null)
		{
			throw new ArgumentException(account);
		}

		user.Name = source.Name;

		await utility.ListSetByIndexAsync(
			key,
			index,
			JsonSerializer.Serialize(user),
			cancellationToken: HttpContext.RequestAborted)
			.ConfigureAwait(false);
	}
}
