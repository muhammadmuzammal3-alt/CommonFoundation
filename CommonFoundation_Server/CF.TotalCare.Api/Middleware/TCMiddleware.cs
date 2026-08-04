using CF.TotalCare.Api.Services.ClientsManager;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Middleware
{
    /// <summary>
    /// The total care middleware.
    /// Will be used to route web socket requests to appropriate recipients.
    /// </summary>
    public class TCMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IClientsManagerService _manager;

        /// <summary>
        /// Initializes a new instance of the <see cref="TCMiddleware"/> class.
        /// </summary>
        /// <param name="next">The next.</param>
        /// <param name="manager">The manager.</param>
        public TCMiddleware(RequestDelegate next, IClientsManagerService manager)
        {
            _next = next;
            _manager = manager;
        }

        /// <summary>
        /// Invokes asynchronously.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <returns>A Task.</returns>
        public async Task InvokeAsync(HttpContext context)
        {
            if (!context.WebSockets.IsWebSocketRequest)
            {
                await _next(context);
                return;
            }

            using var webSocket = await context.WebSockets.AcceptWebSocketAsync();

            var socketFinishedTcs = new TaskCompletionSource<object>();

            await _manager.ManageAsync(webSocket, socketFinishedTcs);

            await socketFinishedTcs.Task;
        }
    }
}