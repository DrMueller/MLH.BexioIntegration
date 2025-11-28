using System.Text.Json;
using JetBrains.Annotations;
using Mmu.Mlh.BexioIntegration.Infrastructure.HttpAbstractions.Models;

namespace Mmu.Mlh.BexioIntegration.Infrastructure.HttpAbstractions.Services.Servants.Implementation
{
    [UsedImplicitly]
    public class HttpCallResultAdapter : IHttpCallResultAdapter
    {
        public HttpCallResult AdaptResult(HttpResponseMessage response)
        {
            return new HttpCallResult((int)response.StatusCode, response.ReasonPhrase ?? "No reason");
        }

        public async Task<HttpCallResult<T>> AdaptResultAsync<T>(HttpResponseMessage response)
        {
            var content = default(T);

            if (response.IsSuccessStatusCode)
            {
                content = await ReadResultContentAsync<T>(response);
            }

            return new HttpCallResult<T>((int)response.StatusCode, response.ReasonPhrase!, content!);
        }

        private static async Task<T> ReadResultContentAsync<T>(HttpResponseMessage response)
        {
            var stringContent = await response.Content.ReadAsStringAsync();
            var targetType = typeof(T);

            if (targetType.IsPrimitive || targetType == typeof(string))
            {
                return (T)Convert.ChangeType(stringContent, typeof(T));
            }

            if (string.IsNullOrEmpty(stringContent) || stringContent == "[]")
            {
                return default!;
            }

            var result = JsonSerializer.Deserialize<T>(stringContent);

            return result!;
        }
    }
}