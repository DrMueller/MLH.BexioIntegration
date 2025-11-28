using Mmu.Mlh.BexioIntegration.Abstractions.Areas.Timesheets;
using Mmu.Mlh.BexioIntegration.Areas.Common;
using Mmu.Mlh.BexioIntegration.Infrastructure.HttpAbstractions.Models;
using Mmu.Mlh.BexioIntegration.Infrastructure.HttpAbstractions.Services;

namespace Mmu.Mlh.BexioIntegration.Areas.Timesheets
{
    internal class TimesheetClient : ITimesheetClient
    {
        private readonly IHttpClientProxyFactory _clientFactory;

        public TimesheetClient(
            IHttpClientProxyFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        public async Task<IReadOnlyCollection<Timesheet>> GetAsync(int projectId)
        {
            var http = _clientFactory.Create();

            var searchDtos = new List<SearchDto> { new() { field = "pr_project_id", value = projectId.ToString() } };
            var offset = 0;
            var allDtos = new List<TimesheetDto>();

            while (true)
            {
                var httpCall = new HttpCall(
                    $"{Constants.BexioApi.TimesheetsApi}/search?order_by=date_desc&offset={offset}",
                    HttpCallMethodType.Post,
                    searchDtos);

                var callResult = await http.SendAsync<List<TimesheetDto>?>(httpCall);

                if (!callResult.WasSuccess)
                {
                    throw new Exception(callResult.ReturnMessage);
                }

                if (!callResult.Result?.Any() ?? true)
                {
                    break;
                }

                allDtos.AddRange(callResult.Result);

                offset += 500;
            }

            var result = allDtos.Select(dto => dto.MapToModel()).ToList();

            return result;
        }
    }
}