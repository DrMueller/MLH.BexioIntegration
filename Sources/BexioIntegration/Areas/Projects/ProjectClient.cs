using Mmu.Mlh.BexioIntegration.Abstractions.Areas.Projects;
using Mmu.Mlh.BexioIntegration.Infrastructure.HttpAbstractions.Models;
using Mmu.Mlh.BexioIntegration.Infrastructure.HttpAbstractions.Services;

namespace Mmu.Mlh.BexioIntegration.Areas.Projects
{
    internal class ProjectClient(
        IHttpClientProxyFactory clientFactory)
        : IProjectClient
    {
        public async Task<Project> GetAsync(int projectId)
        {
            var http = clientFactory.Create();
            var httpCall = new HttpCall(
                $"{Constants.BexioApi.ProjectsApi}/{projectId}",
                HttpCallMethodType.Get,
                null);

            var callResult = await http.SendAsync<ProjectDto>(httpCall);

            if (!callResult.WasSuccess)
            {
                throw new Exception(callResult.ReturnMessage);
            }

            return callResult.Result.MapToModel();
        }
    }
}