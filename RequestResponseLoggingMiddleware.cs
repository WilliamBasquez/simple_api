namespace UserManagementAPI
{
  public class RequestResponseLoggingMiddleware(RequestDelegate next, ILogger<RequestResponseLoggingMiddleware> logger)
  {
    private readonly RequestDelegate _next = next;
    private readonly ILogger<RequestResponseLoggingMiddleware> _logger = logger;

    public async Task InvokeAsync(HttpContext context)
    {
      var requestTime = DateTime.UtcNow;
      _logger.LogInformation("Request {Method} {Path} started at {Timestamp}",
          context.Request.Method,
          context.Request.Path,
          requestTime.ToString("o"));

      await _next(context);

      var responseTime = DateTime.UtcNow;
      var status = context.Response.StatusCode;
      _logger.LogInformation("Response for {Method} {Path} completed at {Timestamp} with status {Status}",
          context.Request.Method,
          context.Request.Path,
          responseTime.ToString("o"),
          status);
    }
  }
}