using Mmu.Mlh.BexioIntegration.Infrastructure.HttpAbstractions.Models;

namespace Mmu.Mlh.BexioIntegration.Infrastructure.HttpAbstractions.Services.Servants
{
    public interface IHttpCallResultAdapter
    {
        HttpCallResult AdaptResult(HttpResponseMessage response);

        Task<HttpCallResult<T>> AdaptResultAsync<T>(HttpResponseMessage response);
    }
}