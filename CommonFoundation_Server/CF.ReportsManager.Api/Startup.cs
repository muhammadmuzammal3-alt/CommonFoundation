using AutoMapper;
using CF.Domain.Core;
using CF.EventBus.RabbitMQ.Config;
using CF.EventBus.RabbitMQ.Sender;
using CF.EventBus.RabbitMQ.Sender.Impl;
using CF.HealthChecks;
using CF.HealthChecks.Constants;
using CF.ReportsManager.Api.Helpers;
using CF.ReportsManager.Api.Models.Mapping;
using CF.ReportsManager.Api.Services;
using CF.ReportsManager.Api.Services.ConnectionProviderFactory;
using CF.ReportsManager.Api.Services.Reports;
using CF.ReportsManager.Api.Services.Reports.Impl;
using CF.Shared.Models.Helpers;
using CF.Shared.Models.Models;
using CF.Shared.Mvc.Options;
using CF.Shared.Services.Localizations;
using CF.Shared.Services.Localizations.Impl;
using CF.Shared.Services.MiddlewareExtensions;
using CF.Shared.Services.Models.Mapping;
using DevExpress.AspNetCore;
using DevExpress.AspNetCore.Reporting;
using DevExpress.DataAccess.Wizard.Services;
using DevExpress.XtraReports.Web.Extensions;
using DevExpress.XtraReports.Web.WebDocumentViewer;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.DataEncryption;
using Microsoft.EntityFrameworkCore.DataEncryption.Providers;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Globalization;
using System.IO;
using System.Reflection;

namespace CF.ReportsManager.Api
{
    /// <summary>
    /// The startup class.
    /// </summary>
    public class Startup
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Startup"/> class.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        /// <summary>
        /// Gets the configuration.
        /// </summary>
        public IConfiguration Configuration { get; }

