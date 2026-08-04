using System;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Helpers
{
    /// <summary>
    /// The web socket client.
    /// </summary>
    public class WSClientInfo
    {
        private readonly WebSocket _socket;
        private readonly CancellationTokenSource _tokenSource;

        /// <summary>
        /// Gets the last communication activity.
        /// </summary>
        public DateTime LastCommunicationActivity { get; private set; } = DateTime.Now;

        /// <summary>
        /// Initializes a new instance of the <see cref="WSClientInfo"/> class.
        /// </summary>
        /// <param name="socket">The socket.</param>
        /// <param name="tokenSource">The cancellation token.</param>
        public WSClientInfo(WebSocket socket, CancellationTokenSource tokenSource)
        {
            _socket = socket;
            _tokenSource = tokenSource;
            Key = Guid.NewGuid().ToString();
        }

        /// <summary>
        /// Gets or sets the client id.
        /// </summary>
        public string ClientId { get; set; }

        /// <summary>
        /// Gets the key.
        /// </summary>
        public string Key { get; }

        /// <summary>
        /// Sends the text async.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <param name="token">The cancellation token.</param>
        /// <returns>A Task.</returns>
        public async Task SendTextAsync(string text, CancellationToken token)
        {
            LastCommunicationActivity = DateTime.Now;
            await _socket.SendAsync(Encoding.UTF8.GetBytes(text), WebSocketMessageType.Text, true, token);
        }

        /// <summary>
        /// Receives the async.
        /// </summary>
        /// <param name="buffer">The buffer.</param>
        /// <param name="token">The cancellation token.</param>
        /// <returns>A Task.</returns>
        internal async Task<WebSocketReceiveResult> ReceiveAsync(ArraySegment<byte> buffer, CancellationToken token)
        {
            LastCommunicationActivity = DateTime.Now;

            //Connection happens here.
            return await _socket.ReceiveAsync(buffer, token);
        }

        /// <summary>
        /// Closes the async.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="token">The cancellation token.</param>
        /// <returns>A Task.</returns>
        internal async Task CloseAsync(WebSocketReceiveResult result, CancellationToken token)
        {
            await _socket.CloseAsync(result.CloseStatus.Value, result.CloseStatusDescription, token);
        }

        /// <summary>
        /// Is socket open.
        /// </summary>
        /// <returns>A bool.</returns>
        internal bool IsOpen()
        {
            return !_socket.CloseStatus.HasValue;
        }

        /// <summary>
        /// Cancels the tasks.
        /// </summary>
        public void CancelTasks()
        {
            _tokenSource.Cancel();
        }
    }
}
