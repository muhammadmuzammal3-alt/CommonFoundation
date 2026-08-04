using CF.Api.Gateway.Services.RoutesService;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace CF.Api.Gateway.Services.Pinging
{
    /// <summary>
    /// The pinging service.
    /// </summary>
    public class PingingService : BackgroundService
    {
        private readonly List<string> _routesList;
        private readonly HttpClient _httpClient;
        private readonly int _pingDelayInMilliseconds;

        private List<string> _ignoreRoutesList = new();

        /// <summary>
        /// Initializes a new instance of the <see cref="PingingService"/> class.
        /// </summary>
        /// <param name="provider">The service provider.</param>
        public PingingService(IServiceProvider provider)
        {
            var scope = provider.CreateScope();
            var routesService = scope.ServiceProvider.GetService<IRoutesService>();
            var config = scope.ServiceProvider.GetService<IConfiguration>();

            int pingDelayInSeconds = config.GetValue<int>(nameof(pingDelayInSeconds));

            _pingDelayInMilliseconds = pingDelayInSeconds * 1000;
            _httpClient = scope.ServiceProvider.GetService<HttpClient>();
            _routesList = routesService.GetAll();
            _routesList = _routesList.Select(x => x.Trim('/') + "/api/v1/monitoring/ping").ToList();
        }

        /// <summary>
        /// Executes the logic async.
        /// </summary>
        /// <param name="stoppingToken">The stopping token.</param>
        /// <returns>A Task.</returns>
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                // Wait for few second(s)
                await Task.Delay(_pingDelayInMilliseconds, stoppingToken);

                // Ping all routes
                await PingServicesAsync();
            }
        }

        /// <summary>
        /// Pings the services async.
        /// </summary>
        /// <returns>A Task.</returns>
        private async Task PingServicesAsync()
        {
            foreach (var apiRoute in _routesList)
            {
                if (_ignoreRoutesList.Exists(x => x == apiRoute))
                    _ignoreRoutesList.Remove(apiRoute);
                else
                    await PingApi(apiRoute);
            }
        }

        /// <summary>
        /// Pings the api.
        /// </summary>
        /// <param name="pingRoute">The api ping route.</param>
        /// <returns>A Task.</returns>
        private async Task PingApi(string pingRoute)
        {
            try
            {
                var temp = await _httpClient.GetAsync(pingRoute);
            }
            catch 
            { 
                _ignoreRoutesList.Add(pingRoute);
            }
        }
    }
}