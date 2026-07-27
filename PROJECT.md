# JellyfinProxy — AI 上手指南

## 仓库

`tardlk/JellyfinProxy` — 一个 Jellyfin 网络代理插件。

## 构建

```bash
dotnet build JellyfinPlugins.sln -c Release                       # 编译
dotnet build JellyfinProxy.csproj -c Release                    # 仅编译插件
```

目标框架 net6.0，NuGet：Jellyfin.Controller 10.8.0、Jellyfin.Model 10.8.0。

---

## JellyfinProxy（网络代理插件）

选择性网络劫持：通过 `HttpClient.DefaultProxy` + 域名白名单精确劫持需要处理的 HTTP 流量，不匹配的域名直连。在 TCP 代理层统一实现代理转发、IPv4 强制、TMDB 域名改写。

通过在 TCP 层拦截而非 Provider 层，JellyfinProxy **不修改任何 TMDB Provider 代码**，Jellyfin 自带的官方刮削器功能完整可用。

**三种运行模式**（`Plugin.ApplyConfig()`）：

1. **纯代理模式**：`SelectiveProxy`（IWebProxy）→ 白名单域名走外部代理，其余直连。不启动本地服务。
2. **TMDB/IPv4 模式**：启动 `LocalProxyServer`（TcpListener on 127.0.0.1:57891），改写 TMDB Host + 强制 IPv4 DNS。仅白名单域名经过本地代理，其余直连。
3. **关闭**：恢复 `HttpClient.DefaultProxy`。

**关键文件：**
- `Plugin.cs` — 入口，模式路由，热重载
- `Mod/LocalProxyServer.cs` — TCP 代理核心（HTTP 转发 + CONNECT 隧道 + TMDB URL 改写 + IPv4 DNS）
- `Common/SelectiveProxy.cs` — IWebProxy 白名单路由（纯代理模式）
- `Common/SelectiveLocalProxy.cs` — IWebProxy 白名单路由（本地代理模式，仅匹配域名走 127.0.0.1）
- `Common/CommonUtility.cs` — 代理 URL 解析 + 域名列表解析

**架构决策：** Jellyfin 10.8+ 移除了 `IHttpClient` 接口，内置 TMDB 走 `TMDbLib`（不经过 `IHttpClientFactory`）。唯一可靠的劫持点是 `HttpClient.DefaultProxy` → 本地 TCP 代理。TMDbLib 内部 HttpClient 不可替换，因此无法在 Provider 层做 IPv4 强制——必须在 TCP 代理层兜底。

### 网络流量路径

```
Jellyfin 进程
  ├── TMDbClient (api.tmdb.org)  ─┐
  ├── HttpClient（图片下载）      ─┤
  └── 其他 HTTP 请求              ─┘
                                      │
                              HttpClient.DefaultProxy
                                      │
                              ┌───────┴────────┐
                              │ LocalProxyServer │  127.0.0.1:57891
                              │   • TMDB URL 改写│
                              │   • IPv4 DNS 锁定│
                              │   • 外部代理转发  │
                              └───────┬────────┘
                                      │
                              ┌───────┴────────┐
                              │   外部代理 / 直连  │
                              └────────────────┘
```

---

## 配置持久化

`BasePlugin<T>` 的 `Configuration` 通过 XML 序列化保存。配置项：

| 字段 | 说明 |
|---|---|
| `ProxyEnabled` | 是否启用外部代理 |
| `ProxyUrl` | 代理地址（http://host:port 或带认证） |
| `ProxyDomains` | 换行分隔的代理白名单域名 |
| `EnableIPv4Only` | 是否启用 IPv4 强制 |
| `IPv4OnlyDomains` | 换行分隔的 IPv4 强制域名 |
| `EnableAltTmdb` | 是否启用 TMDB 域名改写 |
| `AltTmdbApiUrl` | 替换 api.themoviedb.org 的目标 URL |
| `AltTmdbImageUrl` | 替换 image.tmdb.org 的目标 URL |
| `EnableDebugMode` | 调试日志开关 |

## deploy 产物

```bash
bin/Release/net6.0/JellyfinProxy.dll
```

部署只需这一个 DLL，放入 Jellyfin 的 plugins 目录即可。
