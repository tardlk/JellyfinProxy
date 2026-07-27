using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net;

namespace Jellyfin.Plugin.JellyfinProxy.Common
{
    /// <summary>
    /// 选择性代理：仅对白名单域名走代理，其余直连。
    /// </summary>
    public class SelectiveProxy : IWebProxy
    {
        private readonly WebProxy _innerProxy;
        private readonly HashSet<string> _proxyDomains;

        public SelectiveProxy(string proxyUrl, string domainList)
        {
            _innerProxy = new WebProxy(proxyUrl);
            _proxyDomains = CommonUtility.ParseDomainList(domainList);
        }

        public ICredentials Credentials
        {
            get => _innerProxy.Credentials;
            set => _innerProxy.Credentials = value;
        }

        public Uri GetProxy(Uri destination)
        {
            if (_proxyDomains.Count == 0)
            {
                if (Plugin.DebugMode)
                    Plugin.Log.LogWarning("SelectiveProxy: proxy configured but domain whitelist is empty — proxy will NOT be used");
                return null;
            }

            foreach (var d in _proxyDomains)
            {
                if (destination.Host.EndsWith(d, StringComparison.OrdinalIgnoreCase))
                {
                    var proxyUri = _innerProxy.GetProxy(destination);
                    if (Plugin.DebugMode)
                        Plugin.Log.LogInformation("Proxy: {Host} → {Proxy}", destination.Host, proxyUri);
                    return proxyUri;
                }
            }
            return null;
        }

        public bool IsBypassed(Uri host)
        {
            foreach (var d in _proxyDomains)
                if (host.Host.EndsWith(d, StringComparison.OrdinalIgnoreCase))
                    return false;
            return true;
        }
    }
}
