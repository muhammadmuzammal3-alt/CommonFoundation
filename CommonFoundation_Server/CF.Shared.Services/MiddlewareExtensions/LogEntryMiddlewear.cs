using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace CF.Shared.Services.MiddlewareExtensions
{
    /// <summary>
    /// The log entry middlewear.
    /// </summary>
    public class LogEntryMiddlewear
    {
        private readonly ILogger _logger;
        private readonly RequestDelegate _next;

        /// <summary>
        /// Initializes a new instance of the <see cref="LogEntryMiddlewear"/> class.
        /// </summary>
        /// <param name="next">The next.</param>
        /// <param name="logger">The logger.</param>
        public LogEntryMiddlewear(RequestDelegate next, ILogger<LogEntryMiddlewear> logger)
        {
            _next = next;
            _logger = logger;
        }

        /// <summary>
        /// Invokes async.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <returns>A Task.</returns>
        public async Task InvokeAsync(HttpContext context)
        { 
            // Log information
            _logger.LogInformation("Request {method} {url} => {statusCode}",
                                       context.Request?.Method,
                                       context.Request?.Path.Value,
                                       context.Response?.StatusCode);

            // Call the next delegate/middleware in the pipeline
            await _next(context);
        }
    }
}
