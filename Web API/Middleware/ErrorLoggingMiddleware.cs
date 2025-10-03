using Application.Services;

namespace Web_API.Middleware
{
    public class ErrorLoggingMiddleware
    {
        private readonly RequestDelegate _next;

        public ErrorLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, ErrorLogService errorLogService)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await errorLogService.LogAsync(
                    context.Request.Path,
                    ex.Message,
                    ex.ToString()
                );

                context.Response.StatusCode = 500;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsJsonAsync(new
                {
                    error = "An unexpected error occurred. Please contact support.",
                    path = context.Request.Path
                });
            }
        }
    }
}
