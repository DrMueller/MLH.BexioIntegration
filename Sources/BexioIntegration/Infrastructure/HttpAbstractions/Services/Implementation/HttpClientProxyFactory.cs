using Microsoft.Extensions.DependencyInjection;

namespace Mmu.Mlh.BexioIntegration.Infrastructure.HttpAbstractions.Services.Implementation
{
    public class HttpClientProxyFactory(
        IServiceProvider serviceProvider,
        IHttpClientFactory httpClientFactory)
        : IHttpClientProxyFactory
    {
        public IHttpClientProxy Create()
        {
            var proxy = serviceProvider.GetRequiredService<HttpClientProxy>();
            var httpClient = httpClientFactory.CreateClient();

            proxy.Initialize(httpClient);

            return proxy;
        }
    }
}