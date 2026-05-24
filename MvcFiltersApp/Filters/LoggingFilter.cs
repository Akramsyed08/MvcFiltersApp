using Microsoft.AspNetCore.Mvc.Filters;
using MvcFiltersApp.Services;

namespace MvcFiltersApp.Filters
{
    public class LoggingFilter : IActionFilter
    {
        private readonly ILoggingService _logger;

        public LoggingFilter(ILoggingService logger)
        {
            _logger = logger;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            _logger.Log("Request: " + context.HttpContext.Request.Path);
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            _logger.Log("Response: " + context.HttpContext.Response.StatusCode);
        }
    }
}