using Mmu.Mlh.BexioIntegration.Abstractions.Areas.Invoices;

namespace Mmu.Mlh.BexioIntegration.Areas.Invoices
{
    internal static class InvoiceMapper
    {
        internal static InvoiceDto MapToDto(this Invoice invoice)
        {
            return new InvoiceDto
            {
                BankAccountId = invoice.BankAccountId,
                ContactId = invoice.ContactId,
                ContactSubId = invoice.ContactSubId,
                CurrencyId = invoice.CurrencyId,
                LanguageId = invoice.LanguageId,
                LogopaperId = invoice.LogoPaperId,
                MwstIsNet = invoice.MwstIsNet,
                MwstType = invoice.MwstType,
                PaymentTypeId = invoice.PaymentTypeId,
                Positions = invoice.Positions.Positions.Select(f => f.MapToDto()).ToList(),
                ProjectId = invoice.ProjectId,
                ShowPositionTaxes = invoice.ShowPositionTaxes,
                TemplateSlug = invoice.TemplateSlug,
                Title = invoice.Title,
                UserId = invoice.UserId
            };
        }

        private static InvoicePositionDto MapToDto(this InvoicePosition position)
        {
            return new InvoicePositionDto
            {
                AccountId = position.AccountId,
                Amount = position.Amount,
                DiscountInPercent = position.DiscountInPercent,
                Text = position.Text,
                TaxId = position.TaxId,
                Type = position.Type.MapToString(),
                UnitId = position.UnitId,
                UnitPrice = position.UnitPrice
            };
        }

        private static string MapToString(this InvoicePositionType type)
        {
            return type switch
            {
                InvoicePositionType.Custom => "KbPositionCustom",
                _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
            };
        }
    }
}