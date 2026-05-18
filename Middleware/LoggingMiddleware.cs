using System.Diagnostics;

namespace UserManagementAPI.Middleware
{
    public class LoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<LoggingMiddleware> _logger;

        public LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();

            // İsteğin işlenmesi için pipeline'daki bir sonraki adıma geçmesini sağlar
            await _next(context);

            stopwatch.Stop();

            // İstek metodu, rotası ve geçen süreyi loglar
            _logger.LogInformation(
                "Gelen İstek: {Method} {Path} - Yanıt Süresi: {ElapsedMilliseconds}ms - Durum Kodu: {StatusCode}",
                context.Request.Method,
                context.Request.Path,
                stopwatch.ElapsedMilliseconds,
                context.Response.StatusCode
            );
        }
    }
}