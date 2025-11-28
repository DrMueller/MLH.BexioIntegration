using System.Net.Http.Headers;
using System.Text.Json;
using Mmu.Mlh.BexioIntegration.Abstractions.Infrastructure.Settings;
using Mmu.Mlh.BexioIntegration.Infrastructure.HttpAbstractions.Models;

namespace Mmu.Mlh.BexioIntegration.Infrastructure.HttpAbstractions.Services.Servants.Implementation
{
    public class HttpRequestMessageAdapter(IBexioSettingsProvider settingsProvider) : IHttpRequestMessageAdapter
    {
        private const string ContentMediaType = "application/json";

        public Task<HttpRequestMessage> AdaptAsync(HttpCall restCall)
        {
            var httpMethod = MapHttpMethod(restCall.MethodType);
            var request = new HttpRequestMessage(httpMethod, restCall.RequestUri);
            CheckAddBody(request, restCall.Body);
            ApplyHeaders(request);

            return Task.FromResult(request);
        }

        private static void CheckAddBody(HttpRequestMessage requestMessage, object? body)
        {
            if (body == null)
            {
                return;
            }

            string jsonBody;

            if (body is string s)
            {
                jsonBody = s;
            }
            else
            {
                jsonBody = JsonSerializer.Serialize(body);
            }

            requestMessage.Content = new StringContent(jsonBody);
            requestMessage.Content.Headers.ContentType = new MediaTypeHeaderValue(ContentMediaType);
        }

        private static HttpMethod MapHttpMethod(HttpCallMethodType methodType)
        {
            switch (methodType)
            {
                case HttpCallMethodType.Get:
                    return HttpMethod.Get;
                case HttpCallMethodType.Post:
                    return HttpMethod.Post;
                case HttpCallMethodType.Patch:
                    return new HttpMethod("PATCH");
                case HttpCallMethodType.Delete:
                    return HttpMethod.Delete;
                case HttpCallMethodType.Put:
                    return HttpMethod.Put;
                default:
                    throw new ArgumentException($"Invalid RestCallMethodType{methodType}.");
            }
        }

        private void ApplyHeaders(HttpRequestMessage request)
        {
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue(ContentMediaType));
            request.Headers.Authorization = new AuthenticationHeaderValue("bearer", settingsProvider.Settings.PersonalAccessToken);
        }
    }
}