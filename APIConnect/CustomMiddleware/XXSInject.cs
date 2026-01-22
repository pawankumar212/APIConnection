using Ganss.XSS;
using Microsoft.Extensions.Primitives;

namespace APIConnect.CustomMiddleware
{
    public class XXSInject
    {
        private readonly RequestDelegate _next;
        private readonly HtmlSanitizer _sanitizer;
        public XXSInject(RequestDelegate next, HtmlSanitizer sanitizer)
        {
            _next = next; _sanitizer = sanitizer;
        }
        public async Task InvokeAsync(HttpContext context)
        {

            bool maliciousDetected = false;

            // Sanitize query string values
            var queryCollection = new QueryCollection(
                context.Request.Query.ToDictionary(
                    kvp => kvp.Key,
                    kvp =>
                    {
                        var sanitized = kvp.Value.Select(v => _sanitizer.Sanitize(v)).ToArray();
                        if (sanitized.Any(v => v != kvp.Value)) maliciousDetected = true;
                        return new StringValues(sanitized);
                    }
                )
            );
            context.Request.Query = queryCollection;

            // Sanitize form values if present
            if (context.Request.HasFormContentType)
            {
                var formCollection = new FormCollection(
                    context.Request.Form.ToDictionary(
                        kvp => kvp.Key,
                        kvp =>
                        {
                            var sanitized = kvp.Value.Select(v => _sanitizer.Sanitize(v)).ToArray();
                            if (sanitized.Any(v => v != kvp.Value)) maliciousDetected = true;
                            return new StringValues(sanitized);
                        }
                    )
                );
                context.Request.Form = formCollection;
            }

            // If malicious input detected → return 400 Bad Request
            if (maliciousDetected)
            {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                await context.Response.WriteAsync("Bad Request: Malicious input detected");
                return; // stop pipeline
            }

            // Add security headers
            context.Response.OnStarting(() =>
            {
                context.Response.Headers["X-XSS-Protection"] = "1; mode=block";
                context.Response.Headers["Content-Security-Policy"] = "default-src 'self'";
                return Task.CompletedTask;
            });
        }
    }
}

