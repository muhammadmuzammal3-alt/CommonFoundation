using CF.TotalCare.Api.Helpers;
using CF.TotalCare.Api.Services.DataProcessor;
using System;
using System.IO;
using System.Net.WebSockets;
using System.Threading;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Services.DataReceiver.Impl
{
    /// <summary>
    /// The data receiver service.
    /// </summary>
    public class DataReceiverService : IDataReceiverService
    {
        private static readonly int DEFAULT_BUFFER_SIZE_IN_BYTES = 1024 * 4;

        private readonly IDataProcessorService _processData;

        /// <summary>
        /// Initializes a new instance of the <see cref="DataReceiverService"/> class.
        /// </summary>
        /// <param name="processData">The process data service.</param>
        public DataReceiverService(IDataProcessorService processData)
        {
            _processData = processData;
        }

        /// <summary>
        /// Receives the messages async.
        /// </summary>
        /// <param name="client">The web socket client.</param>
        /// <param name="token">The cancellation token.</param>
        /// <returns>A Task.</returns>
        public async Task ReceiveAsync(WSClientInfo client, CancellationToken token)
        {
            var bytes = new byte[DEFAULT_BUFFER_SIZE_IN_BYTES];
            var buffer = new ArraySegment<byte>(bytes);

            var result = await client.ReceiveAsync(buffer, token);
            while (!result.CloseStatus.HasValue)
            {
                using var ms = new MemoryStream();

                result = await ReceiveAsync(client, buffer, result, ms, token);

                await _processData.ProcessDataAsync(client, ms, result.MessageType == WebSocketMessageType.Text, token);

                result = await client.ReceiveAsync(buffer, token);
            }

            await client.CloseAsync(result, token);
        }

        /// <summary>
        /// Receives the data from client async.
        /// </summary>
        /// <param name="client">The web socket client info.</param>
        /// <param name="buffer">The buffer.</param>
        /// <param name="result">The result.</param>
        /// <param name="ms">The memory stream.</param>
        /// <param name="token">The cancellation token.</param>
        /// <returns>A Task.</returns>
        private static async Task<WebSocketReceiveResult> ReceiveAsync(WSClientInfo client,
                                                                        ArraySegment<byte> buffer,
                                                                        WebSocketReceiveResult result,
                                                                        MemoryStream ms,
                                                                        CancellationToken token)
        {
            if (result.EndOfMessage)
            {
                ms.Write(buffer.Array, buffer.Offset, result.Count);
            }
            else
            {
                do
                {
                    ms.Write(buffer.Array, buffer.Offset, buffer.Count);
                    result = await client.ReceiveAsync(buffer, token);
                } while (!result.EndOfMessage);

                ms.Write(buffer.Array, buffer.Offset, result.Count);
            }
            ms.Seek(0, SeekOrigin.Begin);

            return result;
        }
    }
}
