using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using System.Diagnostics;

namespace UserManagementAPI.Middleware
{
    public class RequestResponseLoggingMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestResponseLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Log the incoming request
            var request = context.Request;
            Debug.WriteLine($"Incoming Request: Method = {request.Method}, Path = {request.Path}");

            // Call the next middleware in the pipeline
            await _next(context);

            // Log the outgoing response
            var response = context.Response;
            Debug.WriteLine($"Outgoing Response: Status Code = {response.StatusCode}");
        }
    }
}
