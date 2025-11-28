using Microsoft.Extensions.Options;
using Mmu.Mlh.BexioIntegration.Abstractions.Infrastructure.Settings;
using Mmu.Mlh.BexioIntegration.TestConsole.Infrastructure.Settings;

namespace Mmu.Mlh.BexioIntegration.TestConsole.Infrastructure.BexioIntegrations
{
    public class BexioSettingsProvider(IOptions<AppSettings> appSettings) : IBexioSettingsProvider
    {
        public BexioSettings Settings { get; } = new()
        {
            PersonalAccessToken = appSettings.Value.BexioPat
        };
    }
}