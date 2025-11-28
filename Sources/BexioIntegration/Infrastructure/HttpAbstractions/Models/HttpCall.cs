
namespace Mmu.Mlh.BexioIntegration.Infrastructure.HttpAbstractions.Models
{
    public class HttpCall
    {
        public HttpCall(
            string requestUri,
            HttpCallMethodType methodType,
            object? body = null)
        {
            RequestUri = requestUri;
            MethodType = methodType;
            Body = body;
        }

        public object? Body { get; }
        public HttpCallMethodType MethodType { get; }
        public string RequestUri { get; }
    }
}