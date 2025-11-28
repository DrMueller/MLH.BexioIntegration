namespace Mmu.Mlh.BexioIntegration
{
    internal static class Constants
    {
        public static class BexioApi
        {
            public const string BasePathV2 = "https://api.bexio.com/2.0/";
            public const string BasePathV3 = "  https://api.bexio.com/3.0/";
            public static readonly string TimesheetsApi = $"{BasePathV2}timesheet/";
            public static readonly string InvoicesApi = $"{BasePathV2}kb_invoice";
            public static readonly string ProjectsApi = $"{BasePathV2}pr_project/";
        }
    }
}