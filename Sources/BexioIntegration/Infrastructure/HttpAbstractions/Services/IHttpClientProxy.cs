using Mmu.Mlh.BexioIntegration.Infrastructure.HttpAbstractions.Models;

namespace Mmu.Mlh.BexioIntegration.Infrastructure.HttpAbstractions.Services
{
    public interface IHttpClientProxy
    {
        Task<HttpCallResult> SendAsync(HttpCall httpCall);

        Task<HttpCallResult<T>> SendAsync<T>(HttpCall httpCall);
    }
}