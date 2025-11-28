using Mmu.Mlh.BexioIntegration.Abstractions.Areas.WorkPackages;
using Mmu.Mlh.BexioIntegration.Infrastructure.HttpAbstractions.Models;
using Mmu.Mlh.BexioIntegration.Infrastructure.HttpAbstractions.Services;

namespace Mmu.Mlh.BexioIntegration.Areas.Workpackages
{
    public class WorkPackageClient : IWorkPackageClient
    {
        private readonly IHttpClientProxyFactory _clientFactory;

        public WorkPackageClient(IHttpClientProxyFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        public async Task<IReadOnlyCollection<WorkPackage>> GetAsync(int projectId)
        {
            var client = _clientFactory.Create();
            var path = string.Format($"{Constants.BexioApi.BasePathV3}projects/{projectId}/packages");

            var httpCall = new HttpCall(
                path,
                HttpCallMethodType.Get,
                null);

            var callResult = await client.SendAsync<List<WorkPackageDto>>(httpCall);

            if (!callResult.WasSuccess)
            {
                throw new Exception(callResult.ReturnMessage);
            }

            var result = callResult.Result.Select(f => f.MapToModel()).ToList();

            return result;
        }
    }
}