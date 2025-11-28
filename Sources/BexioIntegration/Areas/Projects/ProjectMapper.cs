using Mmu.Mlh.BexioIntegration.Abstractions.Areas.Projects;

namespace Mmu.Mlh.BexioIntegration.Areas.Projects
{
    internal static class ProjectMapper
    {
        internal static Project MapToModel(this ProjectDto dto)
        {
            return new Project
            {
                Id = dto.Id,
                Name = dto.Name,
                Comment = dto.Comment,
                ContactId = dto.ContactId,
                ContactSubId = dto.ContactSubId,
                EndDate = dto.EndDate,
                Nr = dto.Nr,
                PrBudgetTypeAmount = dto.PrBudgetTypeAmount,
                PrBudgetTypeId = dto.PrBudgetTypeId,
                PrInvoiceTypeAmount = dto.PrInvoiceTypeAmount,
                PrInvoiceTypeId = dto.PrInvoiceTypeId,
                PrProjectTypeId = dto.PrProjectTypeId,
                PrStateId = dto.PrStateId,
                StartDate = dto.StartDate,
                Uuid = dto.Uuid,
                UserId = dto.UserId
            };
        }
    }
}
