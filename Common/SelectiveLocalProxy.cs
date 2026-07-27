using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net;

namespace Jellyfin.Plugin.JellyfinProxy.Common
{
    /// <summary>
    /// 选择性本地代理：仅对需要处理的域名走本地 TCP 代理，其余直连。
    /// 避免全流量不必要的 127.0.0.1 跳转。
    /// </summary>
    public class SelectiveLocalProxy : IWebProxy
    {
        private readonly Uri _localProxyUri;
        private readonly HashSet<string> _domains;

        public SelectiveLocalProxy(string localProxyUrl, IEnumerable<string> domains)
        {
            _localProxyUri = new Uri(localProxyUrl);
            _domains = new HashSet<string>(domains ?? Array.Empty<string>(), StringComparer.OrdinalIgnoreCase);
        }

        public ICredentials Credentials { get; set; }

        public Uri GetProxy(Uri destination)
        {
            if (_domains.Count == 0) return null;

            foreach (var d in _domains)
            {
                if (destination.Host.EndsWith(d, StringComparison.OrdinalIgnoreCase))
                {
                    if (Plugin.DebugMode)
                        Plugin.Log.LogInformation("LocalProxy: {Host} → {Proxy}", destination.Host, _localProxyUri);
                    return _localProxyUri;
                }
            }
            return null;
        }

        public bool IsBypassed(Uri host)
        {
            foreach (var d in _domains)
                if (host.Host.EndsWith(d, StringComparison.OrdinalIgnoreCase))
                    return false;
            return true;
        }
    }
}
