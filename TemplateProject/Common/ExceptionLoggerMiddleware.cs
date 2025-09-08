using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TemplateProjectProject.Common
{
    public class ExceptionLoggerMiddleware
    {
        RequestDelegate requestDelegate;
        ILogger<ExceptionLoggerMiddleware> logger;

        public ExceptionLoggerMiddleware(RequestDelegate requestDelegate, ILogger<ExceptionLoggerMiddleware> logger)
        {
            this.requestDelegate = requestDelegate;
            this.logger = logger;

        }

        public async Task Invoke(HttpContext context)
        {
            string logMessage = context.Request?.Method + context.Request?.Path.Value + context.Response?.StatusCode;
            try
            {
                logger.LogError(logMessage);
                await requestDelegate(context);
            }
            catch(Exception ex)
            {
                logger.LogError(logMessage + " " + ex.Message);

                context.Response?.WriteAsJsonAsync(JsonSerializer.Serialize(ex.Message));
            }
        }
    }
}
