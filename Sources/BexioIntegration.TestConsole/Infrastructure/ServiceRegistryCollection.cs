using Lamar;

namespace Mmu.Mlh.BexioIntegration.TestConsole.Infrastructure
{
    public class ServiceRegistryCollection : ServiceRegistry
    {
        public ServiceRegistryCollection()
        {
            Scan(scanner =>
            {
                scanner.AssemblyContainingType<ServiceRegistryCollection>();
                scanner.WithDefaultConventions();
            });
        }
    }
}