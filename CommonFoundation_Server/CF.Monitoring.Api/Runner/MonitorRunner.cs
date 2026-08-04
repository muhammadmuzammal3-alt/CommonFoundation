using CF.Communication.Core.Constants;
using CF.Communication.Core.Models;
using CF.EventBus.RabbitMQ.Event;
using CF.EventBus.RabbitMQ.Sender;
using CF.Monitoring.Api.Entities;
using CF.Monitoring.Api.Models;
using CF.Shared.Mvc.Extensions;
using CF.Shared.Mvc.Options;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace CF.Monitoring.Api.Runner
{
    /// <summary>
    /// The monitor runner.
    /// </summary>
    public class MonitorRunner
    {
        private static bool _running = false;

        private readonly HttpClient _httpClient;
        private readonly IEventSender _sender;
        private readonly ILogger<MonitorRunner> _logger;
        private readonly MonitoringOptions _options;
        private readonly string _corelationId;

        /// <summary>
        /// Keep the current status (Healthy, Degraded, Unhealthy) for every microservice and DB.
        /// This values are ONLY used by the Gateway's CustomLoadBalancer for the Service Discovery!!!
        /// For dashboard use Db to get analytical values.
        /// </summary>
        public ConcurrentDictionary<string, MonitoredStatus> ServicesStatus { get; set; } = new();

        /// <summary>
        /// Initializes a new instance of the <see cref="MonitorRunner"/> class.
        /// </summary>
        /// <param name="options">The options.</param>
        /// <param name="httpClient">The http client.</param>
        /// <param name="sender">The sender.</param>
        /// <param name="httpContext">The http context.</param>
        /// <param name="logger"></param>
        public MonitorRunner(IOptions<MonitoringOptions> options, 
                                HttpClient httpClient, 
                                IEventSender sender, 
                                IHttpContextAccessor httpContext,
                                ILogger<MonitorRunner> logger)
        {
            _options = options.Value;
            _httpClient = httpClient;
            _sender = sender;
            _logger = logger;

            if (httpContext != null && httpContext.HttpContext != null)
                _corelationId = httpContext.HttpContext.GetCorelationId();
            else
                _corelationId = Guid.NewGuid().ToString();
        }

        /// <summary>
        /// Gets the list of servers.
        /// </summary>
        /// <returns>A Task.</returns>
        private async Task<List<string>> GetListOfServers(HttpClient client, string servicesListEndpoint, int wait = 5 * 1000)
        {
            // Wait for the gateway to become active
            await Task.Delay(wait);

            try
            {
                var result = await client.GetAsync(servicesListEndpoint);
                if (result.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    string responseBody = await result.Content.ReadAsStringAsync();

                    var list = JsonConvert.DeserializeObject<List<string>>(responseBody);

                    if (list == null)
                    {
                        throw new Exception($"Error getting services details from: {servicesListEndpoint}");
                    }

                    list.Add(new Uri(servicesListEndpoint).GetLeftPart(UriPartial.Authority));

                    return list.Where(x => x.StartsWith("http")).ToList();
                }
            }
            catch (Exception ex) 
            {
                _logger.Log(LogLevel.Error, ex.Message, ex);
            }

            // Increment delay by 5 seconds
            wait += (5 * 1000);

            return await GetListOfServers(client, servicesListEndpoint, wait);
        }

        /// <summary>
        /// Starts the monitoring.
        /// </summary>
        public void StartMonitoring()
        {
            if (!_running)
            {
                _running = true;
                Task.Run(() => Initialize());
            }
        }

        /// <summary>
        /// Initializes the servers status.
        /// </summary>
        private async Task Initialize()
        {
            // Get list of servers
            var servers = await GetListOfServers(_httpClient, _options.ServicesListEndpoint);

            // Wait for the services to become active
            await Task.Delay(30 * 1000);

            // Start runner
            await Task.Run(() => DoRun());

            // Initialize List
            await InitializeList(servers);
        }

        /// <summary>
        /// Initializes the list.
        /// </summary>
        /// <param name="servers">The servers.</param>
        /// <returns>A Task.</returns>
        private async Task InitializeList(List<string> servers)
        {
            // return if all servers are already processed
            if (servers == null || servers.Count == 0) return;
            
            var url = servers[0];
            try
            {
                var result = await _httpClient.GetAsync(url + "/api/v1/ServiceInfo");
                if (result.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    var responseBody = await result.Content.ReadAsStringAsync();

                    var info = JsonConvert.DeserializeObject<ServiceInformation>(responseBody);

                    if (ServicesStatus.TryAdd(url, new MonitoredStatus
                    {
                        Url = url,
                        Info = info
                    }))
                        servers.Remove(url);
                }
            }
            catch 
            {
                servers.Remove(url);
            }

            await InitializeList(servers);
        }

        /// <summary>
        /// Runner function.
        /// </summary>
        private async void DoRun()
        {
            while (true)
            {
                foreach (var server in ServicesStatus)
                {
                    var currentStatus = server.Value;
                    MonitoringResult serviceResult = null;
                    try
                    {
                        var result = await _httpClient.GetAsync(currentStatus.Url.Trim('/') + "/HealthCheck"); // <--- check if Server.Url ends with / and trim it, in order not to end up with //hc
                        if (result.StatusCode == System.Net.HttpStatusCode.OK)
                        {
                            var responseBody = await result.Content.ReadAsStringAsync();
                            serviceResult = JsonConvert.DeserializeObject<MonitoringResult>(responseBody); // see results.json
                            if (serviceResult.IsHealthy())
                            {
                                currentStatus.SetStatusHealthy(serviceResult);
                                continue;
                            }
                        }
                        currentStatus.SetStatusUnhealthy(serviceResult);
                    }
                    catch
                    {
                        currentStatus.SetStatusUnhealthy(serviceResult);
                    }
                    finally
                    {
                        if (currentStatus.IsCritical(_options.ConsectiveFailureCount, _options.WaitingTime))
                            SendStatusChangeEmail(currentStatus);
                    }
                }

                // Wait after each cycle
                await Task.Delay(30 * 1000);
            }
        }

        /// <summary>
        /// Sends the status change email async.
        /// </summary>
        /// <returns>A Task.</returns>
        private void SendStatusChangeEmail(MonitoredStatus status)
        {
            var statusString = $"[{_corelationId}] Status of {status.Info.ServiceName} is Unhealthy.";

            _logger.LogError(statusString);

            if (_options != null && _options.EmailRecipient != null)
            {
                var model = new MailMessageModel(_corelationId);

                foreach (var recipient in _options.EmailRecipient)
                {
                    model.To.Add(recipient);
                }

                model.Subject = statusString;
                model.Body = JsonConvert.SerializeObject(status, Formatting.Indented);

                var msg = new MQEvent<MailMessageModel>(CommunicationConstants.SendEmailQueue, model);
                _sender.SendEvent(msg);

                status.EmailSentSuccessfully();
            }
        }
    }
}
