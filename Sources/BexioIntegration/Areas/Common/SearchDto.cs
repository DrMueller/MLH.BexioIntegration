using System.Diagnostics.CodeAnalysis;
using JetBrains.Annotations;

namespace Mmu.Mlh.BexioIntegration.Areas.Common
{
    [PublicAPI]
    [SuppressMessage("ReSharper", "InconsistentNaming")]
    internal class SearchDto
    {
        public string criteria { get; init; } = "=";
        public required string field { get; init; }
        public required string value { get; init; }
    }
}