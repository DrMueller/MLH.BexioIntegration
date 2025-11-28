using System.Text.Json.Serialization;

namespace Mmu.Mlh.BexioIntegration.Areas.Projects
{
    internal class ProjectDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("uuid")]
        public Guid Uuid { get; set; }

        [JsonPropertyName("nr")]
        public string Nr { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("start_date")]
        public string StartDate { get; set; }

        [JsonPropertyName("end_date")]
        public string EndDate { get; set; }

        [JsonPropertyName("comment")]
        public string Comment { get; set; }

        [JsonPropertyName("pr_state_id")]
        public int PrStateId { get; set; }

        [JsonPropertyName("pr_project_type_id")]
        public int PrProjectTypeId { get; set; }

        [JsonPropertyName("contact_id")]
        public int ContactId { get; set; }

        [JsonPropertyName("contact_sub_id")]
        public int? ContactSubId { get; set; }

        [JsonPropertyName("pr_invoice_type_id")]
        public int? PrInvoiceTypeId { get; set; }

        [JsonPropertyName("pr_invoice_type_amount")]
        public decimal PrInvoiceTypeAmount { get; set; }

        [JsonPropertyName("pr_budget_type_id")]
        public int? PrBudgetTypeId { get; set; }

        [JsonPropertyName("pr_budget_type_amount")]
        public int? PrBudgetTypeAmount { get; set; }

        [JsonPropertyName("user_id")]
        public int UserId { get; set; }
    }
}