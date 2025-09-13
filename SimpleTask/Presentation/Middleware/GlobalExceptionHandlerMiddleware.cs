using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Text.Json;

namespace Presentation.Middleware
{
    public class GlobalExceptionHandlerMiddleware : IMiddleware
    {
        private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

        public GlobalExceptionHandlerMiddleware(ILogger<GlobalExceptionHandlerMiddleware> logger)
        {
            _logger = logger;
        }
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);

                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

                ProblemDetails problem = new()
                {
                    Title = "Server Error.",
                    Type = "Server Error",
                    Detail = ex.Message,
                    Status = context.Response.StatusCode
                };

                string json = JsonSerializer.Serialize(problem);

                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync(json);
            }

        }
    }
}
