using Mmu.Mlh.BexioIntegration.Infrastructure.HttpAbstractions.Models;

namespace Mmu.Mlh.BexioIntegration.Infrastructure.HttpAbstractions.Services.Servants
{
    public interface IHttpRequestMessageAdapter
    {
        Task<HttpRequestMessage> AdaptAsync(HttpCall httpCall);
    }
}