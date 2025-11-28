namespace Mmu.Mlh.BexioIntegration.Abstractions.Areas.Invoices
{
    public class Invoice
    {
        public Invoice(
            int contactId,
            int contactSubId,
            int userId,
            int languageId,
            int currencyId,
            int paymentTypeId,
            int mwstType,
            bool mwstIsNet,
            bool showPositionTaxes,
            string templateSlug,
            int projectId,
            int bankAccountId,
            int logoPaperId,
            string title,
            InvoicePositions positions)
        {
            ContactId = contactId;
            ContactSubId = contactSubId;
            UserId = userId;
            LanguageId = languageId;
            CurrencyId = currencyId;
            PaymentTypeId = paymentTypeId;
            MwstType = mwstType;
            MwstIsNet = mwstIsNet;
            ShowPositionTaxes = showPositionTaxes;
            TemplateSlug = templateSlug;
            ProjectId = projectId;
            BankAccountId = bankAccountId;
            LogoPaperId = logoPaperId;
            Title = title;
            Positions = positions;
        }

        public int ContactId { get; }
        public int ContactSubId { get; }
        public int UserId { get; }
        public int LanguageId { get; }
        public int CurrencyId { get; }
        public int PaymentTypeId { get; }
        public int MwstType { get; }
        public bool MwstIsNet { get; }
        public bool ShowPositionTaxes { get; }
        public string TemplateSlug { get; }
        public int ProjectId { get; }
        public int BankAccountId { get; }
        public int LogoPaperId { get; }
        public string Title { get; }
        public InvoicePositions Positions { get; }

        public string Decription => $"Invoice for project {ProjectId} with total time {Positions.TotalTime} hours and {Positions.Positions.Count} different workpackages.";
    }

    public class InvoicePositions(IReadOnlyCollection<InvoicePosition> positions)
    {
        public IReadOnlyCollection<InvoicePosition> Positions { get; } = positions;

        public double TotalTime => Positions.Sum(p => p.Amount);
    }

    public enum InvoicePositionType
    {
        Custom
    }

    public record InvoicePosition(
        double Amount,
        int UnitId,
        int AccountId,
        int TaxId,
        string Text,
        decimal UnitPrice,
        decimal DiscountInPercent,
        InvoicePositionType Type);
}