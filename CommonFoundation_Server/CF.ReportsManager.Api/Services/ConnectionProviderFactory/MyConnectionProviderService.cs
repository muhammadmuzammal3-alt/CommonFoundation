using CF.Shared.Models.Helpers;
using CF.Shared.Models.Models;
using DevExpress.DataAccess.ConnectionParameters;
using DevExpress.DataAccess.Sql;
using DevExpress.DataAccess.Wizard.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Configuration;

namespace CF.ReportsManager.Api.Services.ConnectionProviderFactory
{
    /// <summary>
    /// MyConnectionProviderService
    /// </summary>
    public class MyConnectionProviderService : IConnectionProviderService
    {
        private readonly ILogger<MyConnectionProviderService> _logger;

        /// <summary>
        /// Gets the configuration.
        /// </summary>
        public IConfiguration Configuration { get; set; }

        /// <summary>
        /// Initialize my connection provider service
        /// </summary>
        /// <param name="configuration"></param>
        /// <param name="logger"></param>
        public MyConnectionProviderService(IConfiguration configuration, ILogger<MyConnectionProviderService> logger)
        {
            Configuration = configuration;
            _logger = logger;
        }

        /// <summary>
        /// Loads connection
        /// </summary>
        /// <param name="connectionName"></param>
        /// <returns></returns>
        /// <exception cref="KeyNotFoundException"></exception>
        public SqlDataConnection LoadConnection(string connectionName)
        {
            _logger.LogInformation("Devexpress report requested against connection: {connectionName}", connectionName);

            SqlConnectionConfiguration config = Configuration.GetSection($"DBConnections:" + connectionName)
                                                                .Get<SqlConnectionConfiguration>();
            return new SqlDataConnection(connectionName, 
                    new MsSqlConnectionParameters()
                    {
                        AuthorizationType = config.IntegratedSecurity ? MsSqlAuthorizationType.Windows : MsSqlAuthorizationType.SqlServer,
                        DatabaseName = config.InitialCatalog,
                        ServerName = config.Server,
                        UserName = config.User,
                        Password = EncryptionHelper.DecryptString(config.Password)
                    });
        }
    }
}
