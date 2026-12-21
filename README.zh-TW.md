# ghlearning-network-tracert-sample

[![.NET](https://github.com/gordon-hung/ghlearning-network-tracert-sample/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-network-tracert-sample/actions/workflows/dotnet.yml) [![Ask DeepWiki](https://deepwiki.com/badge.svg)](https://deepwiki.com/gordon-hung/ghlearning-network-tracert-sample) [![codecov](https://codecov.io/gh/gordon-hung/ghlearning-network-tracert-sample/graph/badge.svg)](https://codecov.io/gh/gordon-hung/ghlearning-network-tracert-sample)

[English](README.md) | **繁體中文**

模擬 `tracert` 指令的 ASP.NET Core Web API。對目的地發送 ICMP 回應要求，存留時間（TTL）從 1 開始、每次加 1，每經過一個躍點就以串流回傳一筆資料，直到目的地回應或達到最大躍點數為止。

路徑上的每台路由器在轉送封包前都會把 TTL 至少減 1；TTL 歸零時，路由器會回傳 ICMP「Time Exceeded」訊息，藉此得知這個躍點。有些路由器不會回傳「Time Exceeded」訊息，`tracert` 看不到它們，這些躍點會顯示逾時。

```sh
tracert [/d] [/h <maximumhops>] [/j <hostlist>] [/w <timeout>] [/R] [/S <srcaddr>] [/4][/6] <targetname>
tracert google.com
```

## 技術堆疊

- .NET 11 / ASP.NET Core Web API
- `System.Net.NetworkInformation.Ping`（搭配 `PingOptions.Ttl`）與 `System.Net.Dns`
- Swagger UI（Swashbuckle）
- xUnit 與 NSubstitute

## 專案結構

| 專案 | 職責 |
|---|---|
| `TracertSample` | Web API。`TracertController` 解析網域後逐跳追蹤路徑。`Services/IDnsResolver`（`HostDnsResolver`）包裝 `Dns`；`Services/ITracePingSender`（`TracePingSender`）包裝 `Ping`。`Models/TracertEntry` 描述一個躍點。 |
| `TracertSample.UnitTest` | Controller、`TracertEntry` 與服務實作（對 localhost）的單元測試。 |

## API

| 方法 | 路由 | 說明 |
|---|---|---|
| GET | `/api/tracert/{domain}?maxHops=30` | 每個躍點以串流回傳一筆 `TracertEntry`（`HopID`、`Address`、`Hostname`、`ReplyTime`、`ReplyStatus`）。 |
| GET | `/api/info` | 機器名稱、主機名稱、主機 IP、執行環境、作業系統版本與處理器數量。 |
| GET | `/healthz` | 健康檢查。 |

## 快速開始

先安裝 [.NET 11 SDK](https://dotnet.microsoft.com/download)。

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project TracertSample
```

開啟 `/swagger` 試用 API，或使用 `TracertSample/TracertSample.http`。

## Linux 上的自訂 ping 承載資料

來源：[重大變更：Linux 上的自訂 ping 承載資料 - .NET | Microsoft Learn](https://learn.microsoft.com/zh-tw/dotnet/core/compatibility/networking/7.0/ping-custom-payload-linux)

- **先前行為：** 在非特權的 Linux 處理序中，ping 封包的承載資料會被默默忽略（不會送出）。
- **新行為（.NET 7 起）：** 在非特權的 Linux 處理序中送出自訂承載資料時，會擲回 `PlatformNotSupportedException`。
- **建議做法：** 若一定需要承載資料，請以 root 執行應用程式，或用 `setcap` 授予 `cap_net_raw` 權限；否則請改用不帶自訂承載資料的 `Ping.SendPingAsync` 多載，或傳入空陣列。本範例不送自訂承載資料（`buffer: null`）。

## 給 AI 代理

儲存庫慣例與指令請見 [AGENTS.md](AGENTS.md)。
