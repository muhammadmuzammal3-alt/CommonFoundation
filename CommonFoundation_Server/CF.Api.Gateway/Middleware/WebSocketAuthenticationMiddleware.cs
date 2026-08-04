using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace CF.Api.Gateway.Middleware
{
    /// <summary>
    /// The web socket authentication middleware.
    /// </summary>
    public class WebSocketAuthenticationMiddleware
    {
        private readonly RequestDelegate _next;

        /// <summary>
        /// Initializes a new instance of the <see cref="WebSocketAuthenticationMiddleware"/> class.
        /// </summary>
        /// <param name="next">The next.</param>
        public WebSocketAuthenticationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        /// <summary>
        /// Invokes asynchronously.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <returns>A Task.</returns>
        public async Task InvokeAsync(HttpContext context)
        {
            if (context.WebSockets.IsWebSocketRequest)
                if (!context.User.Identity.IsAuthenticated)
                {
                    context.Response.StatusCode = 401;
                    return;
                }
            await _next(context);
        }
    }
}
