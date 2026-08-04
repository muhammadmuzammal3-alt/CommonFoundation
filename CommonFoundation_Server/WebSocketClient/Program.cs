using Newtonsoft.Json.Linq;
using System;
using System.Diagnostics;
using System.Threading.Tasks;
using WebSocketClient.TMA;

namespace WebSocketClient
{
    /// <summary>
    /// The program.
    /// </summary>
    public class Program
    {
        /// <summary>
        /// Main function.
        /// </summary>
        /// <param name="args">The args.</param>
        /// <returns>A Task.</returns>
        static async Task Main()
        {
            Uri serverUri = null;

            // Prompt user for valid url
            bool flag = GetValidUrlFromUser(ref serverUri);

            if (!flag)
            {
                await RunAgentManager(serverUri);
                ProcessUserInputs();
            }
        }

        /// <summary>
        /// Gets the valid url from user.
        /// </summary>
        /// <param name="serverUri">The server uri.</param>
        /// <returns>A bool.</returns>
        private static bool GetValidUrlFromUser(ref Uri serverUri)
        {
            bool flag = true;
            do
            {
                //Console.WriteLine("Enter the Server Uri to Connect : ");
                //var url = Console.ReadLine();
                string url;
                //url = "ws://unixforapi.hazelsoft.net/tc/ws";
                url = "ws://localhost:6009/ws";
                //url = "ws://localhost:9000/tc/ws";
                try
                {
                    if (string.IsNullOrWhiteSpace(url)) break;

                    serverUri = new Uri(url);
                    flag = false;
                }
                catch (Exception ex)
                {
                    ShowMessage(ex.Message);
                }
            } while (flag);
            return flag;
        }

        /// <summary>
        /// Runs the agent manager.
        /// </summary>
        /// <param name="serverUri">The server uri.</param>
        /// <returns>A Task.</returns>
        private static async Task<TMAgentManager> RunAgentManager(Uri serverUri)
        {
            var config = new TMAManagerConfiguration
            {
                NoOfAgents = 1
            };
            var manager = new TMAgentManager(serverUri, config);
            manager.ShowMessage += Manager_ShowMessage;
            await manager.ManageAsync();
            return manager;
        }

        /// <summary>
        /// Processes the user inputs.
        /// </summary>
        private static void ProcessUserInputs()
        {
            bool flag = true;
            while (flag)
            {
                Console.Title = "Press [Esc] to exit.";
                var keyInfo = Console.ReadKey();
                switch (keyInfo.Key)
                {
                    case ConsoleKey.Escape:
                        flag = false;
                        break;
                    default:
                        break;
                }
            }
        }

        /// <summary>
        /// Managers the show message.
        /// </summary>
        /// <param name="obj">The obj.</param>
        private static void Manager_ShowMessage(string obj) => ShowMessage(obj);

        /// <summary>
        /// Shows the message.
        /// </summary>
        /// <param name="message">The message.</param>
        private static void ShowMessage(string message)
        {
            var msg = $"[{DateTime.Now.ToLongTimeString()}] - {message}";
            Console.WriteLine(msg);

            Console.WriteLine();
            Console.WriteLine();
        }
    }
}
