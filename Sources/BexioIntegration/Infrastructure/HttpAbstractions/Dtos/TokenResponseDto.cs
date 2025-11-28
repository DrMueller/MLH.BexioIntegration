using System.Diagnostics.CodeAnalysis;
using JetBrains.Annotations;

namespace Mmu.Mlh.BexioIntegration.Infrastructure.HttpAbstractions.Dtos
{
    [PublicAPI]
    [SuppressMessage("ReSharper", "InconsistentNaming")]
    public class TokenResponseDto
    {
        public string access_token { get; set; }
    }
}