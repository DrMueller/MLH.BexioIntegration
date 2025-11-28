using System.Text.Json.Serialization;

namespace Mmu.Mlh.BexioIntegration.Areas.Invoices
{
    public class InvoiceDto
    {
        [JsonPropertyName("title")]
        public string Title { get; set; }

        [JsonPropertyName("contact_id")]
        public int ContactId { get; set; }

        [JsonPropertyName("contact_sub_id")]
        public int? ContactSubId { get; set; }

        [JsonPropertyName("user_id")]
        public int UserId { get; set; }

        [JsonPropertyName("pr_project_id")]
        public int? ProjectId { get; set; }

        [JsonPropertyName("logopaper_id")]
        public int LogopaperId { get; set; }

        [JsonPropertyName("language_id")]
        public int LanguageId { get; set; }

        [JsonPropertyName("bank_account_id")]
        public int BankAccountId { get; set; }

        [JsonPropertyName("currency_id")]
        public int CurrencyId { get; set; }

        [JsonPropertyName("payment_type_id")]
        public int PaymentTypeId { get; set; }

        [JsonPropertyName("header")]
        public string Header { get; set; }

        [JsonPropertyName("footer")]
        public string Footer { get; set; }

        [JsonPropertyName("mwst_type")]
        public int MwstType { get; set; }

        [JsonPropertyName("mwst_is_net")]
        public bool MwstIsNet { get; set; }

        [JsonPropertyName("show_position_taxes")]
        public bool ShowPositionTaxes { get; set; }

        [JsonPropertyName("contact_address_manual")]
        public string ContactAddressManual { get; set; }

        [JsonPropertyName("reference")]
        public string Reference { get; set; }

        [JsonPropertyName("api_reference")]
        public string ApiReference { get; set; }

        [JsonPropertyName("template_slug")]
        public string TemplateSlug { get; set; }

        [JsonPropertyName("positions")]
        public List<InvoicePositionDto> Positions { get; set; }
    }

    public class InvoicePositionDto
    {
        [JsonPropertyName("amount")]
        public double Amount { get; set; }

        [JsonPropertyName("unit_id")]
        public int UnitId { get; set; }

        [JsonPropertyName("account_id")]
        public int AccountId { get; set; }

        [JsonPropertyName("tax_id")]
        public int TaxId { get; set; }

        [JsonPropertyName("text")]
        public string Text { get; set; }

        [JsonPropertyName("unit_price")]
        public decimal UnitPrice { get; set; }

        [JsonPropertyName("discount_in_percent")]
        public decimal DiscountInPercent { get; set; }

        [JsonPropertyName("type")]
        public string Type { get; set; }
    }
}