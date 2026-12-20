namespace FluentHttp.Ext.LoadBalancing
{
    public sealed class DefaultChooseUrl : IChooseUrl
    {
        private readonly IEnumerable<ILoadBalancingPolicy> _policies;
        private readonly IDictionary<string, ILoadBalancingPolicy> _policiesDict;

        public DefaultChooseUrl(IEnumerable<ILoadBalancingPolicy> policies)
        {
            _policies = policies;
            _policiesDict = _policies.ToDictionaryByUniqueId(x => x.Name) ?? throw new ArgumentNullException(nameof(policies));
        }

        public string? GetUrl(string appId, ClusterConfig cluster)
        {
            var policy = _policiesDict.GetRequiredServiceById(cluster.LoadBalancingPolicy);
            var service = policy.PickDestination(appId, cluster.Destinations);
            return service?.BaseUrl;
        }
    }
}