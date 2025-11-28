namespace Mmu.Mlh.BexioIntegration.Infrastructure.HttpAbstractions.Services.Servants
{
    public interface IBexioCredentialsProvider
    {
        Task<(string ClientId, string ClientSecret)> ProvideBexioCredentialsAsync();
    }
}