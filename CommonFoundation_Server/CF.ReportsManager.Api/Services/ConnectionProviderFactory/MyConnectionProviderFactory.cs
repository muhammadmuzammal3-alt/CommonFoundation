using DevExpress.DataAccess.Web;
using DevExpress.DataAccess.Wizard.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace CF.ReportsManager.Api.Services.ConnectionProviderFactory
{
    public class MyConnectionProviderFactory : IConnectionProviderFactory
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<MyConnectionProviderService> _logger;

        public MyConnectionProviderFactory(IConfiguration configuration, ILogger<MyConnectionProviderService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public IConnectionProviderService Create()
        {
            return new MyConnectionProviderService(_configuration, _logger);
        }
    }
}
