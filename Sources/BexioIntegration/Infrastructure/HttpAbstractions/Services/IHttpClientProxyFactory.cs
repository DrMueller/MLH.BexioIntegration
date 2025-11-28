namespace Mmu.Mlh.BexioIntegration.Infrastructure.HttpAbstractions.Services
{
    public interface IHttpClientProxyFactory
    {
        IHttpClientProxy Create();
    }
}