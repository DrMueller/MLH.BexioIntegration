namespace Mmu.Mlh.BexioIntegration.Abstractions.Areas.WorkPackages
{
    public interface IWorkPackageClient
    {
        Task<IReadOnlyCollection<WorkPackage>> GetAsync(int projectId); 
    }
}
