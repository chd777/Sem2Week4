using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace Sem2Week4.Middleware
{
    public class RequestLoggerMiddleware(RequestDelegate next, ILogger<RequestLoggerMiddleware>  logger)
        {
        public async Task InvokeAsync(HttpContext context)
        {
           var requestDateTime = DateTime.UtcNow;
            var requestMethod = context.Request.Method;
            var path = context.Request.Path;
            var userRole = "Anonymous";




            await next(context);

            if (context.User.Identity.IsAuthenticated == true)
            {
                var roles = context.User.Claims.Where(c => c.Type.Contains("roles")).Select(c => c.Value).ToList();
                if (roles.Any())
                {
                    userRole = string.Join(",", roles);
                }
            }
            var statusCode = context.Response.StatusCode;
            var responseTime= (DateTime.UtcNow - requestDateTime ).TotalMilliseconds;

            logger.LogInformation($"[{requestDateTime}]{requestMethod}{path} | Status: {statusCode} | Time {responseTime}ms");
        }
    }
}
