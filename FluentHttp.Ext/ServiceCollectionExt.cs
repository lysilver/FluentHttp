using FluentHttp.Ext.LoadBalancing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FluentHttp.Ext
{
    public static partial class ServiceCollectionExt
    {
        /// <summary>
        /// 自行实现IContext
        /// 如果添加了自行替换
        /// services.Replace(ServiceDescriptor.Singleton(typeof(IDapr), typeof(DefaultContext)));
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        public static IServiceCollection AddHttpHeader(this IServiceCollection services)
        {
            services.TryAddSingleton<IContext, DefaultContext>();
            return services;
        }

        public static IServiceCollection AddLoadBalancing(this IServiceCollection services)
        {
            services.TryAddEnumerable(ServiceDescriptor.Singleton<ILoadBalancingPolicy, RandomLoadBalancingPolicy>());
            services.TryAddEnumerable(ServiceDescriptor.Singleton<ILoadBalancingPolicy, RoundRobinLoadBalancingPolicy>());
            services.TryAddEnumerable(ServiceDescriptor.Singleton<ILoadBalancingPolicy, WeightedRandomLoadBalancingPolicy>());
            services.TryAddSingleton<IChooseUrl, DefaultChooseUrl>();
            return services;
        }

        public static IServiceCollection AddHttpAdapter(this IServiceCollection services)
        {
            // 工厂式注册：GetService 取不到依赖时返回 null（适配器内部有兜底），
            // 只注册适配器、其余服务未注册时也能成功激活（退化为不设请求头/无负载均衡）。
            services.TryAddSingleton<IHttpClientAdapter>(sp => new HttpClientAdapter(
                sp.GetService<IContext>(),
                sp.GetService<IChooseUrl>(),
                sp.GetService<IServiceDiscovery>()));
            return services;
        }

        public static IServiceCollection AddDefaultServiceDiscovery(this IServiceCollection services)
        {
            services.AddDefaultServiceDiscovery("YL:FluentHttp");
            return services;
        }

        public static IServiceCollection AddDefaultServiceDiscovery(this IServiceCollection services, string node)
        {
            if (!services.Any(x => x.ServiceType == typeof(IServiceDiscovery)))
            {
                services.TryAddSingleton<IServiceDiscovery, DefaultServiceDiscovery>();
            }
            services.AddOptions<Dictionary<string, ClusterConfig>>().BindConfiguration(node);
            services.AddHttpAdapter();
            return services;
        }

        public static IServiceCollection AddFluentHttpPool(this IServiceCollection services)
        {
            services.AddSingleton(new HttpRequestValuesPool<object>(30));
            services.AddSingleton(new ObjectPool<HttpRequestValues<object>>(() =>
            {
                return new HttpRequestValues<object>();
            }, 30));
            return services;
        }

        public static IServiceCollection AddDefaultFluentHttp(this IServiceCollection services)
        {
            services.AddHttpHeader();
            services.AddDefaultServiceDiscovery();
            services.AddLoadBalancing();
            return services;
        }
    }
}