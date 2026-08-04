using Microsoft.AspNetCore.Builder;

namespace CF.Shared.Services.MiddlewareExtensions
{
    /// <summary>
    /// The extension method.
    /// </summary>
    public static class ExtensionMethod
    {
        /// <summary>
        /// Uses the request logging.
        /// </summary>
        /// <param name="builder">The builder.</param>
        /// <returns>An IApplicationBuilder.</returns>
        public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<LogEntryMiddlewear>();
        }
    }
}
