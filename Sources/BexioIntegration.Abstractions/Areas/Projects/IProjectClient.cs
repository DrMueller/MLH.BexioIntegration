namespace Mmu.Mlh.BexioIntegration.Abstractions.Areas.Projects
{
    public interface IProjectClient
    {
        Task<Project> GetAsync(int projectId);
    }
}
