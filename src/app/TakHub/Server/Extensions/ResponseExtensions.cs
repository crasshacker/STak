using Microsoft.AspNetCore.Http;
using STak.TakHub.Helpers;

namespace STak.TakHub.Extensions
{
    public static class ResponseExtensions
    {
        public static void AddApplicationError(this HttpResponse response, string message)
        {
            response.Headers.Append("Application-Error", Strings.RemoveAllNonPrintableCharacters(message));
            response.Headers.Append("access-control-expose-headers", "Application-Error"); // CORS
        }
    }
}
