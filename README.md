<p align="center">
  <img src="Properties/thumb.png" width="120" alt="JellyfinProxy" />
</p>

<h1 align="center">JellyfinProxy</h1>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-6.0-512BD4?logo=dotnet&style=flat-square" />
  <img src="https://img.shields.io/badge/Jellyfin-10.8+-AA5CC3?logo=jellyfin&style=flat-square" />
  <img src="https://img.shields.io/badge/license-MIT-blue?style=flat-square" />
  <img src="https://img.shields.io/github/v/release/tardlk/JellyfinProxy?style=flat-square" />
</p>

<p align="center">
  <b>Jellyfin 网络优化插件</b><br>
  解决刮削元数据时 TMDB / TVDB / FanArt 的网络连通问题<br>
  选择性代理 · TMDB 域名改写 · 强制 IPv4
</p>

---

## ⚡ 快速开始

### 方式一：插件仓库（推荐）

Jellyfin 控制台 → 插件 → 存储库 → 添加：

```
https://gh-proxy.com/https://raw.githubusercontent.com/tardlk/JellyfinProxy/master/manifest.json
```

然后在插件目录中找到 JellyfinProxy，点击安装，重启 Jellyfin。

### 方式二：手动安装

从 [Releases](https://github.com/tardlk/JellyfinProxy/releases) 下载 `JellyfinProxy.zip`，解压到 Jellyfin 的 `plugins/` 目录，重启 Jellyfin。

> ⚠️ 修改配置后需重启 Jellyfin 完全生效。

---

## 🛠 功能

### 选择性代理

白名单域名走外部 HTTP 代理，其余直连。支持带认证的代理地址。

| 配置项 | 说明 |
|---|---|
| 代理地址 | 格式 `http://user:pass@host:port` |
| 代理域名列表 | 一行一个，匹配的域名走代理 |

### TMDB 域名改写

将 `api.themoviedb.org` / `image.tmdb.org` 的请求透明重定向到镜像站，无需修改 Jellyfin 内置刮削器。

| 配置项 | 说明 |
|---|---|
| TMDB API 地址 | 替换 `api.themoviedb.org`，如 `https://api.tmdb.org` |
| TMDB 图片地址 | 替换 `image.tmdb.org`，留空不替换 |

### 强制 IPv4

指定域名仅通过 IPv4 连接，跳过 IPv6 DNS 解析。

| 配置项 | 说明 |
|---|---|
| IPv4 域名列表 | 一行一个，匹配的域名仅用 IPv4 |

三种功能可任意组合，各自独立配置域名白名单，互不影响。

---

## 🔧 技术架构

```
Jellyfin 进程所有 HTTP 请求
        │
HttpClient.DefaultProxy
        │
  ┌─────┴──────────────────────┐
  │ SelectiveProxy             │  纯代理模式（无需 IPv4/改写时）
  │ 白名单域名 → 外部代理      │
  │ 其余 → 直连                │
  └────────────────────────────┘
  ┌────────────────────────────┐
  │ SelectiveLocalProxy        │  TMDB/IPv4 模式
  │ 仅白名单域名 → 127.0.0.1   │
  │ 其余 → 直连                │
  └──────────┬─────────────────┘
             │
  ┌──────────┴─────────────────┐
  │ LocalProxyServer           │  127.0.0.1:57891
  │   • HTTP 转发 + URL 改写   │
  │   • HTTPS CONNECT 隧道     │
  │   • IPv4 DNS 强制          │
  │   • 可选外部代理转发       │
  └──────────┬─────────────────┘
             │
     外部代理 / 直连
```

**零外部依赖 · 纯 .NET 6 标准库实现**

---

## 📦 本地编译

```bash
git clone https://github.com/tardlk/JellyfinProxy.git
cd JellyfinProxy
dotnet build JellyfinPlugins.sln -c Release
```

需要 .NET 6 SDK，产物在 `bin/Release/net6.0/JellyfinProxy.dll`。

---

## 📄 License

MIT © [tardlk](https://github.com/tardlk)
