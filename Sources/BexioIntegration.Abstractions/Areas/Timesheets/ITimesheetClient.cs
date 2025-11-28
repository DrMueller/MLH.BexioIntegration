namespace Mmu.Mlh.BexioIntegration.Abstractions.Areas.Timesheets
{
    public interface ITimesheetClient
    {
        Task<IReadOnlyCollection<Timesheet>> GetAsync(int projectId);
    }
}