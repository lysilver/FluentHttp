using FluentHttp.Ext.LoadBalancing;
using System.Text.Json;

namespace FluentHttp.Ext
{
    public sealed class HttpClientAdapter : IHttpClientAdapter
    {
        private readonly IContext? _context;
        private readonly IChooseUrl? _chooseUrl;
        private readonly IServiceDiscovery? _serviceDiscovery;

        public HttpClientAdapter(IContext? context, IChooseUrl? chooseUrl,
            IServiceDiscovery? serviceDiscovery)
        {
            _context = context;
            _chooseUrl = chooseUrl;
            _serviceDiscovery = serviceDiscovery;
        }

        public ValueTask ConfigureRequest(string appId, HttpRequestMessage request)
        {
            return _context?.ConfigureRequest(appId, request) ?? ValueTask.CompletedTask;
        }

        public JsonSerializerOptions? GetJsonSerializerOptions(string appId)
        {
            return _context?.GetJsonSerializerOptions(appId);
        }

        public async ValueTask<string> GetUrl(string appId, string url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                return url;
            }
            // 已是绝对 URL 时直接使用，不再拼 baseUrl。
            if (Uri.TryCreate(url, UriKind.Absolute, out _))
            {
                return url;
            }
            if (string.IsNullOrWhiteSpace(appId) || _serviceDiscovery is null)
            {
                return url;
            }
            var services = await _serviceDiscovery.GetUrls();
            if (services is null)
            {
                return url;
            }
            // 配置字典默认大小写敏感，appId 大小写不一致时回退到不敏感匹配。
            if (!services.TryGetValue(appId, out ClusterConfig? cluster) || cluster is null)
            {
                cluster = services.FirstOrDefault(kv => string.Equals(kv.Key, appId, StringComparison.OrdinalIgnoreCase)).Value;
            }
            if (cluster is not null)
            {
                string? baseUrl;
                if (_chooseUrl is not null)
                {
                    baseUrl = _chooseUrl.GetUrl(appId, cluster);
                }
                else
                {
                    baseUrl = cluster.Destinations?.FirstOrDefault()?.BaseUrl;
                }
                // client.BaseAddress = new Uri(baseUrl);
                if (!string.IsNullOrWhiteSpace(baseUrl) && Uri.TryCreate(baseUrl, UriKind.Absolute, out _))
                {
                    var path = url?.TrimStart('/') ?? string.Empty;
                    url = baseUrl.TrimEnd('/') + (path.Length == 0 ? string.Empty : "/" + path);
                }
            }
            return url;
        }

        public ValueTask<Dictionary<string, ClusterConfig>> GetUrls()
        {
            if (_serviceDiscovery is null)
            {
                return ValueTask.FromResult(new Dictionary<string, ClusterConfig>());
            }
            return _serviceDiscovery.GetUrls();
        }

        public JsonSerializerOptions? JsonSerializerOptions(string appId)
        {
            return _context?.GetJsonSerializerOptions(appId);
        }
    }
}