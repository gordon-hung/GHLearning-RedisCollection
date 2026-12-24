# ghlearning-redis-collection-sample

[![.NET](https://github.com/gordon-hung/ghlearning-redis-collection-sample/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-redis-collection-sample/actions/workflows/dotnet.yml) [![codecov](https://codecov.io/github/gordon-hung/ghlearning-redis-collection-sample/graph/badge.svg)](https://codecov.io/github/gordon-hung/ghlearning-redis-collection-sample)

**English** | [繁體中文](README.zh-TW.md)

A set of small libraries that wrap the five core **Redis** data structures with StackExchange.Redis, and a Web API (`RedisSample`) that stores the same user model in each of them so you can compare.

## Projects

All projects live under the `GHLearning.RedisCollectionSample` namespace.

| Project | Wraps | DI extension |
|---|---|---|
| `GHLearning.RedisCollectionSample.RedisString` | Strings (`StringSetAsync`, ...) | `AddRedisString` |
| `GHLearning.RedisCollectionSample.RedisHash` | Hashes (`HashSetAsync`, `HashGetAllAsync`, ...) | `AddRedisHash` |
| `GHLearning.RedisCollectionSample.RedisList` | Lists (`ListRightPushAsync`, ...) | `AddRedisList` |
| `GHLearning.RedisCollectionSample.RedisSet` | Sets (`SetAddAsync`, ...) | `AddRedisSet` |
| `GHLearning.RedisCollectionSample.RedisSortedSet` | Sorted sets (`SortedSetAddAsync`, ...) | `AddRedisSortedSet` |
| `GHLearning.RedisCollectionSample.RedisSample` | Web API using all five, with `IRedisClientFactory` | - |

Each extension takes a resolver for `IDatabase`, for example:

```csharp
builder.Services.AddSingleton<IRedisClientFactory, RedisClientFactory>()
    .AddRedisString(redisDatabaseResolver: sp => sp.GetRequiredService<IRedisClientFactory>().GetDatabase());
```

## Endpoints

Routes are lowercase (`LowercaseUrls = true`). Each controller has the same four operations on a user identified by `account`:

| Method | Path |
|---|---|
| `POST` | `/api/redis-{type}` |
| `GET` | `/api/redis-{type}/{account}` |
| `PATCH` | `/api/redis-{type}/{account}` |
| `DELETE` | `/api/redis-{type}/{account}` |

`{type}` is `string`, `hash`, `list`, `set` or `sortedset`.

## About Redis

Redis (REmote DIctionary Server) is an open-source, high-performance key-value database, commonly used as a cache or message broker. It supports strings, hashes, lists, sets and sorted sets, which makes it versatile for many kinds of data.

- **High performance** - it runs entirely in memory; most operations take microseconds.
- **Multiple data structures** - beyond key-value pairs: lists, sets, sorted sets and hashes.
- **Persistence options** - RDB snapshots and AOF logs keep data across restarts.
- **Atomic operations** - consistent data under high concurrency.
- **Distributed architecture** - clustering and partitioning for scale; distributed locks and transactions.
- **Easy to integrate** - client libraries for many languages, including C#.

Redis is used for caching, message queues, counters, scheduled tasks, real-time leaderboards and more, and also offers pub/sub, Lua scripting and transactions.

### Use cases by data structure

- **Strings** - simple values such as counters and session IDs.
- **Hashes** - objects with multiple fields (for example user profiles).
- **Lists** - queues, task lists or event histories.
- **Sets** - unique items, preventing duplicates.
- **Sorted sets** - rankings, leaderboards or time-based data with scores.

## Getting started

Prerequisites: [.NET 11 SDK](https://dotnet.microsoft.com/download) and Redis on `127.0.0.1:6379` (`ConnectionStrings:Redis` in `appsettings.Development.json`).

```bash
docker run -d --name redis -p 6379:6379 redis
dotnet build
dotnet test
dotnet run --project src/GHLearning.RedisCollectionSample.RedisSample
```

No Redis server is needed for the tests: `IDatabase` is replaced with an in-memory substitute.

## For AI agents

See [AGENTS.md](AGENTS.md) for repository conventions and commands.
