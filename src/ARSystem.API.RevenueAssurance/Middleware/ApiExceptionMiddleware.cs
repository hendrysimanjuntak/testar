using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using System.Diagnostics;
using System.Net;
using System.Text.Json;

namespace ARSystem.API.RevenueAssurance.Middleware
{
    public class ApiExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ApiExceptionMiddleware> _logger;
        private readonly IHostEnvironment _env;

        public ApiExceptionMiddleware(RequestDelegate next, ILogger<ApiExceptionMiddleware> logger, IHostEnvironment env)
        {
            _next = next;
            _logger = logger;
            _env = env;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);

                var trace = new StackTrace(ex, true);
                var frame = trace.GetFrames()?.FirstOrDefault(f =>
                    f.GetMethod()?.DeclaringType?.Name?.Contains("<") == true);

                var declaringType = frame?.GetMethod()?.DeclaringType;
                string? fullTypeName = declaringType?.FullName;
                string? rawMethodName = frame?.GetMethod()?.Name;

                string? parsedMethodName = declaringType?.Name;

                if (!string.IsNullOrEmpty(parsedMethodName) && parsedMethodName.Contains("<") && parsedMethodName.Contains(">"))
                {
                    int start = parsedMethodName.IndexOf('<') + 1;
                    int end = parsedMethodName.IndexOf('>');
                    parsedMethodName = parsedMethodName.Substring(start, end - start);
                }

                string? serviceFullName = declaringType?.FullName;

                string? serviceName = null;

                if (!string.IsNullOrEmpty(serviceFullName))
                {
                    var parts = serviceFullName.Split('+');
                    if (parts.Length > 0)
                    {
                        var fullClassName = parts[0];
                        var prefix = "ARSystem.Application.Services.";
                        if (fullClassName.StartsWith(prefix))
                        {
                            serviceName = fullClassName.Substring(prefix.Length);
                        }
                        else
                        {
                            serviceName = fullClassName;
                        }
                    }
                }

                var logData = new logError
                {
                    Message = ex.Message,
                    InnerException = ex.InnerException?.Message.ToString(),
                    Project = ex.Source,
                    Service = serviceName,
                    Method = parsedMethodName,
                    StackTrace = ex.StackTrace?.ToString(),
                };

                var logService = context.RequestServices.GetService<IlogErrorService>();
                if (logService != null)
                {
                    try
                    {
                        await logService.AddAsync(logData);
                    }
                    catch (Exception logEx)
                    {
                        _logger.LogError(logEx, "Failed to log error to database.");
                    }
                }

                context.Response.ContentType = "application/json";
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;


                var response = ApiResponse<object>.Fail(
                    statusCode: context.Response.StatusCode,
                    message: $"Please contact IT Helpdesk with error ID: {logData.ID}",
                    ex,
                    includeStackTrace: _env.IsDevelopment()
                );

                var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
                var json = JsonSerializer.Serialize(response, options);
                await context.Response.WriteAsync(json);
            }
        }
    }

}
