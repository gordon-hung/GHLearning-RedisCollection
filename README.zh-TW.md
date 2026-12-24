# ghlearning-redis-collection-sample

[![.NET](https://github.com/gordon-hung/ghlearning-redis-collection-sample/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-redis-collection-sample/actions/workflows/dotnet.yml) [![codecov](https://codecov.io/github/gordon-hung/ghlearning-redis-collection-sample/graph/badge.svg)](https://codecov.io/github/gordon-hung/ghlearning-redis-collection-sample)

[English](README.md) | **繁體中文**

一組以 StackExchange.Redis 包裝 **Redis** 五種核心資料結構的小型函式庫，以及一個 Web API（`RedisSample`），把同一個使用者模型分別存進每種結構，方便比較。

## 專案

所有專案都在 `GHLearning.RedisCollectionSample` 命名空間下。

| 專案 | 包裝對象 | DI 擴充方法 |
|---|---|---|
| `GHLearning.RedisCollectionSample.RedisString` | String（`StringSetAsync` 等） | `AddRedisString` |
| `GHLearning.RedisCollectionSample.RedisHash` | Hash（`HashSetAsync`、`HashGetAllAsync` 等） | `AddRedisHash` |
| `GHLearning.RedisCollectionSample.RedisList` | List（`ListRightPushAsync` 等） | `AddRedisList` |
| `GHLearning.RedisCollectionSample.RedisSet` | Set（`SetAddAsync` 等） | `AddRedisSet` |
| `GHLearning.RedisCollectionSample.RedisSortedSet` | Sorted Set（`SortedSetAddAsync` 等） | `AddRedisSortedSet` |
| `GHLearning.RedisCollectionSample.RedisSample` | 使用以上五者的 Web API，含 `IRedisClientFactory` | - |

每個擴充方法都接受一個解析 `IDatabase` 的委派，例如：

```csharp
builder.Services.AddSingleton<IRedisClientFactory, RedisClientFactory>()
    .AddRedisString(redisDatabaseResolver: sp => sp.GetRequiredService<IRedisClientFactory>().GetDatabase());
```

## 端點

路由為小寫（`LowercaseUrls = true`）。每個 controller 都針對以 `account` 識別的使用者提供相同的四種操作：

| 方法 | 路徑 |
|---|---|
| `POST` | `/api/redis-{type}` |
| `GET` | `/api/redis-{type}/{account}` |
| `PATCH` | `/api/redis-{type}/{account}` |
| `DELETE` | `/api/redis-{type}/{account}` |

`{type}` 為 `string`、`hash`、`list`、`set` 或 `sortedset`。

## 關於 Redis

Redis（REmote DIctionary Server）是開源、高效能的鍵值資料庫，常用於快取或訊息代理。它支援 String、Hash、List、Set 與 Sorted Set，能靈活處理各種資料。

- **高效能**：完全在記憶體中運作，大多數操作只需微秒。
- **多種資料結構**：除了鍵值對，還有 List、Set、Sorted Set 與 Hash。
- **持久化選項**：RDB 快照與 AOF 日誌，重新啟動後資料不會遺失。
- **原子操作**：在高併發下確保資料一致。
- **分散式架構**：支援叢集與分割以擴充規模，並支援分散式鎖與交易。
- **易於整合**：提供多種語言的用戶端函式庫，包括 C#。

Redis 除了快取，也常用於訊息佇列、計數器、排程工作、即時排行榜等，並提供 pub/sub、Lua 腳本與交易等進階功能。

### 各資料結構的使用情境

- **String**：計數器、Session ID 等簡單值。
- **Hash**：具有多個欄位的物件（例如使用者資料）。
- **List**：佇列、工作清單或事件歷程。
- **Set**：儲存不重複的項目。
- **Sorted Set**：排名、排行榜或帶分數的時間序列資料。

## 快速開始

需求：[.NET 11 SDK](https://dotnet.microsoft.com/download) 與位於 `127.0.0.1:6379` 的 Redis（`appsettings.Development.json` 中的 `ConnectionStrings:Redis`）。

```bash
docker run -d --name redis -p 6379:6379 redis
dotnet build
dotnet test
dotnet run --project src/GHLearning.RedisCollectionSample.RedisSample
```

執行測試不需要 Redis 伺服器：`IDatabase` 換成記憶體內的替身。

## 給 AI agent

儲存庫慣例與指令請見 [AGENTS.md](AGENTS.md)。
