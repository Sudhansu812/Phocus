using System.Net;

namespace Phocus.Models.HTTP
{
    public class CustomHttpResponse<T>
    {
        public HttpStatusCode StatusCode { get; set; }
        public T? Data { get; set; }
        public string? Error { get; set; }
    }
}
