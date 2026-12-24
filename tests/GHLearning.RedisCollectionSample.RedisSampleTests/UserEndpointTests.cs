using System.Net;
using System.Net.Http.Json;
using GHLearning.RedisCollectionSample.RedisSample.ViewModels;

namespace GHLearning.RedisCollectionSample.RedisSampleTests;

/// <summary>
/// Every Redis type offers the same API, so each case runs once per type.
/// </summary>
public sealed class UserEndpointTests : IDisposable
{
	private readonly IsolatedAppFactory _factory = new();
	private readonly HttpClient _client;

	public UserEndpointTests() => _client = _factory.CreateClient();

	public void Dispose()
	{
		_client.Dispose();
		_factory.Dispose();
	}

	public static TheoryData<string> RedisTypes => ["Redis-String", "Redis-Hash", "Redis-List", "Redis-Set", "Redis-SortedSet"];

	[Theory]
	[MemberData(nameof(RedisTypes))]
	public async Task Added_User_Can_Be_Read(string type)
	{
		await AddAsync(type, "gordon", "Gordon");
		await AddAsync(type, "andy", "Andy");

		Assert.Equal(new UserViewModel("gordon", "Gordon"), await GetAsync(type, "gordon"));
		Assert.Equal(new UserViewModel("andy", "Andy"), await GetAsync(type, "andy"));
	}

	[Theory]
	[MemberData(nameof(RedisTypes))]
	public async Task Unknown_User_Of_Empty_Store_Is_Not_Returned(string type)
	{
		using var response = await _client.GetAsync($"/api/{type}/nobody");

		Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
	}

	[Theory]
	[MemberData(nameof(RedisTypes))]
	public async Task Duplicate_Account_Is_Rejected(string type)
	{
		await AddAsync(type, "gordon", "Gordon");

		using var response = await _client.PostAsJsonAsync($"/api/{type}", new { Account = "gordon", Name = "Other" });

		Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
		Assert.Equal("Gordon", (await GetAsync(type, "gordon")).Name);
	}

	[Theory]
	[MemberData(nameof(RedisTypes))]
	public async Task Update_Only_Changes_Matching_User(string type)
	{
		await AddAsync(type, "gordon", "Gordon");
		await AddAsync(type, "andy", "Andy");

		using var response = await _client.PatchAsJsonAsync($"/api/{type}/andy", new { Name = "New Andy" });

		response.EnsureSuccessStatusCode();
		Assert.Equal("Gordon", (await GetAsync(type, "gordon")).Name);
		Assert.Equal("New Andy", (await GetAsync(type, "andy")).Name);
	}

	[Theory]
	[MemberData(nameof(RedisTypes))]
	public async Task Update_Of_Empty_Store_Fails(string type)
	{
		using var response = await _client.PatchAsJsonAsync($"/api/{type}/nobody", new { Name = "Name" });

		Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
	}

	[Theory]
	[MemberData(nameof(RedisTypes))]
	public async Task Deleted_User_Is_Gone(string type)
	{
		await AddAsync(type, "gordon", "Gordon");

		using var delete = await _client.DeleteAsync($"/api/{type}/gordon");
		using var get = await _client.GetAsync($"/api/{type}/gordon");

		delete.EnsureSuccessStatusCode();
		Assert.Equal(HttpStatusCode.NoContent, get.StatusCode);
	}

	[Theory]
	[MemberData(nameof(RedisTypes))]
	public async Task Missing_Name_Is_Rejected(string type)
	{
		using var response = await _client.PostAsJsonAsync($"/api/{type}", new { Account = "gordon" });

		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
	}

	[Theory]
	[MemberData(nameof(RedisTypes))]
	public async Task Unknown_User_Does_Not_Return_Someone_Else(string type)
	{
		await AddAsync(type, "gordon", "Gordon");

		using var response = await _client.GetAsync($"/api/{type}/nobody");

		Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
	}

	[Theory]
	[MemberData(nameof(RedisTypes))]
	public async Task Update_Of_Unknown_User_Does_Not_Change_Anyone(string type)
	{
		await AddAsync(type, "gordon", "Gordon");
		await AddAsync(type, "andy", "Andy");

		using var response = await _client.PatchAsJsonAsync($"/api/{type}/nobody", new { Name = "Changed" });

		Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
		Assert.Equal("Gordon", (await GetAsync(type, "gordon")).Name);
		Assert.Equal("Andy", (await GetAsync(type, "andy")).Name);
	}

	private async Task AddAsync(string type, string account, string name)
	{
		using var response = await _client.PostAsJsonAsync($"/api/{type}", new { Account = account, Name = name }).ConfigureAwait(true);
		response.EnsureSuccessStatusCode();
	}

	private async Task<UserViewModel> GetAsync(string type, string account)
		=> (await _client.GetFromJsonAsync<UserViewModel>($"/api/{type}/{account}").ConfigureAwait(true))!;
}
