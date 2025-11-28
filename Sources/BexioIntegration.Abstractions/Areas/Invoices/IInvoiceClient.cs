namespace Mmu.Mlh.BexioIntegration.Abstractions.Areas.Invoices
{
    public interface IInvoiceClient
    {
        Task CreateAsync(Invoice invoice);
    }
}
