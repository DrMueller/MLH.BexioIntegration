using Mmu.Mlh.BexioIntegration.Abstractions.Areas.Invoices;
using Mmu.Mlh.BexioIntegration.Infrastructure.HttpAbstractions.Models;
using Mmu.Mlh.BexioIntegration.Infrastructure.HttpAbstractions.Services;

namespace Mmu.Mlh.BexioIntegration.Areas.Invoices
{
    internal class InvoiceClient : IInvoiceClient
    {
        private readonly IHttpClientProxyFactory _clientFactory;

        public InvoiceClient(
            IHttpClientProxyFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        public async Task CreateAsync(Invoice invoice)
        {
            var http = _clientFactory.Create();

            var dto = invoice.MapToDto();

            var httpCall = new HttpCall(
                $"{Constants.BexioApi.InvoicesApi}",
                HttpCallMethodType.Post,
                dto);

            var callResult = await http.SendAsync(httpCall);

            if (!callResult.WasSuccess)
            {
                throw new Exception(callResult.ReturnMessage);
            }
        }
    }
}