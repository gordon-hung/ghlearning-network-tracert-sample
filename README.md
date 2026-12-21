# ghlearning-network-tracert-sample

[![.NET](https://github.com/gordon-hung/ghlearning-network-tracert-sample/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-network-tracert-sample/actions/workflows/dotnet.yml) [![Ask DeepWiki](https://deepwiki.com/badge.svg)](https://deepwiki.com/gordon-hung/ghlearning-network-tracert-sample) [![codecov](https://codecov.io/gh/gordon-hung/ghlearning-network-tracert-sample/graph/badge.svg)](https://codecov.io/gh/gordon-hung/ghlearning-network-tracert-sample)

**English** | [繁體中文](README.zh-TW.md)

An ASP.NET Core Web API that works like the `tracert` command. It sends ICMP echo requests to a destination with a time-to-live (TTL) that starts at 1 and grows by 1 on every request, and streams one entry per hop until the destination replies or the maximum number of hops is reached.

Each router along the path decrements the TTL by at least 1 before forwarding a packet. When the TTL reaches 0, the router returns an ICMP *Time Exceeded* message, which reveals that hop. Some routers do not return *Time Exceeded* messages and are invisible to `tracert`; those hops time out.

```sh
tracert [/d] [/h <maximumhops>] [/j <hostlist>] [/w <timeout>] [/R] [/S <srcaddr>] [/4][/6] <targetname>
tracert google.com
```

## Tech stack

- .NET 11 / ASP.NET Core Web API
- `System.Net.NetworkInformation.Ping` with `PingOptions.Ttl`, and `System.Net.Dns`
- Swagger UI (Swashbuckle)
- xUnit and NSubstitute

## Project structure

| Project | Responsibility |
|---|---|
| `TracertSample` | Web API. `TracertController` resolves the domain and walks the route hop by hop. `Services/IDnsResolver` (`HostDnsResolver`) wraps `Dns`; `Services/ITracePingSender` (`TracePingSender`) wraps `Ping`. `Models/TracertEntry` describes one hop. |
| `TracertSample.UnitTest` | Unit tests for the controllers, `TracertEntry` and the service implementations (against localhost). |

## API

| Method | Route | Description |
|---|---|---|
| GET | `/api/tracert/{domain}?maxHops=30` | Streams a `TracertEntry` (`HopID`, `Address`, `Hostname`, `ReplyTime`, `ReplyStatus`) for every hop. |
| GET | `/api/info` | Machine name, host name, host IP, environment, OS version and processor count. |
| GET | `/healthz` | Health check. |

## Getting started

Prerequisite: [.NET 11 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project TracertSample
```

Open `/swagger` to try the API, or use `TracertSample/TracertSample.http`.

## Custom ping payloads on Linux

Source: [Breaking change: Custom ping payloads on Linux - .NET | Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/core/compatibility/networking/7.0/ping-custom-payload-linux)

- **Previous behavior:** the ping packet payload was silently ignored (not sent) on non-privileged Linux processes.
- **New behavior (since .NET 7):** a `PlatformNotSupportedException` is thrown if you send a custom ping payload from a non-privileged Linux process.
- **Recommended action:** if a payload is necessary, run the application as root or grant the `cap_net_raw` capability with `setcap`. Otherwise use a `Ping.SendPingAsync` overload without a custom payload, or pass an empty array. This sample sends no custom payload (`buffer: null`).

## For AI agents

See [AGENTS.md](AGENTS.md) for repository conventions and commands.
