namespace Mmu.Mlh.BexioIntegration.Infrastructure.HttpAbstractions.Models
{
    public class HttpCallResult<T>(int statusCode, string returnMessage, T result) : HttpCallResult(statusCode, returnMessage)
    {
        public T Result { get; } = result;

        public static HttpCallResult<T> CreateFailure(string returnMessage, T result = default!)
        {
            return new HttpCallResult<T>(500, returnMessage, result);
        }
    }

    public class HttpCallResult(int statusCode, string returnMessage)
    {
        public string ReturnMessage { get; } = returnMessage;
        public bool WasSuccess => StatusCode >= 200 && StatusCode <= 299;
        private int StatusCode { get; } = statusCode;

        public static HttpCallResult CreateFailure(string returnMessage)
        {
            return new HttpCallResult(500, returnMessage);
        }
    }
}