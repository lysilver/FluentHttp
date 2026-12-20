using Microsoft.Extensions.Options;

namespace FluentHttp.Ext
{
    public sealed class DefaultServiceDiscovery : IServiceDiscovery
    {
        private readonly IOptionsMonitor<Dictionary<string, ClusterConfig>> _options;

        public DefaultServiceDiscovery(IOptionsMonitor<Dictionary<string, ClusterConfig>> options)
        {
            _options = options;
        }

        public ValueTask<Dictionary<string, ClusterConfig>> GetUrls()
        {
            // CurrentValue 支持配置文件变更后的热刷新；返回的是配置字典本身，调用方应只读。
            return ValueTask.FromResult(_options.CurrentValue);
        }
    }
}
