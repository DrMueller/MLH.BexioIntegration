using Mmu.Mlh.BexioIntegration.Abstractions.Areas.WorkPackages;

namespace Mmu.Mlh.BexioIntegration.Areas.Workpackages
{
    internal static class WorkPackageMapper
    {
        internal static WorkPackage MapToModel(this WorkPackageDto dto)
        {
            return new WorkPackage
            {
                Id = dto.Id,
                Name = dto.Name,
                MilestoneId = dto.MilestoneId,
                SpentTimeInHours = dto.SpentTimeInHours,
                EstimatedTimeInHours = dto.EstimatedTimeInHours,
                Comment = dto.Comment
            };
        }
    }
}