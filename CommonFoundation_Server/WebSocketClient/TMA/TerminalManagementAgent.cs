using CF.TotalCare.Api.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TMA.Simulated.Models;

namespace WebSocketClient.TMA
{
    /// <summary>
    /// The terminal management agent.
    /// </summary>
    public class TerminalManagementAgent
    {
        public event Action<string> ShowMessage = null;

        private readonly string _clientId = Factory.GetUniqueId();

        /// <summary>
        /// Starts the async.
        /// </summary>
        /// <param name="tokenSource">The token source.</param>
        /// <param name="serverUri">The server uri.</param>
        /// <returns>A Task.</returns>
        public async Task StartAsync(CancellationTokenSource tokenSource, Uri serverUri)
        {
            var lastActivity = new TimeKeeper();

            try
            {
                _ = Task.Run(() => StartAgentAsync(serverUri, lastActivity, tokenSource.Token), tokenSource.Token);
            }
            catch (Exception ex)
            {
                ShowMessage?.Invoke(ex.Message);

                tokenSource.Cancel();
            }

            //*
            // Restart if no last activity since 60 second(s) 
            while (DateTime.Now.Subtract(lastActivity.ActivityTime).TotalSeconds < 60)
            {
                await Task.Delay(1000 * 1);
            }

            lastActivity.ActivityTime = DateTime.Now;

            tokenSource.Cancel(true);

            await StartAsync(new CancellationTokenSource(), serverUri);
            //*/
        }

        /// <summary>
        /// Starts the agent async.
        /// </summary>
        /// <param name="token">The token.</param>
        /// <param name="serverUri">The server uri.</param>
        /// <param name="lastActivity">The last activity.</param>
        /// <returns>A Task.</returns>
        private async Task StartAgentAsync(Uri serverUri, TimeKeeper lastActivity, CancellationToken token)
        {
            var client = new ClientWebSocket();

            var bearerToken = await GetTokenFromServerAsync();
            client.Options.SetRequestHeader("Authorization", "Bearer " + bearerToken);

            var incident = Factory.GetLoadingIncidentMsg(_clientId);
            
            var msg = $"Client {_clientId}, Attempting to connect to server {serverUri} ...";
            ShowMessage?.Invoke(msg);

            await client.ConnectAsync(serverUri, token);

            lastActivity.ActivityTime = DateTime.Now;

            msg = $"Client {_clientId}, Connected to Server :------>>>>> {serverUri}";
            ShowMessage?.Invoke(msg);
            
            await SendDataAsync(incident, client, token);

            await ReceiveAsync(client, lastActivity, token);
        }

        /// <summary>
        /// Gets the token from server async.
        /// </summary>
        /// <returns>A Task.</returns>
        private async Task<string> GetTokenFromServerAsync()
        {
            var credentials = new { UserName = "admin", Password = "Admin!23" };

            var json = JsonConvert.SerializeObject(credentials);
            var data = new StringContent(json, Encoding.UTF8, "application/json");

            var url = "http://unixforapi.hazelsoft.net/api/v1/login";
            using var client = new HttpClient();

            var response = await client.PostAsync(url, data);

            var result = response.Content.ReadAsStringAsync().Result;
            var serverResponse = JsonConvert.DeserializeObject<ServerResponseModel>(result);

            result = serverResponse.Payload["token"].ToString();

            return result;
        }

        /// <summary>
        /// Receives the async.
        /// </summary>
        /// <param name="token">The token.</param>
        /// <param name="client">The client.</param>
        /// <param name="lastActivity">The last activity.</param>
        /// <returns>A Task.</returns>
        public async Task ReceiveAsync(ClientWebSocket client, TimeKeeper lastActivity, CancellationToken token)
        {
            var bytes = new byte[1024 * 4];
            var buffer = new ArraySegment<byte>(bytes);

            var result = await client.ReceiveAsync(buffer, token);
            while (result != null && !result.CloseStatus.HasValue)
            {
                using var ms = new MemoryStream();

                result = await ReceiveAsync(client, buffer, result, ms, token);

                if (result.MessageType == WebSocketMessageType.Text)
                {
                    using var reader = new StreamReader(ms, Encoding.UTF8);
                    var msg = await reader.ReadToEndAsync();

                    msg = JToken.Parse(msg).ToString(Formatting.Indented);
                    
                    ShowMessage?.Invoke($"<<<<<------: {msg}");

                    lastActivity.ActivityTime = DateTime.Now;

                    await ProcessMessagesFromServer(client, lastActivity, msg, token);
                }

                result = await client.ReceiveAsync(buffer, token);
            }
        }

        /// <summary>
        /// Processes the messages from server.
        /// </summary>
        /// <param name="token">The token.</param>
        /// <param name="client">The client.</param>
        /// <param name="lastActivity">The last activity.</param>
        /// <param name="msg">The msg.</param>
        /// <returns>A Task.</returns>
        private async Task ProcessMessagesFromServer(ClientWebSocket client, TimeKeeper lastActivity, string msg, CancellationToken token)
        {
            var dictionary = JsonConvert.DeserializeObject<Dictionary<string, object>>(msg);
            if (dictionary != null)
            {
                foreach (var item in dictionary)
                {
                    msg = JsonConvert.SerializeObject(item.Value);
                    if (item.Key == "HeartbeatRequest")
                    {
                        var heartbeatRequest = JsonConvert.DeserializeObject<HeartbeatRequestModel>(msg);
                        if (heartbeatRequest != null)
                        {
                            lastActivity.ActivityTime = DateTime.Now;

                            dictionary = new Dictionary<string, object>
                            {
                                ["HeartbeatResponse"] = new HeartbeatResponseModel
                                {
                                    MessageId = heartbeatRequest.MessageId,
                                    ClientId = _clientId //+ "a"
                                }
                            };

                            await SendDataAsync(dictionary, client, token);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Receives the async.
        /// </summary>
        /// <param name="webSocket">The web socket.</param>
        /// <param name="buffer">The buffer.</param>
        /// <param name="result">The result.</param>
        /// <param name="ms">The ms.</param>
        /// <param name="token">The token.</param>
        /// <returns>A Task.</returns>
        private static async Task<WebSocketReceiveResult> ReceiveAsync(ClientWebSocket webSocket,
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
                    result = await webSocket.ReceiveAsync(buffer, token);
                } while (!result.EndOfMessage);

                ms.Write(buffer.Array, buffer.Offset, result.Count);
            }
            ms.Seek(0, SeekOrigin.Begin);

            return result;
        }

        /// <summary>
        /// Sends the data async.
        /// </summary>
        /// <param name="obj">The obj.</param>
        /// <param name="token">The token.</param>
        /// <param name="client">The client.</param>
        /// <returns>A Task.</returns>
        public async Task SendDataAsync(object obj, ClientWebSocket client, CancellationToken token)
        {
            if (client.State == WebSocketState.Open)
            {
                var msg = JsonConvert.SerializeObject(obj);
                if (!string.IsNullOrEmpty(msg))
                {
                    var byteToSend = new ArraySegment<byte>(Encoding.UTF8.GetBytes(msg));
                    await client.SendAsync(byteToSend, WebSocketMessageType.Text, true, token);

                    msg = JToken.Parse(msg).ToString(Formatting.Indented);
                    ShowMessage?.Invoke(":------>>>>> " + msg);
                }
            }
        }
    }
}