        /// <summary>
        /// Configures the services.
        /// </summary>
        /// <param name="services">The services collection.</param>
        public void ConfigureServices(IServiceCollection services)
        {
            ConfigureAutoMapper(services);

            // Adding MVC API controllers to services
            services.AddControllers().AddNewtonsoftJson(options =>
            {
                options.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
            });
            ConfigureSwagger(services);

            //Get Sql connection string
            string connectionString = GetSqlConnectionString();

            services.AddDbContext<CFDbContext>(options =>
            {
                options.UseLoggerFactory(LoggerFactory.Create(builder => builder.AddConsole()));
                options.UseSqlServer(connectionString, x => x.MigrationsAssembly("CF.Domain.Core"));
            });

            ConfigureEventBus(services);

            // Configures the encryption provider.
            ConfigureEncryptionProvider(services);

            // Setting up Http Context Accessor to be used to get username from header
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

            // Configure controller services
            ConfigureControllerServices(services);

            // Configure SignalR
            services.AddSignalR();

            // Configure health checks
            ConfigureHealthChecks(services);

            // Get service information e.g., service name
            services.Configure<ServiceInformation>(Configuration.GetSection(nameof(ServiceInformation)));

            // Register reporting services in an application's dependency injection container.
            services.AddDevExpressControls();

            // Register the storage after the AddDevExpressControls method call.
            services.AddScoped<ReportStorageWebExtension, CustomReportStorageWebExtension>();

            // Configure connection provider factory
            services.ConfigureReportingServices(configurator =>
            {
                configurator.ConfigureWebDocumentViewer(viewerConfigurator =>
                {
                    viewerConfigurator.RegisterConnectionProviderFactory<MyConnectionProviderFactory>();
                });
            });

            // Add MVC services
            services.AddMvc(options =>
            {
                options.EnableEndpointRouting = false;
                options.Conventions.Add(new ApiExplorerIgnores());
            });

            // Add Cors support
            services.AddCors(options =>
            {
                options.AddDefaultPolicy(builder =>
                builder.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
            });
        }

        private string GetSqlConnectionString()
        {
            SqlConnectionConfiguration config = Configuration.GetSection($"DBConnections:LocalDB")
                                                                .Get<SqlConnectionConfiguration>();
            return SqlConnectionHelper.ToConnectionString(config);
        }

        /// <summary>
        /// Configures the services required by controller.
        /// </summary>
        /// <param name="services">The services.</param>
        private static void ConfigureControllerServices(IServiceCollection services)
        {
            // Setting up Http Context Accessor to be used to get username from header
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

            //Configure Reports Service
            services.AddScoped<IReportService, ReportService>();

            //Configure Connection Provider Service
            services.AddScoped<IConnectionProviderService, MyConnectionProviderService>();
            services.AddSingleton<WebDocumentViewerOperationLogger, MyOperationLogger>();

            // Configure Localizations Serive
            services.AddScoped<ILocalizationsService, LocalizationsService>();
        }

        /// <summary>
        /// Configures the health checks.
        /// </summary>
        /// <param name="services">The services.</param>
        private void ConfigureHealthChecks(IServiceCollection services)
        {
            // Get service name from configuration
            string serviceName = Configuration.GetSection(nameof(ServiceInformation))[nameof(serviceName)];

            // Create rabbit mq connection
            var rabbitmqConfig = new RabbitMqConfiguration();

            var encryptedPassword = Configuration.GetValue<string>($"RabbitMQ:{nameof(rabbitmqConfig.Password)}");
            var decryptedPassword = EncryptionHelper.DecryptString(encryptedPassword);

            rabbitmqConfig.Hostname = Configuration.GetValue<string>($"RabbitMQ:{nameof(rabbitmqConfig.Hostname)}");
            rabbitmqConfig.UserName = Configuration.GetValue<string>($"RabbitMQ:{nameof(rabbitmqConfig.UserName)}");
            rabbitmqConfig.Password = decryptedPassword;

            //Get Sql connection string
            string connectionString = GetSqlConnectionString();

            // Registers required services for health checks
            services.AddHealthChecks()
                .AddUrlGroup(
                    new Uri("http://localhost:7101/api/v1/monitoring/ping"),
                    name: serviceName,
                    failureStatus: HealthStatus.Unhealthy,
                    timeout: new TimeSpan(0, 0, 15, 0, 0),
                    tags: new string[] { serviceName, HealthCheckConstants.Microservice })
                .AddCheck(
                    $"{serviceName}{HealthCheckConstants.Database}",
                    new SqlConnectionHealthCheck(connectionString),
                    HealthStatus.Unhealthy,
                    new string[] { serviceName, HealthCheckConstants.Database })
                .AddRabbitMQ(
                    $"amqp://{rabbitmqConfig.UserName}:{rabbitmqConfig.Password}@{rabbitmqConfig.Hostname}",
                    name: $"{serviceName}{HealthCheckConstants.RabbitMQ}",
                    failureStatus: HealthStatus.Unhealthy,
                    tags: new string[] { serviceName, HealthCheckConstants.RabbitMQ });
        }

        /// <summary>
        /// Configures the auto mapper.
        /// </summary>
        /// <param name="services">The services collection.</param>
        private static void ConfigureAutoMapper(IServiceCollection services)
        {
            var mapperConfig = new MapperConfiguration(mc =>
            {
                mc.AddProfile(new MappingProfile());
                mc.AddProfile(new CommonMappingProfile());
            });

            IMapper mapper = mapperConfig.CreateMapper();
            services.AddSingleton(mapper);
        }

        /// <summary>
        /// Configures the encryption provider.
        /// </summary>
        /// <param name="services">The services.</param>
        private void ConfigureEncryptionProvider(IServiceCollection services)
        {
            string encryptionKey = EncryptionHelper.GetKey();
            IEncryptionProvider encryptionProvider = new AesProvider(Convert.FromBase64String(encryptionKey));
            services.AddSingleton(encryptionProvider);
        }

        /// <summary>
        /// Configures the event bus.
        /// </summary>
        /// <param name="services">The services required to configure.</param>
        private void ConfigureEventBus(IServiceCollection services)
        {
            services.AddOptions();

            services.Configure<RabbitMqConfiguration>(Configuration.GetSection("RabbitMq"));
            services.AddTransient<IEventSender, EventSender>();
        }

        /// <summary>
        /// Configures the swagger.
        /// </summary>
        /// <param name="services">The services collection.</param>
        private static void ConfigureSwagger(IServiceCollection services)
        {
            // Register the Swagger generator, defining 1 or more Swagger documents
            services.AddSwaggerGen(swagger =>
            {
                swagger.SwaggerDoc("v1", new OpenApiInfo
                {
                    Version = "v1",
                    Title = "UnixFor - Reports Manager",
                    Description = "UnixFor - Reports Manager",
                });

                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

                swagger.IncludeXmlComments(xmlPath);
            });
        }

        /// <summary>
        /// Configures the.
        /// </summary>
        /// <param name="app">The application builder.</param>
        /// <param name="env">The web host enviornment.</param>
        /// <param name="loggerFactory">The logger factory.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="context">The database context.</param>
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ILoggerFactory loggerFactory, ILogger<Startup> logger, CFDbContext context)
        {
            if (Configuration.GetValue<bool>("LogEachHttpRequest")) app.UseRequestLogging();

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler(a => a.Run(async context =>
                {
                    var exceptionHandlerPathFeature = context.Features.Get<IExceptionHandlerPathFeature>();
                    var exception = exceptionHandlerPathFeature.Error;

                    // Log Exception
                    logger.LogError(exception.Message, exception);

                    var result = JsonConvert.SerializeObject(new { error = exception.Message });
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsync(result);
                }));

            }

            loggerFactory.AddFile(Configuration.GetValue<string>("LogsFilePath"));

            if (Configuration.GetValue<bool>("UseHttpsRedirection"))
                app.UseHttpsRedirection();

            // Enable middleware to serve generated Swagger as a JSON endpoint.
            app.UseSwagger(c =>
            {
                c.SerializeAsV2 = true;
            });

            // Enable middleware to serve swagger-ui (HTML, JS, CSS, etc.),
            // specifying the Swagger JSON endpoint.
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "UnixFor Foundation - Reports Manager");
            });

            app.UseStaticFiles();

            // Initialize reporting services.
            app.UseDevExpressControls();

            app.UseRouting();

            // Cors Policy
            app.UseCors();

            app.UseAuthorization();

            //app.UseEndpoints(endpoints =>
            //{
            //    endpoints.MapControllers();
            //});
            app.UseEndpoints(endpoints => {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
            });

            // Setup health check endpoint
            app.UseHealthChecks("/healthcheck", new HealthCheckOptions
            {
                Predicate = _ => true,
                ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
            });

            logger.LogInformation("Service Started Successfully.");
            logger.LogInformation("ServicePath: {0}", AppContext.BaseDirectory);
            logger.LogInformation("Version: {0}", Assembly.GetExecutingAssembly().GetName().Version);
            logger.LogInformation("Profile: {0}", System.Diagnostics.Process.GetCurrentProcess().ProcessName);
        }
    }
}
