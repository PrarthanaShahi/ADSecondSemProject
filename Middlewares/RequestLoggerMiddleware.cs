namespace L3C4WebApi.Middlewares
{
	public class RequestLoggerMiddleware(RequestDelegate next, ILogger<RequestLoggerMiddleware> logger)
	{
		public async Task InvokeAsync(HttpContext context)
		{
			var requestDateTime = DateTime.UtcNow;
			var requestMethod = context.Request.Method;
			var path = context.Request.Path;
			var userRole = "Anonymous";

			await next(context);

			if (context.User?.Identity?.IsAuthenticated == true)
			{
				var roles = context.User.Claims.Where(c => c.Type.Contains("role")).Select(c => c.Value);
				if (roles.Any())
				{
					userRole = string.Join(",", roles);
				}
			}

			var statusCode = context.Response.StatusCode;
			var responseTime = (DateTime.UtcNow - requestDateTime).TotalMilliseconds;

			logger.LogInformation($"[{requestDateTime}] {requestMethod} {path} | User: {userRole} | Status: {statusCode} | Time: {responseTime}ms");
			//
		}
	}
}
