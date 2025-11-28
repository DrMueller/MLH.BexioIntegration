namespace Mmu.Mlh.BexioIntegration.Abstractions.Areas.Projects
{
    public class Project
    {
        public int Id { get; set; }

        public Guid Uuid { get; set; }

        public string Nr { get; set; }

        public string Name { get; set; }

        public string StartDate { get; set; }

        public string EndDate { get; set; }

        public string Comment { get; set; }

        public int PrStateId { get; set; }

        public int PrProjectTypeId { get; set; }

        public int ContactId { get; set; }

        public int? ContactSubId { get; set; }

        public int? PrInvoiceTypeId { get; set; }

        public decimal PrInvoiceTypeAmount { get; set; }

        public int? PrBudgetTypeId { get; set; }

        public int? PrBudgetTypeAmount { get; set; }

        public int UserId { get; set; }
    }
}