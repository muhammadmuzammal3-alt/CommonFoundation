using Microsoft.Extensions.Options;
using Ocelot.Configuration.File;
using System.Collections.Generic;
using System.Linq;

namespace CF.Api.Gateway.Services.RoutesService.Impl
{
    /// <summary>
    /// The routes service.
    /// </summary>
    public class RoutesService : IRoutesService
    {
        private readonly List<FileRoute> _routes;

        /// <summary>
        /// Initializes a new instance of the <see cref="RoutesService"/> class.
        /// </summary>
        public RoutesService(IOptions<List<FileRoute>> options)
        {
            _routes = options.Value;
        }

        /// <summary>
        /// Get all services base urls.
        /// </summary>
        /// <returns>Routes list.</returns>
        public List<string> GetAll()
        {
            var list = new List<string>();

            _routes.ForEach(route =>
            {
                route.DownstreamHostAndPorts.ForEach(host =>
                {
                    if (!route.DownstreamScheme.Equals("ws"))
                        list.Add($"{route.DownstreamScheme}://{host.Host}:{host.Port}");
                });
            });

            list = list.Distinct().ToList();
            list.Sort();

            return list;
        }
    }
}
