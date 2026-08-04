using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WebSocketClient.TMA
{
    /// <summary>
    /// The tm agent manager.
    /// </summary>
    public class TMAgentManager
    {
        public event Action<string> ShowMessage = null;

        readonly List<TerminalManagementAgent> _agents = new();
        private readonly Uri _serverUri;
        private readonly TMAManagerConfiguration _config;

        /// <summary>
        /// Initializes a new instance of the <see cref="TMAgentManager"/> class.
        /// </summary>
        /// <param name="serverUri">The server uri.</param>
        /// <param name="config">The config.</param>
        public TMAgentManager(Uri serverUri, TMAManagerConfiguration config)
        {
            _serverUri = serverUri;
            _config = config;
        }

        /// <summary>
        /// Manages the async.
        /// </summary>
        /// <returns>A Task.</returns>
        public async Task ManageAsync()
        {
            var source = new System.Threading.CancellationTokenSource();

            for (int i = 0; i < _config.NoOfAgents; i++)
            {
                var tma = new TerminalManagementAgent();
                tma.ShowMessage += ShowMessage;

                try
                {
                    ShowMessage?.Invoke($"+++++++++++ Starting Agent # [-{i + 1}-] ... ");

                    _agents.Add(tma);

                    await Task.Delay(1000 * Randomizer.GetRandom(1, 3));

                    _ = Task.Run(() => tma.StartAsync(source, _serverUri), source.Token);

                    ShowMessage?.Invoke($" ... Agent # [-{i + 1}-] Started +++++++++++");
                }
                catch (Exception ex)
                {
                    ShowMessage?.Invoke(ex.Message);

                    source.Cancel();

                    break;
                }
            }
        }
    }
}
