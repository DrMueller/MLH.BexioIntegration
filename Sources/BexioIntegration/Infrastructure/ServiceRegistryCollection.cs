using JetBrains.Annotations;
using Lamar;
using Microsoft.Extensions.DependencyInjection;
using Mmu.Mlh.BexioIntegration.Abstractions.Areas.Invoices;
using Mmu.Mlh.BexioIntegration.Abstractions.Areas.Projects;
using Mmu.Mlh.BexioIntegration.Abstractions.Areas.Timesheets;
using Mmu.Mlh.BexioIntegration.Abstractions.Areas.WorkPackages;
using Mmu.Mlh.BexioIntegration.Areas.Invoices;
using Mmu.Mlh.BexioIntegration.Areas.Projects;
using Mmu.Mlh.BexioIntegration.Areas.Timesheets;
using Mmu.Mlh.BexioIntegration.Areas.Workpackages;

namespace Mmu.Mlh.BexioIntegration.Infrastructure
{
    [UsedImplicitly]
    public class ServiceRegistryCollection : ServiceRegistry
    {
        public ServiceRegistryCollection()
        {
            Scan(scanner =>
            {
                scanner.AssemblyContainingType<ServiceRegistryCollection>();
                scanner.WithDefaultConventions();
            });

            For<IInvoiceClient>().Use<InvoiceClient>().Scoped();
            For<IProjectClient>().Use<ProjectClient>().Scoped();
            For<ITimesheetClient>().Use<TimesheetClient>().Scoped();
            For<IWorkPackageClient>().Use<WorkPackageClient>().Scoped();

            this.AddHttpClient();
        }
    }
}