using System.Diagnostics;
using System.Text;
using Mmu.Mlh.BexioIntegration.Infrastructure.HttpAbstractions.Models;
using Mmu.Mlh.BexioIntegration.Infrastructure.HttpAbstractions.Services.Servants;

namespace Mmu.Mlh.BexioIntegration.Infrastructure.HttpAbstractions.Services.Implementation
{
    public sealed class HttpClientProxy(
        IHttpCallResultAdapter resultAdapter,
        IHttpRequestMessageAdapter requestMessageAdapter)
        : IHttpClientProxy
    {
        private HttpClient _httpClient;

        public async Task<HttpCallResult> SendAsync(HttpCall httpCall)
        {
            try
            {
                var requestMessage = await requestMessageAdapter.AdaptAsync(httpCall);
                using var httpResponseMessage = await _httpClient.SendAsync(requestMessage);
                await LogResponseAsync(httpResponseMessage, httpCall.RequestUri);

                return resultAdapter.AdaptResult(httpResponseMessage);
            }
            catch (HttpRequestException httpRequestException)
            {
                return HttpCallResult.CreateFailure(httpRequestException.Message);
            }
        }

        public async Task<HttpCallResult<T>> SendAsync<T>(HttpCall httpCall)
        {
            try
            {
                var requestMessage = await requestMessageAdapter.AdaptAsync(httpCall);
                using var httpResponseMessage = await _httpClient.SendAsync(requestMessage);
                await LogResponseAsync(httpResponseMessage, httpCall.RequestUri);

                return await resultAdapter.AdaptResultAsync<T>(httpResponseMessage);
            }
            catch (HttpRequestException httpRequestException)
            {
                return HttpCallResult<T>.CreateFailure(httpRequestException.Message);
            }
        }

        internal void Initialize(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        private static async Task LogResponseAsync(HttpResponseMessage httpResponseMessage, string requestUri)
        {
            var sb = new StringBuilder();
            sb.Append("HTTP request returned with Status Code: ");
            sb.Append(httpResponseMessage.StatusCode.ToString());
            sb.Append(". Request URI: ");
            sb.Append(requestUri);

            var responseContent = await httpResponseMessage.Content.ReadAsStringAsync();

            if (!string.IsNullOrEmpty(responseContent))
            {
                sb.Append(". Response content: ");
                sb.AppendLine(responseContent);
            }

            var message = sb.ToString();
            Debug.WriteLine(message);
        }
    }
}